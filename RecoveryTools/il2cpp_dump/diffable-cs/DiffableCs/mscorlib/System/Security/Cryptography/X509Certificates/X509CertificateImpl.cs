namespace System.Security.Cryptography.X509Certificates;

[Token(Token = "0x200030E")]
internal abstract class X509CertificateImpl : IDisposable
{

	[Token(Token = "0x170002A5")]
	public abstract bool HasPrivateKey
	{
		[Token(Token = "0x600196F")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700029B")]
	public abstract string Issuer
	{
		[Token(Token = "0x6001964")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700029A")]
	public abstract bool IsValid
	{
		[Token(Token = "0x6001961")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002A1")]
	public abstract string KeyAlgorithm
	{
		[Token(Token = "0x600196B")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002A2")]
	public abstract Byte[] KeyAlgorithmParameters
	{
		[Token(Token = "0x600196C")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700029E")]
	public abstract DateTime NotAfter
	{
		[Token(Token = "0x6001967")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700029F")]
	public abstract DateTime NotBefore
	{
		[Token(Token = "0x6001968")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002A3")]
	public abstract Byte[] PublicKeyValue
	{
		[Token(Token = "0x600196D")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700029D")]
	public abstract Byte[] RawData
	{
		[Token(Token = "0x6001966")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002A4")]
	public abstract Byte[] SerialNumber
	{
		[Token(Token = "0x600196E")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700029C")]
	public abstract string Subject
	{
		[Token(Token = "0x6001965")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002A0")]
	public abstract Byte[] Thumbprint
	{
		[Token(Token = "0x6001969")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x1187B3C", Offset = "0x1187B3C", Length = "0x8")]
	[Token(Token = "0x6001976")]
	protected X509CertificateImpl() { }

	[Token(Token = "0x6001963")]
	public abstract X509CertificateImpl Clone() { }

	[Address(RVA = "0x1187AA4", Offset = "0x1187AA4", Length = "0x4")]
	[Token(Token = "0x6001974")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x118674C", Offset = "0x118674C", Length = "0x70")]
	[Token(Token = "0x6001973")]
	public override void Dispose() { }

	[Address(RVA = "0x1187944", Offset = "0x1187944", Length = "0x160")]
	[Token(Token = "0x6001972")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1187AA8", Offset = "0x1187AA8", Length = "0x94")]
	[Token(Token = "0x6001975")]
	protected virtual void Finalize() { }

	[Token(Token = "0x600196F")]
	public abstract bool get_HasPrivateKey() { }

	[Token(Token = "0x6001964")]
	public abstract string get_Issuer() { }

	[Token(Token = "0x6001961")]
	public abstract bool get_IsValid() { }

	[Token(Token = "0x600196B")]
	public abstract string get_KeyAlgorithm() { }

	[Token(Token = "0x600196C")]
	public abstract Byte[] get_KeyAlgorithmParameters() { }

	[Token(Token = "0x6001967")]
	public abstract DateTime get_NotAfter() { }

	[Token(Token = "0x6001968")]
	public abstract DateTime get_NotBefore() { }

	[Token(Token = "0x600196D")]
	public abstract Byte[] get_PublicKeyValue() { }

	[Token(Token = "0x6001966")]
	public abstract Byte[] get_RawData() { }

	[Token(Token = "0x600196E")]
	public abstract Byte[] get_SerialNumber() { }

	[Token(Token = "0x6001965")]
	public abstract string get_Subject() { }

	[Token(Token = "0x6001969")]
	public abstract Byte[] get_Thumbprint() { }

	[Token(Token = "0x6001971")]
	public abstract DSA GetDSAPrivateKey() { }

	[Address(RVA = "0x11878CC", Offset = "0x11878CC", Length = "0x78")]
	[Token(Token = "0x600196A")]
	public virtual int GetHashCode() { }

	[Token(Token = "0x6001970")]
	public abstract RSA GetRSAPrivateKey() { }

	[Address(RVA = "0x1187810", Offset = "0x1187810", Length = "0x3C")]
	[Token(Token = "0x6001962")]
	protected void ThrowIfContextInvalid() { }

}

