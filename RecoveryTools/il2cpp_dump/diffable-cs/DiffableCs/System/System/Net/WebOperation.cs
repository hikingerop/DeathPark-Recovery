namespace System.Net;

[Token(Token = "0x2000275")]
internal class WebOperation
{
	[CompilerGenerated]
	[Token(Token = "0x2000276")]
	private struct <Run>d__58 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A75")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000A76")]
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000A77")]
		public WebOperation <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000A78")]
		private WebRequestStream <requestStream>5__2; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000A79")]
		private WebResponseStream <stream>5__3; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000A7A")]
		private ConfiguredTaskAwaiter<WebRequestStream> <>u__1; //Field offset: 0x40
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000A7B")]
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x50

		[Address(RVA = "0x178EE7C", Offset = "0x178EE7C", Length = "0x5BC")]
		[Token(Token = "0x600105F")]
		private override void MoveNext() { }

		[Address(RVA = "0x178F508", Offset = "0x178F508", Length = "0xC")]
		[DebuggerHidden]
		[Token(Token = "0x6001060")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A64")]
	private readonly HttpWebRequest <Request>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000A65")]
	private WebConnection <Connection>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000A66")]
	private ServicePoint <ServicePoint>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000A67")]
	private readonly BufferOffsetSize <WriteBuffer>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000A68")]
	private readonly bool <IsNtlmChallenge>k__BackingField; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000A69")]
	private CancellationTokenSource cts; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000A6A")]
	private WebCompletionSource<WebRequestStream> requestTask; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000A6B")]
	private WebCompletionSource<WebRequestStream> requestWrittenTask; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000A6C")]
	private WebCompletionSource<WebResponseStream> responseTask; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000A6D")]
	private WebCompletionSource<ValueTuple`2<Boolean, WebOperation>> finishedTask; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000A6E")]
	private WebRequestStream writeStream; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000A6F")]
	private WebResponseStream responseStream; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000A70")]
	private ExceptionDispatchInfo disposedInfo; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000A71")]
	private ExceptionDispatchInfo closedInfo; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000A72")]
	private WebOperation priorityRequest; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000A73")]
	private int requestSent; //Field offset: 0x88
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x4000A74")]
	private int finished; //Field offset: 0x8C

	[Token(Token = "0x170003A3")]
	public bool Aborted
	{
		[Address(RVA = "0x1787408", Offset = "0x1787408", Length = "0x50")]
		[Token(Token = "0x6001048")]
		 get { } //Length: 80
	}

	[Token(Token = "0x170003A4")]
	public bool Closed
	{
		[Address(RVA = "0x178E7A0", Offset = "0x178E7A0", Length = "0x2C")]
		[Token(Token = "0x6001049")]
		 get { } //Length: 44
	}

	[Token(Token = "0x1700039F")]
	public private WebConnection Connection
	{
		[Address(RVA = "0x178E5D8", Offset = "0x178E5D8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001041")]
		 get { } //Length: 8
		[Address(RVA = "0x178E5E0", Offset = "0x178E5E0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001042")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170003A6")]
	internal WebCompletionSource<ValueTuple`2<Boolean, WebOperation>> Finished
	{
		[Address(RVA = "0x178EDD4", Offset = "0x178EDD4", Length = "0x8")]
		[Token(Token = "0x600105A")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170003A2")]
	public bool IsNtlmChallenge
	{
		[Address(RVA = "0x178E600", Offset = "0x178E600", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001046")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700039E")]
	public HttpWebRequest Request
	{
		[Address(RVA = "0x178E5D0", Offset = "0x178E5D0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001040")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003A0")]
	public private ServicePoint ServicePoint
	{
		[Address(RVA = "0x178E5E8", Offset = "0x178E5E8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001043")]
		 get { } //Length: 8
		[Address(RVA = "0x178E5F0", Offset = "0x178E5F0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001044")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170003A1")]
	public BufferOffsetSize WriteBuffer
	{
		[Address(RVA = "0x178E5F8", Offset = "0x178E5F8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001045")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003A5")]
	public WebRequestStream WriteStream
	{
		[Address(RVA = "0x17800C4", Offset = "0x17800C4", Length = "0x18")]
		[Token(Token = "0x6001058")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x178E608", Offset = "0x178E608", Length = "0x198")]
	[Token(Token = "0x6001047")]
	public WebOperation(HttpWebRequest request, BufferOffsetSize writeBuffer, bool isNtlmChallenge, CancellationToken cancellationToken) { }

	[Address(RVA = "0x178EE5C", Offset = "0x178EE5C", Length = "0x20")]
	[CompilerGenerated]
	[Token(Token = "0x600105E")]
	private void <RegisterRequest>b__48_0() { }

	[Address(RVA = "0x178E7CC", Offset = "0x178E7CC", Length = "0x40")]
	[Token(Token = "0x600104A")]
	public void Abort() { }

	[Address(RVA = "0x178EB14", Offset = "0x178EB14", Length = "0x88")]
	[Token(Token = "0x600104F")]
	internal ExceptionDispatchInfo CheckDisposed(CancellationToken cancellationToken) { }

	[Address(RVA = "0x178EB9C", Offset = "0x178EB9C", Length = "0x58")]
	[Token(Token = "0x6001054")]
	private ExceptionDispatchInfo CheckThrowDisposed(bool throwIt, ref ExceptionDispatchInfo field) { }

	[Address(RVA = "0x178E9C4", Offset = "0x178E9C4", Length = "0xAC")]
	[Token(Token = "0x600104B")]
	public void Close() { }

	[Address(RVA = "0x178EDDC", Offset = "0x178EDDC", Length = "0x80")]
	[Token(Token = "0x600105C")]
	internal void CompleteRequestWritten(WebRequestStream stream, Exception error = null) { }

	[Address(RVA = "0x178024C", Offset = "0x178024C", Length = "0x254")]
	[Token(Token = "0x600105D")]
	internal void Finish(bool ok, Exception error = null) { }

	[Address(RVA = "0x1787408", Offset = "0x1787408", Length = "0x50")]
	[Token(Token = "0x6001048")]
	public bool get_Aborted() { }

	[Address(RVA = "0x178E7A0", Offset = "0x178E7A0", Length = "0x2C")]
	[Token(Token = "0x6001049")]
	public bool get_Closed() { }

	[Address(RVA = "0x178E5D8", Offset = "0x178E5D8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001041")]
	public WebConnection get_Connection() { }

	[Address(RVA = "0x178EDD4", Offset = "0x178EDD4", Length = "0x8")]
	[Token(Token = "0x600105A")]
	internal WebCompletionSource<ValueTuple`2<Boolean, WebOperation>> get_Finished() { }

	[Address(RVA = "0x178E600", Offset = "0x178E600", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001046")]
	public bool get_IsNtlmChallenge() { }

	[Address(RVA = "0x178E5D0", Offset = "0x178E5D0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001040")]
	public HttpWebRequest get_Request() { }

	[Address(RVA = "0x178E5E8", Offset = "0x178E5E8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001043")]
	public ServicePoint get_ServicePoint() { }

	[Address(RVA = "0x178E5F8", Offset = "0x178E5F8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001045")]
	public BufferOffsetSize get_WriteBuffer() { }

	[Address(RVA = "0x17800C4", Offset = "0x17800C4", Length = "0x18")]
	[Token(Token = "0x6001058")]
	public WebRequestStream get_WriteStream() { }

	[Address(RVA = "0x17800DC", Offset = "0x17800DC", Length = "0x50")]
	[Token(Token = "0x6001057")]
	internal Task<WebRequestStream> GetRequestStreamInternal() { }

	[Address(RVA = "0x17801FC", Offset = "0x17801FC", Length = "0x50")]
	[Token(Token = "0x6001059")]
	public Task<WebResponseStream> GetResponseStream() { }

	[Address(RVA = "0x1789EDC", Offset = "0x1789EDC", Length = "0x26C")]
	[Token(Token = "0x6001055")]
	internal void RegisterRequest(ServicePoint servicePoint, WebConnection connection) { }

	[Address(RVA = "0x178A148", Offset = "0x178A148", Length = "0x90")]
	[AsyncStateMachine(typeof(<Run>d__58))]
	[Token(Token = "0x600105B")]
	internal void Run() { }

	[Address(RVA = "0x178E5E0", Offset = "0x178E5E0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001042")]
	private void set_Connection(WebConnection value) { }

	[Address(RVA = "0x178E5F0", Offset = "0x178E5F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001044")]
	private void set_ServicePoint(ServicePoint value) { }

	[Address(RVA = "0x178E8FC", Offset = "0x178E8FC", Length = "0xC8")]
	[Token(Token = "0x600104C")]
	private void SetCanceled() { }

	[Address(RVA = "0x178E80C", Offset = "0x178E80C", Length = "0xF0")]
	[Token(Token = "0x600104E")]
	private ValueTuple<ExceptionDispatchInfo, Boolean> SetDisposed(ref ExceptionDispatchInfo field) { }

	[Address(RVA = "0x178EA70", Offset = "0x178EA70", Length = "0xA4")]
	[Token(Token = "0x600104D")]
	private void SetError(Exception error) { }

	[Address(RVA = "0x178EC54", Offset = "0x178EC54", Length = "0x180")]
	[Token(Token = "0x6001056")]
	public void SetPriorityRequest(WebOperation operation) { }

	[Address(RVA = "0x178BBC4", Offset = "0x178BBC4", Length = "0x88")]
	[Token(Token = "0x6001053")]
	internal void ThrowIfClosedOrDisposed(CancellationToken cancellationToken) { }

	[Address(RVA = "0x178C410", Offset = "0x178C410", Length = "0x60")]
	[Token(Token = "0x6001052")]
	internal void ThrowIfClosedOrDisposed() { }

	[Address(RVA = "0x178EBF4", Offset = "0x178EBF4", Length = "0x60")]
	[Token(Token = "0x6001050")]
	internal void ThrowIfDisposed() { }

	[Address(RVA = "0x178AD24", Offset = "0x178AD24", Length = "0x80")]
	[Token(Token = "0x6001051")]
	internal void ThrowIfDisposed(CancellationToken cancellationToken) { }

}

