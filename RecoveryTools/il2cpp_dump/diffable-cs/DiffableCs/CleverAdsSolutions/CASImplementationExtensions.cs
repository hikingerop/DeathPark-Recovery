//Type is in global namespace

[Extension]
[Token(Token = "0x2000002")]
public static class CASImplementationExtensions
{

	[Address(RVA = "0xEBFB18", Offset = "0xEBFB18", Length = "0x58")]
	[Extension]
	[Token(Token = "0x6000002")]
	public static void Show(ConsentFlow flow) { }

	[Address(RVA = "0xEBF86C", Offset = "0xEBF86C", Length = "0x58")]
	[Extension]
	[Token(Token = "0x6000001")]
	public static void ShowIfRequired(ConsentFlow flow) { }

}

