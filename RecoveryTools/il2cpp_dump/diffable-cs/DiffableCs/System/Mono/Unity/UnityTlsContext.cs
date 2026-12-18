namespace Mono.Unity;

[Token(Token = "0x2000041")]
internal class UnityTlsContext : MobileTlsContext
{
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000081")]
	private unitytls_tlsctx* tlsContext; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000082")]
	private unitytls_x509list* requestedClientCertChain; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000083")]
	private unitytls_key* requestedClientKey; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000084")]
	private unitytls_tlsctx_read_callback readCallback; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000085")]
	private unitytls_tlsctx_write_callback writeCallback; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000086")]
	private unitytls_tlsctx_certificate_callback certificateCallback; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000087")]
	private unitytls_tlsctx_x509verify_callback verifyCallback; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000088")]
	private X509Certificate localClientCertificate; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000089")]
	private X509Certificate2 remoteCertificate; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x400008A")]
	private MonoTlsConnectionInfo connectioninfo; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x400008B")]
	private bool isAuthenticated; //Field offset: 0xA8
	[FieldOffset(Offset = "0xA9")]
	[Token(Token = "0x400008C")]
	private bool hasContext; //Field offset: 0xA9
	[FieldOffset(Offset = "0xAA")]
	[Token(Token = "0x400008D")]
	private bool closedGraceful; //Field offset: 0xAA
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x400008E")]
	private Byte[] writeBuffer; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x400008F")]
	private Byte[] readBuffer; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000090")]
	private GCHandle handle; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000091")]
	private Exception lastException; //Field offset: 0xC8

	[Token(Token = "0x1700000A")]
	public virtual bool IsAuthenticated
	{
		[Address(RVA = "0x1427D0C", Offset = "0x1427D0C", Length = "0x8")]
		[Token(Token = "0x6000079")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000B")]
	internal virtual X509Certificate LocalClientCertificate
	{
		[Address(RVA = "0x1427D14", Offset = "0x1427D14", Length = "0x8")]
		[Token(Token = "0x600007A")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700000C")]
	public virtual X509Certificate2 RemoteCertificate
	{
		[Address(RVA = "0x1427D1C", Offset = "0x1427D1C", Length = "0x8")]
		[Token(Token = "0x600007B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1427188", Offset = "0x1427188", Length = "0x6A4")]
	[Token(Token = "0x6000077")]
	public UnityTlsContext(MobileAuthenticatedStream parent, MonoSslAuthenticationOptions options) { }

	[Address(RVA = "0x1427078", Offset = "0x1427078", Length = "0x110")]
	[MonoPInvokeCallback(typeof(unitytls_tlsctx_certificate_callback))]
	[Token(Token = "0x600008B")]
	private static void CertificateCallback(Void* userData, unitytls_tlsctx* ctx, Byte* cn, IntPtr cnLen, unitytls_x509name* caList, IntPtr caListLen, unitytls_x509list_ref* chain, unitytls_key_ref* key, unitytls_errorstate* errorState) { }

	[Address(RVA = "0x14292FC", Offset = "0x14292FC", Length = "0x2B4")]
	[Token(Token = "0x600008C")]
	private void CertificateCallback(unitytls_tlsctx* ctx, Byte* cn, IntPtr cnLen, unitytls_x509name* caList, IntPtr caListLen, unitytls_x509list_ref* chain, unitytls_key_ref* key, unitytls_errorstate* errorState) { }

	[Address(RVA = "0x14281EC", Offset = "0x14281EC", Length = "0x78")]
	[Token(Token = "0x6000081")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x14279CC", Offset = "0x14279CC", Length = "0x340")]
	[Token(Token = "0x6000078")]
	private static void ExtractNativeKeyAndChainFromManagedCertificate(X509Certificate cert, unitytls_errorstate* errorState, out unitytls_x509list* nativeCertChain, out unitytls_key* nativeKey) { }

	[Address(RVA = "0x1428598", Offset = "0x1428598", Length = "0x128")]
	[Token(Token = "0x6000084")]
	public virtual void FinishHandshake() { }

	[Address(RVA = "0x1427D0C", Offset = "0x1427D0C", Length = "0x8")]
	[Token(Token = "0x6000079")]
	public virtual bool get_IsAuthenticated() { }

	[Address(RVA = "0x1427D14", Offset = "0x1427D14", Length = "0x8")]
	[Token(Token = "0x600007A")]
	internal virtual X509Certificate get_LocalClientCertificate() { }

	[Address(RVA = "0x1427D1C", Offset = "0x1427D1C", Length = "0x8")]
	[Token(Token = "0x600007B")]
	public virtual X509Certificate2 get_RemoteCertificate() { }

	[Address(RVA = "0x14280D4", Offset = "0x14280D4", Length = "0x8")]
	[Token(Token = "0x600007F")]
	public virtual bool PendingRenegotiation() { }

	[Address(RVA = "0x14283E4", Offset = "0x14283E4", Length = "0x164")]
	[Token(Token = "0x6000083")]
	public virtual bool ProcessHandshake() { }

	[Address(RVA = "0x1427D24", Offset = "0x1427D24", Length = "0x1C0")]
	[Token(Token = "0x600007C")]
	public virtual ValueTuple<Int32, Boolean> Read(Byte[] buffer, int offset, int count) { }

	[Address(RVA = "0x1426E70", Offset = "0x1426E70", Length = "0x110")]
	[MonoPInvokeCallback(typeof(unitytls_tlsctx_read_callback))]
	[Token(Token = "0x6000087")]
	private static IntPtr ReadCallback(Void* userData, Byte* buffer, IntPtr bufferLen, unitytls_errorstate* errorState) { }

	[Address(RVA = "0x1428B04", Offset = "0x1428B04", Length = "0x304")]
	[Token(Token = "0x6000088")]
	private IntPtr ReadCallback(Byte* buffer, IntPtr bufferLen, unitytls_errorstate* errorState) { }

	[Address(RVA = "0x142809C", Offset = "0x142809C", Length = "0x38")]
	[Token(Token = "0x600007E")]
	public virtual void Renegotiate() { }

	[Address(RVA = "0x14280DC", Offset = "0x14280DC", Length = "0xF8")]
	[Token(Token = "0x6000080")]
	public virtual void Shutdown() { }

	[Address(RVA = "0x1428264", Offset = "0x1428264", Length = "0x180")]
	[Token(Token = "0x6000082")]
	public virtual void StartHandshake() { }

	[Address(RVA = "0x1426F80", Offset = "0x1426F80", Length = "0xF8")]
	[MonoPInvokeCallback(typeof(unitytls_tlsctx_x509verify_callback))]
	[Token(Token = "0x6000089")]
	private static unitytls_x509verify_result VerifyCallback(Void* userData, unitytls_x509list_ref chain, unitytls_errorstate* errorState) { }

	[Address(RVA = "0x1428F08", Offset = "0x1428F08", Length = "0x370")]
	[Token(Token = "0x600008A")]
	private unitytls_x509verify_result VerifyCallback(unitytls_x509list_ref chain, unitytls_errorstate* errorState) { }

	[Address(RVA = "0x1427EE4", Offset = "0x1427EE4", Length = "0x1B8")]
	[Token(Token = "0x600007D")]
	public virtual ValueTuple<Int32, Boolean> Write(Byte[] buffer, int offset, int count) { }

	[Address(RVA = "0x1426D60", Offset = "0x1426D60", Length = "0x110")]
	[MonoPInvokeCallback(typeof(unitytls_tlsctx_write_callback))]
	[Token(Token = "0x6000085")]
	private static IntPtr WriteCallback(Void* userData, Byte* data, IntPtr bufferLen, unitytls_errorstate* errorState) { }

	[Address(RVA = "0x14286E0", Offset = "0x14286E0", Length = "0x260")]
	[Token(Token = "0x6000086")]
	private IntPtr WriteCallback(Byte* data, IntPtr bufferLen, unitytls_errorstate* errorState) { }

}

