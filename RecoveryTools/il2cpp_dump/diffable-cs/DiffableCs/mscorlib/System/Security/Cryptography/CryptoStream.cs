namespace System.Security.Cryptography;

[Token(Token = "0x20002BA")]
public class CryptoStream : Stream, IDisposable
{
	[CompilerGenerated]
	[Token(Token = "0x20002BF")]
	private sealed class <>c
	{
		[Token(Token = "0x4000C05")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000C06")]
		public static Func<SemaphoreSlim> <>9__54_0; //Field offset: 0x8

		[Address(RVA = "0x116D21C", Offset = "0x116D21C", Length = "0x5C")]
		[Token(Token = "0x600178D")]
		private static <>c() { }

		[Address(RVA = "0x116D278", Offset = "0x116D278", Length = "0x8")]
		[Token(Token = "0x600178E")]
		public <>c() { }

		[Address(RVA = "0x116D280", Offset = "0x116D280", Length = "0x5C")]
		[Token(Token = "0x600178F")]
		internal SemaphoreSlim <get_AsyncActiveSemaphore>b__54_0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20002BC")]
	private struct <ReadAsyncCore>d__42 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000BDF")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000BE0")]
		public AsyncTaskMethodBuilder<Int32> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000BE1")]
		public int count; //Field offset: 0x20
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000BE2")]
		public int offset; //Field offset: 0x24
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000BE3")]
		public CryptoStream <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000BE4")]
		public Byte[] buffer; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000BE5")]
		public bool useAsync; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000BE6")]
		public CancellationToken cancellationToken; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000BE7")]
		private int <bytesToDeliver>5__2; //Field offset: 0x48
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000BE8")]
		private int <currentOutputIndex>5__3; //Field offset: 0x4C
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000BE9")]
		private int <numWholeBlocksInBytes>5__4; //Field offset: 0x50
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000BEA")]
		private Byte[] <tempInputBuffer>5__5; //Field offset: 0x58
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000BEB")]
		private Byte[] <tempOutputBuffer>5__6; //Field offset: 0x60
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000BEC")]
		private ValueTaskAwaiter<Int32> <>u__1; //Field offset: 0x68

		[Address(RVA = "0x116AFAC", Offset = "0x116AFAC", Length = "0xF28")]
		[Token(Token = "0x6001787")]
		private override void MoveNext() { }

		[Address(RVA = "0x116BF3C", Offset = "0x116BF3C", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x6001788")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20002BB")]
	private struct <ReadAsyncInternal>d__37 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000BD5")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000BD6")]
		public AsyncTaskMethodBuilder<Int32> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000BD7")]
		public CryptoStream <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000BD8")]
		public Byte[] buffer; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000BD9")]
		public int offset; //Field offset: 0x30
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000BDA")]
		public int count; //Field offset: 0x34
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000BDB")]
		public CancellationToken cancellationToken; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000BDC")]
		private SemaphoreSlim <semaphore>5__2; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000BDD")]
		private ForceAsyncAwaiter <>u__1; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000BDE")]
		private TaskAwaiter<Int32> <>u__2; //Field offset: 0x50

		[Address(RVA = "0x116AA9C", Offset = "0x116AA9C", Length = "0x494")]
		[Token(Token = "0x6001785")]
		private override void MoveNext() { }

		[Address(RVA = "0x116AF30", Offset = "0x116AF30", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x6001786")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20002BE")]
	private struct <WriteAsyncCore>d__49 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000BF7")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000BF8")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000BF9")]
		public int count; //Field offset: 0x20
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000BFA")]
		public int offset; //Field offset: 0x24
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000BFB")]
		public CryptoStream <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000BFC")]
		public Byte[] buffer; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000BFD")]
		public bool useAsync; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000BFE")]
		public CancellationToken cancellationToken; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000BFF")]
		private int <bytesToWrite>5__2; //Field offset: 0x48
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000C00")]
		private int <currentInputIndex>5__3; //Field offset: 0x4C
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000C01")]
		private int <numOutputBytes>5__4; //Field offset: 0x50
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000C02")]
		private ValueTaskAwaiter <>u__1; //Field offset: 0x58
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000C03")]
		private int <numWholeBlocksInBytes>5__5; //Field offset: 0x68
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000C04")]
		private Byte[] <tempOutputBuffer>5__6; //Field offset: 0x70

		[Address(RVA = "0x116C41C", Offset = "0x116C41C", Length = "0xD98")]
		[Token(Token = "0x600178B")]
		private override void MoveNext() { }

		[Address(RVA = "0x116D1B4", Offset = "0x116D1B4", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x600178C")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20002BD")]
	private struct <WriteAsyncInternal>d__46 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000BED")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000BEE")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000BEF")]
		public CryptoStream <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000BF0")]
		public Byte[] buffer; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000BF1")]
		public int offset; //Field offset: 0x30
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000BF2")]
		public int count; //Field offset: 0x34
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000BF3")]
		public CancellationToken cancellationToken; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000BF4")]
		private SemaphoreSlim <semaphore>5__2; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000BF5")]
		private ForceAsyncAwaiter <>u__1; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000BF6")]
		private TaskAwaiter <>u__2; //Field offset: 0x50

		[Address(RVA = "0x116BFB8", Offset = "0x116BFB8", Length = "0x3FC")]
		[Token(Token = "0x6001789")]
		private override void MoveNext() { }

		[Address(RVA = "0x116C3B4", Offset = "0x116C3B4", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x600178A")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000BC7")]
	private readonly Stream _stream; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000BC8")]
	private readonly ICryptoTransform _transform; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000BC9")]
	private readonly CryptoStreamMode _transformMode; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000BCA")]
	private Byte[] _inputBuffer; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000BCB")]
	private int _inputBufferIndex; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000BCC")]
	private int _inputBlockSize; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000BCD")]
	private Byte[] _outputBuffer; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000BCE")]
	private int _outputBufferIndex; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000BCF")]
	private int _outputBlockSize; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000BD0")]
	private bool _canRead; //Field offset: 0x60
	[FieldOffset(Offset = "0x61")]
	[Token(Token = "0x4000BD1")]
	private bool _canWrite; //Field offset: 0x61
	[FieldOffset(Offset = "0x62")]
	[Token(Token = "0x4000BD2")]
	private bool _finalBlockTransformed; //Field offset: 0x62
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000BD3")]
	private SemaphoreSlim _lazyAsyncActiveSemaphore; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000BD4")]
	private readonly bool _leaveOpen; //Field offset: 0x70

	[Token(Token = "0x17000262")]
	private SemaphoreSlim AsyncActiveSemaphore
	{
		[Address(RVA = "0x116A9AC", Offset = "0x116A9AC", Length = "0xF0")]
		[Token(Token = "0x6001784")]
		private get { } //Length: 240
	}

	[Token(Token = "0x1700025C")]
	public virtual bool CanRead
	{
		[Address(RVA = "0x1169A4C", Offset = "0x1169A4C", Length = "0x8")]
		[Token(Token = "0x6001767")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700025D")]
	public virtual bool CanSeek
	{
		[Address(RVA = "0x1169A54", Offset = "0x1169A54", Length = "0x8")]
		[Token(Token = "0x6001768")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700025E")]
	public virtual bool CanWrite
	{
		[Address(RVA = "0x1169A5C", Offset = "0x1169A5C", Length = "0x8")]
		[Token(Token = "0x6001769")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000261")]
	public bool HasFlushedFinalBlock
	{
		[Address(RVA = "0x1169B48", Offset = "0x1169B48", Length = "0x8")]
		[Token(Token = "0x600176D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700025F")]
	public virtual long Length
	{
		[Address(RVA = "0x1169A64", Offset = "0x1169A64", Length = "0x4C")]
		[Token(Token = "0x600176A")]
		 get { } //Length: 76
	}

	[Token(Token = "0x17000260")]
	public virtual long Position
	{
		[Address(RVA = "0x1169AB0", Offset = "0x1169AB0", Length = "0x4C")]
		[Token(Token = "0x600176B")]
		 get { } //Length: 76
		[Address(RVA = "0x1169AFC", Offset = "0x1169AFC", Length = "0x4C")]
		[Token(Token = "0x600176C")]
		 set { } //Length: 76
	}

	[Address(RVA = "0x116973C", Offset = "0x116973C", Length = "0x8")]
	[Token(Token = "0x6001765")]
	public CryptoStream(Stream stream, ICryptoTransform transform, CryptoStreamMode mode) { }

	[Address(RVA = "0x1169744", Offset = "0x1169744", Length = "0x1BC")]
	[Token(Token = "0x6001766")]
	public CryptoStream(Stream stream, ICryptoTransform transform, CryptoStreamMode mode, bool leaveOpen) { }

	[Address(RVA = "0x116A06C", Offset = "0x116A06C", Length = "0xB4")]
	[Token(Token = "0x6001772")]
	public virtual IAsyncResult BeginRead(Byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	[Address(RVA = "0x116A6C0", Offset = "0x116A6C0", Length = "0xB4")]
	[Token(Token = "0x600177B")]
	public virtual IAsyncResult BeginWrite(Byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	[Address(RVA = "0x1169E10", Offset = "0x1169E10", Length = "0x138")]
	[Token(Token = "0x6001778")]
	private void CheckReadArguments(Byte[] buffer, int offset, int count) { }

	[Address(RVA = "0x116A494", Offset = "0x116A494", Length = "0x138")]
	[Token(Token = "0x600177F")]
	private void CheckWriteArguments(Byte[] buffer, int offset, int count) { }

	[Address(RVA = "0x116A8F8", Offset = "0x116A8F8", Length = "0x10")]
	[Token(Token = "0x6001781")]
	public void Clear() { }

	[Address(RVA = "0x116A908", Offset = "0x116A908", Length = "0xA4")]
	[Token(Token = "0x6001782")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x116A120", Offset = "0x116A120", Length = "0x5C")]
	[Token(Token = "0x6001773")]
	public virtual int EndRead(IAsyncResult asyncResult) { }

	[Address(RVA = "0x116A774", Offset = "0x116A774", Length = "0xC")]
	[Token(Token = "0x600177C")]
	public virtual void EndWrite(IAsyncResult asyncResult) { }

	[Address(RVA = "0x1169D78", Offset = "0x1169D78", Length = "0x4")]
	[Token(Token = "0x600176F")]
	public virtual void Flush() { }

	[Address(RVA = "0x1169B50", Offset = "0x1169B50", Length = "0x228")]
	[Token(Token = "0x600176E")]
	public void FlushFinalBlock() { }

	[Address(RVA = "0x116A9AC", Offset = "0x116A9AC", Length = "0xF0")]
	[Token(Token = "0x6001784")]
	private SemaphoreSlim get_AsyncActiveSemaphore() { }

	[Address(RVA = "0x1169A4C", Offset = "0x1169A4C", Length = "0x8")]
	[Token(Token = "0x6001767")]
	public virtual bool get_CanRead() { }

	[Address(RVA = "0x1169A54", Offset = "0x1169A54", Length = "0x8")]
	[Token(Token = "0x6001768")]
	public virtual bool get_CanSeek() { }

	[Address(RVA = "0x1169A5C", Offset = "0x1169A5C", Length = "0x8")]
	[Token(Token = "0x6001769")]
	public virtual bool get_CanWrite() { }

	[Address(RVA = "0x1169B48", Offset = "0x1169B48", Length = "0x8")]
	[Token(Token = "0x600176D")]
	public bool get_HasFlushedFinalBlock() { }

	[Address(RVA = "0x1169A64", Offset = "0x1169A64", Length = "0x4C")]
	[Token(Token = "0x600176A")]
	public virtual long get_Length() { }

	[Address(RVA = "0x1169AB0", Offset = "0x1169AB0", Length = "0x4C")]
	[Token(Token = "0x600176B")]
	public virtual long get_Position() { }

	[Address(RVA = "0x1169900", Offset = "0x1169900", Length = "0x14C")]
	[Token(Token = "0x6001783")]
	private void InitializeBuffer() { }

	[Address(RVA = "0x116A24C", Offset = "0x116A24C", Length = "0xCC")]
	[Token(Token = "0x6001777")]
	public virtual int Read(Byte[] buffer, int offset, int count) { }

	[Address(RVA = "0x1169DC8", Offset = "0x1169DC8", Length = "0x48")]
	[Token(Token = "0x6001771")]
	public virtual Task<Int32> ReadAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	[Address(RVA = "0x116A318", Offset = "0x116A318", Length = "0x134")]
	[AsyncStateMachine(typeof(<ReadAsyncCore>d__42))]
	[Token(Token = "0x6001779")]
	private Task<Int32> ReadAsyncCore(Byte[] buffer, int offset, int count, CancellationToken cancellationToken, bool useAsync) { }

	[Address(RVA = "0x1169F48", Offset = "0x1169F48", Length = "0x124")]
	[AsyncStateMachine(typeof(<ReadAsyncInternal>d__37))]
	[Token(Token = "0x6001774")]
	private Task<Int32> ReadAsyncInternal(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	[Address(RVA = "0x116A17C", Offset = "0x116A17C", Length = "0x7C")]
	[Token(Token = "0x6001775")]
	public virtual int ReadByte() { }

	[Address(RVA = "0x1169D7C", Offset = "0x1169D7C", Length = "0x4C")]
	[Token(Token = "0x6001770")]
	public virtual long Seek(long offset, SeekOrigin origin) { }

	[Address(RVA = "0x1169AFC", Offset = "0x1169AFC", Length = "0x4C")]
	[Token(Token = "0x600176C")]
	public virtual void set_Position(long value) { }

	[Address(RVA = "0x116A780", Offset = "0x116A780", Length = "0x70")]
	[Token(Token = "0x600177E")]
	public virtual void Write(Byte[] buffer, int offset, int count) { }

	[Address(RVA = "0x116A44C", Offset = "0x116A44C", Length = "0x48")]
	[Token(Token = "0x600177A")]
	public virtual Task WriteAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	[Address(RVA = "0x116A7F0", Offset = "0x116A7F0", Length = "0x108")]
	[AsyncStateMachine(typeof(<WriteAsyncCore>d__49))]
	[Token(Token = "0x6001780")]
	private Task WriteAsyncCore(Byte[] buffer, int offset, int count, CancellationToken cancellationToken, bool useAsync) { }

	[Address(RVA = "0x116A5CC", Offset = "0x116A5CC", Length = "0xF4")]
	[AsyncStateMachine(typeof(<WriteAsyncInternal>d__46))]
	[Token(Token = "0x600177D")]
	private Task WriteAsyncInternal(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	[Address(RVA = "0x116A1F8", Offset = "0x116A1F8", Length = "0x54")]
	[Token(Token = "0x6001776")]
	public virtual void WriteByte(byte value) { }

}

