namespace System.Net;

[Token(Token = "0x2000277")]
internal abstract class WebReadStream : Stream
{
	[CompilerGenerated]
	[Token(Token = "0x2000278")]
	private struct <ReadAsync>d__28 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A7F")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000A80")]
		public AsyncTaskMethodBuilder<Int32> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000A81")]
		public WebReadStream <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000A82")]
		public CancellationToken cancellationToken; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000A83")]
		public Byte[] buffer; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000A84")]
		public int offset; //Field offset: 0x38
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000A85")]
		public int size; //Field offset: 0x3C
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000A86")]
		private ConfiguredTaskAwaiter<Int32> <>u__1; //Field offset: 0x40
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000A87")]
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x50

		[Address(RVA = "0x178FEE8", Offset = "0x178FEE8", Length = "0x5AC")]
		[Token(Token = "0x6001075")]
		private override void MoveNext() { }

		[Address(RVA = "0x1790494", Offset = "0x1790494", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x6001076")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000A7C")]
	private readonly WebOperation <Operation>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000A7D")]
	private readonly Stream <InnerStream>k__BackingField; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000A7E")]
	private bool disposed; //Field offset: 0x38

	[Token(Token = "0x170003AC")]
	public virtual bool CanRead
	{
		[Address(RVA = "0x178F5D4", Offset = "0x178F5D4", Length = "0x8")]
		[Token(Token = "0x6001068")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003AB")]
	public virtual bool CanSeek
	{
		[Address(RVA = "0x178F5CC", Offset = "0x178F5CC", Length = "0x8")]
		[Token(Token = "0x6001067")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003AD")]
	public virtual bool CanWrite
	{
		[Address(RVA = "0x178F5DC", Offset = "0x178F5DC", Length = "0x8")]
		[Token(Token = "0x6001069")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003A8")]
	protected Stream InnerStream
	{
		[Address(RVA = "0x178F51C", Offset = "0x178F51C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001062")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003A9")]
	public virtual long Length
	{
		[Address(RVA = "0x178F524", Offset = "0x178F524", Length = "0x38")]
		[Token(Token = "0x6001064")]
		 get { } //Length: 56
	}

	[Token(Token = "0x170003A7")]
	public WebOperation Operation
	{
		[Address(RVA = "0x178F514", Offset = "0x178F514", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001061")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003AA")]
	public virtual long Position
	{
		[Address(RVA = "0x178F55C", Offset = "0x178F55C", Length = "0x38")]
		[Token(Token = "0x6001065")]
		 get { } //Length: 56
		[Address(RVA = "0x178F594", Offset = "0x178F594", Length = "0x38")]
		[Token(Token = "0x6001066")]
		 set { } //Length: 56
	}

	[Address(RVA = "0x1782F9C", Offset = "0x1782F9C", Length = "0x70")]
	[Token(Token = "0x6001063")]
	public WebReadStream(WebOperation operation, Stream innerStream) { }

	[Address(RVA = "0x178FA78", Offset = "0x178FA78", Length = "0x1C0")]
	[Token(Token = "0x600106F")]
	public virtual IAsyncResult BeginRead(Byte[] buffer, int offset, int size, AsyncCallback cb, object state) { }

	[Address(RVA = "0x178FE9C", Offset = "0x178FE9C", Length = "0x4C")]
	[Token(Token = "0x6001074")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x178FC38", Offset = "0x178FC38", Length = "0x14C")]
	[Token(Token = "0x6001070")]
	public virtual int EndRead(IAsyncResult r) { }

	[Address(RVA = "0x1783258", Offset = "0x1783258", Length = "0x104")]
	[Token(Token = "0x6001073")]
	internal override Task FinishReading(CancellationToken cancellationToken) { }

	[Address(RVA = "0x178F654", Offset = "0x178F654", Length = "0x38")]
	[Token(Token = "0x600106C")]
	public virtual void Flush() { }

	[Address(RVA = "0x178F5D4", Offset = "0x178F5D4", Length = "0x8")]
	[Token(Token = "0x6001068")]
	public virtual bool get_CanRead() { }

	[Address(RVA = "0x178F5CC", Offset = "0x178F5CC", Length = "0x8")]
	[Token(Token = "0x6001067")]
	public virtual bool get_CanSeek() { }

	[Address(RVA = "0x178F5DC", Offset = "0x178F5DC", Length = "0x8")]
	[Token(Token = "0x6001069")]
	public virtual bool get_CanWrite() { }

	[Address(RVA = "0x178F51C", Offset = "0x178F51C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001062")]
	protected Stream get_InnerStream() { }

	[Address(RVA = "0x178F524", Offset = "0x178F524", Length = "0x38")]
	[Token(Token = "0x6001064")]
	public virtual long get_Length() { }

	[Address(RVA = "0x178F514", Offset = "0x178F514", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001061")]
	public WebOperation get_Operation() { }

	[Address(RVA = "0x178F55C", Offset = "0x178F55C", Length = "0x38")]
	[Token(Token = "0x6001065")]
	public virtual long get_Position() { }

	[Address(RVA = "0x178F68C", Offset = "0x178F68C", Length = "0x168")]
	[Token(Token = "0x600106D")]
	protected Exception GetException(Exception e) { }

	[Token(Token = "0x6001072")]
	protected abstract Task<Int32> ProcessReadAsync(Byte[] buffer, int offset, int size, CancellationToken cancellationToken) { }

	[Address(RVA = "0x178F7F4", Offset = "0x178F7F4", Length = "0x284")]
	[Token(Token = "0x600106E")]
	public virtual int Read(Byte[] buffer, int offset, int size) { }

	[Address(RVA = "0x178FD84", Offset = "0x178FD84", Length = "0x118")]
	[AsyncStateMachine(typeof(<ReadAsync>d__28))]
	[Token(Token = "0x6001071")]
	public virtual Task<Int32> ReadAsync(Byte[] buffer, int offset, int size, CancellationToken cancellationToken) { }

	[Address(RVA = "0x178F5E4", Offset = "0x178F5E4", Length = "0x38")]
	[Token(Token = "0x600106A")]
	public virtual long Seek(long offset, SeekOrigin origin) { }

	[Address(RVA = "0x178F594", Offset = "0x178F594", Length = "0x38")]
	[Token(Token = "0x6001066")]
	public virtual void set_Position(long value) { }

	[Address(RVA = "0x178F61C", Offset = "0x178F61C", Length = "0x38")]
	[Token(Token = "0x600106B")]
	public virtual void Write(Byte[] buffer, int offset, int count) { }

}

