namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x20003F6")]
internal sealed class MessageEnd
{

	[Address(RVA = "0x11C5E50", Offset = "0x11C5E50", Length = "0x8")]
	[Token(Token = "0x6001E34")]
	internal MessageEnd() { }

	[Address(RVA = "0x11C5E84", Offset = "0x11C5E84", Length = "0x4")]
	[Token(Token = "0x6001E37")]
	public void Dump() { }

	[Address(RVA = "0x11C5E88", Offset = "0x11C5E88", Length = "0x4")]
	[Token(Token = "0x6001E38")]
	public void Dump(Stream sout) { }

	[Address(RVA = "0x11C5E80", Offset = "0x11C5E80", Length = "0x4")]
	[Token(Token = "0x6001E36")]
	public override void Read(__BinaryParser input) { }

	[Address(RVA = "0x11C5E58", Offset = "0x11C5E58", Length = "0x28")]
	[Token(Token = "0x6001E35")]
	public override void Write(__BinaryWriter sout) { }

}

