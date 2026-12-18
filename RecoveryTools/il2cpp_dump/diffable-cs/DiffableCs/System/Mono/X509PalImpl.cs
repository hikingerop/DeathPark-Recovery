namespace Mono;

[Token(Token = "0x2000006")]
internal abstract class X509PalImpl
{
	[Token(Token = "0x4000007")]
	private static Byte[] signedData; //Field offset: 0x0

	[Token(Token = "0x17000007")]
	public bool SupportsLegacyBasicConstraintsExtension
	{
		[Address(RVA = "0x1424878", Offset = "0x1424878", Length = "0x8")]
		[Token(Token = "0x600001E")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1424C7C", Offset = "0x1424C7C", Length = "0x94")]
	[Token(Token = "0x6000021")]
	private static X509PalImpl() { }

	[Address(RVA = "0x1424630", Offset = "0x1424630", Length = "0x8")]
	[Token(Token = "0x6000020")]
	protected X509PalImpl() { }

	[Address(RVA = "0x142476C", Offset = "0x142476C", Length = "0x10C")]
	[Token(Token = "0x600001B")]
	protected static Byte[] ConvertData(Byte[] data) { }

	[Address(RVA = "0x1424878", Offset = "0x1424878", Length = "0x8")]
	[Token(Token = "0x600001E")]
	public bool get_SupportsLegacyBasicConstraintsExtension() { }

	[Address(RVA = "0x1424880", Offset = "0x1424880", Length = "0x3FC")]
	[Token(Token = "0x600001F")]
	public X509ContentType GetCertContentType(Byte[] rawData) { }

	[Token(Token = "0x6000017")]
	public abstract X509CertificateImpl Import(Byte[] data) { }

	[Token(Token = "0x6000018")]
	public abstract X509Certificate2Impl Import(Byte[] data, SafePasswordHandle password, X509KeyStorageFlags keyStorageFlags) { }

	[Token(Token = "0x6000019")]
	public abstract X509Certificate2Impl Import(X509Certificate cert) { }

	[Address(RVA = "0x1423EA4", Offset = "0x1423EA4", Length = "0x1B0")]
	[Token(Token = "0x600001C")]
	internal X509Certificate2Impl ImportFallback(Byte[] data) { }

	[Address(RVA = "0x14240E8", Offset = "0x14240E8", Length = "0x74")]
	[Token(Token = "0x600001D")]
	internal X509Certificate2Impl ImportFallback(Byte[] data, SafePasswordHandle password, X509KeyStorageFlags keyStorageFlags) { }

	[Address(RVA = "0x1424638", Offset = "0x1424638", Length = "0x134")]
	[Token(Token = "0x600001A")]
	private static Byte[] PEM(string type, Byte[] data) { }

}

