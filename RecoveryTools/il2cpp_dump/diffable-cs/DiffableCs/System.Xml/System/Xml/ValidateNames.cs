namespace System.Xml;

[Token(Token = "0x20000C2")]
internal static class ValidateNames
{
	[Token(Token = "0x400054C")]
	private static XmlCharType xmlCharType; //Field offset: 0x0

	[Address(RVA = "0x164F744", Offset = "0x164F744", Length = "0x4C")]
	[Token(Token = "0x6000A6B")]
	private static ValidateNames() { }

	[Address(RVA = "0x164F20C", Offset = "0x164F20C", Length = "0x1B4")]
	[Token(Token = "0x6000A69")]
	internal static Exception GetInvalidNameException(string s, int offsetStartChar, int offsetBadChar) { }

	[Address(RVA = "0x164EA84", Offset = "0x164EA84", Length = "0x80")]
	[Token(Token = "0x6000A63")]
	internal static bool IsNameNoNamespaces(string s) { }

	[Address(RVA = "0x164E92C", Offset = "0x164E92C", Length = "0x158")]
	[Token(Token = "0x6000A62")]
	internal static int ParseNameNoNamespaces(string s, int offset) { }

	[Address(RVA = "0x164EB04", Offset = "0x164EB04", Length = "0x11C")]
	[Token(Token = "0x6000A64")]
	internal static int ParseNCName(string s, int offset) { }

	[Address(RVA = "0x164EC20", Offset = "0x164EC20", Length = "0x58")]
	[Token(Token = "0x6000A65")]
	internal static int ParseNCName(string s) { }

	[Address(RVA = "0x164E780", Offset = "0x164E780", Length = "0xC8")]
	[Token(Token = "0x6000A60")]
	internal static int ParseNmtoken(string s, int offset) { }

	[Address(RVA = "0x164E848", Offset = "0x164E848", Length = "0xE4")]
	[Token(Token = "0x6000A61")]
	internal static int ParseNmtokenNoNamespaces(string s, int offset) { }

	[Address(RVA = "0x164EC78", Offset = "0x164EC78", Length = "0xDC")]
	[Token(Token = "0x6000A66")]
	internal static int ParseQName(string s, int offset, out int colonOffset) { }

	[Address(RVA = "0x164ED54", Offset = "0x164ED54", Length = "0x110")]
	[Token(Token = "0x6000A67")]
	internal static void ParseQNameThrow(string s, out string prefix, out string localName) { }

	[Address(RVA = "0x164F3C0", Offset = "0x164F3C0", Length = "0x124")]
	[Token(Token = "0x6000A6A")]
	internal static void SplitQName(string name, out string prefix, out string lname) { }

	[Address(RVA = "0x164EE64", Offset = "0x164EE64", Length = "0x16C")]
	[Token(Token = "0x6000A68")]
	internal static void ThrowInvalidName(string s, int offsetStartChar, int offsetBadChar) { }

}

