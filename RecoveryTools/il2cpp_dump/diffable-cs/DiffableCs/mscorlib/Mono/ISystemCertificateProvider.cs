namespace Mono;

[Token(Token = "0x2000010")]
internal interface ISystemCertificateProvider
{

	[Token(Token = "0x6000031")]
	public X509CertificateImpl Import(Byte[] data, CertificateImportFlags importFlags = 0) { }

	[Token(Token = "0x6000032")]
	public X509CertificateImpl Import(Byte[] data, SafePasswordHandle password, X509KeyStorageFlags keyStorageFlags, CertificateImportFlags importFlags = 0) { }

	[Token(Token = "0x6000033")]
	public X509CertificateImpl Import(X509Certificate cert, CertificateImportFlags importFlags = 0) { }

}

