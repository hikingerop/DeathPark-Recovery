namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x20003EA")]
internal sealed class BinaryMethodCall
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000F71")]
	private string methodName; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000F72")]
	private string typeName; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000F73")]
	private Object[] args; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000F74")]
	private object callContext; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000F75")]
	private Type[] argTypes; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000F76")]
	private bool bArgsPrimitive; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000F77")]
	private MessageEnum messageEnum; //Field offset: 0x3C

	[Address(RVA = "0x11C4508", Offset = "0x11C4508", Length = "0x10")]
	[Token(Token = "0x6001DFF")]
	public BinaryMethodCall() { }

	[Address(RVA = "0x11C4504", Offset = "0x11C4504", Length = "0x4")]
	[Token(Token = "0x6001DFE")]
	internal void Dump() { }

	[Address(RVA = "0x11C43DC", Offset = "0x11C43DC", Length = "0x128")]
	[Token(Token = "0x6001DFD")]
	internal void Write(__BinaryWriter sout) { }

}

