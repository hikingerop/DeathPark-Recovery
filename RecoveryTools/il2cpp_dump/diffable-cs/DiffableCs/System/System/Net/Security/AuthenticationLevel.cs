namespace System.Net.Security;

[Token(Token = "0x20002BC")]
public enum AuthenticationLevel
{
	None = 0,
	MutualAuthRequested = 1,
	MutualAuthRequired = 2,
}

