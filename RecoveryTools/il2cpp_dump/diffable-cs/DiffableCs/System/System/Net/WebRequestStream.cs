namespace System.Net;

[Token(Token = "0x2000279")]
internal class WebRequestStream : WebConnectionStream
{
	[CompilerGenerated]
	[Token(Token = "0x200027A")]
	private struct <FinishWriting>d__31 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A95")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000A96")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000A97")]
		public WebRequestStream <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000A98")]
		public CancellationToken cancellationToken; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000A99")]
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		[Address(RVA = "0x179118C", Offset = "0x179118C", Length = "0x35C")]
		[Token(Token = "0x600108E")]
		private override void MoveNext() { }

		[Address(RVA = "0x17914E8", Offset = "0x17914E8", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x600108F")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200027D")]
	private struct <Initialize>d__36 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000AAC")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AAD")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000AAE")]
		public WebRequestStream <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000AAF")]
		public CancellationToken cancellationToken; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000AB0")]
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000AB1")]
		private TaskAwaiter <>u__2; //Field offset: 0x40

		[Address(RVA = "0x17920F4", Offset = "0x17920F4", Length = "0x380")]
		[Token(Token = "0x6001094")]
		private override void MoveNext() { }

		[Address(RVA = "0x1792474", Offset = "0x1792474", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x6001095")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200027C")]
	private struct <ProcessWrite>d__34 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000AA4")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AA5")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000AA6")]
		public WebRequestStream <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000AA7")]
		public CancellationToken cancellationToken; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000AA8")]
		public int size; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000AA9")]
		public Byte[] buffer; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000AAA")]
		public int offset; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000AAB")]
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48

		[Address(RVA = "0x1791AF8", Offset = "0x1791AF8", Length = "0x594")]
		[Token(Token = "0x6001092")]
		private override void MoveNext() { }

		[Address(RVA = "0x179208C", Offset = "0x179208C", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x6001093")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200027E")]
	private struct <SetHeadersAsync>d__37 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000AB2")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AB3")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000AB4")]
		public WebRequestStream <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000AB5")]
		public CancellationToken cancellationToken; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000AB6")]
		public bool setInternalLength; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000AB7")]
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38

		[Address(RVA = "0x17924DC", Offset = "0x17924DC", Length = "0x720")]
		[Token(Token = "0x6001096")]
		private override void MoveNext() { }

		[Address(RVA = "0x1792BFC", Offset = "0x1792BFC", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x6001097")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200027B")]
	private struct <WriteAsyncInner>d__33 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A9A")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000A9B")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000A9C")]
		public WebRequestStream <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000A9D")]
		public Byte[] buffer; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000A9E")]
		public int offset; //Field offset: 0x30
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000A9F")]
		public int size; //Field offset: 0x34
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000AA0")]
		public CancellationToken cancellationToken; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000AA1")]
		public WebCompletionSource completion; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000AA2")]
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000AA3")]
		private TaskAwaiter <>u__2; //Field offset: 0x58

		[Address(RVA = "0x1791550", Offset = "0x1791550", Length = "0x540")]
		[Token(Token = "0x6001090")]
		private override void MoveNext() { }

		[Address(RVA = "0x1791A90", Offset = "0x1791A90", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x6001091")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000280")]
	private struct <WriteChunkTrailer_inner>d__39 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000ABF")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AC0")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000AC1")]
		public WebRequestStream <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000AC2")]
		public CancellationToken cancellationToken; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000AC3")]
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		[Address(RVA = "0x1793200", Offset = "0x1793200", Length = "0x29C")]
		[Token(Token = "0x600109A")]
		private override void MoveNext() { }

		[Address(RVA = "0x179349C", Offset = "0x179349C", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x600109B")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000281")]
	private struct <WriteChunkTrailer>d__40 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000AC4")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AC5")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000AC6")]
		public WebRequestStream <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000AC7")]
		private CancellationTokenSource <cts>5__2; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000AC8")]
		private Task <timeoutTask>5__3; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000AC9")]
		private ConfiguredTaskAwaiter<Task> <>u__1; //Field offset: 0x38
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000ACA")]
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x48

		[Address(RVA = "0x1793504", Offset = "0x1793504", Length = "0x798")]
		[Token(Token = "0x600109C")]
		private override void MoveNext() { }

		[Address(RVA = "0x1793C9C", Offset = "0x1793C9C", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x600109D")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200027F")]
	private struct <WriteRequestAsync>d__38 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000AB8")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AB9")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000ABA")]
		public WebRequestStream <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000ABB")]
		public CancellationToken cancellationToken; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000ABC")]
		private BufferOffsetSize <buffer>5__2; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000ABD")]
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x38
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000ABE")]
		private TaskAwaiter <>u__2; //Field offset: 0x48

		[Address(RVA = "0x1792C64", Offset = "0x1792C64", Length = "0x534")]
		[Token(Token = "0x6001098")]
		private override void MoveNext() { }

		[Address(RVA = "0x1793198", Offset = "0x1793198", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x6001099")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Token(Token = "0x4000A88")]
	private static Byte[] crlf; //Field offset: 0x0
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000A89")]
	private MemoryStream writeBuffer; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000A8A")]
	private bool requestWritten; //Field offset: 0x60
	[FieldOffset(Offset = "0x61")]
	[Token(Token = "0x4000A8B")]
	private bool allowBuffering; //Field offset: 0x61
	[FieldOffset(Offset = "0x62")]
	[Token(Token = "0x4000A8C")]
	private bool sendChunked; //Field offset: 0x62
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000A8D")]
	private WebCompletionSource pendingWrite; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000A8E")]
	private long totalWritten; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000A8F")]
	private Byte[] headers; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000A90")]
	private bool headersSent; //Field offset: 0x80
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x4000A91")]
	private int completeRequestWritten; //Field offset: 0x84
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000A92")]
	private int chunkTrailerWritten; //Field offset: 0x88
	[CompilerGenerated]
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000A93")]
	private readonly Stream <InnerStream>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000A94")]
	private readonly bool <KeepAlive>k__BackingField; //Field offset: 0x98

	[Token(Token = "0x170003B0")]
	public virtual bool CanRead
	{
		[Address(RVA = "0x1790520", Offset = "0x1790520", Length = "0x8")]
		[Token(Token = "0x600107A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003B1")]
	public virtual bool CanWrite
	{
		[Address(RVA = "0x1790528", Offset = "0x1790528", Length = "0x8")]
		[Token(Token = "0x600107B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003B2")]
	internal bool HasWriteBuffer
	{
		[Address(RVA = "0x1790530", Offset = "0x1790530", Length = "0x30")]
		[Token(Token = "0x600107C")]
		internal get { } //Length: 48
	}

	[Token(Token = "0x170003AE")]
	internal Stream InnerStream
	{
		[Address(RVA = "0x1790510", Offset = "0x1790510", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001078")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170003AF")]
	public bool KeepAlive
	{
		[Address(RVA = "0x1790518", Offset = "0x1790518", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001079")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003B3")]
	internal int WriteBufferLength
	{
		[Address(RVA = "0x1790560", Offset = "0x1790560", Length = "0x44")]
		[Token(Token = "0x600107D")]
		internal get { } //Length: 68
	}

	[Address(RVA = "0x17910F8", Offset = "0x17910F8", Length = "0x94")]
	[Token(Token = "0x600108D")]
	private static WebRequestStream() { }

	[Address(RVA = "0x178BC4C", Offset = "0x178BC4C", Length = "0x168")]
	[Token(Token = "0x6001077")]
	public WebRequestStream(WebConnection connection, WebOperation operation, Stream stream, WebConnectionTunnel tunnel) { }

	[Address(RVA = "0x1790B90", Offset = "0x1790B90", Length = "0x98")]
	[Token(Token = "0x6001083")]
	private void CheckWriteOverflow(long contentLength, long totalWritten, long size) { }

	[Address(RVA = "0x1790F80", Offset = "0x1790F80", Length = "0x178")]
	[Token(Token = "0x600108C")]
	protected virtual void Close_internal(ref bool disposed) { }

	[Address(RVA = "0x179067C", Offset = "0x179067C", Length = "0xCC")]
	[AsyncStateMachine(typeof(<FinishWriting>d__31))]
	[Token(Token = "0x600107F")]
	private Task FinishWriting(CancellationToken cancellationToken) { }

	[Address(RVA = "0x1790520", Offset = "0x1790520", Length = "0x8")]
	[Token(Token = "0x600107A")]
	public virtual bool get_CanRead() { }

	[Address(RVA = "0x1790528", Offset = "0x1790528", Length = "0x8")]
	[Token(Token = "0x600107B")]
	public virtual bool get_CanWrite() { }

	[Address(RVA = "0x1790530", Offset = "0x1790530", Length = "0x30")]
	[Token(Token = "0x600107C")]
	internal bool get_HasWriteBuffer() { }

	[Address(RVA = "0x1790510", Offset = "0x1790510", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001078")]
	internal Stream get_InnerStream() { }

	[Address(RVA = "0x1790518", Offset = "0x1790518", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001079")]
	public bool get_KeepAlive() { }

	[Address(RVA = "0x1790560", Offset = "0x1790560", Length = "0x44")]
	[Token(Token = "0x600107D")]
	internal int get_WriteBufferLength() { }

	[Address(RVA = "0x17905A4", Offset = "0x17905A4", Length = "0xD8")]
	[Token(Token = "0x600107E")]
	internal BufferOffsetSize GetWriteBuffer() { }

	[Address(RVA = "0x178F438", Offset = "0x178F438", Length = "0xD0")]
	[AsyncStateMachine(typeof(<Initialize>d__36))]
	[Token(Token = "0x6001084")]
	internal Task Initialize(CancellationToken cancellationToken) { }

	[Address(RVA = "0x1781048", Offset = "0x1781048", Length = "0x8")]
	[Token(Token = "0x6001089")]
	internal void KillBuffer() { }

	[Address(RVA = "0x1790A9C", Offset = "0x1790A9C", Length = "0xF4")]
	[AsyncStateMachine(typeof(<ProcessWrite>d__34))]
	[Token(Token = "0x6001082")]
	private Task ProcessWrite(Byte[] buffer, int offset, int size, CancellationToken cancellationToken) { }

	[Address(RVA = "0x1790E98", Offset = "0x1790E98", Length = "0xB0")]
	[Token(Token = "0x600108A")]
	public virtual Task<Int32> ReadAsync(Byte[] buffer, int offset, int size, CancellationToken cancellationToken) { }

	[Address(RVA = "0x1790C28", Offset = "0x1790C28", Length = "0xDC")]
	[AsyncStateMachine(typeof(<SetHeadersAsync>d__37))]
	[Token(Token = "0x6001085")]
	private Task SetHeadersAsync(bool setInternalLength, CancellationToken cancellationToken) { }

	[Address(RVA = "0x1790F48", Offset = "0x1790F48", Length = "0x38")]
	[Token(Token = "0x600108B")]
	protected virtual bool TryReadFromBufferedContent(Byte[] buffer, int offset, int count, out int result) { }

	[Address(RVA = "0x1790748", Offset = "0x1790748", Length = "0x25C")]
	[Token(Token = "0x6001080")]
	public virtual Task WriteAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	[Address(RVA = "0x17909A4", Offset = "0x17909A4", Length = "0xF8")]
	[AsyncStateMachine(typeof(<WriteAsyncInner>d__33))]
	[Token(Token = "0x6001081")]
	private Task WriteAsyncInner(Byte[] buffer, int offset, int size, WebCompletionSource completion, CancellationToken cancellationToken) { }

	[Address(RVA = "0x1790DD0", Offset = "0x1790DD0", Length = "0xC8")]
	[AsyncStateMachine(typeof(<WriteChunkTrailer>d__40))]
	[Token(Token = "0x6001088")]
	private Task WriteChunkTrailer() { }

	[Address(RVA = "0x1790D04", Offset = "0x1790D04", Length = "0xCC")]
	[AsyncStateMachine(typeof(<WriteChunkTrailer_inner>d__39))]
	[Token(Token = "0x6001087")]
	private Task WriteChunkTrailer_inner(CancellationToken cancellationToken) { }

	[Address(RVA = "0x178012C", Offset = "0x178012C", Length = "0xD0")]
	[AsyncStateMachine(typeof(<WriteRequestAsync>d__38))]
	[Token(Token = "0x6001086")]
	internal Task WriteRequestAsync(CancellationToken cancellationToken) { }

}

