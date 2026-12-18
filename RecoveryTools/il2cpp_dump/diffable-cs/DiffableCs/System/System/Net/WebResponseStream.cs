namespace System.Net;

[Token(Token = "0x2000282")]
internal class WebResponseStream : WebConnectionStream
{
	[CompilerGenerated]
	[Token(Token = "0x2000284")]
	private sealed class <>c__DisplayClass41_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000AE5")]
		public WebResponseStream <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000AE6")]
		public Byte[] buffer; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000AE7")]
		public int offset; //Field offset: 0x20
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000AE8")]
		public int size; //Field offset: 0x24

		[Address(RVA = "0x16BE4F4", Offset = "0x16BE4F4", Length = "0x8")]
		[Token(Token = "0x60010BC")]
		public <>c__DisplayClass41_0() { }

		[Address(RVA = "0x16C0390", Offset = "0x16C0390", Length = "0x3C")]
		[Token(Token = "0x60010BD")]
		internal Task<Int32> <ProcessRead>b__0(CancellationToken ct) { }

		[Address(RVA = "0x16C03CC", Offset = "0x16C03CC", Length = "0x40")]
		[Token(Token = "0x60010BE")]
		internal void <ProcessRead>b__1() { }

		[Address(RVA = "0x16C040C", Offset = "0x16C040C", Length = "0x24")]
		[Token(Token = "0x60010BF")]
		internal bool <ProcessRead>b__2() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000287")]
	private struct <InitReadAsync>d__52 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000AFB")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AFC")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000AFD")]
		public WebResponseStream <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000AFE")]
		public CancellationToken cancellationToken; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000AFF")]
		private BufferOffsetSize <buffer>5__2; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000B00")]
		private ReadState <state>5__3; //Field offset: 0x38
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000B01")]
		private int <position>5__4; //Field offset: 0x3C
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000B02")]
		private ConfiguredTaskAwaiter<Int32> <>u__1; //Field offset: 0x40

		[Address(RVA = "0x16C15B0", Offset = "0x16C15B0", Length = "0x748")]
		[Token(Token = "0x60010C4")]
		private override void MoveNext() { }

		[Address(RVA = "0x16C1CF8", Offset = "0x16C1CF8", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x60010C5")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000286")]
	private struct <ReadAllAsync>d__48 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000AF1")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AF2")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000AF3")]
		public WebResponseStream <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000AF4")]
		public CancellationToken cancellationToken; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000AF5")]
		public bool resending; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000AF6")]
		private WebCompletionSource <completion>5__2; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000AF7")]
		private CancellationTokenSource <timeoutCts>5__3; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000AF8")]
		private Task <timeoutTask>5__4; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000AF9")]
		private ConfiguredTaskAwaiter<Task> <>u__1; //Field offset: 0x50
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000AFA")]
		private ConfiguredTaskAwaiter<Byte[]> <>u__2; //Field offset: 0x60

		[Address(RVA = "0x16C0A90", Offset = "0x16C0A90", Length = "0xAB8")]
		[Token(Token = "0x60010C2")]
		private override void MoveNext() { }

		[Address(RVA = "0x16C1548", Offset = "0x16C1548", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x60010C3")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000285")]
	private struct <ReadAllAsyncInner>d__47 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000AE9")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AEA")]
		public AsyncTaskMethodBuilder<Byte[]> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000AEB")]
		public CancellationToken cancellationToken; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000AEC")]
		public WebResponseStream <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000AED")]
		private long <maximumSize>5__2; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000AEE")]
		private MemoryStream <ms>5__3; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000AEF")]
		private Byte[] <buffer>5__4; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000AF0")]
		private ConfiguredTaskAwaiter<Int32> <>u__1; //Field offset: 0x48

		[Address(RVA = "0x16C0430", Offset = "0x16C0430", Length = "0x5E4")]
		[Token(Token = "0x60010C0")]
		private override void MoveNext() { }

		[Address(RVA = "0x16C0A14", Offset = "0x16C0A14", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x60010C1")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000283")]
	private struct <ReadAsync>d__40 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000AD9")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000ADA")]
		public AsyncTaskMethodBuilder<Int32> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000ADB")]
		public CancellationToken cancellationToken; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000ADC")]
		public Byte[] buffer; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000ADD")]
		public int offset; //Field offset: 0x30
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000ADE")]
		public int count; //Field offset: 0x34
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000ADF")]
		public WebResponseStream <>4__this; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000AE0")]
		private WebCompletionSource <completion>5__2; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000AE1")]
		private int <nbytes>5__3; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000AE2")]
		private Exception <throwMe>5__4; //Field offset: 0x50
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000AE3")]
		private ConfiguredTaskAwaiter<Object> <>u__1; //Field offset: 0x58
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000AE4")]
		private ConfiguredTaskAwaiter<Int32> <>u__2; //Field offset: 0x68

		[Address(RVA = "0x16BF964", Offset = "0x16BF964", Length = "0x9B0")]
		[Token(Token = "0x60010BA")]
		private override void MoveNext() { }

		[Address(RVA = "0x16C0314", Offset = "0x16C0314", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x60010BB")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000ACB")]
	private WebReadStream innerStream; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000ACC")]
	private bool nextReadCalled; //Field offset: 0x60
	[FieldOffset(Offset = "0x61")]
	[Token(Token = "0x4000ACD")]
	private bool bufferedEntireContent; //Field offset: 0x61
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000ACE")]
	private WebCompletionSource pendingRead; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000ACF")]
	private object locker; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000AD0")]
	private int nestedRead; //Field offset: 0x78
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x4000AD1")]
	private bool read_eof; //Field offset: 0x7C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000AD2")]
	private readonly WebRequestStream <RequestStream>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000AD3")]
	private WebHeaderCollection <Headers>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000AD4")]
	private HttpStatusCode <StatusCode>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000AD5")]
	private string <StatusDescription>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000AD6")]
	private Version <Version>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000AD7")]
	private bool <KeepAlive>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[FieldOffset(Offset = "0xA9")]
	[Token(Token = "0x4000AD8")]
	private bool <ChunkedRead>k__BackingField; //Field offset: 0xA9

	[Token(Token = "0x170003BA")]
	public virtual bool CanRead
	{
		[Address(RVA = "0x16BE128", Offset = "0x16BE128", Length = "0x8")]
		[Token(Token = "0x60010AA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003BB")]
	public virtual bool CanWrite
	{
		[Address(RVA = "0x16BE130", Offset = "0x16BE130", Length = "0x8")]
		[Token(Token = "0x60010AB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003BC")]
	private bool ChunkedRead
	{
		[Address(RVA = "0x16BE138", Offset = "0x16BE138", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60010AC")]
		private get { } //Length: 8
		[Address(RVA = "0x16BE140", Offset = "0x16BE140", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60010AD")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170003BD")]
	private bool ExpectContent
	{
		[Address(RVA = "0x16BE5C8", Offset = "0x16BE5C8", Length = "0x8C")]
		[Token(Token = "0x60010B1")]
		private get { } //Length: 140
	}

	[Token(Token = "0x170003B5")]
	public private WebHeaderCollection Headers
	{
		[Address(RVA = "0x16BE058", Offset = "0x16BE058", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600109F")]
		 get { } //Length: 8
		[Address(RVA = "0x16BE060", Offset = "0x16BE060", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60010A0")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170003B9")]
	public private bool KeepAlive
	{
		[Address(RVA = "0x16BE098", Offset = "0x16BE098", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60010A7")]
		 get { } //Length: 8
		[Address(RVA = "0x16BE0A0", Offset = "0x16BE0A0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60010A8")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170003B4")]
	public WebRequestStream RequestStream
	{
		[Address(RVA = "0x16BE050", Offset = "0x16BE050", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600109E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003B6")]
	public private HttpStatusCode StatusCode
	{
		[Address(RVA = "0x16BE068", Offset = "0x16BE068", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60010A1")]
		 get { } //Length: 8
		[Address(RVA = "0x16BE070", Offset = "0x16BE070", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60010A2")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170003B7")]
	public private string StatusDescription
	{
		[Address(RVA = "0x16BE078", Offset = "0x16BE078", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60010A3")]
		 get { } //Length: 8
		[Address(RVA = "0x16BE080", Offset = "0x16BE080", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60010A4")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170003B8")]
	public private Version Version
	{
		[Address(RVA = "0x16BE088", Offset = "0x16BE088", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60010A5")]
		 get { } //Length: 8
		[Address(RVA = "0x16BE090", Offset = "0x16BE090", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60010A6")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x16BE0A8", Offset = "0x16BE0A8", Length = "0x80")]
	[Token(Token = "0x60010A9")]
	public WebResponseStream(WebRequestStream request) { }

	[Address(RVA = "0x16BEDE0", Offset = "0x16BEDE0", Length = "0x88")]
	[Token(Token = "0x60010B6")]
	protected virtual void Close_internal(ref bool disposed) { }

	[Address(RVA = "0x16BE128", Offset = "0x16BE128", Length = "0x8")]
	[Token(Token = "0x60010AA")]
	public virtual bool get_CanRead() { }

	[Address(RVA = "0x16BE130", Offset = "0x16BE130", Length = "0x8")]
	[Token(Token = "0x60010AB")]
	public virtual bool get_CanWrite() { }

	[Address(RVA = "0x16BE138", Offset = "0x16BE138", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60010AC")]
	private bool get_ChunkedRead() { }

	[Address(RVA = "0x16BE5C8", Offset = "0x16BE5C8", Length = "0x8C")]
	[Token(Token = "0x60010B1")]
	private bool get_ExpectContent() { }

	[Address(RVA = "0x16BE058", Offset = "0x16BE058", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600109F")]
	public WebHeaderCollection get_Headers() { }

	[Address(RVA = "0x16BE098", Offset = "0x16BE098", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60010A7")]
	public bool get_KeepAlive() { }

	[Address(RVA = "0x16BE050", Offset = "0x16BE050", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600109E")]
	public WebRequestStream get_RequestStream() { }

	[Address(RVA = "0x16BE068", Offset = "0x16BE068", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60010A1")]
	public HttpStatusCode get_StatusCode() { }

	[Address(RVA = "0x16BE078", Offset = "0x16BE078", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60010A3")]
	public string get_StatusDescription() { }

	[Address(RVA = "0x16BE088", Offset = "0x16BE088", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60010A5")]
	public Version get_Version() { }

	[Address(RVA = "0x16BEE68", Offset = "0x16BEE68", Length = "0x294")]
	[Token(Token = "0x60010B7")]
	private WebException GetReadException(WebExceptionStatus status, Exception error, string where) { }

	[Address(RVA = "0x16BF1CC", Offset = "0x16BF1CC", Length = "0x798")]
	[Token(Token = "0x60010B9")]
	private bool GetResponse(BufferOffsetSize buffer, ref int pos, ref ReadState state) { }

	[Address(RVA = "0x16BE654", Offset = "0x16BE654", Length = "0x514")]
	[Token(Token = "0x60010B2")]
	private void Initialize(BufferOffsetSize buffer) { }

	[Address(RVA = "0x16BF0FC", Offset = "0x16BF0FC", Length = "0xD0")]
	[AsyncStateMachine(typeof(<InitReadAsync>d__52))]
	[Token(Token = "0x60010B8")]
	internal Task InitReadAsync(CancellationToken cancellationToken) { }

	[Address(RVA = "0x16BE268", Offset = "0x16BE268", Length = "0x28C")]
	[Token(Token = "0x60010AF")]
	private Task<Int32> ProcessRead(Byte[] buffer, int offset, int size, CancellationToken cancellationToken) { }

	[Address(RVA = "0x16BEC64", Offset = "0x16BEC64", Length = "0xE0")]
	[AsyncStateMachine(typeof(<ReadAllAsync>d__48))]
	[Token(Token = "0x60010B4")]
	internal Task ReadAllAsync(bool resending, CancellationToken cancellationToken) { }

	[Address(RVA = "0x16BEB68", Offset = "0x16BEB68", Length = "0xFC")]
	[AsyncStateMachine(typeof(<ReadAllAsyncInner>d__47))]
	[Token(Token = "0x60010B3")]
	private Task<Byte[]> ReadAllAsyncInner(CancellationToken cancellationToken) { }

	[Address(RVA = "0x16BE148", Offset = "0x16BE148", Length = "0x120")]
	[AsyncStateMachine(typeof(<ReadAsync>d__40))]
	[Token(Token = "0x60010AE")]
	public virtual Task<Int32> ReadAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	[Address(RVA = "0x16BE140", Offset = "0x16BE140", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60010AD")]
	private void set_ChunkedRead(bool value) { }

	[Address(RVA = "0x16BE060", Offset = "0x16BE060", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60010A0")]
	private void set_Headers(WebHeaderCollection value) { }

	[Address(RVA = "0x16BE0A0", Offset = "0x16BE0A0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60010A8")]
	private void set_KeepAlive(bool value) { }

	[Address(RVA = "0x16BE070", Offset = "0x16BE070", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60010A2")]
	private void set_StatusCode(HttpStatusCode value) { }

	[Address(RVA = "0x16BE080", Offset = "0x16BE080", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60010A4")]
	private void set_StatusDescription(string value) { }

	[Address(RVA = "0x16BE090", Offset = "0x16BE090", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60010A6")]
	private void set_Version(Version value) { }

	[Address(RVA = "0x16BE4FC", Offset = "0x16BE4FC", Length = "0xCC")]
	[Token(Token = "0x60010B0")]
	protected virtual bool TryReadFromBufferedContent(Byte[] buffer, int offset, int count, out int result) { }

	[Address(RVA = "0x16BED44", Offset = "0x16BED44", Length = "0x9C")]
	[Token(Token = "0x60010B5")]
	public virtual Task WriteAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

}

