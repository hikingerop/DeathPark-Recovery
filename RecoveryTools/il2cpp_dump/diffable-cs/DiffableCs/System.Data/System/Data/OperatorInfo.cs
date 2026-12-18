namespace System.Data;

[Token(Token = "0x2000064")]
internal sealed class OperatorInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400022B")]
	internal Nodes _type; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400022C")]
	internal int _op; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400022D")]
	internal int _priority; //Field offset: 0x18

	[Address(RVA = "0x1492270", Offset = "0x1492270", Length = "0x3C")]
	[Token(Token = "0x6000598")]
	internal OperatorInfo(Nodes type, int op, int pri) { }

}

