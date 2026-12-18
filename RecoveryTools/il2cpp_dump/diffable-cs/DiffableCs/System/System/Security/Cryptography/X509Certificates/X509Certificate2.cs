namespace System.Security.Cryptography.X509Certificates;

[Token(Token = "0x20000DE")]
public class X509Certificate2 : X509Certificate
{
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000447")]
	private Byte[] lazyRawData; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000448")]
	private Oid lazySignatureAlgorithm; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000449")]
	private int lazyVersion; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400044A")]
	private X500DistinguishedName lazySubjectName; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400044B")]
	private X500DistinguishedName lazyIssuerName; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x400044C")]
	private PublicKey lazyPublicKey; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400044D")]
	private AsymmetricAlgorithm lazyPrivateKey; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400044E")]
	private X509ExtensionCollection lazyExtensions; //Field offset: 0x98

	[Token(Token = "0x170000D2")]
	public X509ExtensionCollection Extensions
	{
		[Address(RVA = "0x1704A54", Offset = "0x1704A54", Length = "0x38C")]
		[Token(Token = "0x60004FA")]
		 get { } //Length: 908
	}

	[Token(Token = "0x170000D3")]
	public bool HasPrivateKey
	{
		[Address(RVA = "0x1705108", Offset = "0x1705108", Length = "0x34")]
		[Token(Token = "0x60004FB")]
		 get { } //Length: 52
	}

	[Token(Token = "0x170000DF")]
	internal X509Certificate2Impl Impl
	{
		[Address(RVA = "0x1704E44", Offset = "0x1704E44", Length = "0x8C")]
		[Token(Token = "0x600050D")]
		internal get { } //Length: 140
	}

	[Token(Token = "0x170000D5")]
	public X500DistinguishedName IssuerName
	{
		[Address(RVA = "0x1705294", Offset = "0x1705294", Length = "0x5C")]
		[Token(Token = "0x60004FD")]
		 get { } //Length: 92
	}

	[Token(Token = "0x170000D6")]
	public DateTime NotAfter
	{
		[Address(RVA = "0x17052F0", Offset = "0x17052F0", Length = "0x8")]
		[Token(Token = "0x60004FE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000D7")]
	public DateTime NotBefore
	{
		[Address(RVA = "0x17052F8", Offset = "0x17052F8", Length = "0x8")]
		[Token(Token = "0x60004FF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000D4")]
	public AsymmetricAlgorithm PrivateKey
	{
		[Address(RVA = "0x170513C", Offset = "0x170513C", Length = "0x158")]
		[Token(Token = "0x60004FC")]
		 get { } //Length: 344
	}

	[Token(Token = "0x170000D8")]
	public PublicKey PublicKey
	{
		[Address(RVA = "0x1705300", Offset = "0x1705300", Length = "0x148")]
		[Token(Token = "0x6000500")]
		 get { } //Length: 328
	}

	[Token(Token = "0x170000D9")]
	public Byte[] RawData
	{
		[Address(RVA = "0x1705448", Offset = "0x1705448", Length = "0x5C")]
		[Token(Token = "0x6000501")]
		 get { } //Length: 92
	}

	[Token(Token = "0x170000DA")]
	public string SerialNumber
	{
		[Address(RVA = "0x17054A4", Offset = "0x17054A4", Length = "0x10")]
		[Token(Token = "0x6000502")]
		 get { } //Length: 16
	}

	[Token(Token = "0x170000DB")]
	public Oid SignatureAlgorithm
	{
		[Address(RVA = "0x17054B4", Offset = "0x17054B4", Length = "0x64")]
		[Token(Token = "0x6000503")]
		 get { } //Length: 100
	}

	[Token(Token = "0x170000DC")]
	public X500DistinguishedName SubjectName
	{
		[Address(RVA = "0x1705518", Offset = "0x1705518", Length = "0x5C")]
		[Token(Token = "0x6000504")]
		 get { } //Length: 92
	}

	[Token(Token = "0x170000DD")]
	public string Thumbprint
	{
		[Address(RVA = "0x1705574", Offset = "0x1705574", Length = "0x1C")]
		[Token(Token = "0x6000505")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170000DE")]
	public int Version
	{
		[Address(RVA = "0x1705590", Offset = "0x1705590", Length = "0x5C")]
		[Token(Token = "0x6000506")]
		 get { } //Length: 92
	}

	[Address(RVA = "0x1704884", Offset = "0x1704884", Length = "0x8")]
	[Token(Token = "0x60004F6")]
	public X509Certificate2() { }

	[Address(RVA = "0x170488C", Offset = "0x170488C", Length = "0x180")]
	[Token(Token = "0x60004F7")]
	public X509Certificate2(Byte[] rawData) { }

	[Address(RVA = "0x1704A0C", Offset = "0x1704A0C", Length = "0x8")]
	[Token(Token = "0x60004F8")]
	public X509Certificate2(X509Certificate certificate) { }

	[Address(RVA = "0x1704A14", Offset = "0x1704A14", Length = "0x40")]
	[Token(Token = "0x60004F9")]
	protected X509Certificate2(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1704ED0", Offset = "0x1704ED0", Length = "0x1C8")]
	[Token(Token = "0x600050C")]
	private static X509Extension CreateCustomExtensionIfAny(Oid oid) { }

	[Address(RVA = "0x1704A54", Offset = "0x1704A54", Length = "0x38C")]
	[Token(Token = "0x60004FA")]
	public X509ExtensionCollection get_Extensions() { }

	[Address(RVA = "0x1705108", Offset = "0x1705108", Length = "0x34")]
	[Token(Token = "0x60004FB")]
	public bool get_HasPrivateKey() { }

	[Address(RVA = "0x1704E44", Offset = "0x1704E44", Length = "0x8C")]
	[Token(Token = "0x600050D")]
	internal X509Certificate2Impl get_Impl() { }

	[Address(RVA = "0x1705294", Offset = "0x1705294", Length = "0x5C")]
	[Token(Token = "0x60004FD")]
	public X500DistinguishedName get_IssuerName() { }

	[Address(RVA = "0x17052F0", Offset = "0x17052F0", Length = "0x8")]
	[Token(Token = "0x60004FE")]
	public DateTime get_NotAfter() { }

	[Address(RVA = "0x17052F8", Offset = "0x17052F8", Length = "0x8")]
	[Token(Token = "0x60004FF")]
	public DateTime get_NotBefore() { }

	[Address(RVA = "0x170513C", Offset = "0x170513C", Length = "0x158")]
	[Token(Token = "0x60004FC")]
	public AsymmetricAlgorithm get_PrivateKey() { }

	[Address(RVA = "0x1705300", Offset = "0x1705300", Length = "0x148")]
	[Token(Token = "0x6000500")]
	public PublicKey get_PublicKey() { }

	[Address(RVA = "0x1705448", Offset = "0x1705448", Length = "0x5C")]
	[Token(Token = "0x6000501")]
	public Byte[] get_RawData() { }

	[Address(RVA = "0x17054A4", Offset = "0x17054A4", Length = "0x10")]
	[Token(Token = "0x6000502")]
	public string get_SerialNumber() { }

	[Address(RVA = "0x17054B4", Offset = "0x17054B4", Length = "0x64")]
	[Token(Token = "0x6000503")]
	public Oid get_SignatureAlgorithm() { }

	[Address(RVA = "0x1705518", Offset = "0x1705518", Length = "0x5C")]
	[Token(Token = "0x6000504")]
	public X500DistinguishedName get_SubjectName() { }

	[Address(RVA = "0x1705574", Offset = "0x1705574", Length = "0x1C")]
	[Token(Token = "0x6000505")]
	public string get_Thumbprint() { }

	[Address(RVA = "0x1705590", Offset = "0x1705590", Length = "0x5C")]
	[Token(Token = "0x6000506")]
	public int get_Version() { }

	[Address(RVA = "0x17055EC", Offset = "0x17055EC", Length = "0x98")]
	[Token(Token = "0x6000507")]
	public static X509ContentType GetCertContentType(Byte[] rawData) { }

	[Address(RVA = "0x1705684", Offset = "0x1705684", Length = "0x3C")]
	[Token(Token = "0x6000508")]
	public string GetNameInfo(X509NameType nameType, bool forIssuer) { }

	[Address(RVA = "0x170482C", Offset = "0x170482C", Length = "0x58")]
	[Token(Token = "0x60004F5")]
	public virtual void Reset() { }

	[Address(RVA = "0x17056C0", Offset = "0x17056C0", Length = "0xC")]
	[Token(Token = "0x6000509")]
	public virtual string ToString() { }

	[Address(RVA = "0x17056CC", Offset = "0x17056CC", Length = "0xEAC")]
	[Token(Token = "0x600050A")]
	public virtual string ToString(bool verbose) { }

	[Address(RVA = "0x1706784", Offset = "0x1706784", Length = "0x2C")]
	[Token(Token = "0x600050B")]
	public bool Verify() { }

}

