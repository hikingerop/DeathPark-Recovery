namespace Unity.IO.LowLevel.Unsafe;

[Token(Token = "0x2000036")]
public struct FileInfoResult
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400009F")]
	public long FileSize; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40000A0")]
	public FileState FileState; //Field offset: 0x8

}

