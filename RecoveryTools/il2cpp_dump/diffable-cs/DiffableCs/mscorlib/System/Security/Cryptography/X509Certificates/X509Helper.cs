namespace System.Security.Cryptography.X509Certificates;

[Token(Token = "0x200030F")]
internal static class X509Helper
{

	[Token(Token = "0x170002A6")]
	private static ISystemCertificateProvider CertificateProvider
	{
		[Address(RVA = "0x1187B44", Offset = "0x1187B44", Length = "0xC8")]
		[Token(Token = "0x6001977")]
		private get { } //Length: 200
	}

	[Address(RVA = "0x1187B44", Offset = "0x1187B44", Length = "0xC8")]
	[Token(Token = "0x6001977")]
	private static ISystemCertificateProvider get_CertificateProvider() { }

	[Address(RVA = "0x118784C", Offset = "0x118784C", Length = "0x80")]
	[Token(Token = "0x600197C")]
	internal static Exception GetInvalidContextException() { }

	[Address(RVA = "0x11868CC", Offset = "0x11868CC", Length = "0xAC")]
	[Token(Token = "0x600197D")]
	public static X509CertificateImpl Import(Byte[] rawData) { }

	[Address(RVA = "0x1187C0C", Offset = "0x1187C0C", Length = "0xC8")]
	[Token(Token = "0x600197E")]
	public static X509CertificateImpl Import(Byte[] rawData, SafePasswordHandle password, X509KeyStorageFlags keyStorageFlags) { }

	[Address(RVA = "0x1186B0C", Offset = "0x1186B0C", Length = "0xB0")]
	[Token(Token = "0x6001978")]
	public static X509CertificateImpl InitFromCertificate(X509Certificate cert) { }

	[Address(RVA = "0x1186A1C", Offset = "0x1186A1C", Length = "0x14")]
	[Token(Token = "0x6001979")]
	public static X509CertificateImpl InitFromCertificate(X509CertificateImpl impl) { }

	[Address(RVA = "0x11874EC", Offset = "0x11874EC", Length = "0x14")]
	[Token(Token = "0x600197A")]
	public static bool IsValid(X509CertificateImpl impl) { }

	[Address(RVA = "0x11877D0", Offset = "0x11877D0", Length = "0x40")]
	[Token(Token = "0x600197B")]
	internal static void ThrowIfContextInvalid(X509CertificateImpl impl) { }

}

