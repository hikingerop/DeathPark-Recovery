namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x20003EB")]
internal sealed class BinaryMethodReturn
{
	[Token(Token = "0x4000F7F")]
	private static object instanceOfVoid; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000F78")]
	private object returnValue; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000F79")]
	private Object[] args; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000F7A")]
	private object callContext; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000F7B")]
	private Type[] argTypes; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000F7C")]
	private bool bArgsPrimitive; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000F7D")]
	private MessageEnum messageEnum; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000F7E")]
	private Type returnType; //Field offset: 0x38

	[Address(RVA = "0x11C4518", Offset = "0x11C4518", Length = "0xAC")]
	[Token(Token = "0x6001E00")]
	private static BinaryMethodReturn() { }

	[Address(RVA = "0x11C45C4", Offset = "0x11C45C4", Length = "0x10")]
	[Token(Token = "0x6001E01")]
	internal BinaryMethodReturn() { }

	[Address(RVA = "0x11C46FC", Offset = "0x11C46FC", Length = "0x4")]
	[Token(Token = "0x6001E03")]
	public void Dump() { }

	[Address(RVA = "0x11C45D4", Offset = "0x11C45D4", Length = "0x128")]
	[Token(Token = "0x6001E02")]
	public override void Write(__BinaryWriter sout) { }

}

