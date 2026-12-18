namespace Mono.Net.Security;

[Token(Token = "0x200005F")]
internal sealed class MonoSslClientAuthenticationOptions : MonoSslAuthenticationOptions
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000111")]
	private readonly SslClientAuthenticationOptions <Options>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000048")]
	public virtual X509RevocationMode CertificateRevocationCheckMode
	{
		[Address(RVA = "0x1431384", Offset = "0x1431384", Length = "0x18")]
		[Token(Token = "0x6000149")]
		 set { } //Length: 24
	}

	[Token(Token = "0x1700004C")]
	public virtual bool ClientCertificateRequired
	{
		[Address(RVA = "0x1431414", Offset = "0x1431414", Length = "0x38")]
		[Token(Token = "0x600014F")]
		 get { } //Length: 56
	}

	[Token(Token = "0x1700004D")]
	public virtual X509CertificateCollection ClientCertificates
	{
		[Address(RVA = "0x143144C", Offset = "0x143144C", Length = "0x18")]
		[Token(Token = "0x6000150")]
		 get { } //Length: 24
		[Address(RVA = "0x1431464", Offset = "0x1431464", Length = "0x18")]
		[Token(Token = "0x6000151")]
		 set { } //Length: 24
	}

	[Token(Token = "0x1700004A")]
	public virtual SslProtocols EnabledSslProtocols
	{
		[Address(RVA = "0x14313B4", Offset = "0x14313B4", Length = "0x18")]
		[Token(Token = "0x600014B")]
		 get { } //Length: 24
		[Address(RVA = "0x14313CC", Offset = "0x14313CC", Length = "0x18")]
		[Token(Token = "0x600014C")]
		 set { } //Length: 24
	}

	[Token(Token = "0x17000049")]
	public virtual EncryptionPolicy EncryptionPolicy
	{
		[Address(RVA = "0x143139C", Offset = "0x143139C", Length = "0x18")]
		[Token(Token = "0x600014A")]
		 set { } //Length: 24
	}

	[Token(Token = "0x17000046")]
	public SslClientAuthenticationOptions Options
	{
		[Address(RVA = "0x1431374", Offset = "0x1431374", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000146")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700004E")]
	public virtual X509Certificate ServerCertificate
	{
		[Address(RVA = "0x143147C", Offset = "0x143147C", Length = "0x38")]
		[Token(Token = "0x6000152")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000047")]
	public virtual bool ServerMode
	{
		[Address(RVA = "0x143137C", Offset = "0x143137C", Length = "0x8")]
		[Token(Token = "0x6000147")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700004B")]
	public virtual string TargetHost
	{
		[Address(RVA = "0x14313E4", Offset = "0x14313E4", Length = "0x18")]
		[Token(Token = "0x600014D")]
		 get { } //Length: 24
		[Address(RVA = "0x14313FC", Offset = "0x14313FC", Length = "0x18")]
		[Token(Token = "0x600014E")]
		 set { } //Length: 24
	}

	[Address(RVA = "0x142E754", Offset = "0x142E754", Length = "0x64")]
	[Token(Token = "0x6000148")]
	public MonoSslClientAuthenticationOptions() { }

	[Address(RVA = "0x1431414", Offset = "0x1431414", Length = "0x38")]
	[Token(Token = "0x600014F")]
	public virtual bool get_ClientCertificateRequired() { }

	[Address(RVA = "0x143144C", Offset = "0x143144C", Length = "0x18")]
	[Token(Token = "0x6000150")]
	public virtual X509CertificateCollection get_ClientCertificates() { }

	[Address(RVA = "0x14313B4", Offset = "0x14313B4", Length = "0x18")]
	[Token(Token = "0x600014B")]
	public virtual SslProtocols get_EnabledSslProtocols() { }

	[Address(RVA = "0x1431374", Offset = "0x1431374", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000146")]
	public SslClientAuthenticationOptions get_Options() { }

	[Address(RVA = "0x143147C", Offset = "0x143147C", Length = "0x38")]
	[Token(Token = "0x6000152")]
	public virtual X509Certificate get_ServerCertificate() { }

	[Address(RVA = "0x143137C", Offset = "0x143137C", Length = "0x8")]
	[Token(Token = "0x6000147")]
	public virtual bool get_ServerMode() { }

	[Address(RVA = "0x14313E4", Offset = "0x14313E4", Length = "0x18")]
	[Token(Token = "0x600014D")]
	public virtual string get_TargetHost() { }

	[Address(RVA = "0x1431384", Offset = "0x1431384", Length = "0x18")]
	[Token(Token = "0x6000149")]
	public virtual void set_CertificateRevocationCheckMode(X509RevocationMode value) { }

	[Address(RVA = "0x1431464", Offset = "0x1431464", Length = "0x18")]
	[Token(Token = "0x6000151")]
	public virtual void set_ClientCertificates(X509CertificateCollection value) { }

	[Address(RVA = "0x14313CC", Offset = "0x14313CC", Length = "0x18")]
	[Token(Token = "0x600014C")]
	public virtual void set_EnabledSslProtocols(SslProtocols value) { }

	[Address(RVA = "0x143139C", Offset = "0x143139C", Length = "0x18")]
	[Token(Token = "0x600014A")]
	public virtual void set_EncryptionPolicy(EncryptionPolicy value) { }

	[Address(RVA = "0x14313FC", Offset = "0x14313FC", Length = "0x18")]
	[Token(Token = "0x600014E")]
	public virtual void set_TargetHost(string value) { }

}

