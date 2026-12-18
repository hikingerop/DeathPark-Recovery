namespace System.Runtime.CompilerServices;

[IsReadOnly]
[Token(Token = "0x2000466")]
public struct TaskAwaiter : ICriticalNotifyCompletion
{
	[CompilerGenerated]
	[Token(Token = "0x2000467")]
	private sealed class <>c__DisplayClass11_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40011BC")]
		public Task task; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40011BD")]
		public Action continuation; //Field offset: 0x18

		[Address(RVA = "0x11DB460", Offset = "0x11DB460", Length = "0x8")]
		[Token(Token = "0x6002041")]
		public <>c__DisplayClass11_0() { }

		[Address(RVA = "0x11DB468", Offset = "0x11DB468", Length = "0x174")]
		[Token(Token = "0x6002042")]
		internal void <OutputWaitEtwEvents>b__0() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40011BB")]
	internal readonly Task m_task; //Field offset: 0x0

	[Token(Token = "0x17000403")]
	public bool IsCompleted
	{
		[Address(RVA = "0x11DAFD8", Offset = "0x11DAFD8", Length = "0x18")]
		[Token(Token = "0x6002039")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x11DAFD0", Offset = "0x11DAFD0", Length = "0x8")]
	[Token(Token = "0x6002038")]
	internal TaskAwaiter(Task task) { }

	[Address(RVA = "0x11DAFD8", Offset = "0x11DAFD8", Length = "0x18")]
	[Token(Token = "0x6002039")]
	public bool get_IsCompleted() { }

	[Address(RVA = "0x11DB0A0", Offset = "0x11DB0A0", Length = "0x8")]
	[StackTraceHidden]
	[Token(Token = "0x600203B")]
	public void GetResult() { }

	[Address(RVA = "0x11DB0F4", Offset = "0x11DB0F4", Length = "0x60")]
	[StackTraceHidden]
	[Token(Token = "0x600203D")]
	private static void HandleNonSuccessAndDebuggerNotification(Task task) { }

	[Address(RVA = "0x11DAFF0", Offset = "0x11DAFF0", Length = "0xB0")]
	[Token(Token = "0x600203F")]
	internal static void OnCompletedInternal(Task task, Action continuation, bool continueOnCapturedContext, bool flowExecutionContext) { }

	[Address(RVA = "0x11DB288", Offset = "0x11DB288", Length = "0x1D8")]
	[Token(Token = "0x6002040")]
	private static Action OutputWaitEtwEvents(Task task, Action continuation) { }

	[Address(RVA = "0x11DB154", Offset = "0x11DB154", Length = "0x134")]
	[StackTraceHidden]
	[Token(Token = "0x600203E")]
	private static void ThrowForNonSuccess(Task task) { }

	[Address(RVA = "0x11DAE24", Offset = "0x11DAE24", Length = "0x10")]
	[Token(Token = "0x600203A")]
	public override void UnsafeOnCompleted(Action continuation) { }

	[Address(RVA = "0x11DB0A8", Offset = "0x11DB0A8", Length = "0x4C")]
	[StackTraceHidden]
	[Token(Token = "0x600203C")]
	internal static void ValidateEnd(Task task) { }

}

