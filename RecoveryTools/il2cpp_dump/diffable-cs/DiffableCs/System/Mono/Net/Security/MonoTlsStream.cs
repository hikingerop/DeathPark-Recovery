namespace Mono.Net.Security;

[Token(Token = "0x2000061")]
internal class MonoTlsStream : IDisposable
{
	[CompilerGenerated]
	[Token(Token = "0x2000062")]
	private struct <CreateStream>d__18 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000122")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000123")]
		public AsyncTaskMethodBuilder<Stream> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000124")]
		public MonoTlsStream <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000125")]
		public WebConnectionTunnel tunnel; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000126")]
		public CancellationToken cancellationToken; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000127")]
		private Socket <socket>5__2; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000128")]
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40

		[Address(RVA = "0x14328F4", Offset = "0x14328F4", Length = "0x750")]
		[Token(Token = "0x6000164")]
		private override void MoveNext() { }

		[Address(RVA = "0x1433044", Offset = "0x1433044", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x6000165")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400011A")]
	private readonly MobileTlsProvider provider; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400011B")]
	private readonly NetworkStream networkStream; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400011C")]
	private readonly HttpWebRequest request; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400011D")]
	private readonly MonoTlsSettings settings; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400011E")]
	private SslStream sslStream; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400011F")]
	private readonly object sslStreamLock; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000120")]
	private WebExceptionStatus status; //Field offset: 0x40
	[CompilerGenerated]
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000121")]
	private bool <CertificateValidationFailed>k__BackingField; //Field offset: 0x44

	[Token(Token = "0x17000051")]
	internal bool CertificateValidationFailed
	{
		[Address(RVA = "0x1432558", Offset = "0x1432558", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600015E")]
		internal get { } //Length: 8
		[Address(RVA = "0x1432560", Offset = "0x1432560", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600015F")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000050")]
	internal WebExceptionStatus ExceptionStatus
	{
		[Address(RVA = "0x1432550", Offset = "0x1432550", Length = "0x8")]
		[Token(Token = "0x600015D")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700004F")]
	internal HttpWebRequest Request
	{
		[Address(RVA = "0x1432548", Offset = "0x1432548", Length = "0x8")]
		[Token(Token = "0x600015C")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1432568", Offset = "0x1432568", Length = "0x104")]
	[Token(Token = "0x6000160")]
	public MonoTlsStream(HttpWebRequest request, NetworkStream networkStream) { }

	[Address(RVA = "0x1432820", Offset = "0x1432820", Length = "0xD4")]
	[Token(Token = "0x6000163")]
	private void CloseSslStream() { }

	[Address(RVA = "0x1432718", Offset = "0x1432718", Length = "0x104")]
	[AsyncStateMachine(typeof(<CreateStream>d__18))]
	[Token(Token = "0x6000161")]
	internal Task<Stream> CreateStream(WebConnectionTunnel tunnel, CancellationToken cancellationToken) { }

	[Address(RVA = "0x143281C", Offset = "0x143281C", Length = "0x4")]
	[Token(Token = "0x6000162")]
	public override void Dispose() { }

	[Address(RVA = "0x1432558", Offset = "0x1432558", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600015E")]
	internal bool get_CertificateValidationFailed() { }

	[Address(RVA = "0x1432550", Offset = "0x1432550", Length = "0x8")]
	[Token(Token = "0x600015D")]
	internal WebExceptionStatus get_ExceptionStatus() { }

	[Address(RVA = "0x1432548", Offset = "0x1432548", Length = "0x8")]
	[Token(Token = "0x600015C")]
	internal HttpWebRequest get_Request() { }

	[Address(RVA = "0x1432560", Offset = "0x1432560", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600015F")]
	internal void set_CertificateValidationFailed(bool value) { }

}

