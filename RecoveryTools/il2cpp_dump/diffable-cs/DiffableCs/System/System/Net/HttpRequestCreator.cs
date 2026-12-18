namespace System.Net;

[Token(Token = "0x200024A")]
internal class HttpRequestCreator : IWebRequestCreate
{

	[Address(RVA = "0x177B6BC", Offset = "0x177B6BC", Length = "0x8")]
	[Token(Token = "0x6000EF6")]
	internal HttpRequestCreator() { }

	[Address(RVA = "0x177B6C4", Offset = "0x177B6C4", Length = "0x58")]
	[Token(Token = "0x6000EF7")]
	public override WebRequest Create(Uri uri) { }

}

