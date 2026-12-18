namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x20003E9")]
internal sealed class BinaryObject
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000F6F")]
	internal int objectId; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000F70")]
	internal int mapId; //Field offset: 0x14

	[Address(RVA = "0x11C42F8", Offset = "0x11C42F8", Length = "0x8")]
	[Token(Token = "0x6001DF8")]
	internal BinaryObject() { }

	[Address(RVA = "0x11C43D8", Offset = "0x11C43D8", Length = "0x4")]
	[Token(Token = "0x6001DFC")]
	public void Dump() { }

	[Address(RVA = "0x11C4378", Offset = "0x11C4378", Length = "0x60")]
	[Token(Token = "0x6001DFB")]
	public override void Read(__BinaryParser input) { }

	[Address(RVA = "0x11C4300", Offset = "0x11C4300", Length = "0x8")]
	[Token(Token = "0x6001DF9")]
	internal void Set(int objectId, int mapId) { }

	[Address(RVA = "0x11C4308", Offset = "0x11C4308", Length = "0x70")]
	[Token(Token = "0x6001DFA")]
	public override void Write(__BinaryWriter sout) { }

}

