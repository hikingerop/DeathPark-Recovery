namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x20003E6")]
internal sealed class SerializationHeaderRecord
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000F64")]
	internal int binaryFormatterMajorVersion; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000F65")]
	internal int binaryFormatterMinorVersion; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000F66")]
	internal BinaryHeaderEnum binaryHeaderEnum; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000F67")]
	internal int topId; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000F68")]
	internal int headerId; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000F69")]
	internal int majorVersion; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000F6A")]
	internal int minorVersion; //Field offset: 0x28

	[Address(RVA = "0x11C3EA0", Offset = "0x11C3EA0", Length = "0x10")]
	[Token(Token = "0x6001DEA")]
	internal SerializationHeaderRecord() { }

	[Address(RVA = "0x11C3EB0", Offset = "0x11C3EB0", Length = "0x58")]
	[Token(Token = "0x6001DEB")]
	internal SerializationHeaderRecord(BinaryHeaderEnum binaryHeaderEnum, int topId, int headerId, int majorVersion, int minorVersion) { }

	[Address(RVA = "0x11C41A0", Offset = "0x11C41A0", Length = "0x4")]
	[Token(Token = "0x6001DEF")]
	public void Dump() { }

	[Address(RVA = "0x11C3FB8", Offset = "0x11C3FB8", Length = "0x70")]
	[Token(Token = "0x6001DED")]
	private static int GetInt32(Byte[] buffer, int index) { }

	[Address(RVA = "0x11C4028", Offset = "0x11C4028", Length = "0x158")]
	[Token(Token = "0x6001DEE")]
	public override void Read(__BinaryParser input) { }

	[Address(RVA = "0x11C3F08", Offset = "0x11C3F08", Length = "0xB0")]
	[Token(Token = "0x6001DEC")]
	public override void Write(__BinaryWriter sout) { }

}

