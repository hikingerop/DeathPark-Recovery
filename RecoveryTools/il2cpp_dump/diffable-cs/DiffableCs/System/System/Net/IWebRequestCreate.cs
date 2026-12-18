namespace System.Net;

[Token(Token = "0x20001F4")]
public interface IWebRequestCreate
{

	[Token(Token = "0x6000CFE")]
	public WebRequest Create(Uri uri) { }

}

