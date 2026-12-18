namespace System.Net;

[Token(Token = "0x20001F2")]
public interface ICredentials
{

	[Token(Token = "0x6000CF7")]
	public NetworkCredential GetCredential(Uri uri, string authType) { }

}

