import ctypes as C, os
os.environ['EGL_PLATFORM']='surfaceless'; e=C.CDLL('libEGL.so.1'); P=C.c_void_p; I=C.c_int; U=C.c_uint
def f(n,t,args):
 a=getattr(e,n);a.restype=t;a.argtypes=args;return a
get=f('eglGetDisplay',P,[P]); init=f('eglInitialize',U,[P,C.POINTER(I),C.POINTER(I)]); bind=f('eglBindAPI',U,[U]);choose=f('eglChooseConfig',U,[P,C.POINTER(I),C.POINTER(P),I,C.POINTER(I)]); create=f('eglCreateContext',P,[P,P,P,C.POINTER(I)]);make=f('eglMakeCurrent',U,[P,P,P,P]); proc=f('eglGetProcAddress',P,[C.c_char_p]);
d=get(None);a=I();b=I(); print('init',init(d,C.byref(a),C.byref(b)),a.value,b.value);print('bind',bind(0x30A2)); cfg=P();n=I();print('choose',choose(d,(I*5)(0x3040,8,0x3033,1,0x3038),C.byref(cfg),1,C.byref(n)),n.value);ctx=create(d,cfg,None,(I*1)(0x3038));print('ctx',ctx,'make',make(d,None,None,ctx)); glstr=C.CFUNCTYPE(C.c_char_p,U)(proc(b'glGetString'));print(glstr(0x1F02),glstr(0x1F01));s=glstr(0x1F03);print([x for x in s.split() if b'astc' in x.lower()])
import numpy as np
from PIL import Image
def gl(n,t,*args): return C.CFUNCTYPE(t,*args)(proc(n.encode()))
gen=gl('glGenTextures',None,I,C.POINTER(U)); bindtex=gl('glBindTexture',None,U,U); upload=gl('glCompressedTexImage2D',None,U,I,U,I,I,I,I,P); error=gl('glGetError',U); download=gl('glGetTexImage',None,U,I,U,U,P); delete=gl('glDeleteTextures',None,I,C.POINTER(U)); texparam=gl('glGetTexLevelParameteriv',None,U,I,U,C.POINTER(I))
def decode(raw,w,h,fmt):
 internal={51:0x93B7,52:0x93BB,34:0x9274}[fmt] # ASTC 8x8 and 10x10 (verify index)
 t=U();gen(1,C.byref(t));bindtex(0x0DE1,t); assert error()==0
 try:
  upload(0x0DE1,0,internal,w,h,0,len(raw),C.cast(C.create_string_buffer(raw),P)); err=error(); assert not err,hex(err)
  x=I();texparam(0x0DE1,0,0x1000,C.byref(x));assert x.value==w
  out=np.empty((h,w,4),np.uint8);download(0x0DE1,0,0x1908,0x1401,out.ctypes.data);err=error();assert not err,hex(err)
  return out
 finally:delete(1,C.byref(t))
if __name__=='__main__':
 # constant void-extent RGBA ASTC block: R=0x2222 G=0x4444 B=0x8888 A=0xffff
 raw=bytes.fromhex('fc fd ff ff ff ff ff ff 22 22 44 44 88 88 ff ff'); print(decode(raw,8,8,51)[0,0]);print(decode(raw,10,10,52)[0,0]);print(decode(bytes(8),4,4,34)[0,0])
