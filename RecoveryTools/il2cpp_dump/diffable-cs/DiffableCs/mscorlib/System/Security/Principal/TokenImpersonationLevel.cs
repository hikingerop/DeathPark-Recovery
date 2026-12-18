namespace System.Security.Principal;

[Token(Token = "0x2000312")]
public enum TokenImpersonationLevel
{
	None = 0,
	Anonymous = 1,
	Identification = 2,
	Impersonation = 3,
	Delegation = 4,
}

