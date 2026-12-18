namespace System.Security.Cryptography.X509Certificates;

[Extension]
[Token(Token = "0x2000016")]
public static class RSACertificateExtensions
{

	[Address(RVA = "0x13AE760", Offset = "0x13AE760", Length = "0xE0")]
	[Extension]
	[Token(Token = "0x6000052")]
	public static RSA GetRSAPublicKey(X509Certificate2 certificate) { }

}

