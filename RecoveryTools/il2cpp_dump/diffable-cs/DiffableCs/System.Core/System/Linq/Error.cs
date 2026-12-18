namespace System.Linq;

[Token(Token = "0x2000017")]
internal static class Error
{

	[Address(RVA = "0x13AE840", Offset = "0x13AE840", Length = "0x5C")]
	[Token(Token = "0x6000053")]
	internal static Exception ArgumentNull(string s) { }

	[Address(RVA = "0x13AE89C", Offset = "0x13AE89C", Length = "0x5C")]
	[Token(Token = "0x6000054")]
	internal static Exception ArgumentOutOfRange(string s) { }

	[Address(RVA = "0x13AE8F8", Offset = "0x13AE8F8", Length = "0x6C")]
	[Token(Token = "0x6000055")]
	internal static Exception MoreThanOneElement() { }

	[Address(RVA = "0x13AE964", Offset = "0x13AE964", Length = "0x6C")]
	[Token(Token = "0x6000056")]
	internal static Exception MoreThanOneMatch() { }

	[Address(RVA = "0x13AE9D0", Offset = "0x13AE9D0", Length = "0x6C")]
	[Token(Token = "0x6000057")]
	internal static Exception NoElements() { }

	[Address(RVA = "0x13AEA3C", Offset = "0x13AEA3C", Length = "0x6C")]
	[Token(Token = "0x6000058")]
	internal static Exception NoMatch() { }

	[Address(RVA = "0x13AEAA8", Offset = "0x13AEAA8", Length = "0x54")]
	[Token(Token = "0x6000059")]
	internal static Exception NotSupported() { }

}

