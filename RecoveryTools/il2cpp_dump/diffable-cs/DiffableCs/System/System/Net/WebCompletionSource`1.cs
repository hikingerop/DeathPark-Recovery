namespace System.Net;

[Token(Token = "0x2000265")]
internal class WebCompletionSource
{
	[CompilerGenerated]
	[Token(Token = "0x2000268")]
	private struct <WaitForCompletion>d__15 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A08")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A09")]
		public AsyncTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A0A")]
		public WebCompletionSource<T> <>4__this; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A0B")]
		private ConfiguredTaskAwaiter<Result<T>> <>u__1; //Field offset: 0x0

		[Address(RVA = "0xF81A5C", Offset = "0xF81A5C", Length = "0x570")]
		[Token(Token = "0x6000FE4")]
		private override void MoveNext() { }

		[Address(RVA = "0xF81FCC", Offset = "0xF81FCC", Length = "0x80")]
		[DebuggerHidden]
		[Token(Token = "0x6000FE5")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Token(Token = "0x2000267")]
	public class Result
	{
		[CompilerGenerated]
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A05")]
		private readonly Status<T> <Status>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A06")]
		private readonly ExceptionDispatchInfo <Error>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A07")]
		private readonly T <Argument>k__BackingField; //Field offset: 0x0

		[Token(Token = "0x17000383")]
		public T Argument
		{
			[Address(RVA = "0x1047EF0", Offset = "0x1047EF0", Length = "0x44")]
			[CompilerGenerated]
			[Token(Token = "0x6000FE1")]
			 get { } //Length: 68
		}

		[Token(Token = "0x17000382")]
		public ExceptionDispatchInfo Error
		{
			[Address(RVA = "0x1047EC8", Offset = "0x1047EC8", Length = "0x28")]
			[CompilerGenerated]
			[Token(Token = "0x6000FE0")]
			 get { } //Length: 40
		}

		[Token(Token = "0x17000380")]
		public Status<T> Status
		{
			[Address(RVA = "0x1047E6C", Offset = "0x1047E6C", Length = "0x24")]
			[CompilerGenerated]
			[Token(Token = "0x6000FDE")]
			 get { } //Length: 36
		}

		[Token(Token = "0x17000381")]
		public bool Success
		{
			[Address(RVA = "0x1047E90", Offset = "0x1047E90", Length = "0x38")]
			[Token(Token = "0x6000FDF")]
			 get { } //Length: 56
		}

		[Address(RVA = "0x1047F34", Offset = "0x1047F34", Length = "0x108")]
		[Token(Token = "0x6000FE2")]
		public Result(T argument) { }

		[Address(RVA = "0x104803C", Offset = "0x104803C", Length = "0x8C")]
		[Token(Token = "0x6000FE3")]
		public Result(Status<T> state, ExceptionDispatchInfo error) { }

		[Address(RVA = "0x1047EF0", Offset = "0x1047EF0", Length = "0x44")]
		[CompilerGenerated]
		[Token(Token = "0x6000FE1")]
		public T get_Argument() { }

		[Address(RVA = "0x1047EC8", Offset = "0x1047EC8", Length = "0x28")]
		[CompilerGenerated]
		[Token(Token = "0x6000FE0")]
		public ExceptionDispatchInfo get_Error() { }

		[Address(RVA = "0x1047E6C", Offset = "0x1047E6C", Length = "0x24")]
		[CompilerGenerated]
		[Token(Token = "0x6000FDE")]
		public Status<T> get_Status() { }

		[Address(RVA = "0x1047E90", Offset = "0x1047E90", Length = "0x38")]
		[Token(Token = "0x6000FDF")]
		public bool get_Success() { }

	}

	[Token(Token = "0x2000266")]
	public enum Status
	{
		Running = 0,
		Completed = 1,
		Canceled = 2,
		Faulted = 3,
	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40009FE")]
	private TaskCompletionSource<Result<T>> completion; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40009FF")]
	private Result<T> currentResult; //Field offset: 0x0

	[Token(Token = "0x1700037E")]
	internal Result<T> CurrentResult
	{
		[Address(RVA = "0x10C6524", Offset = "0x10C6524", Length = "0x8")]
		[Token(Token = "0x6000FD5")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700037F")]
	internal Task Task
	{
		[Address(RVA = "0x10C652C", Offset = "0x10C652C", Length = "0x18")]
		[Token(Token = "0x6000FD6")]
		internal get { } //Length: 24
	}

	[Address(RVA = "0x10C64AC", Offset = "0x10C64AC", Length = "0x78")]
	[Token(Token = "0x6000FD4")]
	public WebCompletionSource`1(bool runAsync = true) { }

	[Address(RVA = "0x10C6524", Offset = "0x10C6524", Length = "0x8")]
	[Token(Token = "0x6000FD5")]
	internal Result<T> get_CurrentResult() { }

	[Address(RVA = "0x10C652C", Offset = "0x10C652C", Length = "0x18")]
	[Token(Token = "0x6000FD6")]
	internal Task get_Task() { }

	[Address(RVA = "0x10C6934", Offset = "0x10C6934", Length = "0x9C")]
	[Token(Token = "0x6000FDC")]
	public void ThrowOnError() { }

	[Address(RVA = "0x10C6740", Offset = "0x10C6740", Length = "0x74")]
	[Token(Token = "0x6000FD9")]
	public bool TrySetCanceled() { }

	[Address(RVA = "0x10C67B4", Offset = "0x10C67B4", Length = "0xC0")]
	[Token(Token = "0x6000FDA")]
	public bool TrySetCanceled(OperationCanceledException error) { }

	[Address(RVA = "0x10C6544", Offset = "0x10C6544", Length = "0x158")]
	[Token(Token = "0x6000FD7")]
	public bool TrySetCompleted(T argument) { }

	[Address(RVA = "0x10C669C", Offset = "0x10C669C", Length = "0xA4")]
	[Token(Token = "0x6000FD8")]
	public bool TrySetCompleted() { }

	[Address(RVA = "0x10C6874", Offset = "0x10C6874", Length = "0xC0")]
	[Token(Token = "0x6000FDB")]
	public bool TrySetException(Exception error) { }

	[Address(RVA = "0x10C69D0", Offset = "0x10C69D0", Length = "0xB8")]
	[AsyncStateMachine(typeof(<WaitForCompletion>d__15))]
	[Token(Token = "0x6000FDD")]
	public Task<T> WaitForCompletion() { }

}

