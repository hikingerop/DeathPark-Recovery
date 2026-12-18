namespace Mono.Net.Security;

[Token(Token = "0x2000052")]
internal class ChainValidationHelper : ICertificateValidator
{
	[CompilerGenerated]
	[Token(Token = "0x2000053")]
	private sealed class <>c__DisplayClass11_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000C9")]
		public MonoTlsSettings settings; //Field offset: 0x10

		[Address(RVA = "0x142D9FC", Offset = "0x142D9FC", Length = "0x8")]
		[Token(Token = "0x60000DF")]
		public <>c__DisplayClass11_0() { }

		[Address(RVA = "0x142E120", Offset = "0x142E120", Length = "0x160")]
		[Token(Token = "0x60000E0")]
		internal bool <GetValidationCallback>b__0(object s, X509Certificate c, X509Chain ch, SslPolicyErrors e) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000C2")]
	private readonly WeakReference<SslStream> owner; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000C3")]
	private readonly MonoTlsSettings settings; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000C4")]
	private readonly MobileTlsProvider provider; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000C5")]
	private readonly ServerCertValidationCallback certValidationCallback; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000C6")]
	private readonly LocalCertSelectionCallback certSelectionCallback; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000C7")]
	private readonly MonoTlsStream tlsStream; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000C8")]
	private readonly HttpWebRequest request; //Field offset: 0x40

	[Token(Token = "0x17000022")]
	public override MonoTlsSettings Settings
	{
		[Address(RVA = "0x142DA40", Offset = "0x142DA40", Length = "0x8")]
		[Token(Token = "0x60000D9")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x142D38C", Offset = "0x142D38C", Length = "0x328")]
	[Token(Token = "0x60000D6")]
	private ChainValidationHelper(SslStream owner, MobileTlsProvider provider, MonoTlsSettings settings, bool cloneSettings, MonoTlsStream stream) { }

	[Address(RVA = "0x142D6B4", Offset = "0x142D6B4", Length = "0x8C")]
	[Token(Token = "0x60000D5")]
	internal static ChainValidationHelper Create(MobileTlsProvider provider, ref MonoTlsSettings settings, MonoTlsStream stream) { }

	[Address(RVA = "0x142DA04", Offset = "0x142DA04", Length = "0x3C")]
	[Token(Token = "0x60000D8")]
	private static X509Certificate DefaultSelectionCallback(string targetHost, X509CertificateCollection localCertificates, X509Certificate remoteCertificate, String[] acceptableIssuers) { }

	[Address(RVA = "0x142DA40", Offset = "0x142DA40", Length = "0x8")]
	[Token(Token = "0x60000D9")]
	public override MonoTlsSettings get_Settings() { }

	[Address(RVA = "0x142D2B8", Offset = "0x142D2B8", Length = "0xD4")]
	[Token(Token = "0x60000D4")]
	internal static ChainValidationHelper GetInternalValidator(SslStream owner, MobileTlsProvider provider, MonoTlsSettings settings) { }

	[Address(RVA = "0x142D860", Offset = "0x142D860", Length = "0xF0")]
	[Token(Token = "0x60000D7")]
	private static ServerCertValidationCallback GetValidationCallback(MonoTlsSettings settings) { }

	[Address(RVA = "0x142E064", Offset = "0x142E064", Length = "0xB4")]
	[Token(Token = "0x60000DE")]
	private bool InvokeCallback(X509Certificate leaf, X509Chain chain, SslPolicyErrors errors) { }

	[Address(RVA = "0x142DA48", Offset = "0x142DA48", Length = "0x48")]
	[Token(Token = "0x60000DA")]
	public override bool SelectClientCertificate(string targetHost, X509CertificateCollection localCertificates, X509Certificate remoteCertificate, String[] acceptableIssuers, out X509Certificate clientCertificate) { }

	[Address(RVA = "0x142DA90", Offset = "0x142DA90", Length = "0xD8")]
	[Token(Token = "0x60000DB")]
	public ValidationResult ValidateCertificate(string host, bool serverMode, X509Certificate leaf, X509Chain chain) { }

	[Address(RVA = "0x142DB68", Offset = "0x142DB68", Length = "0xDC")]
	[Token(Token = "0x60000DC")]
	private ValidationResult ValidateChain(string host, bool server, X509Certificate leaf, X509Chain chain, X509CertificateCollection certs, SslPolicyErrors errors) { }

	[Address(RVA = "0x142DC44", Offset = "0x142DC44", Length = "0x420")]
	[Token(Token = "0x60000DD")]
	private ValidationResult ValidateChain(string host, bool server, X509Certificate leaf, ref X509Chain chain, X509CertificateCollection certs, SslPolicyErrors errors) { }

}

