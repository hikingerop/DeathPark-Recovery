namespace System.Security.Cryptography.X509Certificates;

[Token(Token = "0x20000D7")]
public enum X509RevocationFlag
{
	EndCertificateOnly = 0,
	EntireChain = 1,
	ExcludeRoot = 2,
}

