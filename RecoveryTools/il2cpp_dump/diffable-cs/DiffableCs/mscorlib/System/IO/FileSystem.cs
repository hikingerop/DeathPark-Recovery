namespace System.IO;

[Token(Token = "0x200060A")]
internal static class FileSystem
{

	[Address(RVA = "0x1255BD4", Offset = "0x1255BD4", Length = "0x5C4")]
	[Token(Token = "0x6002D21")]
	public static void CreateDirectory(string fullPath) { }

	[Address(RVA = "0x12557DC", Offset = "0x12557DC", Length = "0x1A8")]
	[Token(Token = "0x6002D20")]
	public static void DeleteFile(string fullPath) { }

	[Address(RVA = "0x125624C", Offset = "0x125624C", Length = "0x1C")]
	[Token(Token = "0x6002D22")]
	public static bool DirectoryExists(ReadOnlySpan<Char> fullPath) { }

	[Address(RVA = "0x1256418", Offset = "0x1256418", Length = "0xC")]
	[Token(Token = "0x6002D23")]
	private static bool DirectoryExists(ReadOnlySpan<Char> fullPath, out ErrorInfo errorInfo) { }

	[Address(RVA = "0x125639C", Offset = "0x125639C", Length = "0x7C")]
	[Token(Token = "0x6002D24")]
	public static bool FileExists(ReadOnlySpan<Char> fullPath) { }

	[Address(RVA = "0x1255AC4", Offset = "0x1255AC4", Length = "0x110")]
	[Token(Token = "0x6002D25")]
	private static bool FileExists(ReadOnlySpan<Char> fullPath, int fileType, out ErrorInfo errorInfo) { }

}

