namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x20003E7")]
internal sealed class BinaryAssembly
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000F6B")]
	internal int assemId; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000F6C")]
	internal string assemblyString; //Field offset: 0x18

	[Address(RVA = "0x11C41A4", Offset = "0x11C41A4", Length = "0x8")]
	[Token(Token = "0x6001DF0")]
	internal BinaryAssembly() { }

	[Address(RVA = "0x11C4288", Offset = "0x11C4288", Length = "0x4")]
	[Token(Token = "0x6001DF4")]
	public void Dump() { }

	[Address(RVA = "0x11C4228", Offset = "0x11C4228", Length = "0x60")]
	[Token(Token = "0x6001DF3")]
	public override void Read(__BinaryParser input) { }

	[Address(RVA = "0x11C41AC", Offset = "0x11C41AC", Length = "0xC")]
	[Token(Token = "0x6001DF1")]
	internal void Set(int assemId, string assemblyString) { }

	[Address(RVA = "0x11C41B8", Offset = "0x11C41B8", Length = "0x70")]
	[Token(Token = "0x6001DF2")]
	public override void Write(__BinaryWriter sout) { }

}

