//Type is in global namespace

[Token(Token = "0x2000002")]
internal sealed class Locale
{

	[Address(RVA = "0x10F3B0C", Offset = "0x10F3B0C", Length = "0x4")]
	[Token(Token = "0x6000001")]
	public static string GetText(string msg) { }

	[Address(RVA = "0x10F3B10", Offset = "0x10F3B10", Length = "0x8")]
	[Token(Token = "0x6000002")]
	public static string GetText(string fmt, Object[] args) { }

}

