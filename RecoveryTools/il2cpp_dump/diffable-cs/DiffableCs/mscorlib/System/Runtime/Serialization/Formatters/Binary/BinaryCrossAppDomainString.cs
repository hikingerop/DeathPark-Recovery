namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x20003ED")]
internal sealed class BinaryCrossAppDomainString
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000F82")]
	internal int objectId; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000F83")]
	internal int value; //Field offset: 0x14

	[Address(RVA = "0x11C47E8", Offset = "0x11C47E8", Length = "0x8")]
	[Token(Token = "0x6001E09")]
	internal BinaryCrossAppDomainString() { }

	[Address(RVA = "0x11C4850", Offset = "0x11C4850", Length = "0x4")]
	[Token(Token = "0x6001E0B")]
	public void Dump() { }

	[Address(RVA = "0x11C47F0", Offset = "0x11C47F0", Length = "0x60")]
	[Token(Token = "0x6001E0A")]
	public override void Read(__BinaryParser input) { }

}

