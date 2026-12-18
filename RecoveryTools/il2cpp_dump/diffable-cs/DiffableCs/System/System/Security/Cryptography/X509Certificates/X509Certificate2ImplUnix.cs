namespace System.Security.Cryptography.X509Certificates;

[Token(Token = "0x20000E3")]
internal abstract class X509Certificate2ImplUnix : X509Certificate2Impl
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000455")]
	private bool readCertData; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000456")]
	private CertificateData certData; //Field offset: 0x18

	[Token(Token = "0x170000FC")]
	public virtual IEnumerable<X509Extension> Extensions
	{
		[Address(RVA = "0x1709F78", Offset = "0x1709F78", Length = "0x18")]
		[Token(Token = "0x600054B")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170000F9")]
	public virtual string Issuer
	{
		[Address(RVA = "0x1709DC4", Offset = "0x1709DC4", Length = "0x28")]
		[Token(Token = "0x6000547")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170000F7")]
	public virtual X500DistinguishedName IssuerName
	{
		[Address(RVA = "0x1709D84", Offset = "0x1709D84", Length = "0x18")]
		[Token(Token = "0x6000545")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170000F0")]
	public virtual string KeyAlgorithm
	{
		[Address(RVA = "0x1709CD8", Offset = "0x1709CD8", Length = "0x18")]
		[Token(Token = "0x600053E")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170000F1")]
	public virtual Byte[] KeyAlgorithmParameters
	{
		[Address(RVA = "0x1709CF0", Offset = "0x1709CF0", Length = "0x18")]
		[Token(Token = "0x600053F")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170000FD")]
	public virtual DateTime NotAfter
	{
		[Address(RVA = "0x1709F90", Offset = "0x1709F90", Length = "0x60")]
		[Token(Token = "0x600054C")]
		 get { } //Length: 96
	}

	[Token(Token = "0x170000FE")]
	public virtual DateTime NotBefore
	{
		[Address(RVA = "0x1709FF0", Offset = "0x1709FF0", Length = "0x60")]
		[Token(Token = "0x600054D")]
		 get { } //Length: 96
	}

	[Token(Token = "0x170000F2")]
	public virtual Byte[] PublicKeyValue
	{
		[Address(RVA = "0x1709D08", Offset = "0x1709D08", Length = "0x18")]
		[Token(Token = "0x6000540")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170000FA")]
	public virtual Byte[] RawData
	{
		[Address(RVA = "0x1709DEC", Offset = "0x1709DEC", Length = "0x18")]
		[Token(Token = "0x6000548")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170000F3")]
	public virtual Byte[] SerialNumber
	{
		[Address(RVA = "0x1709D20", Offset = "0x1709D20", Length = "0x18")]
		[Token(Token = "0x6000541")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170000F4")]
	public virtual string SignatureAlgorithm
	{
		[Address(RVA = "0x1709D38", Offset = "0x1709D38", Length = "0x18")]
		[Token(Token = "0x6000542")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170000F8")]
	public virtual string Subject
	{
		[Address(RVA = "0x1709D9C", Offset = "0x1709D9C", Length = "0x28")]
		[Token(Token = "0x6000546")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170000F6")]
	public virtual X500DistinguishedName SubjectName
	{
		[Address(RVA = "0x1709D6C", Offset = "0x1709D6C", Length = "0x18")]
		[Token(Token = "0x6000544")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170000FB")]
	public virtual Byte[] Thumbprint
	{
		[Address(RVA = "0x1709E04", Offset = "0x1709E04", Length = "0x140")]
		[Token(Token = "0x6000549")]
		 get { } //Length: 320
	}

	[Token(Token = "0x170000F5")]
	public virtual int Version
	{
		[Address(RVA = "0x1709D50", Offset = "0x1709D50", Length = "0x1C")]
		[Token(Token = "0x6000543")]
		 get { } //Length: 28
	}

	[Address(RVA = "0x1708864", Offset = "0x1708864", Length = "0x8")]
	[Token(Token = "0x600054F")]
	protected X509Certificate2ImplUnix() { }

	[Address(RVA = "0x170A050", Offset = "0x170A050", Length = "0x94")]
	[Token(Token = "0x600054E")]
	public virtual void AppendPrivateKeyInfo(StringBuilder sb) { }

	[Address(RVA = "0x1709C54", Offset = "0x1709C54", Length = "0x84")]
	[Token(Token = "0x600053C")]
	private void EnsureCertData() { }

	[Address(RVA = "0x1709F78", Offset = "0x1709F78", Length = "0x18")]
	[Token(Token = "0x600054B")]
	public virtual IEnumerable<X509Extension> get_Extensions() { }

	[Address(RVA = "0x1709DC4", Offset = "0x1709DC4", Length = "0x28")]
	[Token(Token = "0x6000547")]
	public virtual string get_Issuer() { }

	[Address(RVA = "0x1709D84", Offset = "0x1709D84", Length = "0x18")]
	[Token(Token = "0x6000545")]
	public virtual X500DistinguishedName get_IssuerName() { }

	[Address(RVA = "0x1709CD8", Offset = "0x1709CD8", Length = "0x18")]
	[Token(Token = "0x600053E")]
	public virtual string get_KeyAlgorithm() { }

	[Address(RVA = "0x1709CF0", Offset = "0x1709CF0", Length = "0x18")]
	[Token(Token = "0x600053F")]
	public virtual Byte[] get_KeyAlgorithmParameters() { }

	[Address(RVA = "0x1709F90", Offset = "0x1709F90", Length = "0x60")]
	[Token(Token = "0x600054C")]
	public virtual DateTime get_NotAfter() { }

	[Address(RVA = "0x1709FF0", Offset = "0x1709FF0", Length = "0x60")]
	[Token(Token = "0x600054D")]
	public virtual DateTime get_NotBefore() { }

	[Address(RVA = "0x1709D08", Offset = "0x1709D08", Length = "0x18")]
	[Token(Token = "0x6000540")]
	public virtual Byte[] get_PublicKeyValue() { }

	[Address(RVA = "0x1709DEC", Offset = "0x1709DEC", Length = "0x18")]
	[Token(Token = "0x6000548")]
	public virtual Byte[] get_RawData() { }

	[Address(RVA = "0x1709D20", Offset = "0x1709D20", Length = "0x18")]
	[Token(Token = "0x6000541")]
	public virtual Byte[] get_SerialNumber() { }

	[Address(RVA = "0x1709D38", Offset = "0x1709D38", Length = "0x18")]
	[Token(Token = "0x6000542")]
	public virtual string get_SignatureAlgorithm() { }

	[Address(RVA = "0x1709D9C", Offset = "0x1709D9C", Length = "0x28")]
	[Token(Token = "0x6000546")]
	public virtual string get_Subject() { }

	[Address(RVA = "0x1709D6C", Offset = "0x1709D6C", Length = "0x18")]
	[Token(Token = "0x6000544")]
	public virtual X500DistinguishedName get_SubjectName() { }

	[Address(RVA = "0x1709E04", Offset = "0x1709E04", Length = "0x140")]
	[Token(Token = "0x6000549")]
	public virtual Byte[] get_Thumbprint() { }

	[Address(RVA = "0x1709D50", Offset = "0x1709D50", Length = "0x1C")]
	[Token(Token = "0x6000543")]
	public virtual int get_Version() { }

	[Address(RVA = "0x1709F44", Offset = "0x1709F44", Length = "0x34")]
	[Token(Token = "0x600054A")]
	public virtual string GetNameInfo(X509NameType nameType, bool forIssuer) { }

	[Token(Token = "0x600053D")]
	protected abstract Byte[] GetRawCertData() { }

}

