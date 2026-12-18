namespace System.Security.Cryptography.X509Certificates;

[Token(Token = "0x20000E1")]
internal abstract class X509Certificate2Impl : X509CertificateImpl
{

	[Token(Token = "0x170000E3")]
	public abstract IEnumerable<X509Extension> Extensions
	{
		[Token(Token = "0x600051E")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170000E9")]
	internal abstract X509CertificateImplCollection IntermediateCertificates
	{
		[Token(Token = "0x6000525")]
		internal get { } //Length: 0
	}

	[Token(Token = "0x170000E4")]
	public abstract X500DistinguishedName IssuerName
	{
		[Token(Token = "0x600051F")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170000E5")]
	public abstract AsymmetricAlgorithm PrivateKey
	{
		[Token(Token = "0x6000520")]
		 get { } //Length: 0
		[Token(Token = "0x6000521")]
		 set { } //Length: 0
	}

	[Token(Token = "0x170000E6")]
	public abstract string SignatureAlgorithm
	{
		[Token(Token = "0x6000522")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170000E7")]
	public abstract X500DistinguishedName SubjectName
	{
		[Token(Token = "0x6000523")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170000E8")]
	public abstract int Version
	{
		[Token(Token = "0x6000524")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x1708824", Offset = "0x1708824", Length = "0x8")]
	[Token(Token = "0x6000529")]
	protected X509Certificate2Impl() { }

	[Token(Token = "0x6000528")]
	public abstract void AppendPrivateKeyInfo(StringBuilder sb) { }

	[Token(Token = "0x600051E")]
	public abstract IEnumerable<X509Extension> get_Extensions() { }

	[Token(Token = "0x6000525")]
	internal abstract X509CertificateImplCollection get_IntermediateCertificates() { }

	[Token(Token = "0x600051F")]
	public abstract X500DistinguishedName get_IssuerName() { }

	[Token(Token = "0x6000520")]
	public abstract AsymmetricAlgorithm get_PrivateKey() { }

	[Token(Token = "0x6000522")]
	public abstract string get_SignatureAlgorithm() { }

	[Token(Token = "0x6000523")]
	public abstract X500DistinguishedName get_SubjectName() { }

	[Token(Token = "0x6000524")]
	public abstract int get_Version() { }

	[Token(Token = "0x6000526")]
	public abstract string GetNameInfo(X509NameType nameType, bool forIssuer) { }

	[Token(Token = "0x6000521")]
	public abstract void set_PrivateKey(AsymmetricAlgorithm value) { }

	[Token(Token = "0x6000527")]
	public abstract bool Verify(X509Certificate2 thisCertificate) { }

}

