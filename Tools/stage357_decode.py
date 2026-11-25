#!/usr/bin/env python3
"""Decode original FSB5 sample data. Uses exact CRC-matched Vorbis setup packets and standard IMA ADPCM. No resampling, synthesis or substitution."""
import argparse, pathlib, json, struct, hashlib, zlib, ctypes as c, wave, re, subprocess, tempfile, collections, zipfile
import numpy as np
import soundfile as sf
from stage357_vorbis_setup import bank, Packet, opaque, lib

def sha(x):return hashlib.sha256(x).hexdigest()
def chunk(tag,b):return tag+struct.pack('<I',len(b))+b+(b'\0' if len(b)%2 else b'')
def ima(data,ch,n,rate):
    # Xbox IMA uses 64 output samples per 36 bytes/channel; MS IMA emits one extra final sample per block.
    bs=36*ch;blocks=(n+63)//64;need=bs*blocks
    assert len(data)>=need and len(data)-need<32 and not any(data[need:]),(len(data),need)
    for off in range(0,need,bs):
        for k in range(ch): assert data[off+4*k+2]<=88 and data[off+4*k+3]==0
    fmt=struct.pack('<HHIIHHHH',0x11,ch,rate,rate*bs//65,bs,4,2,65)
    body=b'WAVE'+chunk(b'fmt ',fmt)+chunk(b'data',data[:need]);riff=b'RIFF'+struct.pack('<I',len(body))+body
    with tempfile.TemporaryDirectory() as td:
        p=pathlib.Path(td)/'a.wav';p.write_bytes(riff)
        pcm=subprocess.run(['ffmpeg','-v','error','-xerror','-i',str(p),'-f','s16le','-acodec','pcm_s16le','-'],capture_output=True,check=True).stdout
        a=np.frombuffer(pcm,dtype='<i2').reshape(blocks,65,ch)[:,:64,:].reshape(-1,ch)[:n]
        assert len(a)==n
        # Validate that decoded block predictors exactly match the original headers.
        for i in range(blocks):
            for k in range(ch): assert a[i*64,k]==struct.unpack_from('<h',data,i*bs+4*k)[0]
    return a,{'decoder':'FFmpeg MS-IMA block decode / Xbox 64-sample framing','blocks':blocks,'paddingBytes':len(data)-need}

def packet(b,num=0):
    arr=(c.c_ubyte*len(b)).from_buffer_copy(b);return Packet(arr,len(b),int(num==0),0,0,num),arr

def header(ch,rate,bs):return b'\x01vorbis'+struct.pack('<IBIiiiBB',0,ch,rate,0,0,0,bs,1)
COMMENT=b'\x03vorbis'+struct.pack('<I',0)+struct.pack('<I',0)+b'\x01'
CRC=[]
for k in range(256):
    val=k<<24
    for _ in range(8):val=((val<<1)^ (0x04c11db7 if val&0x80000000 else 0))&0xffffffff
    CRC.append(val)
def page(payload,seq,gran,flag):
    lace=bytes([255]*(len(payload)//255)+[len(payload)%255]);assert len(lace)<=255
    buf=bytearray(b'OggS'+struct.pack('<BBqIIIB',0,flag,gran,0x5041524b,seq,0,len(lace))+lace+payload);crc=0
    for v in buf:crc=((crc<<8)&0xffffffff)^CRC[(crc>>24)^v]
    struct.pack_into('<I',buf,22,crc);return bytes(buf)
def vorbis(data,ch,rate,n,setup,known):
    packets=[];pos=0
    while pos+2<=len(data):
        size=struct.unpack_from('<H',data,pos)[0];pos+=2
        if size==0:break
        assert pos+size<=len(data);packets.append(data[pos:pos+size]);pos+=size
    assert len(packets)>1 and not any(data[pos:]),(len(data),pos)
    v=lib('vorbis');v.vorbis_packet_blocksize.argtypes=[c.c_void_p,c.POINTER(Packet)];v.vorbis_packet_blocksize.restype=c.c_long
    candidates=[]
    for bs in ([known] if known else [0xa9,0x99,0xa8,0xb8,0xb9,0x98,0xaa,0x88,0xba,0xc8,0xc9,0xa7,0x97,0xb7]):
        vi,vc=opaque(),opaque();v.vorbis_info_init(vi);v.vorbis_comment_init(vc)
        try:
            h=[header(ch,rate,bs),COMMENT,setup]
            for i,b in enumerate(h):
                pkt,hold=packet(b,i)
                if v.vorbis_synthesis_headerin(vi,vc,c.byref(pkt))!=0:break
            else:
                sizes=[]
                for i,b in enumerate(packets):
                    pkt,hold=packet(b,i+3);sizes.append(v.vorbis_packet_blocksize(vi,c.byref(pkt)))
                if min(sizes)<=0:continue
                counts=[0]+[(a+b)//4 for a,b in zip(sizes,sizes[1:])];total=sum(counts)
                if total-counts[-1]<n<=total:candidates.append((bs,counts,h,total))
        finally:v.vorbis_comment_clear(vc);v.vorbis_info_clear(vi)
    if len(candidates)>1:
        # All independently identified encoder configurations and unambiguous APK-only setups use 0xb8.
        candidates=[x for x in candidates if x[0]==0xb8]
    assert len(candidates)==1,[(hex(x[0]),x[3],x[1][-1]) for x in candidates]
    bs,counts,h,total=candidates[0];buf=[page(x,i,0,2 if i==0 else 0) for i,x in enumerate(h)];gran=0
    for i,(p,k) in enumerate(zip(packets,counts)):
        gran+=k;last=i==len(packets)-1;buf.append(page(p,i+3,n if last else gran,4 if last else 0))
    with tempfile.TemporaryDirectory() as td:
        p=pathlib.Path(td)/'a.ogg';p.write_bytes(b''.join(buf));floats,sr=sf.read(p,dtype='float32',always_2d=True);assert sr==rate and floats.shape==(n,ch),(floats.shape,n,ch);assert np.all(np.isfinite(floats));a=np.clip(np.rint(floats.astype(np.float64)*32768),-32768,32767).astype(np.int16)
        # Separate decoder cross-check; native FFmpeg may differ by quantization of at most a few LSB.
        raw=subprocess.run(['ffmpeg','-v','error','-xerror','-i',str(p),'-f','s16le','-acodec','pcm_s16le','-'],capture_output=True,check=True).stdout
        other=np.frombuffer(raw,dtype='<i2').reshape(-1,ch)
        # FFmpeg may expose Vorbis priming or discard padding differently. Record rather than conceal.
        check={'ffmpegFrames':len(other),'sameFrameCount':len(other)==n}
        if len(other)==n:
            dif=np.abs(a.astype(np.int32)-other.astype(np.int32));check.update({'maxAbsDifference':int(dif.max()),'meanAbsDifference':float(dif.mean())})
    return a,{'decoder':'libsndfile/libvorbis exact-CRC setup','blocksizeByte':bs,'packets':len(packets),'naturalFrames':total,'codecEndPadding':total-n,'clippedFloatSamples':int(np.count_nonzero((floats>=1)|(floats< -1))),'blocksizeBasis':'exact encoder match' if known else 'APK CRC / packet duration / common b8 layout','crossCheck':check}

def category(name):
    for cat,pat in [('Concrete',r'бетон|concrete'),('Wood',r'wood|дерев'),('Slime',r'слиз|slime'),('Dirt',r'гряз|dirt'),('Metal',r'металл|metal'),('Trash',r'мусор|trash')]:
        if re.search(pat,name,re.I):return cat
    return 'Unclassified'
def main():
    p=argparse.ArgumentParser();p.add_argument('--apk',required=True);p.add_argument('--base',required=True);p.add_argument('--setup',required=True);p.add_argument('--out',required=True);a=p.parse_args();base=pathlib.Path(a.base);setup=pathlib.Path(a.setup);out=pathlib.Path(a.out);dest=out/'Assets/ParkProject/Recovery360/WAV';dest.mkdir(parents=True,exist_ok=True);reports=out/'Reports';reports.mkdir(exist_ok=True)
    m=json.loads((base/'Reports/Stage352_Audio_Manifest.json').read_text())['clips'];meta=json.loads((setup/'setup_report.json').read_text())['matched'];z=zipfile.ZipFile(a.apk);original={};rows=[]
    for x in m:
        row=dict(x);row['category']=category(x['name']);row['status']='UNRESOLVED'
        try:
            b=(base/'SourceOriginal/AudioFSB5'/x['bankFile']).read_bytes();assert sha(b)==x['sha256'];res=x['resource'];
            if res not in original:
                names=[y for y in z.namelist() if y=='assets/bin/Data/'+res or y.startswith('assets/bin/Data/'+res+'.split')];assert names;original[res]=b''.join(z.read(y) for y in sorted(names,key=lambda y:int(y.rsplit('.split',1)[-1]) if '.split' in y else 0))
            assert original[res][x['offset']:x['offset']+x['size']]==b
            codec,n,parts,data=bank(b);assert codec==x['codecMode'] and n==x['samples'];ch=x['channels'];rate=x['sampleRate']
            if codec==7:pcm,info=ima(data,ch,n,rate)
            else:
                assert codec==15;crc=struct.unpack_from('<I',parts[11])[0];s=(setup/f'{crc:08x}.bin').read_bytes();assert zlib.crc32(s)==crc
                pcm,info=vorbis(data,ch,rate,n,s,meta[f'{crc:08x}'].get('blocksizeByte'));info['setupCRC32']=f'{crc:08x}'
            assert pcm.shape==(n,ch) and np.any(pcm);folder=dest/row['category'];folder.mkdir(exist_ok=True);name=re.sub(r'[^\w -]','_',x['name']).strip() or 'unnamed';name+='__'+re.sub(r'[^A-Za-z0-9_-]','_',x['key']);f=folder/(name+'.wav')
            with wave.open(str(f),'wb') as w:w.setnchannels(ch);w.setsampwidth(2);w.setframerate(rate);w.writeframes(pcm.astype('<i2').tobytes())
            with wave.open(str(f),'rb') as w:assert (w.getnchannels(),w.getframerate(),w.getnframes())==(ch,rate,n) and w.readframes(n)==pcm.astype('<i2').tobytes()
            row.update({'status':'DECODED_SOURCE_METADATA_MATCH','file':str(f.relative_to(out)),'wavSHA256':sha(f.read_bytes()),'decode':info,'peakPCM16':int(np.max(np.abs(pcm.astype(np.int32))))})
        except Exception as e:row['error']=repr(e)
        rows.append(row)
    (reports/'Stage357_Audio_Decode.json').write_text(json.dumps({'clips':rows},ensure_ascii=False,indent=2));print(collections.Counter((x['codecMode'],x['status']) for x in rows));print(collections.Counter(x.get('error') for x in rows if x['status']=='UNRESOLVED'))
if __name__=='__main__':main()
