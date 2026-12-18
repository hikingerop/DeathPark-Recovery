namespace System.IO;

[Token(Token = "0x2000630")]
public abstract class Stream : MarshalByRefObject, IDisposable
{
	[CompilerGenerated]
	[Token(Token = "0x2000638")]
	private struct <<ReadAsync>g__FinishReadAsync|44_0>d : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40018D9")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40018DA")]
		public AsyncValueTaskMethodBuilder<Int32> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40018DB")]
		public Task<Int32> readTask; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40018DC")]
		public Byte[] localBuffer; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40018DD")]
		public Memory<Byte> localDestination; //Field offset: 0x38
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40018DE")]
		private ConfiguredTaskAwaiter<Int32> <>u__1; //Field offset: 0x48

		[Address(RVA = "0x1265EE0", Offset = "0x1265EE0", Length = "0x368")]
		[Token(Token = "0x6002EC2")]
		private override void MoveNext() { }

		[Address(RVA = "0x1266248", Offset = "0x1266248", Length = "0x58")]
		[DebuggerHidden]
		[Token(Token = "0x6002EC3")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000636")]
	private sealed class <>c
	{
		[Token(Token = "0x40018CB")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40018CC")]
		public static Func<SemaphoreSlim> <>9__4_0; //Field offset: 0x8
		[Token(Token = "0x40018CD")]
		public static Func<Object, Int32> <>9__40_0; //Field offset: 0x10
		[Token(Token = "0x40018CE")]
		public static Func<Stream, ReadWriteParameters, AsyncCallback, Object, IAsyncResult> <>9__45_0; //Field offset: 0x18
		[Token(Token = "0x40018CF")]
		public static Func<Stream, IAsyncResult, Int32> <>9__45_1; //Field offset: 0x20
		[Token(Token = "0x40018D0")]
		public static Func<Object, Int32> <>9__48_0; //Field offset: 0x28
		[Token(Token = "0x40018D1")]
		public static Action<Task, Object> <>9__49_0; //Field offset: 0x30
		[Token(Token = "0x40018D2")]
		public static Func<Stream, ReadWriteParameters, AsyncCallback, Object, IAsyncResult> <>9__58_0; //Field offset: 0x38
		[Token(Token = "0x40018D3")]
		public static Func<Stream, IAsyncResult, VoidTaskResult> <>9__58_1; //Field offset: 0x40

		[Address(RVA = "0x12656F4", Offset = "0x12656F4", Length = "0x5C")]
		[Token(Token = "0x6002EB6")]
		private static <>c() { }

		[Address(RVA = "0x1265750", Offset = "0x1265750", Length = "0x8")]
		[Token(Token = "0x6002EB7")]
		public <>c() { }

		[Address(RVA = "0x1265944", Offset = "0x1265944", Length = "0x30")]
		[Token(Token = "0x6002EBA")]
		internal IAsyncResult <BeginEndReadAsync>b__45_0(Stream stream, ReadWriteParameters args, AsyncCallback callback, object state) { }

		[Address(RVA = "0x1265974", Offset = "0x1265974", Length = "0x28")]
		[Token(Token = "0x6002EBB")]
		internal int <BeginEndReadAsync>b__45_1(Stream stream, IAsyncResult asyncResult) { }

		[Address(RVA = "0x1265B8C", Offset = "0x1265B8C", Length = "0x30")]
		[Token(Token = "0x6002EBE")]
		internal IAsyncResult <BeginEndWriteAsync>b__58_0(Stream stream, ReadWriteParameters args, AsyncCallback callback, object state) { }

		[Address(RVA = "0x1265BBC", Offset = "0x1265BBC", Length = "0x34")]
		[Token(Token = "0x6002EBF")]
		internal VoidTaskResult <BeginEndWriteAsync>b__58_1(Stream stream, IAsyncResult asyncResult) { }

		[Address(RVA = "0x12657B4", Offset = "0x12657B4", Length = "0x190")]
		[Token(Token = "0x6002EB9")]
		internal int <BeginReadInternal>b__40_0(object <p0>) { }

		[Address(RVA = "0x126599C", Offset = "0x126599C", Length = "0x184")]
		[Token(Token = "0x6002EBC")]
		internal int <BeginWriteInternal>b__48_0(object <p0>) { }

		[Address(RVA = "0x1265758", Offset = "0x1265758", Length = "0x5C")]
		[Token(Token = "0x6002EB8")]
		internal SemaphoreSlim <EnsureAsyncActiveSemaphoreInitialized>b__4_0() { }

		[Address(RVA = "0x1265B20", Offset = "0x1265B20", Length = "0x6C")]
		[Token(Token = "0x6002EBD")]
		internal void <RunReadWriteTaskWhenReady>b__49_0(Task t, object state) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000637")]
	private struct <FinishWriteAsync>d__57 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40018D4")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40018D5")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40018D6")]
		public Task writeTask; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40018D7")]
		public Byte[] localBuffer; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40018D8")]
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		[Address(RVA = "0x1265BF0", Offset = "0x1265BF0", Length = "0x288")]
		[Token(Token = "0x6002EC0")]
		private override void MoveNext() { }

		[Address(RVA = "0x1265E78", Offset = "0x1265E78", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x6002EC1")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Token(Token = "0x2000633")]
	private sealed class NullStream : Stream
	{
		[Token(Token = "0x40018C2")]
		private static readonly Task<Int32> s_zeroTask; //Field offset: 0x0

		[Token(Token = "0x1700076F")]
		public virtual bool CanRead
		{
			[Address(RVA = "0x1264F88", Offset = "0x1264F88", Length = "0x8")]
			[Token(Token = "0x6002E91")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000771")]
		public virtual bool CanSeek
		{
			[Address(RVA = "0x1264F98", Offset = "0x1264F98", Length = "0x8")]
			[Token(Token = "0x6002E93")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000770")]
		public virtual bool CanWrite
		{
			[Address(RVA = "0x1264F90", Offset = "0x1264F90", Length = "0x8")]
			[Token(Token = "0x6002E92")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000772")]
		public virtual long Length
		{
			[Address(RVA = "0x1264FA0", Offset = "0x1264FA0", Length = "0x8")]
			[Token(Token = "0x6002E94")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000773")]
		public virtual long Position
		{
			[Address(RVA = "0x1264FA8", Offset = "0x1264FA8", Length = "0x8")]
			[Token(Token = "0x6002E95")]
			 get { } //Length: 8
			[Address(RVA = "0x1264FB0", Offset = "0x1264FB0", Length = "0x4")]
			[Token(Token = "0x6002E96")]
			 set { } //Length: 4
		}

		[Address(RVA = "0x126548C", Offset = "0x126548C", Length = "0x90")]
		[Token(Token = "0x6002EA8")]
		private static NullStream() { }

		[Address(RVA = "0x1264D88", Offset = "0x1264D88", Length = "0x58")]
		[Token(Token = "0x6002E90")]
		internal NullStream() { }

		[Address(RVA = "0x1264FBC", Offset = "0x1264FBC", Length = "0x88")]
		[Token(Token = "0x6002E99")]
		public virtual IAsyncResult BeginRead(Byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

		[Address(RVA = "0x12650E4", Offset = "0x12650E4", Length = "0x88")]
		[Token(Token = "0x6002E9B")]
		public virtual IAsyncResult BeginWrite(Byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

		[Address(RVA = "0x1264FB4", Offset = "0x1264FB4", Length = "0x4")]
		[Token(Token = "0x6002E97")]
		protected virtual void Dispose(bool disposing) { }

		[Address(RVA = "0x1265044", Offset = "0x1265044", Length = "0xA0")]
		[Token(Token = "0x6002E9A")]
		public virtual int EndRead(IAsyncResult asyncResult) { }

		[Address(RVA = "0x126516C", Offset = "0x126516C", Length = "0xA0")]
		[Token(Token = "0x6002E9C")]
		public virtual void EndWrite(IAsyncResult asyncResult) { }

		[Address(RVA = "0x1264FB8", Offset = "0x1264FB8", Length = "0x4")]
		[Token(Token = "0x6002E98")]
		public virtual void Flush() { }

		[Address(RVA = "0x1264F88", Offset = "0x1264F88", Length = "0x8")]
		[Token(Token = "0x6002E91")]
		public virtual bool get_CanRead() { }

		[Address(RVA = "0x1264F98", Offset = "0x1264F98", Length = "0x8")]
		[Token(Token = "0x6002E93")]
		public virtual bool get_CanSeek() { }

		[Address(RVA = "0x1264F90", Offset = "0x1264F90", Length = "0x8")]
		[Token(Token = "0x6002E92")]
		public virtual bool get_CanWrite() { }

		[Address(RVA = "0x1264FA0", Offset = "0x1264FA0", Length = "0x8")]
		[Token(Token = "0x6002E94")]
		public virtual long get_Length() { }

		[Address(RVA = "0x1264FA8", Offset = "0x1264FA8", Length = "0x8")]
		[Token(Token = "0x6002E95")]
		public virtual long get_Position() { }

		[Address(RVA = "0x1265214", Offset = "0x1265214", Length = "0x8")]
		[Token(Token = "0x6002E9E")]
		public virtual int Read(Span<Byte> buffer) { }

		[Address(RVA = "0x126520C", Offset = "0x126520C", Length = "0x8")]
		[Token(Token = "0x6002E9D")]
		public virtual int Read(Byte[] buffer, int offset, int count) { }

		[Address(RVA = "0x126521C", Offset = "0x126521C", Length = "0x58")]
		[Token(Token = "0x6002E9F")]
		public virtual Task<Int32> ReadAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

		[Address(RVA = "0x1265274", Offset = "0x1265274", Length = "0x60")]
		[Token(Token = "0x6002EA0")]
		public virtual ValueTask<Int32> ReadAsync(Memory<Byte> buffer, CancellationToken cancellationToken = null) { }

		[Address(RVA = "0x12652D4", Offset = "0x12652D4", Length = "0x8")]
		[Token(Token = "0x6002EA1")]
		public virtual int ReadByte() { }

		[Address(RVA = "0x1265484", Offset = "0x1265484", Length = "0x8")]
		[Token(Token = "0x6002EA7")]
		public virtual long Seek(long offset, SeekOrigin origin) { }

		[Address(RVA = "0x1264FB0", Offset = "0x1264FB0", Length = "0x4")]
		[Token(Token = "0x6002E96")]
		public virtual void set_Position(long value) { }

		[Address(RVA = "0x12652DC", Offset = "0x12652DC", Length = "0x4")]
		[Token(Token = "0x6002EA2")]
		public virtual void Write(Byte[] buffer, int offset, int count) { }

		[Address(RVA = "0x12652E0", Offset = "0x12652E0", Length = "0x4")]
		[Token(Token = "0x6002EA3")]
		public virtual void Write(ReadOnlySpan<Byte> buffer) { }

		[Address(RVA = "0x12652E4", Offset = "0x12652E4", Length = "0xE4")]
		[Token(Token = "0x6002EA4")]
		public virtual Task WriteAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

		[Address(RVA = "0x12653C8", Offset = "0x12653C8", Length = "0xB8")]
		[Token(Token = "0x6002EA5")]
		public virtual ValueTask WriteAsync(ReadOnlyMemory<Byte> buffer, CancellationToken cancellationToken = null) { }

		[Address(RVA = "0x1265480", Offset = "0x1265480", Length = "0x4")]
		[Token(Token = "0x6002EA6")]
		public virtual void WriteByte(byte value) { }

	}

	[Token(Token = "0x2000631")]
	private struct ReadWriteParameters
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40018B6")]
		internal Byte[] Buffer; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40018B7")]
		internal int Offset; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40018B8")]
		internal int Count; //Field offset: 0xC

	}

	[Token(Token = "0x2000632")]
	private sealed class ReadWriteTask : Task<Int32>, ITaskCompletionAction
	{
		[Token(Token = "0x40018C1")]
		private static ContextCallback s_invokeAsyncCallback; //Field offset: 0x0
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40018B9")]
		internal readonly bool _isRead; //Field offset: 0x54
		[FieldOffset(Offset = "0x55")]
		[Token(Token = "0x40018BA")]
		internal readonly bool _apm; //Field offset: 0x55
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40018BB")]
		internal Stream _stream; //Field offset: 0x58
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40018BC")]
		internal Byte[] _buffer; //Field offset: 0x60
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x40018BD")]
		internal readonly int _offset; //Field offset: 0x68
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x40018BE")]
		internal readonly int _count; //Field offset: 0x6C
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x40018BF")]
		private AsyncCallback _callback; //Field offset: 0x70
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x40018C0")]
		private ExecutionContext _context; //Field offset: 0x78

		[Token(Token = "0x1700076E")]
		private override bool System.Threading.Tasks.ITaskCompletionAction.InvokeMayRunArbitraryCode
		{
			[Address(RVA = "0x1264F80", Offset = "0x1264F80", Length = "0x8")]
			[Token(Token = "0x6002E8F")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x1263008", Offset = "0x1263008", Length = "0x148")]
		[Token(Token = "0x6002E8C")]
		public ReadWriteTask(bool isRead, bool apm, Func<Object, Int32> function, object state, Stream stream, Byte[] buffer, int offset, int count, AsyncCallback callback) { }

		[Address(RVA = "0x1264DE0", Offset = "0x1264DE0", Length = "0x8")]
		[Token(Token = "0x6002E8B")]
		internal void ClearBeginState() { }

		[Address(RVA = "0x1264DE8", Offset = "0x1264DE8", Length = "0x7C")]
		[Token(Token = "0x6002E8D")]
		private static void InvokeAsyncCallback(object completedTask) { }

		[Address(RVA = "0x1264F80", Offset = "0x1264F80", Length = "0x8")]
		[Token(Token = "0x6002E8F")]
		private override bool System.Threading.Tasks.ITaskCompletionAction.get_InvokeMayRunArbitraryCode() { }

		[Address(RVA = "0x1264E64", Offset = "0x1264E64", Length = "0x11C")]
		[Token(Token = "0x6002E8E")]
		private override void System.Threading.Tasks.ITaskCompletionAction.Invoke(Task completingTask) { }

	}

	[Token(Token = "0x2000634")]
	private sealed class SynchronousAsyncResult : IAsyncResult
	{
		[CompilerGenerated]
		[Token(Token = "0x2000635")]
		private sealed class <>c
		{
			[Token(Token = "0x40018C9")]
			public static readonly <>c <>9; //Field offset: 0x0
			[Token(Token = "0x40018CA")]
			public static Func<ManualResetEvent> <>9__12_0; //Field offset: 0x8

			[Address(RVA = "0x1265638", Offset = "0x1265638", Length = "0x5C")]
			[Token(Token = "0x6002EB3")]
			private static <>c() { }

			[Address(RVA = "0x1265694", Offset = "0x1265694", Length = "0x8")]
			[Token(Token = "0x6002EB4")]
			public <>c() { }

			[Address(RVA = "0x126569C", Offset = "0x126569C", Length = "0x58")]
			[Token(Token = "0x6002EB5")]
			internal ManualResetEvent <get_AsyncWaitHandle>b__12_0() { }

		}

		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40018C3")]
		private readonly object _stateObject; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40018C4")]
		private readonly bool _isWrite; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40018C5")]
		private ManualResetEvent _waitHandle; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40018C6")]
		private ExceptionDispatchInfo _exceptionInfo; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40018C7")]
		private bool _endXxxCalled; //Field offset: 0x30
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40018C8")]
		private int _bytesRead; //Field offset: 0x34

		[Token(Token = "0x17000776")]
		public override object AsyncState
		{
			[Address(RVA = "0x1265614", Offset = "0x1265614", Length = "0x8")]
			[Token(Token = "0x6002EAE")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000775")]
		public override WaitHandle AsyncWaitHandle
		{
			[Address(RVA = "0x1265524", Offset = "0x1265524", Length = "0xF0")]
			[Token(Token = "0x6002EAD")]
			 get { } //Length: 240
		}

		[Token(Token = "0x17000777")]
		public override bool CompletedSynchronously
		{
			[Address(RVA = "0x126561C", Offset = "0x126561C", Length = "0x8")]
			[Token(Token = "0x6002EAF")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000774")]
		public override bool IsCompleted
		{
			[Address(RVA = "0x126551C", Offset = "0x126551C", Length = "0x8")]
			[Token(Token = "0x6002EAC")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x1264930", Offset = "0x1264930", Length = "0x30")]
		[Token(Token = "0x6002EA9")]
		internal SynchronousAsyncResult(int bytesRead, object asyncStateObject) { }

		[Address(RVA = "0x1264BFC", Offset = "0x1264BFC", Length = "0x30")]
		[Token(Token = "0x6002EAA")]
		internal SynchronousAsyncResult(object asyncStateObject) { }

		[Address(RVA = "0x1264960", Offset = "0x1264960", Length = "0x4C")]
		[Token(Token = "0x6002EAB")]
		internal SynchronousAsyncResult(Exception ex, object asyncStateObject, bool isWrite) { }

		[Address(RVA = "0x12649B0", Offset = "0x12649B0", Length = "0xE8")]
		[Token(Token = "0x6002EB1")]
		internal static int EndRead(IAsyncResult asyncResult) { }

		[Address(RVA = "0x1264C30", Offset = "0x1264C30", Length = "0xEC")]
		[Token(Token = "0x6002EB2")]
		internal static void EndWrite(IAsyncResult asyncResult) { }

		[Address(RVA = "0x1265614", Offset = "0x1265614", Length = "0x8")]
		[Token(Token = "0x6002EAE")]
		public override object get_AsyncState() { }

		[Address(RVA = "0x1265524", Offset = "0x1265524", Length = "0xF0")]
		[Token(Token = "0x6002EAD")]
		public override WaitHandle get_AsyncWaitHandle() { }

		[Address(RVA = "0x126561C", Offset = "0x126561C", Length = "0x8")]
		[Token(Token = "0x6002EAF")]
		public override bool get_CompletedSynchronously() { }

		[Address(RVA = "0x126551C", Offset = "0x126551C", Length = "0x8")]
		[Token(Token = "0x6002EAC")]
		public override bool get_IsCompleted() { }

		[Address(RVA = "0x1265624", Offset = "0x1265624", Length = "0x14")]
		[Token(Token = "0x6002EB0")]
		internal void ThrowIfError() { }

	}

	[Token(Token = "0x40018B3")]
	public static readonly Stream Null; //Field offset: 0x0
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40018B4")]
	private ReadWriteTask _activeReadWriteTask; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40018B5")]
	private SemaphoreSlim _asyncActiveSemaphore; //Field offset: 0x20

	[Token(Token = "0x17000766")]
	public abstract bool CanRead
	{
		[Token(Token = "0x6002E5A")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000767")]
	public abstract bool CanSeek
	{
		[Token(Token = "0x6002E5B")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000768")]
	public override bool CanTimeout
	{
		[Address(RVA = "0x1262C3C", Offset = "0x1262C3C", Length = "0x8")]
		[Token(Token = "0x6002E5C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000769")]
	public abstract bool CanWrite
	{
		[Token(Token = "0x6002E5D")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700076A")]
	public abstract long Length
	{
		[Token(Token = "0x6002E5E")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700076B")]
	public abstract long Position
	{
		[Token(Token = "0x6002E5F")]
		 get { } //Length: 0
		[Token(Token = "0x6002E60")]
		 set { } //Length: 0
	}

	[Token(Token = "0x1700076C")]
	public override int ReadTimeout
	{
		[Address(RVA = "0x1262C44", Offset = "0x1262C44", Length = "0x4C")]
		[Token(Token = "0x6002E61")]
		 get { } //Length: 76
		[Address(RVA = "0x1262C90", Offset = "0x1262C90", Length = "0x4C")]
		[Token(Token = "0x6002E62")]
		 set { } //Length: 76
	}

	[Token(Token = "0x1700076D")]
	public override int WriteTimeout
	{
		[Address(RVA = "0x1262CDC", Offset = "0x1262CDC", Length = "0x4C")]
		[Token(Token = "0x6002E63")]
		 get { } //Length: 76
		[Address(RVA = "0x1262D28", Offset = "0x1262D28", Length = "0x4C")]
		[Token(Token = "0x6002E64")]
		 set { } //Length: 76
	}

	[Address(RVA = "0x1264D1C", Offset = "0x1264D1C", Length = "0x6C")]
	[Token(Token = "0x6002E89")]
	private static Stream() { }

	[Address(RVA = "0x12573BC", Offset = "0x12573BC", Length = "0x8")]
	[Token(Token = "0x6002E88")]
	protected Stream() { }

	[Address(RVA = "0x1263B0C", Offset = "0x1263B0C", Length = "0xF8")]
	[AsyncStateMachine(typeof(<<ReadAsync>g__FinishReadAsync|44_0>d))]
	[CompilerGenerated]
	[Token(Token = "0x6002E8A")]
	internal static ValueTask<Int32> <ReadAsync>g__FinishReadAsync|44_0(Task<Int32> readTask, Byte[] localBuffer, Memory<Byte> localDestination) { }

	[Address(RVA = "0x12636B8", Offset = "0x12636B8", Length = "0x1BC")]
	[Token(Token = "0x6002E6F")]
	private Task<Int32> BeginEndReadAsync(Byte[] buffer, int offset, int count) { }

	[Address(RVA = "0x1264164", Offset = "0x1264164", Length = "0x1BC")]
	[Token(Token = "0x6002E7A")]
	private Task BeginEndWriteAsync(Byte[] buffer, int offset, int count) { }

	[Address(RVA = "0x1262DF4", Offset = "0x1262DF4", Length = "0x20")]
	[Token(Token = "0x6002E69")]
	public override IAsyncResult BeginRead(Byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	[Address(RVA = "0x1262E14", Offset = "0x1262E14", Length = "0x1F4")]
	[Token(Token = "0x6002E6A")]
	internal IAsyncResult BeginReadInternal(Byte[] buffer, int offset, int count, AsyncCallback callback, object state, bool serializeAsynchronously, bool apm) { }

	[Address(RVA = "0x1263C0C", Offset = "0x1263C0C", Length = "0x20")]
	[Token(Token = "0x6002E70")]
	public override IAsyncResult BeginWrite(Byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	[Address(RVA = "0x1263C2C", Offset = "0x1263C2C", Length = "0x200")]
	[Token(Token = "0x6002E71")]
	internal IAsyncResult BeginWriteInternal(Byte[] buffer, int offset, int count, AsyncCallback callback, object state, bool serializeAsynchronously, bool apm) { }

	[Address(RVA = "0x12647C0", Offset = "0x12647C0", Length = "0x170")]
	[Token(Token = "0x6002E82")]
	internal IAsyncResult BlockingBeginRead(Byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	[Address(RVA = "0x1264A98", Offset = "0x1264A98", Length = "0x164")]
	[Token(Token = "0x6002E84")]
	internal IAsyncResult BlockingBeginWrite(Byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	[Address(RVA = "0x12649AC", Offset = "0x12649AC", Length = "0x4")]
	[Token(Token = "0x6002E83")]
	internal static int BlockingEndRead(IAsyncResult asyncResult) { }

	[Address(RVA = "0x1264C2C", Offset = "0x1264C2C", Length = "0x4")]
	[Token(Token = "0x6002E85")]
	internal static void BlockingEndWrite(IAsyncResult asyncResult) { }

	[Address(RVA = "0x1262D74", Offset = "0x1262D74", Length = "0x70")]
	[Token(Token = "0x6002E65")]
	public override void Close() { }

	[Address(RVA = "0x1262DE4", Offset = "0x1262DE4", Length = "0x10")]
	[Token(Token = "0x6002E66")]
	public override void Dispose() { }

	[Address(RVA = "0x125EAD0", Offset = "0x125EAD0", Length = "0x4")]
	[Token(Token = "0x6002E67")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x1263384", Offset = "0x1263384", Length = "0x1C0")]
	[Token(Token = "0x6002E6B")]
	public override int EndRead(IAsyncResult asyncResult) { }

	[Address(RVA = "0x1263E4C", Offset = "0x1263E4C", Length = "0x1B8")]
	[Token(Token = "0x6002E75")]
	public override void EndWrite(IAsyncResult asyncResult) { }

	[Address(RVA = "0x1262B4C", Offset = "0x1262B4C", Length = "0xF0")]
	[Token(Token = "0x6002E59")]
	internal SemaphoreSlim EnsureAsyncActiveSemaphoreInitialized() { }

	[Address(RVA = "0x1263E2C", Offset = "0x1263E2C", Length = "0x20")]
	[Token(Token = "0x6002E74")]
	private void FinishTrackingAsyncOperation() { }

	[Address(RVA = "0x12645CC", Offset = "0x12645CC", Length = "0xCC")]
	[AsyncStateMachine(typeof(<FinishWriteAsync>d__57))]
	[Token(Token = "0x6002E79")]
	private Task FinishWriteAsync(Task writeTask, Byte[] localBuffer) { }

	[Token(Token = "0x6002E68")]
	public abstract void Flush() { }

	[Token(Token = "0x6002E5A")]
	public abstract bool get_CanRead() { }

	[Token(Token = "0x6002E5B")]
	public abstract bool get_CanSeek() { }

	[Address(RVA = "0x1262C3C", Offset = "0x1262C3C", Length = "0x8")]
	[Token(Token = "0x6002E5C")]
	public override bool get_CanTimeout() { }

	[Token(Token = "0x6002E5D")]
	public abstract bool get_CanWrite() { }

	[Token(Token = "0x6002E5E")]
	public abstract long get_Length() { }

	[Token(Token = "0x6002E5F")]
	public abstract long get_Position() { }

	[Address(RVA = "0x1262C44", Offset = "0x1262C44", Length = "0x4C")]
	[Token(Token = "0x6002E61")]
	public override int get_ReadTimeout() { }

	[Address(RVA = "0x1262CDC", Offset = "0x1262CDC", Length = "0x4C")]
	[Token(Token = "0x6002E63")]
	public override int get_WriteTimeout() { }

	[Address(RVA = "0x1263C04", Offset = "0x1263C04", Length = "0x8")]
	[Token(Token = "0x6002E86")]
	private bool HasOverriddenBeginEndRead() { }

	[Address(RVA = "0x1264698", Offset = "0x1264698", Length = "0x8")]
	[Token(Token = "0x6002E87")]
	private bool HasOverriddenBeginEndWrite() { }

	[Address(RVA = "0x1257F90", Offset = "0x1257F90", Length = "0x260")]
	[Token(Token = "0x6002E7D")]
	public override int Read(Span<Byte> buffer) { }

	[Token(Token = "0x6002E7C")]
	public abstract int Read(Byte[] buffer, int offset, int count) { }

	[Address(RVA = "0x1263544", Offset = "0x1263544", Length = "0x94")]
	[Token(Token = "0x6002E6C")]
	public Task<Int32> ReadAsync(Byte[] buffer, int offset, int count) { }

	[Address(RVA = "0x1263874", Offset = "0x1263874", Length = "0x298")]
	[Token(Token = "0x6002E6E")]
	public override ValueTask<Int32> ReadAsync(Memory<Byte> buffer, CancellationToken cancellationToken = null) { }

	[Address(RVA = "0x12635D8", Offset = "0x12635D8", Length = "0xE0")]
	[Token(Token = "0x6002E6D")]
	public override Task<Int32> ReadAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	[Address(RVA = "0x12646A0", Offset = "0x12646A0", Length = "0x94")]
	[Token(Token = "0x6002E7E")]
	public override int ReadByte() { }

	[Address(RVA = "0x12632D0", Offset = "0x12632D0", Length = "0xB4")]
	[Token(Token = "0x6002E73")]
	private void RunReadWriteTask(ReadWriteTask readWriteTask) { }

	[Address(RVA = "0x1263150", Offset = "0x1263150", Length = "0x180")]
	[Token(Token = "0x6002E72")]
	private void RunReadWriteTaskWhenReady(Task asyncWaiter, ReadWriteTask readWriteTask) { }

	[Token(Token = "0x6002E7B")]
	public abstract long Seek(long offset, SeekOrigin origin) { }

	[Token(Token = "0x6002E60")]
	public abstract void set_Position(long value) { }

	[Address(RVA = "0x1262C90", Offset = "0x1262C90", Length = "0x4C")]
	[Token(Token = "0x6002E62")]
	public override void set_ReadTimeout(int value) { }

	[Address(RVA = "0x1262D28", Offset = "0x1262D28", Length = "0x4C")]
	[Token(Token = "0x6002E64")]
	public override void set_WriteTimeout(int value) { }

	[Address(RVA = "0x125906C", Offset = "0x125906C", Length = "0x1D8")]
	[Token(Token = "0x6002E80")]
	public override void Write(ReadOnlySpan<Byte> buffer) { }

	[Token(Token = "0x6002E7F")]
	public abstract void Write(Byte[] buffer, int offset, int count) { }

	[Address(RVA = "0x1264320", Offset = "0x1264320", Length = "0x2AC")]
	[Token(Token = "0x6002E78")]
	public override ValueTask WriteAsync(ReadOnlyMemory<Byte> buffer, CancellationToken cancellationToken = null) { }

	[Address(RVA = "0x1264098", Offset = "0x1264098", Length = "0xCC")]
	[Token(Token = "0x6002E77")]
	public override Task WriteAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	[Address(RVA = "0x1264004", Offset = "0x1264004", Length = "0x94")]
	[Token(Token = "0x6002E76")]
	public Task WriteAsync(Byte[] buffer, int offset, int count) { }

	[Address(RVA = "0x1264734", Offset = "0x1264734", Length = "0x8C")]
	[Token(Token = "0x6002E81")]
	public override void WriteByte(byte value) { }

}

