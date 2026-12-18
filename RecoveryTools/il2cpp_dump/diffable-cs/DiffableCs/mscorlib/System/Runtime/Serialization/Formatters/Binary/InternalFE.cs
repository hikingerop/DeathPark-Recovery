namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x200040D")]
internal sealed class InternalFE
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40010C4")]
	internal FormatterTypeStyle FEtypeFormat; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40010C5")]
	internal FormatterAssemblyStyle FEassemblyFormat; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40010C6")]
	internal TypeFilterLevel FEsecurityLevel; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40010C7")]
	internal InternalSerializerTypeE FEserializerTypeEnum; //Field offset: 0x1C

	[Address(RVA = "0x11D688C", Offset = "0x11D688C", Length = "0x8")]
	[Token(Token = "0x6001F50")]
	public InternalFE() { }

}

