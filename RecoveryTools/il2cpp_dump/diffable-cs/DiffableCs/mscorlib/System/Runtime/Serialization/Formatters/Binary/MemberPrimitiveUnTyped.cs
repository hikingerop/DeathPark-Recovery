namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x20003F3")]
internal sealed class MemberPrimitiveUnTyped
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000F9F")]
	internal InternalPrimitiveTypeE typeInformation; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000FA0")]
	internal object value; //Field offset: 0x18

	[Address(RVA = "0x11C5C0C", Offset = "0x11C5C0C", Length = "0x8")]
	[Token(Token = "0x6001E24")]
	internal MemberPrimitiveUnTyped() { }

	[Address(RVA = "0x11C5C74", Offset = "0x11C5C74", Length = "0x4")]
	[Token(Token = "0x6001E29")]
	public void Dump() { }

	[Address(RVA = "0x11C5C48", Offset = "0x11C5C48", Length = "0x2C")]
	[Token(Token = "0x6001E28")]
	public override void Read(__BinaryParser input) { }

	[Address(RVA = "0x11C5C14", Offset = "0x11C5C14", Length = "0xC")]
	[Token(Token = "0x6001E25")]
	internal void Set(InternalPrimitiveTypeE typeInformation, object value) { }

	[Address(RVA = "0x11C5C20", Offset = "0x11C5C20", Length = "0x8")]
	[Token(Token = "0x6001E26")]
	internal void Set(InternalPrimitiveTypeE typeInformation) { }

	[Address(RVA = "0x11C5C28", Offset = "0x11C5C28", Length = "0x20")]
	[Token(Token = "0x6001E27")]
	public override void Write(__BinaryWriter sout) { }

}

