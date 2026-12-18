namespace System.Net;

[Token(Token = "0x20001E5")]
internal class FtpWebRequestCreator : IWebRequestCreate
{

	[Address(RVA = "0x175DD78", Offset = "0x175DD78", Length = "0x8")]
	[Token(Token = "0x6000CBD")]
	internal FtpWebRequestCreator() { }

	[Address(RVA = "0x175DD80", Offset = "0x175DD80", Length = "0x58")]
	[Token(Token = "0x6000CBE")]
	public override WebRequest Create(Uri uri) { }

}

