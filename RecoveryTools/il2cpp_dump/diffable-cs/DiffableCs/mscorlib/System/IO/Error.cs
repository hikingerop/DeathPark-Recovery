namespace System.IO;

[Token(Token = "0x200060D")]
internal static class Error
{

	[Address(RVA = "0x12566C0", Offset = "0x12566C0", Length = "0x78")]
	[Token(Token = "0x6002D2D")]
	internal static Exception GetEndOfFile() { }

	[Address(RVA = "0x1256738", Offset = "0x1256738", Length = "0x6C")]
	[Token(Token = "0x6002D2E")]
	internal static Exception GetReadNotSupported() { }

	[Address(RVA = "0x1256650", Offset = "0x1256650", Length = "0x70")]
	[Token(Token = "0x6002D2C")]
	internal static Exception GetStreamIsClosed() { }

	[Address(RVA = "0x12567A4", Offset = "0x12567A4", Length = "0x6C")]
	[Token(Token = "0x6002D2F")]
	internal static Exception GetWriteNotSupported() { }

}

