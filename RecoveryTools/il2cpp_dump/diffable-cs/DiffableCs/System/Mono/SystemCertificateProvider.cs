namespace Mono;

[Token(Token = "0x2000002")]
internal class SystemCertificateProvider : ISystemCertificateProvider
{
	[Token(Token = "0x4000001")]
	private static int initialized; //Field offset: 0x0
	[Token(Token = "0x4000002")]
	private static X509PalImpl x509pal; //Field offset: 0x8
	[Token(Token = "0x4000003")]
	private static object syncRoot; //Field offset: 0x10

	[Token(Token = "0x17000001")]
	public X509PalImpl X509Pal
	{
		[Address(RVA = "0x1423DDC", Offset = "0x1423DDC", Length = "0x5C")]
		[Token(Token = "0x6000003")]
		 get { } //Length: 92
	}

	[Address(RVA = "0x142427C", Offset = "0x142427C", Length = "0x70")]
	[Token(Token = "0x600000A")]
	private static SystemCertificateProvider() { }

	[Address(RVA = "0x1424274", Offset = "0x1424274", Length = "0x8")]
	[Token(Token = "0x6000009")]
	public SystemCertificateProvider() { }

	[Address(RVA = "0x1423C84", Offset = "0x1423C84", Length = "0x158")]
	[Token(Token = "0x6000002")]
	private static void EnsureInitialized() { }

	[Address(RVA = "0x1423DDC", Offset = "0x1423DDC", Length = "0x5C")]
	[Token(Token = "0x6000003")]
	public X509PalImpl get_X509Pal() { }

	[Address(RVA = "0x1423BDC", Offset = "0x1423BDC", Length = "0x50")]
	[Token(Token = "0x6000001")]
	private static X509PalImpl GetX509Pal() { }

	[Address(RVA = "0x1423E38", Offset = "0x1423E38", Length = "0x6C")]
	[Token(Token = "0x6000004")]
	public override X509CertificateImpl Import(Byte[] data, CertificateImportFlags importFlags = 0) { }

	[Address(RVA = "0x1424058", Offset = "0x1424058", Length = "0x90")]
	[Token(Token = "0x6000006")]
	public X509Certificate2Impl Import(Byte[] data, SafePasswordHandle password, X509KeyStorageFlags keyStorageFlags, CertificateImportFlags importFlags = 0) { }

	[Address(RVA = "0x1424160", Offset = "0x1424160", Length = "0x114")]
	[Token(Token = "0x6000008")]
	public X509Certificate2Impl Import(X509Certificate cert, CertificateImportFlags importFlags = 0) { }

	[Address(RVA = "0x1424054", Offset = "0x1424054", Length = "0x4")]
	[Token(Token = "0x6000005")]
	private override X509CertificateImpl Mono.ISystemCertificateProvider.Import(Byte[] data, SafePasswordHandle password, X509KeyStorageFlags keyStorageFlags, CertificateImportFlags importFlags) { }

	[Address(RVA = "0x142415C", Offset = "0x142415C", Length = "0x4")]
	[Token(Token = "0x6000007")]
	private override X509CertificateImpl Mono.ISystemCertificateProvider.Import(X509Certificate cert, CertificateImportFlags importFlags) { }

}

