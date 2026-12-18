namespace System.Net;

[Token(Token = "0x200022D")]
internal class FileWebRequestCreator : IWebRequestCreate
{

	[Address(RVA = "0x17734B0", Offset = "0x17734B0", Length = "0x8")]
	[Token(Token = "0x6000E69")]
	internal FileWebRequestCreator() { }

	[Address(RVA = "0x17734B8", Offset = "0x17734B8", Length = "0x58")]
	[Token(Token = "0x6000E6A")]
	public override WebRequest Create(Uri uri) { }

}

