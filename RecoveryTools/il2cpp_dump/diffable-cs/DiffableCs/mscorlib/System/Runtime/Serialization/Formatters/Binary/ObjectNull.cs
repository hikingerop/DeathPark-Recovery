namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x20003F5")]
internal sealed class ObjectNull
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000FA2")]
	internal int nullCount; //Field offset: 0x10

	[Address(RVA = "0x11C5D14", Offset = "0x11C5D14", Length = "0x8")]
	[Token(Token = "0x6001E2F")]
	internal ObjectNull() { }

	[Address(RVA = "0x11C5E4C", Offset = "0x11C5E4C", Length = "0x4")]
	[Token(Token = "0x6001E33")]
	public void Dump() { }

	[Address(RVA = "0x11C5DD8", Offset = "0x11C5DD8", Length = "0x74")]
	[Token(Token = "0x6001E32")]
	public void Read(__BinaryParser input, BinaryHeaderEnum binaryHeaderEnum) { }

	[Address(RVA = "0x11C5D1C", Offset = "0x11C5D1C", Length = "0x8")]
	[Token(Token = "0x6001E30")]
	internal void SetNullCount(int nullCount) { }

	[Address(RVA = "0x11C5D24", Offset = "0x11C5D24", Length = "0xB4")]
	[Token(Token = "0x6001E31")]
	public override void Write(__BinaryWriter sout) { }

}

