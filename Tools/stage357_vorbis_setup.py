#!/usr/bin/env python3
"""Find exact Vorbis setup packets from a user-supplied Unity APK, and from local libvorbis encoder configurations. No approximated headers accepted."""
import ctypes as c, ctypes.util, zlib, struct, re, zipfile, pathlib, json, argparse
class Packet(c.Structure):
    _fields_=[('packet',c.POINTER(c.c_ubyte)),('bytes',c.c_long),('bos',c.c_long),('eos',c.c_long),('granule',c.c_int64),('number',c.c_int64)]
def lib(name):return c.CDLL(ctypes.util.find_library(name))
def opaque():return (c.c_longlong*1024)()
def find_apk(z,targets):
    found={}
    for name in ('lib/arm64-v8a/libunity.so','lib/armeabi-v7a/libunity.so'):
        if name not in z.namelist():continue
        b=z.read(name)
        for hit in re.finditer(b'\x05vorbis',b):
            start=hit.start();crc=0
            for end in range(start,min(len(b),start+20000)):
                crc=zlib.crc32(b[end:end+1],crc)
                if crc in targets:
                    packet=b[start:end+1]
                    if crc in found: assert found[crc][0]==packet
                    else:found[crc]=(packet,{'source':name,'offset':start,'length':len(packet)})
    return found
def encode_search(targets,configs):
    v=lib('vorbis');e=lib('vorbisenc');e.vorbis_encode_init_vbr.argtypes=[c.c_void_p,c.c_long,c.c_long,c.c_float];found={}
    for channels,rate in sorted(configs):
        for i in range(-20,201):
            quality=i/200
            vi,vd,vc=opaque(),opaque(),opaque();a,b,d=Packet(),Packet(),Packet();v.vorbis_info_init(vi)
            try:
                if e.vorbis_encode_init_vbr(vi,channels,rate,quality):continue
                if v.vorbis_analysis_init(vd,vi):continue
                v.vorbis_comment_init(vc)
                try:
                    if v.vorbis_analysis_headerout(vd,vc,c.byref(a),c.byref(b),c.byref(d)):continue
                    setup=c.string_at(d.packet,d.bytes);crc=zlib.crc32(setup)
                    if crc in targets:
                        ident=c.string_at(a.packet,a.bytes)
                        found[crc]=(setup,{'source':'local libvorbis encoder','channels':channels,'rate':rate,'quality':quality,'blocksizeByte':ident[28]})
                finally:v.vorbis_comment_clear(vc);v.vorbis_dsp_clear(vd)
            finally:v.vorbis_info_clear(vi)
    return found

def bank(b):
    assert b[:4]==b'FSB5';ver,n,h,ns,d,codec=struct.unpack_from('<6I',b,4);assert ver==1 and n==1 and 60+h+ns+d==len(b)
    mode=struct.unpack_from('<Q',b,60)[0];pos=68;more=mode&1;chunks={}
    while more:
        flag=struct.unpack_from('<I',b,pos)[0];pos+=4;more=flag&1;sz=(flag>>1)&0xffffff;kind=flag>>25;assert pos+sz<=60+h;chunks[kind]=b[pos:pos+sz];pos+=sz
    assert pos<=60+h
    assert ((mode>>7)&0x7ffffff)==0
    return codec,mode>>34,chunks,b[60+h+ns:]
if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('--apk',required=True);p.add_argument('--base',required=True);p.add_argument('--out',required=True);a=p.parse_args();base=pathlib.Path(a.base);out=pathlib.Path(a.out);out.mkdir(parents=True,exist_ok=True)
    clips=json.loads((base/'Reports/Stage352_Audio_Manifest.json').read_text())['clips'];targets=set();configs=set()
    for x in clips:
        if x['codecMode']==15:
            _,_,chunks,_=bank((base/'SourceOriginal/AudioFSB5'/x['bankFile']).read_bytes());targets.add(struct.unpack_from('<I',chunks[11])[0]);configs.add((x['channels'],x['sampleRate']))
    f=find_apk(zipfile.ZipFile(a.apk),targets);print('APK exact CRC matches:',len(f),flush=True);g=encode_search(targets,configs);print('Encoder exact CRC matches:',len(g),flush=True);
    for k,(packet,meta) in g.items():
        if k in f: assert f[k][0]==packet;f[k][1]["encoderMatch"]=meta;f[k][1]["blocksizeByte"]=meta["blocksizeByte"]
        else:f[k]=(packet,meta)
    # setup bytes retained only as transient decoder inputs; provenance report can be distributed independently.
    for k,(b,meta) in f.items():(out/f'{k:08x}.bin').write_bytes(b)
    (out/'setup_report.json').write_text(json.dumps({'targets':[f'{x:08x}' for x in sorted(targets)],'matched':{f'{k:08x}':meta for k,(b,meta) in f.items()}},indent=2))
