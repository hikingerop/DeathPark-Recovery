namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x20003E8")]
internal sealed class BinaryCrossAppDomainAssembly
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000F6D")]
	internal int assemId; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000F6E")]
	internal int assemblyIndex; //Field offset: 0x14

	[Address(RVA = "0x11C428C", Offset = "0x11C428C", Length = "0x8")]
	[Token(Token = "0x6001DF5")]
	internal BinaryCrossAppDomainAssembly() { }

	[Address(RVA = "0x11C42F4", Offset = "0x11C42F4", Length = "0x4")]
	[Token(Token = "0x6001DF7")]
	public void Dump() { }

	[Address(RVA = "0x11C4294", Offset = "0x11C4294", Length = "0x60")]
	[Token(Token = "0x6001DF6")]
	public override void Read(__BinaryParser input) { }

}

