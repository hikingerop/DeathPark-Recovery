namespace Mono.Unity;

[Token(Token = "0x2000043")]
internal class UnityTlsProvider : MobileTlsProvider
{

	[Token(Token = "0x1700000E")]
	public virtual Guid ID
	{
		[Address(RVA = "0x1429C28", Offset = "0x1429C28", Length = "0x58")]
		[Token(Token = "0x6000094")]
		 get { } //Length: 88
	}

	[Token(Token = "0x1700000D")]
	public virtual string Name
	{
		[Address(RVA = "0x1429BE8", Offset = "0x1429BE8", Length = "0x40")]
		[Token(Token = "0x6000093")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000013")]
	public virtual SslProtocols SupportedProtocols
	{
		[Address(RVA = "0x1429CA0", Offset = "0x1429CA0", Length = "0x8")]
		[Token(Token = "0x6000099")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000012")]
	internal virtual bool SupportsCleanShutdown
	{
		[Address(RVA = "0x1429C98", Offset = "0x1429C98", Length = "0x8")]
		[Token(Token = "0x6000098")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000011")]
	public virtual bool SupportsConnectionInfo
	{
		[Address(RVA = "0x1429C90", Offset = "0x1429C90", Length = "0x8")]
		[Token(Token = "0x6000097")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000010")]
	public virtual bool SupportsMonoExtensions
	{
		[Address(RVA = "0x1429C88", Offset = "0x1429C88", Length = "0x8")]
		[Token(Token = "0x6000096")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000F")]
	public virtual bool SupportsSslStream
	{
		[Address(RVA = "0x1429C80", Offset = "0x1429C80", Length = "0x8")]
		[Token(Token = "0x6000095")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x142A728", Offset = "0x142A728", Length = "0x8")]
	[Token(Token = "0x600009D")]
	public UnityTlsProvider() { }

	[Address(RVA = "0x1429CA8", Offset = "0x1429CA8", Length = "0x88")]
	[Token(Token = "0x600009A")]
	internal virtual MobileAuthenticatedStream CreateSslStream(SslStream sslStream, Stream innerStream, bool leaveInnerStreamOpen, MonoTlsSettings settings) { }

	[Address(RVA = "0x1429C28", Offset = "0x1429C28", Length = "0x58")]
	[Token(Token = "0x6000094")]
	public virtual Guid get_ID() { }

	[Address(RVA = "0x1429BE8", Offset = "0x1429BE8", Length = "0x40")]
	[Token(Token = "0x6000093")]
	public virtual string get_Name() { }

	[Address(RVA = "0x1429CA0", Offset = "0x1429CA0", Length = "0x8")]
	[Token(Token = "0x6000099")]
	public virtual SslProtocols get_SupportedProtocols() { }

	[Address(RVA = "0x1429C98", Offset = "0x1429C98", Length = "0x8")]
	[Token(Token = "0x6000098")]
	internal virtual bool get_SupportsCleanShutdown() { }

	[Address(RVA = "0x1429C90", Offset = "0x1429C90", Length = "0x8")]
	[Token(Token = "0x6000097")]
	public virtual bool get_SupportsConnectionInfo() { }

	[Address(RVA = "0x1429C88", Offset = "0x1429C88", Length = "0x8")]
	[Token(Token = "0x6000096")]
	public virtual bool get_SupportsMonoExtensions() { }

	[Address(RVA = "0x1429C80", Offset = "0x1429C80", Length = "0x8")]
	[Token(Token = "0x6000095")]
	public virtual bool get_SupportsSslStream() { }

	[Address(RVA = "0x1429DC4", Offset = "0x1429DC4", Length = "0x8A8")]
	[Token(Token = "0x600009C")]
	internal virtual bool ValidateCertificate(ChainValidationHelper validator, string targetHost, bool serverMode, X509CertificateCollection certificates, bool wantsChain, ref X509Chain chain, ref SslPolicyErrors errors, ref int status11) { }

	[Address(RVA = "0x1429B84", Offset = "0x1429B84", Length = "0x64")]
	[MonoPInvokeCallback(typeof(unitytls_x509verify_callback))]
	[Token(Token = "0x600009B")]
	private static unitytls_x509verify_result x509verify_callback(Void* userData, unitytls_x509_ref cert, unitytls_x509verify_result result, unitytls_errorstate* errorState) { }

}

