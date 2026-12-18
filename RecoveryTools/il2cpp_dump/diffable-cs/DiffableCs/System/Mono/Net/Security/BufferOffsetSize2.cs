namespace Mono.Net.Security;

[Token(Token = "0x2000047")]
internal class BufferOffsetSize2 : BufferOffsetSize
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400009D")]
	public readonly int InitialSize; //Field offset: 0x28

	[Address(RVA = "0x142AF0C", Offset = "0x142AF0C", Length = "0x70")]
	[Token(Token = "0x60000AE")]
	public BufferOffsetSize2(int size) { }

	[Address(RVA = "0x142B08C", Offset = "0x142B08C", Length = "0x60")]
	[Token(Token = "0x60000B1")]
	public void AppendData(Byte[] buffer, int offset, int size) { }

	[Address(RVA = "0x142AFD8", Offset = "0x142AFD8", Length = "0xB4")]
	[Token(Token = "0x60000B0")]
	public void MakeRoom(int size) { }

	[Address(RVA = "0x142AF7C", Offset = "0x142AF7C", Length = "0x5C")]
	[Token(Token = "0x60000AF")]
	public void Reset() { }

}

