namespace System.Net.Security;

[Token(Token = "0x20002BA")]
public class SslClientAuthenticationOptions
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000CA1")]
	private EncryptionPolicy _encryptionPolicy; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000CA2")]
	private X509RevocationMode _checkCertificateRevocation; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000CA3")]
	private SslProtocols _enabledSslProtocols; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000CA4")]
	private bool _allowRenegotiation; //Field offset: 0x1C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000CA5")]
	private string <TargetHost>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000CA6")]
	private X509CertificateCollection <ClientCertificates>k__BackingField; //Field offset: 0x28

	[Token(Token = "0x170003F9")]
	public X509RevocationMode CertificateRevocationCheckMode
	{
		[Address(RVA = "0x16D4DE8", Offset = "0x16D4DE8", Length = "0x94")]
		[Token(Token = "0x6001224")]
		 set { } //Length: 148
	}

	[Token(Token = "0x170003F8")]
	public X509CertificateCollection ClientCertificates
	{
		[Address(RVA = "0x16D4DD8", Offset = "0x16D4DD8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001222")]
		 get { } //Length: 8
		[Address(RVA = "0x16D4DE0", Offset = "0x16D4DE0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001223")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170003FB")]
	public SslProtocols EnabledSslProtocols
	{
		[Address(RVA = "0x16D4F10", Offset = "0x16D4F10", Length = "0x8")]
		[Token(Token = "0x6001226")]
		 get { } //Length: 8
		[Address(RVA = "0x16D4F18", Offset = "0x16D4F18", Length = "0x8")]
		[Token(Token = "0x6001227")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170003FA")]
	public EncryptionPolicy EncryptionPolicy
	{
		[Address(RVA = "0x16D4E7C", Offset = "0x16D4E7C", Length = "0x94")]
		[Token(Token = "0x6001225")]
		 set { } //Length: 148
	}

	[Token(Token = "0x170003F7")]
	public string TargetHost
	{
		[Address(RVA = "0x16D4DC8", Offset = "0x16D4DC8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001220")]
		 get { } //Length: 8
		[Address(RVA = "0x16D4DD0", Offset = "0x16D4DD0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001221")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x16D4F20", Offset = "0x16D4F20", Length = "0x10")]
	[Token(Token = "0x6001228")]
	public SslClientAuthenticationOptions() { }

	[Address(RVA = "0x16D4DD8", Offset = "0x16D4DD8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001222")]
	public X509CertificateCollection get_ClientCertificates() { }

	[Address(RVA = "0x16D4F10", Offset = "0x16D4F10", Length = "0x8")]
	[Token(Token = "0x6001226")]
	public SslProtocols get_EnabledSslProtocols() { }

	[Address(RVA = "0x16D4DC8", Offset = "0x16D4DC8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001220")]
	public string get_TargetHost() { }

	[Address(RVA = "0x16D4DE8", Offset = "0x16D4DE8", Length = "0x94")]
	[Token(Token = "0x6001224")]
	public void set_CertificateRevocationCheckMode(X509RevocationMode value) { }

	[Address(RVA = "0x16D4DE0", Offset = "0x16D4DE0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001223")]
	public void set_ClientCertificates(X509CertificateCollection value) { }

	[Address(RVA = "0x16D4F18", Offset = "0x16D4F18", Length = "0x8")]
	[Token(Token = "0x6001227")]
	public void set_EnabledSslProtocols(SslProtocols value) { }

	[Address(RVA = "0x16D4E7C", Offset = "0x16D4E7C", Length = "0x94")]
	[Token(Token = "0x6001225")]
	public void set_EncryptionPolicy(EncryptionPolicy value) { }

	[Address(RVA = "0x16D4DD0", Offset = "0x16D4DD0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001221")]
	public void set_TargetHost(string value) { }

}

