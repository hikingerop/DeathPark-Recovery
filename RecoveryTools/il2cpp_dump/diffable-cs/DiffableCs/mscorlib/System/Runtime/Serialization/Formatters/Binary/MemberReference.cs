namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x20003F4")]
internal sealed class MemberReference
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000FA1")]
	internal int idRef; //Field offset: 0x10

	[Address(RVA = "0x11C5C78", Offset = "0x11C5C78", Length = "0x8")]
	[Token(Token = "0x6001E2A")]
	internal MemberReference() { }

	[Address(RVA = "0x11C5D10", Offset = "0x11C5D10", Length = "0x4")]
	[Token(Token = "0x6001E2E")]
	public void Dump() { }

	[Address(RVA = "0x11C5CDC", Offset = "0x11C5CDC", Length = "0x34")]
	[Token(Token = "0x6001E2D")]
	public override void Read(__BinaryParser input) { }

	[Address(RVA = "0x11C5C80", Offset = "0x11C5C80", Length = "0x8")]
	[Token(Token = "0x6001E2B")]
	internal void Set(int idRef) { }

	[Address(RVA = "0x11C5C88", Offset = "0x11C5C88", Length = "0x54")]
	[Token(Token = "0x6001E2C")]
	public override void Write(__BinaryWriter sout) { }

}

