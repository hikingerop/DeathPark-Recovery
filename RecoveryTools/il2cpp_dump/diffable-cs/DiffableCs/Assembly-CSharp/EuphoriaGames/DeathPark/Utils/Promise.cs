namespace EuphoriaGames.DeathPark.Utils;

[Token(Token = "0x2000307")]
public class Promise
{
	[CompilerGenerated]
	[Token(Token = "0x2000308")]
	private struct <TryRejectAfterTimeout>d__2 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000C91")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000C92")]
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000C93")]
		public int msTimeout; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000C94")]
		public Promise <>4__this; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000C95")]
		private TaskAwaiter <>u__1; //Field offset: 0x38

		[Address(RVA = "0xEADB88", Offset = "0xEADB88", Length = "0x258")]
		[Token(Token = "0x6001097")]
		private override void MoveNext() { }

		[Address(RVA = "0xEADDE0", Offset = "0xEADDE0", Length = "0xC")]
		[DebuggerHidden]
		[Token(Token = "0x6001098")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000C90")]
	private readonly TaskCompletionSource<Object> _taskCompletionSource; //Field offset: 0x10

	[Token(Token = "0x170002F5")]
	public Task Task
	{
		[Address(RVA = "0xEADAC4", Offset = "0xEADAC4", Length = "0x48")]
		[Token(Token = "0x6001095")]
		 get { } //Length: 72
	}

	[Address(RVA = "0xEADB0C", Offset = "0xEADB0C", Length = "0x7C")]
	[Token(Token = "0x6001096")]
	public Promise() { }

	[Address(RVA = "0xEADA74", Offset = "0xEADA74", Length = "0x50")]
	[Token(Token = "0x6001094")]
	public void Cancel() { }

	[Address(RVA = "0xEADAC4", Offset = "0xEADAC4", Length = "0x48")]
	[Token(Token = "0x6001095")]
	public Task get_Task() { }

	[Address(RVA = "0xEAD9C4", Offset = "0xEAD9C4", Length = "0x58")]
	[Token(Token = "0x6001092")]
	public void Reject(Exception exception) { }

	[Address(RVA = "0xEAD970", Offset = "0xEAD970", Length = "0x54")]
	[Token(Token = "0x6001091")]
	public void Resolve() { }

	[Address(RVA = "0xEADA1C", Offset = "0xEADA1C", Length = "0x58")]
	[Token(Token = "0x6001093")]
	public bool TryReject(Exception exception) { }

	[Address(RVA = "0xEAD8D4", Offset = "0xEAD8D4", Length = "0x9C")]
	[AsyncStateMachine(typeof(<TryRejectAfterTimeout>d__2))]
	[Token(Token = "0x6001090")]
	public void TryRejectAfterTimeout(int msTimeout) { }

	[Address(RVA = "0xEAD880", Offset = "0xEAD880", Length = "0x54")]
	[Token(Token = "0x600108F")]
	public bool TryResolve() { }

}

