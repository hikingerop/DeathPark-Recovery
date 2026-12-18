namespace EuphoriaGames.DeathPark.Utils;

[Token(Token = "0x2000305")]
public class Promise
{
	[CompilerGenerated]
	[Token(Token = "0x2000306")]
	private struct <TryRejectAfterTimeout>d__3 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000C8B")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000C8C")]
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000C8D")]
		public int msTimeout; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000C8E")]
		public Promise<T> <>4__this; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000C8F")]
		private TaskAwaiter <>u__1; //Field offset: 0x0

		[Address(RVA = "0xF806E4", Offset = "0xF806E4", Length = "0x27C")]
		[Token(Token = "0x600108D")]
		private override void MoveNext() { }

		[Address(RVA = "0xF80960", Offset = "0xF80960", Length = "0xC")]
		[DebuggerHidden]
		[Token(Token = "0x600108E")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000C8A")]
	private readonly TaskCompletionSource<T> _taskCompletionSource; //Field offset: 0x0

	[Token(Token = "0x170002F4")]
	public Task<T> Task
	{
		[Address(RVA = "0x10340DC", Offset = "0x10340DC", Length = "0x18")]
		[Token(Token = "0x600108B")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x10340F4", Offset = "0x10340F4", Length = "0x68")]
	[Token(Token = "0x600108C")]
	public Promise`1() { }

	[Address(RVA = "0x10340BC", Offset = "0x10340BC", Length = "0x20")]
	[Token(Token = "0x600108A")]
	public void Cancel() { }

	[Address(RVA = "0x10340DC", Offset = "0x10340DC", Length = "0x18")]
	[Token(Token = "0x600108B")]
	public Task<T> get_Task() { }

	[Address(RVA = "0x103407C", Offset = "0x103407C", Length = "0x20")]
	[Token(Token = "0x6001088")]
	public void Reject(Exception exception) { }

	[Address(RVA = "0x1033F20", Offset = "0x1033F20", Length = "0xC4")]
	[Token(Token = "0x6001085")]
	public void Resolve(T result) { }

	[Address(RVA = "0x103409C", Offset = "0x103409C", Length = "0x20")]
	[Token(Token = "0x6001089")]
	public bool TryCancel() { }

	[Address(RVA = "0x103405C", Offset = "0x103405C", Length = "0x20")]
	[Token(Token = "0x6001087")]
	public bool TryReject(Exception exception) { }

	[Address(RVA = "0x1033FE4", Offset = "0x1033FE4", Length = "0x78")]
	[AsyncStateMachine(typeof(<TryRejectAfterTimeout>d__3))]
	[Token(Token = "0x6001086")]
	public void TryRejectAfterTimeout(int msTimeout) { }

	[Address(RVA = "0x1033E58", Offset = "0x1033E58", Length = "0xC8")]
	[Token(Token = "0x6001084")]
	public bool TryResolve(T result) { }

}

