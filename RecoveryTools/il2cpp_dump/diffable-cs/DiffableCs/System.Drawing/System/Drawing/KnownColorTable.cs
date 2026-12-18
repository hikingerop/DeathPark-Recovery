namespace System.Drawing;

[Token(Token = "0x2000004")]
internal static class KnownColorTable
{
	[Token(Token = "0x40000B1")]
	private static Int32[] s_colorTable; //Field offset: 0x0
	[Token(Token = "0x40000B2")]
	private static String[] s_colorNameTable; //Field offset: 0x8

	[Address(RVA = "0x1524220", Offset = "0x1524220", Length = "0x58")]
	[Token(Token = "0x6000005")]
	private static void EnsureColorNameTable() { }

	[Address(RVA = "0x15235E4", Offset = "0x15235E4", Length = "0x58")]
	[Token(Token = "0x6000003")]
	private static void EnsureColorTable() { }

	[Address(RVA = "0x1524278", Offset = "0x1524278", Length = "0x162C")]
	[Token(Token = "0x6000006")]
	private static void InitColorNameTable() { }

	[Address(RVA = "0x152363C", Offset = "0x152363C", Length = "0xAB0")]
	[Token(Token = "0x6000004")]
	private static void InitColorTable() { }

	[Address(RVA = "0x15258A4", Offset = "0x15258A4", Length = "0x70")]
	[Token(Token = "0x6000007")]
	public static int KnownColorToArgb(KnownColor color) { }

	[Address(RVA = "0x1525914", Offset = "0x1525914", Length = "0x70")]
	[Token(Token = "0x6000008")]
	public static string KnownColorToName(KnownColor color) { }

	[Address(RVA = "0x15240EC", Offset = "0x15240EC", Length = "0x134")]
	[Token(Token = "0x6000009")]
	private static void UpdateSystemColors(Int32[] colorTable) { }

}

