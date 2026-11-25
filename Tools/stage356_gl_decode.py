import ctypes as C,os
os.environ['EGL_PLATFORM']='surfaceless';os.environ['LIBGL_ALWAYS_SOFTWARE']='1'
e=C.CDLL('libEGL.so.1');g=C.CDLL('libGL.so.1');V=C.c_void_p;I=C.c_int;U=C.c_uint

def fn(lib,n,r,args):
 f=getattr(lib,n);f.restype=r;f.argtypes=args;return f
D=fn(e,'eglGetDisplay',V,[V])(None);a=I();b=I();assert fn(e,'eglInitialize',U,[V,C.POINTER(I),C.POINTER(I)])(D,C.byref(a),C.byref(b));assert fn(e,'eglBindAPI',U,[U])(0x30A2)
attrs=(I*7)(0x3033,1,0x3040,8,0x3024,8,0x3038);cfg=V();num=I();assert fn(e,'eglChooseConfig',U,[V,C.POINTER(I),C.POINTER(V),I,C.POINTER(I)])(D,attrs,C.byref(cfg),1,C.byref(num)) and num.value
ctx=fn(e,'eglCreateContext',V,[V,V,V,C.POINTER(I)])(D,cfg,None,(I*1)(0x3038));assert ctx;assert fn(e,'eglMakeCurrent',U,[V,V,V,V])(D,None,None,ctx)
get=fn(g,'glGetString',C.c_char_p,[U]);print(get(0x1F02));ext=get(0x1F03) or b'';print([x for x in ext.split() if b'astc' in x.lower() or b'etc' in x.lower() or b'ES3' in x]);
import numpy as np
G=fn(g,'glGetError',U,[])
gen=fn(g,'glGenTextures',None,[I,C.POINTER(U)]);bind=fn(g,'glBindTexture',None,[U,U]);up=fn(g,'glCompressedTexImage2D',None,[U,I,U,I,I,I,I,V]);read=fn(g,'glGetTexImage',None,[U,I,U,U,V]);delete=fn(g,'glDeleteTextures',None,[I,C.POINTER(U)]);store=fn(g,'glPixelStorei',None,[U,I]);store(0x0D05,1)
fmtmap={34:(0x9274,4,4,8),45:(0x9274,4,4,8),46:(0x9276,4,4,8),47:(0x9278,4,4,16),48:(0x93B0,4,4,16),49:(0x93B2,5,5,16),50:(0x93B4,6,6,16),51:(0x93B7,8,8,16),52:(0x93BB,10,10,16),53:(0x93BD,12,12,16)}
def decode(fmt,w,h,data):
 f,bx,by,bytesblock=fmtmap[fmt];n=((w+bx-1)//bx)*((h+by-1)//by)*bytesblock;assert len(data)>=n
 t=U();gen(1,C.byref(t));bind(0x0DE1,t);buf=C.create_string_buffer(data[:n]);up(0x0DE1,0,f,w,h,0,n,buf);err=G();assert not err,hex(err)
 a=np.empty((h,w,4),np.uint8);read(0x0DE1,0,0x1908,0x1401,a.ctypes.data);err=G();delete(1,C.byref(t));assert not err,hex(err);return a
