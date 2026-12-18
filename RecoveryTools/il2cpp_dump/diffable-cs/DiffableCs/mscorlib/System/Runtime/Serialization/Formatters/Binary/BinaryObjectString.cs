namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x20003EC")]
internal sealed class BinaryObjectString
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000F80")]
	internal int objectId; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000F81")]
	internal string value; //Field offset: 0x18

	[Address(RVA = "0x11C4700", Offset = "0x11C4700", Length = "0x8")]
	[Token(Token = "0x6001E04")]
	internal BinaryObjectString() { }

	[Address(RVA = "0x11C47E4", Offset = "0x11C47E4", Length = "0x4")]
	[Token(Token = "0x6001E08")]
	public void Dump() { }

	[Address(RVA = "0x11C4784", Offset = "0x11C4784", Length = "0x60")]
	[Token(Token = "0x6001E07")]
	public override void Read(__BinaryParser input) { }

	[Address(RVA = "0x11C4708", Offset = "0x11C4708", Length = "0xC")]
	[Token(Token = "0x6001E05")]
	internal void Set(int objectId, string value) { }

	[Address(RVA = "0x11C4714", Offset = "0x11C4714", Length = "0x70")]
	[Token(Token = "0x6001E06")]
	public override void Write(__BinaryWriter sout) { }

}

