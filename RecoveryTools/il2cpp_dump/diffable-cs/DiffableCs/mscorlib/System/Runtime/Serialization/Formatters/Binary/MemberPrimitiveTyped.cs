namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x20003EF")]
internal sealed class MemberPrimitiveTyped
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000F85")]
	internal InternalPrimitiveTypeE primitiveTypeEnum; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000F86")]
	internal object value; //Field offset: 0x18

	[Address(RVA = "0x11C4894", Offset = "0x11C4894", Length = "0x8")]
	[Token(Token = "0x6001E0F")]
	internal MemberPrimitiveTyped() { }

	[Address(RVA = "0x11C4D28", Offset = "0x11C4D28", Length = "0x4")]
	[Token(Token = "0x6001E13")]
	public void Dump() { }

	[Address(RVA = "0x11C4908", Offset = "0x11C4908", Length = "0x4C")]
	[Token(Token = "0x6001E12")]
	public override void Read(__BinaryParser input) { }

	[Address(RVA = "0x11C489C", Offset = "0x11C489C", Length = "0xC")]
	[Token(Token = "0x6001E10")]
	internal void Set(InternalPrimitiveTypeE primitiveTypeEnum, object value) { }

	[Address(RVA = "0x11C48A8", Offset = "0x11C48A8", Length = "0x60")]
	[Token(Token = "0x6001E11")]
	public override void Write(__BinaryWriter sout) { }

}

