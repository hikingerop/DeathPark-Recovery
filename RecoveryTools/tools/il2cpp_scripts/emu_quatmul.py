# Emulate the inlined quaternion multiply after Internal_FromEulerRad to decide operand order.
# Usage: emu_quatmul.py <start VA> <end VA (the str q0 to the field)> <layout: comma list of sp offsets for r.x,r.y,r.z,r.w>
import sys, struct, unicorn as uc
from unicorn.arm64_const import *
f=open('/home/user/park/apk/apkdata/lib/arm64-v8a/libil2cpp.so','rb').read()
start=int(sys.argv[1],16); end=int(sys.argv[2],16)
offs=[int(x,16) for x in sys.argv[3].split(',')]
code_base=start & ~0xfff
mu=uc.Uc(uc.UC_ARCH_ARM64, uc.UC_MODE_ARM)
mu.mem_map(code_base, 0x10000)
mu.mem_write(code_base, f[code_base-0x4000:code_base-0x4000+0x10000])
mu.mem_map(0x100000, 0x10000)  # stack
mu.mem_map(0x200000, 0x1000)   # object
SP=0x108000
r=(0.1,0.2,0.3,0.927)   # x,y,z,w (any non-commuting pair)
e=(0.5,-0.4,0.25,0.7)
for o,val in zip(offs,r):
    mu.mem_write(SP+o, struct.pack('<4f', val,0,0,0))
mu.reg_write(UC_ARM64_REG_SP, SP)
mu.reg_write(UC_ARM64_REG_X19, 0x200000)
# euler result in s0..s3
mu.reg_write(UC_ARM64_REG_CPACR_EL1, 0x300000)
for reg,val in zip((UC_ARM64_REG_Q0,UC_ARM64_REG_Q1,UC_ARM64_REG_Q2,UC_ARM64_REG_Q3), e):
    mu.reg_write(reg, int.from_bytes(struct.pack('<4f', val,0,0,0),'little'))
mu.emu_start(start, end+4)
out=struct.unpack('<4f', mu.mem_read(0x200000+int(sys.argv[4],16), 16))
def mul(l,rr):
    lx,ly,lz,lw=l; rx,ry,rz,rw=rr
    return (lw*rx+lx*rw+ly*rz-lz*ry, lw*ry+ly*rw+lz*rx-lx*rz, lw*rz+lz*rw+lx*ry-ly*rx, lw*rw-lx*rx-ly*ry-lz*rz)
print('emulated', [round(x,5) for x in out])
print('rot*euler', [round(x,5) for x in mul(r,e)])
print('euler*rot', [round(x,5) for x in mul(e,r)])
