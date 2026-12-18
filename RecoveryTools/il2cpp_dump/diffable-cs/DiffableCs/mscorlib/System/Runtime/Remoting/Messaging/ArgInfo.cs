namespace System.Runtime.Remoting.Messaging;

[Token(Token = "0x200037D")]
internal class ArgInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000DFD")]
	private Int32[] _paramMap; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000DFE")]
	private int _inoutArgCount; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000DFF")]
	private MethodBase _method; //Field offset: 0x20

	[Address(RVA = "0x11AB1A4", Offset = "0x11AB1A4", Length = "0x1B4")]
	[Token(Token = "0x6001BB9")]
	public ArgInfo(MethodBase method, ArgInfoType type) { }

	[Address(RVA = "0x11AB358", Offset = "0x11AB358", Length = "0xF8")]
	[Token(Token = "0x6001BBA")]
	public Object[] GetInOutArgs(Object[] args) { }

}

