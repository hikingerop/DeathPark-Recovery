namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x20003EE")]
internal sealed class BinaryCrossAppDomainMap
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000F84")]
	internal int crossAppDomainArrayIndex; //Field offset: 0x10

	[Address(RVA = "0x11C4854", Offset = "0x11C4854", Length = "0x8")]
	[Token(Token = "0x6001E0C")]
	internal BinaryCrossAppDomainMap() { }

	[Address(RVA = "0x11C4890", Offset = "0x11C4890", Length = "0x4")]
	[Token(Token = "0x6001E0E")]
	public void Dump() { }

	[Address(RVA = "0x11C485C", Offset = "0x11C485C", Length = "0x34")]
	[Token(Token = "0x6001E0D")]
	public override void Read(__BinaryParser input) { }

}

