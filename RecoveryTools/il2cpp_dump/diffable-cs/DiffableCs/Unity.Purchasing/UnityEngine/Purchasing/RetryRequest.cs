namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200008B")]
internal class RetryRequest : IRetryRequest
{
	[CompilerGenerated]
	[Token(Token = "0x200008C")]
	private sealed class <>c__DisplayClass7_0
	{
		[Token(Token = "0x200008D")]
		private struct <<RunTaskOnMainThread>g__RunRequestAndSetResult|0>d : IAsyncStateMachine
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000DF")]
			public int <>1__state; //Field offset: 0x0
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40000E0")]
			public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
			[FieldOffset(Offset = "0x28")]
			[Nullable(0)]
			[Token(Token = "0x40000E1")]
			public <>c__DisplayClass7_0 <>4__this; //Field offset: 0x28
			[FieldOffset(Offset = "0x30")]
			[Nullable(0)]
			[Token(Token = "0x40000E2")]
			private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x30

			[Address(RVA = "0x188EA80", Offset = "0x188EA80", Length = "0x244")]
			[Token(Token = "0x60001BA")]
			private override void MoveNext() { }

			[Address(RVA = "0x188ECC4", Offset = "0x188ECC4", Length = "0xC")]
			[DebuggerHidden]
			[Token(Token = "0x60001BB")]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		[FieldOffset(Offset = "0x10")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		[Token(Token = "0x40000DD")]
		public Func<Task`1<Boolean>> function; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Nullable(0)]
		[Token(Token = "0x40000DE")]
		public TaskCompletionSource<Boolean> completionSource; //Field offset: 0x18

		[Address(RVA = "0x188E6D8", Offset = "0x188E6D8", Length = "0x8")]
		[Token(Token = "0x60001B8")]
		public <>c__DisplayClass7_0() { }

		[Address(RVA = "0x188E9F0", Offset = "0x188E9F0", Length = "0x90")]
		[AsyncStateMachine(typeof(<<RunTaskOnMainThread>g__RunRequestAndSetResult|0>d))]
		[Token(Token = "0x60001B9")]
		internal void <RunTaskOnMainThread>g__RunRequestAndSetResult|0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200008E")]
	private struct <InvokeFromMainThread>d__8 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000E3")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Nullable(0)]
		[Token(Token = "0x40000E4")]
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Nullable(0)]
		[Token(Token = "0x40000E5")]
		public RetryRequest <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Nullable(0)]
		[Token(Token = "0x40000E6")]
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x28

		[Address(RVA = "0x188ECD0", Offset = "0x188ECD0", Length = "0x274")]
		[Token(Token = "0x60001BC")]
		private override void MoveNext() { }

		[Address(RVA = "0x188EF44", Offset = "0x188EF44", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x60001BD")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200008F")]
	private struct <Retry>d__10 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000E7")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Nullable(0)]
		[Token(Token = "0x40000E8")]
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Nullable(0)]
		[Token(Token = "0x40000E9")]
		public IRetryableRequestFailureDescription requestFailureDescription; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Nullable(0)]
		[Token(Token = "0x40000EA")]
		public RetryRequest <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Nullable(0)]
		[Token(Token = "0x40000EB")]
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x30

		[Address(RVA = "0x188EFC0", Offset = "0x188EFC0", Length = "0x340")]
		[Token(Token = "0x60001BE")]
		private override void MoveNext() { }

		[Address(RVA = "0x188F300", Offset = "0x188F300", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x60001BF")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000090")]
	private struct <RetryFromMainThread>d__11 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000EC")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Nullable(0)]
		[Token(Token = "0x40000ED")]
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Nullable(0)]
		[Token(Token = "0x40000EE")]
		public RetryRequest <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Nullable(0)]
		[Token(Token = "0x40000EF")]
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x28

		[Address(RVA = "0x188F37C", Offset = "0x188F37C", Length = "0x35C")]
		[Token(Token = "0x60001C0")]
		private override void MoveNext() { }

		[Address(RVA = "0x188F6D8", Offset = "0x188F6D8", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x60001C1")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000D8")]
	private float m_StartTime; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40000D9")]
	private int m_NumberOfAttempts; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000DA")]
	private readonly Action m_Request; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000DB")]
	private readonly IRetryPolicy m_RetryPolicy; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000DC")]
	private readonly IUtil m_Util; //Field offset: 0x28

	[Address(RVA = "0x188E494", Offset = "0x188E494", Length = "0x3C")]
	[Token(Token = "0x60001B1")]
	public RetryRequest(Action request, IRetryPolicy retryPolicy, IUtil util) { }

	[Address(RVA = "0x188E7CC", Offset = "0x188E7CC", Length = "0x40")]
	[Token(Token = "0x60001B5")]
	private void FirstTry() { }

	[Address(RVA = "0x188E4D0", Offset = "0x188E4D0", Length = "0x80")]
	[Token(Token = "0x60001B2")]
	public override Task<Boolean> Invoke() { }

	[Address(RVA = "0x188E6E0", Offset = "0x188E6E0", Length = "0xEC")]
	[AsyncStateMachine(typeof(<InvokeFromMainThread>d__8))]
	[Token(Token = "0x60001B4")]
	private Task<Boolean> InvokeFromMainThread() { }

	[Address(RVA = "0x188E80C", Offset = "0x188E80C", Length = "0xF8")]
	[AsyncStateMachine(typeof(<Retry>d__10))]
	[Token(Token = "0x60001B6")]
	public override Task<Boolean> Retry(IRetryableRequestFailureDescription requestFailureDescription) { }

	[Address(RVA = "0x188E904", Offset = "0x188E904", Length = "0xEC")]
	[AsyncStateMachine(typeof(<RetryFromMainThread>d__11))]
	[Token(Token = "0x60001B7")]
	private Task<Boolean> RetryFromMainThread() { }

	[Address(RVA = "0x188E550", Offset = "0x188E550", Length = "0x188")]
	[Token(Token = "0x60001B3")]
	public Task<Boolean> RunTaskOnMainThread(Func<Task`1<Boolean>> function) { }

}

