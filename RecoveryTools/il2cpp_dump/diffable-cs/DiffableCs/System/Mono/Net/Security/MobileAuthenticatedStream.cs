namespace Mono.Net.Security;

[Token(Token = "0x2000054")]
internal abstract class MobileAuthenticatedStream : AuthenticatedStream, IDisposable
{
	[CompilerGenerated]
	[Token(Token = "0x2000059")]
	private sealed class <>c__DisplayClass66_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000F7")]
		public MobileAuthenticatedStream <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000F8")]
		public int len; //Field offset: 0x18

		[Address(RVA = "0x1430978", Offset = "0x1430978", Length = "0x8")]
		[Token(Token = "0x6000116")]
		public <>c__DisplayClass66_0() { }

		[Address(RVA = "0x1430980", Offset = "0x1430980", Length = "0x48")]
		[Token(Token = "0x6000117")]
		internal int <InnerRead>b__0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200005A")]
	private struct <InnerRead>d__66 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000F9")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000FA")]
		public AsyncTaskMethodBuilder<Int32> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000FB")]
		public MobileAuthenticatedStream <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000FC")]
		public CancellationToken cancellationToken; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000FD")]
		public int requestedSize; //Field offset: 0x30
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40000FE")]
		public bool sync; //Field offset: 0x34
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000FF")]
		private ConfiguredTaskAwaiter<Int32> <>u__1; //Field offset: 0x38

		[Address(RVA = "0x14309C8", Offset = "0x14309C8", Length = "0x4C8")]
		[Token(Token = "0x6000118")]
		private override void MoveNext() { }

		[Address(RVA = "0x1430E90", Offset = "0x1430E90", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x6000119")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200005B")]
	private struct <InnerWrite>d__67 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000100")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000101")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000102")]
		public CancellationToken cancellationToken; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000103")]
		public MobileAuthenticatedStream <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000104")]
		public bool sync; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000105")]
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		[Address(RVA = "0x1430F0C", Offset = "0x1430F0C", Length = "0x318")]
		[Token(Token = "0x600011A")]
		private override void MoveNext() { }

		[Address(RVA = "0x1431224", Offset = "0x1431224", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x600011B")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000057")]
	private struct <ProcessAuthentication>d__48 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000E9")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000EA")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000EB")]
		public MonoSslAuthenticationOptions options; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000EC")]
		public MobileAuthenticatedStream <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000ED")]
		public bool runSynchronously; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000EE")]
		public CancellationToken cancellationToken; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40000EF")]
		private ConfiguredTaskAwaiter<AsyncProtocolResult> <>u__1; //Field offset: 0x40

		[Address(RVA = "0x142F7CC", Offset = "0x142F7CC", Length = "0x92C")]
		[Token(Token = "0x6000112")]
		private override void MoveNext() { }

		[Address(RVA = "0x14300F8", Offset = "0x14300F8", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x6000113")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000058")]
	private struct <StartOperation>d__57 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000F0")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000F1")]
		public AsyncTaskMethodBuilder<Int32> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000F2")]
		public MobileAuthenticatedStream <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000F3")]
		public OperationType type; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000F4")]
		public AsyncProtocolRequest asyncRequest; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000F5")]
		public CancellationToken cancellationToken; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40000F6")]
		private ConfiguredTaskAwaiter<AsyncProtocolResult> <>u__1; //Field offset: 0x40

		[Address(RVA = "0x1430160", Offset = "0x1430160", Length = "0x79C")]
		[Token(Token = "0x6000114")]
		private override void MoveNext() { }

		[Address(RVA = "0x14308FC", Offset = "0x14308FC", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x6000115")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Token(Token = "0x2000055")]
	private enum Operation
	{
		None = 0,
		Handshake = 1,
		Authenticated = 2,
		Renegotiate = 3,
		Read = 4,
		Write = 5,
		Close = 6,
	}

	[Token(Token = "0x2000056")]
	private enum OperationType
	{
		Read = 0,
		Write = 1,
		Renegotiate = 2,
		Shutdown = 3,
	}

	[Token(Token = "0x40000D5")]
	private static int uniqueNameInteger; //Field offset: 0x0
	[Token(Token = "0x40000DA")]
	private static int nextId; //Field offset: 0x4
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000CA")]
	private MobileTlsContext xobileTlsContext; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000CB")]
	private ExceptionDispatchInfo lastException; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000CC")]
	private AsyncProtocolRequest asyncHandshakeRequest; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40000CD")]
	private AsyncProtocolRequest asyncReadRequest; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40000CE")]
	private AsyncProtocolRequest asyncWriteRequest; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40000CF")]
	private BufferOffsetSize2 readBuffer; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40000D0")]
	private BufferOffsetSize2 writeBuffer; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40000D1")]
	private object ioLock; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40000D2")]
	private int closeRequested; //Field offset: 0x78
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x40000D3")]
	private bool shutdown; //Field offset: 0x7C
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40000D4")]
	private Operation operation; //Field offset: 0x80
	[CompilerGenerated]
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40000D6")]
	private readonly SslStream <SslStream>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40000D7")]
	private readonly MonoTlsSettings <Settings>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40000D8")]
	private readonly MobileTlsProvider <Provider>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40000D9")]
	private string <TargetHost>k__BackingField; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40000DB")]
	internal readonly int ID; //Field offset: 0xA8

	[Token(Token = "0x1700002A")]
	public virtual bool CanRead
	{
		[Address(RVA = "0x142F590", Offset = "0x142F590", Length = "0x44")]
		[Token(Token = "0x6000105")]
		 get { } //Length: 68
	}

	[Token(Token = "0x1700002D")]
	public virtual bool CanSeek
	{
		[Address(RVA = "0x142F654", Offset = "0x142F654", Length = "0x8")]
		[Token(Token = "0x6000108")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700002B")]
	public virtual bool CanTimeout
	{
		[Address(RVA = "0x142F5D4", Offset = "0x142F5D4", Length = "0x1C")]
		[Token(Token = "0x6000106")]
		 get { } //Length: 28
	}

	[Token(Token = "0x1700002C")]
	public virtual bool CanWrite
	{
		[Address(RVA = "0x142F5F0", Offset = "0x142F5F0", Length = "0x64")]
		[Token(Token = "0x6000107")]
		 get { } //Length: 100
	}

	[Token(Token = "0x17000029")]
	public override X509Certificate InternalLocalCertificate
	{
		[Address(RVA = "0x142F454", Offset = "0x142F454", Length = "0x104")]
		[Token(Token = "0x6000103")]
		 get { } //Length: 260
	}

	[Token(Token = "0x17000027")]
	public virtual bool IsAuthenticated
	{
		[Address(RVA = "0x142F02C", Offset = "0x142F02C", Length = "0xEC")]
		[Token(Token = "0x60000FF")]
		 get { } //Length: 236
	}

	[Token(Token = "0x1700002E")]
	public virtual long Length
	{
		[Address(RVA = "0x142F65C", Offset = "0x142F65C", Length = "0x1C")]
		[Token(Token = "0x6000109")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000028")]
	public override X509Certificate LocalCertificate
	{
		[Address(RVA = "0x142F378", Offset = "0x142F378", Length = "0xDC")]
		[Token(Token = "0x6000102")]
		 get { } //Length: 220
	}

	[Token(Token = "0x1700002F")]
	public virtual long Position
	{
		[Address(RVA = "0x142F678", Offset = "0x142F678", Length = "0x1C")]
		[Token(Token = "0x600010A")]
		 get { } //Length: 28
		[Address(RVA = "0x142F694", Offset = "0x142F694", Length = "0x38")]
		[Token(Token = "0x600010B")]
		 set { } //Length: 56
	}

	[Token(Token = "0x17000025")]
	public MobileTlsProvider Provider
	{
		[Address(RVA = "0x142E290", Offset = "0x142E290", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000E4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000030")]
	public virtual int ReadTimeout
	{
		[Address(RVA = "0x142F6CC", Offset = "0x142F6CC", Length = "0x20")]
		[Token(Token = "0x600010C")]
		 get { } //Length: 32
		[Address(RVA = "0x142F6EC", Offset = "0x142F6EC", Length = "0x20")]
		[Token(Token = "0x600010D")]
		 set { } //Length: 32
	}

	[Token(Token = "0x17000024")]
	public MonoTlsSettings Settings
	{
		[Address(RVA = "0x142E288", Offset = "0x142E288", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000E3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000023")]
	public override SslStream SslStream
	{
		[Address(RVA = "0x142E280", Offset = "0x142E280", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000E2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000026")]
	internal string TargetHost
	{
		[Address(RVA = "0x142E298", Offset = "0x142E298", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000E5")]
		internal get { } //Length: 8
		[Address(RVA = "0x142E2A0", Offset = "0x142E2A0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000E6")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000031")]
	public virtual int WriteTimeout
	{
		[Address(RVA = "0x142F70C", Offset = "0x142F70C", Length = "0x20")]
		[Token(Token = "0x600010E")]
		 get { } //Length: 32
		[Address(RVA = "0x142F72C", Offset = "0x142F72C", Length = "0x20")]
		[Token(Token = "0x600010F")]
		 set { } //Length: 32
	}

	[Address(RVA = "0x142F74C", Offset = "0x142F74C", Length = "0x4C")]
	[Token(Token = "0x6000110")]
	private static MobileAuthenticatedStream() { }

	[Address(RVA = "0x142A738", Offset = "0x142A738", Length = "0x124")]
	[Token(Token = "0x60000E1")]
	public MobileAuthenticatedStream(Stream innerStream, bool leaveInnerStreamOpen, SslStream owner, MonoTlsSettings settings, MobileTlsProvider provider) { }

	[Address(RVA = "0x142F798", Offset = "0x142F798", Length = "0x34")]
	[CompilerGenerated]
	[Token(Token = "0x6000111")]
	private void <InnerWrite>b__67_0() { }

	[Address(RVA = "0x142E57C", Offset = "0x142E57C", Length = "0x1D8")]
	[Token(Token = "0x60000ED")]
	public void AuthenticateAsClient(string targetHost, X509CertificateCollection clientCertificates, SslProtocols enabledSslProtocols, bool checkCertificateRevocation) { }

	[Address(RVA = "0x142E8A8", Offset = "0x142E8A8", Length = "0x11C")]
	[Token(Token = "0x60000EE")]
	public override Task AuthenticateAsClientAsync(string targetHost, X509CertificateCollection clientCertificates, SslProtocols enabledSslProtocols, bool checkCertificateRevocation) { }

	[Address(RVA = "0x142E2A8", Offset = "0x142E2A8", Length = "0xC0")]
	[Token(Token = "0x60000E7")]
	internal void CheckThrow(bool authSuccessCheck, bool shutdownCheck = false) { }

	[Token(Token = "0x60000F0")]
	protected abstract MobileTlsContext CreateContext(MonoSslAuthenticationOptions options) { }

	[Address(RVA = "0x142F118", Offset = "0x142F118", Length = "0x1D0")]
	[Token(Token = "0x6000100")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x142F358", Offset = "0x142F358", Length = "0x20")]
	[Token(Token = "0x6000101")]
	public virtual void Flush() { }

	[Address(RVA = "0x142F590", Offset = "0x142F590", Length = "0x44")]
	[Token(Token = "0x6000105")]
	public virtual bool get_CanRead() { }

	[Address(RVA = "0x142F654", Offset = "0x142F654", Length = "0x8")]
	[Token(Token = "0x6000108")]
	public virtual bool get_CanSeek() { }

	[Address(RVA = "0x142F5D4", Offset = "0x142F5D4", Length = "0x1C")]
	[Token(Token = "0x6000106")]
	public virtual bool get_CanTimeout() { }

	[Address(RVA = "0x142F5F0", Offset = "0x142F5F0", Length = "0x64")]
	[Token(Token = "0x6000107")]
	public virtual bool get_CanWrite() { }

	[Address(RVA = "0x142F454", Offset = "0x142F454", Length = "0x104")]
	[Token(Token = "0x6000103")]
	public override X509Certificate get_InternalLocalCertificate() { }

	[Address(RVA = "0x142F02C", Offset = "0x142F02C", Length = "0xEC")]
	[Token(Token = "0x60000FF")]
	public virtual bool get_IsAuthenticated() { }

	[Address(RVA = "0x142F65C", Offset = "0x142F65C", Length = "0x1C")]
	[Token(Token = "0x6000109")]
	public virtual long get_Length() { }

	[Address(RVA = "0x142F378", Offset = "0x142F378", Length = "0xDC")]
	[Token(Token = "0x6000102")]
	public override X509Certificate get_LocalCertificate() { }

	[Address(RVA = "0x142F678", Offset = "0x142F678", Length = "0x1C")]
	[Token(Token = "0x600010A")]
	public virtual long get_Position() { }

	[Address(RVA = "0x142E290", Offset = "0x142E290", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000E4")]
	public MobileTlsProvider get_Provider() { }

	[Address(RVA = "0x142F6CC", Offset = "0x142F6CC", Length = "0x20")]
	[Token(Token = "0x600010C")]
	public virtual int get_ReadTimeout() { }

	[Address(RVA = "0x142E288", Offset = "0x142E288", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000E3")]
	public MonoTlsSettings get_Settings() { }

	[Address(RVA = "0x142E280", Offset = "0x142E280", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000E2")]
	public override SslStream get_SslStream() { }

	[Address(RVA = "0x142E298", Offset = "0x142E298", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000E5")]
	internal string get_TargetHost() { }

	[Address(RVA = "0x142F70C", Offset = "0x142F70C", Length = "0x20")]
	[Token(Token = "0x600010E")]
	public virtual int get_WriteTimeout() { }

	[Address(RVA = "0x142E4E4", Offset = "0x142E4E4", Length = "0x4C")]
	[Token(Token = "0x60000EA")]
	internal static Exception GetInternalError() { }

	[Address(RVA = "0x142E530", Offset = "0x142E530", Length = "0x4C")]
	[Token(Token = "0x60000EB")]
	internal static Exception GetInvalidNestedCallException() { }

	[Address(RVA = "0x142E368", Offset = "0x142E368", Length = "0x17C")]
	[Token(Token = "0x60000E9")]
	internal static Exception GetIOException(Exception e, string message) { }

	[Address(RVA = "0x142C170", Offset = "0x142C170", Length = "0x194")]
	[Token(Token = "0x60000E8")]
	internal static Exception GetSSPIException(Exception e) { }

	[Address(RVA = "0x142C8DC", Offset = "0x142C8DC", Length = "0x114")]
	[AsyncStateMachine(typeof(<InnerRead>d__66))]
	[Token(Token = "0x60000FA")]
	internal Task<Int32> InnerRead(bool sync, int requestedSize, CancellationToken cancellationToken) { }

	[Address(RVA = "0x142C304", Offset = "0x142C304", Length = "0xDC")]
	[AsyncStateMachine(typeof(<InnerWrite>d__67))]
	[Token(Token = "0x60000FB")]
	internal Task InnerWrite(bool sync, CancellationToken cancellationToken) { }

	[Address(RVA = "0x142EDBC", Offset = "0x142EDBC", Length = "0x178")]
	[Token(Token = "0x60000F7")]
	private ValueTuple<Int32, Boolean> InternalRead(AsyncProtocolRequest asyncRequest, BufferOffsetSize internalBuffer, Byte[] buffer, int offset, int size) { }

	[Address(RVA = "0x1428E08", Offset = "0x1428E08", Length = "0x100")]
	[Token(Token = "0x60000F6")]
	internal int InternalRead(Byte[] buffer, int offset, int size, out bool outWantMore) { }

	[Address(RVA = "0x142EF34", Offset = "0x142EF34", Length = "0xF8")]
	[Token(Token = "0x60000F9")]
	private bool InternalWrite(AsyncProtocolRequest asyncRequest, BufferOffsetSize2 internalBuffer, Byte[] buffer, int offset, int size) { }

	[Address(RVA = "0x1428940", Offset = "0x1428940", Length = "0x1C4")]
	[Token(Token = "0x60000F8")]
	internal bool InternalWrite(Byte[] buffer, int offset, int size) { }

	[Address(RVA = "0x142E7B8", Offset = "0x142E7B8", Length = "0xF0")]
	[AsyncStateMachine(typeof(<ProcessAuthentication>d__48))]
	[Token(Token = "0x60000EF")]
	private Task ProcessAuthentication(bool runSynchronously, MonoSslAuthenticationOptions options, CancellationToken cancellationToken) { }

	[Address(RVA = "0x142CA88", Offset = "0x142CA88", Length = "0x398")]
	[Token(Token = "0x60000FC")]
	internal AsyncOperationStatus ProcessHandshake(AsyncOperationStatus status, bool renegotiate) { }

	[Address(RVA = "0x142CF9C", Offset = "0x142CF9C", Length = "0x150")]
	[Token(Token = "0x60000FD")]
	internal ValueTuple<Int32, Boolean> ProcessRead(BufferOffsetSize userBuffer) { }

	[Address(RVA = "0x142D168", Offset = "0x142D168", Length = "0x150")]
	[Token(Token = "0x60000FE")]
	internal ValueTuple<Int32, Boolean> ProcessWrite(BufferOffsetSize userBuffer) { }

	[Address(RVA = "0x142E9C4", Offset = "0x142E9C4", Length = "0xF4")]
	[Token(Token = "0x60000F1")]
	public virtual int Read(Byte[] buffer, int offset, int count) { }

	[Address(RVA = "0x142EC94", Offset = "0x142EC94", Length = "0x94")]
	[Token(Token = "0x60000F3")]
	public virtual Task<Int32> ReadAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	[Address(RVA = "0x142F558", Offset = "0x142F558", Length = "0x38")]
	[Token(Token = "0x6000104")]
	public virtual long Seek(long offset, SeekOrigin origin) { }

	[Address(RVA = "0x142F694", Offset = "0x142F694", Length = "0x38")]
	[Token(Token = "0x600010B")]
	public virtual void set_Position(long value) { }

	[Address(RVA = "0x142F6EC", Offset = "0x142F6EC", Length = "0x20")]
	[Token(Token = "0x600010D")]
	public virtual void set_ReadTimeout(int value) { }

	[Address(RVA = "0x142E2A0", Offset = "0x142E2A0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000E6")]
	private void set_TargetHost(string value) { }

	[Address(RVA = "0x142F72C", Offset = "0x142F72C", Length = "0x20")]
	[Token(Token = "0x600010F")]
	public virtual void set_WriteTimeout(int value) { }

	[Address(RVA = "0x142B994", Offset = "0x142B994", Length = "0x40")]
	[Token(Token = "0x60000EC")]
	internal ExceptionDispatchInfo SetException(Exception e) { }

	[Address(RVA = "0x142EAB8", Offset = "0x142EAB8", Length = "0x110")]
	[AsyncStateMachine(typeof(<StartOperation>d__57))]
	[Token(Token = "0x60000F5")]
	private Task<Int32> StartOperation(OperationType type, AsyncProtocolRequest asyncRequest, CancellationToken cancellationToken) { }

	[Address(RVA = "0x142EBC8", Offset = "0x142EBC8", Length = "0xCC")]
	[Token(Token = "0x60000F2")]
	public virtual void Write(Byte[] buffer, int offset, int count) { }

	[Address(RVA = "0x142ED28", Offset = "0x142ED28", Length = "0x94")]
	[Token(Token = "0x60000F4")]
	public virtual Task WriteAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

}

