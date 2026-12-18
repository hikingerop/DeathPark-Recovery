import sys, capstone
f=open('/home/user/park/apk/apkdata/lib/arm64-v8a/libil2cpp.so','rb').read()
md=capstone.Cs(capstone.CS_ARCH_ARM64, capstone.CS_MODE_ARM)
addr=int(sys.argv[1],16); n=int(sys.argv[2]); delta=int(sys.argv[3],16) if len(sys.argv)>3 else 0x4000
off=addr-delta
for i in md.disasm(f[off:off+n*4], addr):
    print(hex(i.address), i.mnemonic, i.op_str)
