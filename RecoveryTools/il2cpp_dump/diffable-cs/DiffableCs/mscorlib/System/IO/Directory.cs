namespace System.IO;

[Token(Token = "0x2000625")]
public static class Directory
{

	[Address(RVA = "0x1260324", Offset = "0x1260324", Length = "0x140")]
	[Token(Token = "0x6002E1C")]
	public static DirectoryInfo CreateDirectory(string path) { }

	[Address(RVA = "0x12604AC", Offset = "0x12604AC", Length = "0x17C")]
	[Token(Token = "0x6002E1D")]
	public static bool Exists(string path) { }

	[Address(RVA = "0x12608F0", Offset = "0x12608F0", Length = "0x8")]
	[Token(Token = "0x6002E22")]
	public static string GetCurrentDirectory() { }

	[Address(RVA = "0x1260628", Offset = "0x1260628", Length = "0xA0")]
	[Token(Token = "0x6002E1E")]
	public static String[] GetFiles(string path, string searchPattern) { }

	[Address(RVA = "0x12606C8", Offset = "0x12606C8", Length = "0x68")]
	[Token(Token = "0x6002E1F")]
	public static String[] GetFiles(string path, string searchPattern, EnumerationOptions enumerationOptions) { }

	[Address(RVA = "0x12608F8", Offset = "0x12608F8", Length = "0x9C")]
	[Token(Token = "0x6002E23")]
	internal static string InsecureGetCurrentDirectory() { }

	[Address(RVA = "0x1260730", Offset = "0x1260730", Length = "0x1C0")]
	[Token(Token = "0x6002E20")]
	internal static IEnumerable<String> InternalEnumeratePaths(string path, string searchPattern, SearchTarget searchTarget, EnumerationOptions options) { }

	[Address(RVA = "0x12562E4", Offset = "0x12562E4", Length = "0xB8")]
	[Token(Token = "0x6002E21")]
	internal static string InternalGetDirectoryRoot(string path) { }

}

