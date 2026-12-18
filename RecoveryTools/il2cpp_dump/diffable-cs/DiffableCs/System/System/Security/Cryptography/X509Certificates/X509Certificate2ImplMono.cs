namespace System.Security.Cryptography.X509Certificates;

[Token(Token = "0x20000E2")]
internal class X509Certificate2ImplMono : X509Certificate2ImplUnix
{
	[Token(Token = "0x4000453")]
	private static string empty_error; //Field offset: 0x0
	[Token(Token = "0x4000454")]
	private static Byte[] signedData; //Field offset: 0x8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000451")]
	private X509CertificateImplCollection intermediateCerts; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000452")]
	private X509Certificate _cert; //Field offset: 0xB8

	[Token(Token = "0x170000EB")]
	private X509Certificate Cert
	{
		[Address(RVA = "0x1708B10", Offset = "0x1708B10", Length = "0x1C")]
		[Token(Token = "0x600052F")]
		private get { } //Length: 28
	}

	[Token(Token = "0x170000EC")]
	public virtual bool HasPrivateKey
	{
		[Address(RVA = "0x1708B64", Offset = "0x1708B64", Length = "0x24")]
		[Token(Token = "0x6000531")]
		 get { } //Length: 36
	}

	[Token(Token = "0x170000EE")]
	internal virtual X509CertificateImplCollection IntermediateCertificates
	{
		[Address(RVA = "0x1709B84", Offset = "0x1709B84", Length = "0x8")]
		[Token(Token = "0x6000539")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170000EA")]
	public virtual bool IsValid
	{
		[Address(RVA = "0x170882C", Offset = "0x170882C", Length = "0x10")]
		[Token(Token = "0x600052A")]
		 get { } //Length: 16
	}

	[Token(Token = "0x170000EF")]
	internal X509Certificate MonoCertificate
	{
		[Address(RVA = "0x1709B8C", Offset = "0x1709B8C", Length = "0x8")]
		[Token(Token = "0x600053A")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170000ED")]
	public virtual AsymmetricAlgorithm PrivateKey
	{
		[Address(RVA = "0x1708B88", Offset = "0x1708B88", Length = "0x41C")]
		[Token(Token = "0x6000532")]
		 get { } //Length: 1052
		[Address(RVA = "0x1708FA4", Offset = "0x1708FA4", Length = "0x188")]
		[Token(Token = "0x6000533")]
		 set { } //Length: 392
	}

	[Address(RVA = "0x1709B94", Offset = "0x1709B94", Length = "0xC0")]
	[Token(Token = "0x600053B")]
	private static X509Certificate2ImplMono() { }

	[Address(RVA = "0x170883C", Offset = "0x170883C", Length = "0x28")]
	[Token(Token = "0x600052B")]
	public X509Certificate2ImplMono(X509Certificate cert) { }

	[Address(RVA = "0x170886C", Offset = "0x170886C", Length = "0x40")]
	[Token(Token = "0x600052C")]
	private X509Certificate2ImplMono(X509Certificate2ImplMono other) { }

	[Address(RVA = "0x1708904", Offset = "0x1708904", Length = "0x150")]
	[Token(Token = "0x600052D")]
	public X509Certificate2ImplMono(Byte[] rawData, SafePasswordHandle password, X509KeyStorageFlags keyStorageFlags) { }

	[Address(RVA = "0x1708AAC", Offset = "0x1708AAC", Length = "0x64")]
	[Token(Token = "0x600052E")]
	public virtual X509CertificateImpl Clone() { }

	[Address(RVA = "0x1708B10", Offset = "0x1708B10", Length = "0x1C")]
	[Token(Token = "0x600052F")]
	private X509Certificate get_Cert() { }

	[Address(RVA = "0x1708B64", Offset = "0x1708B64", Length = "0x24")]
	[Token(Token = "0x6000531")]
	public virtual bool get_HasPrivateKey() { }

	[Address(RVA = "0x1709B84", Offset = "0x1709B84", Length = "0x8")]
	[Token(Token = "0x6000539")]
	internal virtual X509CertificateImplCollection get_IntermediateCertificates() { }

	[Address(RVA = "0x170882C", Offset = "0x170882C", Length = "0x10")]
	[Token(Token = "0x600052A")]
	public virtual bool get_IsValid() { }

	[Address(RVA = "0x1709B8C", Offset = "0x1709B8C", Length = "0x8")]
	[Token(Token = "0x600053A")]
	internal X509Certificate get_MonoCertificate() { }

	[Address(RVA = "0x1708B88", Offset = "0x1708B88", Length = "0x41C")]
	[Token(Token = "0x6000532")]
	public virtual AsymmetricAlgorithm get_PrivateKey() { }

	[Address(RVA = "0x17091B8", Offset = "0x17091B8", Length = "0x8C")]
	[Token(Token = "0x6000535")]
	public virtual DSA GetDSAPrivateKey() { }

	[Address(RVA = "0x1708B2C", Offset = "0x1708B2C", Length = "0x38")]
	[Token(Token = "0x6000530")]
	protected virtual Byte[] GetRawCertData() { }

	[Address(RVA = "0x170912C", Offset = "0x170912C", Length = "0x8C")]
	[Token(Token = "0x6000534")]
	public virtual RSA GetRSAPrivateKey() { }

	[Address(RVA = "0x1708A54", Offset = "0x1708A54", Length = "0x58")]
	[Token(Token = "0x6000536")]
	private X509Certificate ImportPkcs12(Byte[] rawData, SafePasswordHandle password) { }

	[Address(RVA = "0x1709244", Offset = "0x1709244", Length = "0x714")]
	[Token(Token = "0x6000537")]
	private X509Certificate ImportPkcs12(Byte[] rawData, string password) { }

	[Address(RVA = "0x1708FA4", Offset = "0x1708FA4", Length = "0x188")]
	[Token(Token = "0x6000533")]
	public virtual void set_PrivateKey(AsymmetricAlgorithm value) { }

	[Address(RVA = "0x1709A58", Offset = "0x1709A58", Length = "0x8C")]
	[MonoTODO("by default this depends on the incomplete X509Chain")]
	[Token(Token = "0x6000538")]
	public virtual bool Verify(X509Certificate2 thisCertificate) { }

}

