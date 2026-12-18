namespace Mono.Net.Security;

[Token(Token = "0x200005E")]
internal abstract class MonoSslAuthenticationOptions
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000110")]
	private ServerCertSelectionCallback <ServerCertSelectionDelegate>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000040")]
	public abstract X509RevocationMode CertificateRevocationCheckMode
	{
		[Token(Token = "0x600013D")]
		 set { } //Length: 0
	}

	[Token(Token = "0x17000044")]
	public abstract bool ClientCertificateRequired
	{
		[Token(Token = "0x6000143")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000043")]
	public abstract X509CertificateCollection ClientCertificates
	{
		[Token(Token = "0x6000141")]
		 get { } //Length: 0
		[Token(Token = "0x6000142")]
		 set { } //Length: 0
	}

	[Token(Token = "0x1700003E")]
	public abstract SslProtocols EnabledSslProtocols
	{
		[Token(Token = "0x600013A")]
		 get { } //Length: 0
		[Token(Token = "0x600013B")]
		 set { } //Length: 0
	}

	[Token(Token = "0x1700003F")]
	public abstract EncryptionPolicy EncryptionPolicy
	{
		[Token(Token = "0x600013C")]
		 set { } //Length: 0
	}

	[Token(Token = "0x17000042")]
	public abstract X509Certificate ServerCertificate
	{
		[Token(Token = "0x6000140")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000045")]
	internal ServerCertSelectionCallback ServerCertSelectionDelegate
	{
		[Address(RVA = "0x1431364", Offset = "0x1431364", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000144")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700003D")]
	public abstract bool ServerMode
	{
		[Token(Token = "0x6000139")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000041")]
	public abstract string TargetHost
	{
		[Token(Token = "0x600013E")]
		 get { } //Length: 0
		[Token(Token = "0x600013F")]
		 set { } //Length: 0
	}

	[Address(RVA = "0x143136C", Offset = "0x143136C", Length = "0x8")]
	[Token(Token = "0x6000145")]
	protected MonoSslAuthenticationOptions() { }

	[Token(Token = "0x6000143")]
	public abstract bool get_ClientCertificateRequired() { }

	[Token(Token = "0x6000141")]
	public abstract X509CertificateCollection get_ClientCertificates() { }

	[Token(Token = "0x600013A")]
	public abstract SslProtocols get_EnabledSslProtocols() { }

	[Token(Token = "0x6000140")]
	public abstract X509Certificate get_ServerCertificate() { }

	[Address(RVA = "0x1431364", Offset = "0x1431364", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000144")]
	internal ServerCertSelectionCallback get_ServerCertSelectionDelegate() { }

	[Token(Token = "0x6000139")]
	public abstract bool get_ServerMode() { }

	[Token(Token = "0x600013E")]
	public abstract string get_TargetHost() { }

	[Token(Token = "0x600013D")]
	public abstract void set_CertificateRevocationCheckMode(X509RevocationMode value) { }

	[Token(Token = "0x6000142")]
	public abstract void set_ClientCertificates(X509CertificateCollection value) { }

	[Token(Token = "0x600013B")]
	public abstract void set_EnabledSslProtocols(SslProtocols value) { }

	[Token(Token = "0x600013C")]
	public abstract void set_EncryptionPolicy(EncryptionPolicy value) { }

	[Token(Token = "0x600013F")]
	public abstract void set_TargetHost(string value) { }

}

