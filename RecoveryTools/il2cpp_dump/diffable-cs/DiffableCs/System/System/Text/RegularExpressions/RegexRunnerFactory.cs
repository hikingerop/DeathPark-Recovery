namespace System.Text.RegularExpressions;

[Token(Token = "0x20000B9")]
public abstract class RegexRunnerFactory
{

	[Address(RVA = "0x16FD2FC", Offset = "0x16FD2FC", Length = "0x8")]
	[Token(Token = "0x6000467")]
	protected RegexRunnerFactory() { }

	[Token(Token = "0x6000468")]
	protected private abstract RegexRunner CreateInstance() { }

}

