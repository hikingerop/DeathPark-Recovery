namespace System.IO;

[Token(Token = "0x2000628")]
public static class File
{

	[Address(RVA = "0x126111C", Offset = "0x126111C", Length = "0xA8")]
	[Token(Token = "0x6002E37")]
	public static StreamWriter AppendText(string path) { }

	[Address(RVA = "0x1261074", Offset = "0x1261074", Length = "0xA8")]
	[Token(Token = "0x6002E36")]
	public static StreamWriter CreateText(string path) { }

	[Address(RVA = "0x12611C4", Offset = "0x12611C4", Length = "0xA8")]
	[Token(Token = "0x6002E38")]
	public static void Delete(string path) { }

	[Address(RVA = "0x1259DC4", Offset = "0x1259DC4", Length = "0x1BC")]
	[Token(Token = "0x6002E39")]
	public static bool Exists(string path) { }

	[Address(RVA = "0x1261474", Offset = "0x1261474", Length = "0x174")]
	[Token(Token = "0x6002E3E")]
	private static string InternalReadAllText(string path, Encoding encoding) { }

	[Address(RVA = "0x1262114", Offset = "0x1262114", Length = "0x184")]
	[Token(Token = "0x6002E43")]
	private static void InternalWriteAllBytes(string path, Byte[] bytes) { }

	[Address(RVA = "0x126126C", Offset = "0x126126C", Length = "0x14")]
	[Token(Token = "0x6002E3A")]
	public static FileStream Open(string path, FileMode mode) { }

	[Address(RVA = "0x1261280", Offset = "0x1261280", Length = "0x94")]
	[Token(Token = "0x6002E3B")]
	public static FileStream Open(string path, FileMode mode, FileAccess access, FileShare share) { }

	[Address(RVA = "0x1261338", Offset = "0x1261338", Length = "0x78")]
	[Token(Token = "0x6002E3C")]
	public static FileStream OpenRead(string path) { }

	[Address(RVA = "0x1260FB8", Offset = "0x1260FB8", Length = "0xBC")]
	[Token(Token = "0x6002E35")]
	public static StreamReader OpenText(string path) { }

	[Address(RVA = "0x12617DC", Offset = "0x12617DC", Length = "0x28C")]
	[Token(Token = "0x6002E40")]
	public static Byte[] ReadAllBytes(string path) { }

	[Address(RVA = "0x1261A88", Offset = "0x1261A88", Length = "0x590")]
	[Token(Token = "0x6002E41")]
	private static Byte[] ReadAllBytesUnknownLength(FileStream fs) { }

	[Address(RVA = "0x12613B0", Offset = "0x12613B0", Length = "0xC4")]
	[Token(Token = "0x6002E3D")]
	public static string ReadAllText(string path) { }

	[Address(RVA = "0x1262018", Offset = "0x1262018", Length = "0xFC")]
	[Token(Token = "0x6002E42")]
	public static void WriteAllBytes(string path, Byte[] bytes) { }

	[Address(RVA = "0x12615E8", Offset = "0x12615E8", Length = "0x1F4")]
	[Token(Token = "0x6002E3F")]
	public static void WriteAllText(string path, string contents) { }

}

