#!/usr/bin/env python3
"""Independent IMA block decoder; compare PCM with earlier export without rewriting audio."""
import argparse, json, pathlib, struct, wave, hashlib
import numpy as np
STEPS=[7,8,9,10,11,12,13,14,16,17,19,21,23,25,28,31,34,37,41,45,50,55,60,66,73,80,88,97,107,118,130,143,157,173,190,209,230,253,279,307,337,371,408,449,494,544,598,658,724,796,876,963,1060,1166,1282,1411,1552,1707,1878,2066,2272,2499,2749,3024,3327,3660,4026,4428,4871,5358,5894,6484,7132,7845,8630,9493,10442,11487,12635,13899,15289,16818,18500,20350,22385,24623,27086,29794,32767]
INDEX=(-1,-1,-1,-1,2,4,6,8)
def decode(data,n,ch):
    block=36*ch; blocks=(n+63)//64
    assert len(data)>=blocks*block and len(data)-blocks*block<32 and not any(data[blocks*block:])
    out=np.empty((blocks,64,ch),dtype=np.int16)
    for b in range(blocks):
        off=b*block
        for c in range(ch):
            val,idx,res=struct.unpack_from('<hBB',data,off+4*c); assert idx<=88 and res==0
            out[b,0,c]=val; k=1
            for g in range(8):
                for x in data[off+4*ch+g*4*ch+c*4:off+4*ch+g*4*ch+c*4+4]:
                    for nib in (x&15,x>>4):
                        if k==64: break
                        step=STEPS[idx]; diff=((2*(nib&7)+1)*step)>>3
                        val=max(-32768,min(32767,val-diff if nib&8 else val+diff));idx=max(0,min(88,idx+INDEX[nib&7]));out[b,k,c]=val;k+=1
            assert k==64
    return out.reshape(-1,ch)[:n]
def main():
    p=argparse.ArgumentParser();p.add_argument('--banks',required=True);p.add_argument('--audio',required=True);p.add_argument('--report',required=True);a=p.parse_args();root=pathlib.Path(a.audio);rows=[]
    for x in json.loads((root/'Reports/Stage357_Audio_Decode.json').read_text())['clips']:
        if x['codecMode']!=7:continue
        raw=(pathlib.Path(a.banks)/x['bankFile']).read_bytes();assert hashlib.sha256(raw).hexdigest()==x['sha256'];version,num,hs,ns,ds,mode=struct.unpack_from('<6I',raw,4);assert raw[:4]==b'FSB5' and (version,num,mode)==(1,1,7) and len(raw)==60+hs+ns+ds
        decoded=decode(raw[60+hs+ns:],x['samples'],x['channels']);path=root/x['file'];assert hashlib.sha256(path.read_bytes()).hexdigest()==x['wavSHA256']
        with wave.open(str(path)) as w:
            assert (w.getnchannels(),w.getframerate(),w.getnframes(),w.getsampwidth())==(x['channels'],x['sampleRate'],x['samples'],2);previous=np.frombuffer(w.readframes(w.getnframes()),dtype='<i2').reshape(-1,x['channels'])
        diff=np.abs(decoded.astype(np.int32)-previous.astype(np.int32));rows.append(dict(key=x['key'],samples=x['samples'],channels=x['channels'],maxAbsDifference=int(diff.max()),differentSamples=int(np.count_nonzero(diff)),pcmSHA256=hashlib.sha256(decoded.astype('<i2').tobytes()).hexdigest()))
    r=dict(method='Independent Python IMA nibble expansion; 64 samples per Xbox block, same framing assumption as previous export',checked=len(rows),exact=sum(x['maxAbsDifference']==0 for x in rows),maxAbsDifference=max(x['maxAbsDifference'] for x in rows),clips=rows);pathlib.Path(a.report).write_text(json.dumps(r,indent=2));print({k:v for k,v in r.items() if k!='clips'})
if __name__=='__main__':main()
