namespace System.Xml.Serialization;

[Token(Token = "0x20000FB")]
internal class KeyHelper
{

	[Address(RVA = "0x1660D54", Offset = "0x1660D54", Length = "0x8")]
	[Token(Token = "0x6000BF2")]
	public static void AddField(StringBuilder sb, int n, string val) { }

	[Address(RVA = "0x1660D5C", Offset = "0x1660D5C", Length = "0xE4")]
	[Token(Token = "0x6000BF3")]
	public static void AddField(StringBuilder sb, int n, string val, string def) { }

	[Address(RVA = "0x1660E40", Offset = "0x1660E40", Length = "0x8")]
	[Token(Token = "0x6000BF4")]
	public static void AddField(StringBuilder sb, int n, bool val) { }

	[Address(RVA = "0x1660E48", Offset = "0x1660E48", Length = "0x50")]
	[Token(Token = "0x6000BF5")]
	public static void AddField(StringBuilder sb, int n, bool val, bool def) { }

	[Address(RVA = "0x1660E98", Offset = "0x1660E98", Length = "0xB8")]
	[Token(Token = "0x6000BF6")]
	public static void AddField(StringBuilder sb, int n, int val, int def) { }

	[Address(RVA = "0x1660F50", Offset = "0x1660F50", Length = "0xE0")]
	[Token(Token = "0x6000BF7")]
	public static void AddField(StringBuilder sb, int n, Type val) { }

}

