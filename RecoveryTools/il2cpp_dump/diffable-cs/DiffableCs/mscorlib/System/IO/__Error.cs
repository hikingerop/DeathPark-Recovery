namespace System.IO;

[Token(Token = "0x2000639")]
internal static class __Error
{

	[Address(RVA = "0x12662A0", Offset = "0x12662A0", Length = "0x54")]
	[Token(Token = "0x6002EC4")]
	internal static void EndOfFile() { }

	[Address(RVA = "0x12662F4", Offset = "0x12662F4", Length = "0x5C")]
	[Token(Token = "0x6002EC5")]
	internal static void FileNotOpen() { }

	[Address(RVA = "0x12663AC", Offset = "0x12663AC", Length = "0x138")]
	[Token(Token = "0x6002EC7")]
	internal static string GetDisplayablePath(string path, bool isInvalidPath) { }

	[Address(RVA = "0x1266350", Offset = "0x1266350", Length = "0x5C")]
	[Token(Token = "0x6002EC6")]
	internal static void ReaderClosed() { }

	[Address(RVA = "0x12664E4", Offset = "0x12664E4", Length = "0x528")]
	[Token(Token = "0x6002EC8")]
	internal static void WinIOError(int errorCode, string maybeFullPath) { }

	[Address(RVA = "0x1266A0C", Offset = "0x1266A0C", Length = "0x5C")]
	[Token(Token = "0x6002EC9")]
	internal static void WriterClosed() { }

}

