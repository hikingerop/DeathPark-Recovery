namespace EuphoriaGames.DeathPark.Utility;

[Token(Token = "0x200030E")]
public static class ActionHelper
{
	[CompilerGenerated]
	[Token(Token = "0x200030F")]
	private sealed class <>c__DisplayClass0_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000CA3")]
		public float lastEventTime; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000CA4")]
		public float delay; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000CA5")]
		public Action<T> action; //Field offset: 0x0

		[Address(RVA = "0xF6BACC", Offset = "0xF6BACC", Length = "0x8")]
		[Token(Token = "0x60010B7")]
		public <>c__DisplayClass0_0`1() { }

		[Address(RVA = "0xF6BAD4", Offset = "0xF6BAD4", Length = "0x108")]
		[Token(Token = "0x60010B8")]
		internal void <Throttle>b__0(T arg) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000310")]
	private sealed class <>c__DisplayClass1_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000CA6")]
		public Action action; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000CA7")]
		public Action<Object> throttled; //Field offset: 0x18

		[Address(RVA = "0xEAEBC0", Offset = "0xEAEBC0", Length = "0x8")]
		[Token(Token = "0x60010B9")]
		public <>c__DisplayClass1_0() { }

		[Address(RVA = "0xEAEDC4", Offset = "0xEAEDC4", Length = "0x20")]
		[Token(Token = "0x60010BA")]
		internal void <Throttle>b__0(object _) { }

		[Address(RVA = "0xEAEDE4", Offset = "0xEAEDE4", Length = "0x24")]
		[Token(Token = "0x60010BB")]
		internal void <Throttle>b__1() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000311")]
	private sealed class <>c__DisplayClass2_0
	{
		[Token(Token = "0x2000312")]
		private struct <<Debounce>b__0>d : IAsyncStateMachine
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000CAB")]
			public int <>1__state; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000CAC")]
			public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000CAD")]
			public <>c__DisplayClass2_0<T> <>4__this; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000CAE")]
			public T arg; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000CAF")]
			private TaskAwaiter <>u__1; //Field offset: 0x0

			[Address(RVA = "0xF65C54", Offset = "0xF65C54", Length = "0x788")]
			[Token(Token = "0x60010BE")]
			private override void MoveNext() { }

			[Address(RVA = "0xF663DC", Offset = "0xF663DC", Length = "0x58")]
			[DebuggerHidden]
			[Token(Token = "0x60010BF")]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000CA8")]
		public CancellationTokenSource cancellation; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000CA9")]
		public float delay; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000CAA")]
		public Action<T> action; //Field offset: 0x0

		[Address(RVA = "0xF6DFF8", Offset = "0xF6DFF8", Length = "0x8")]
		[Token(Token = "0x60010BC")]
		public <>c__DisplayClass2_0`1() { }

		[Address(RVA = "0xF6E000", Offset = "0xF6E000", Length = "0x1C8")]
		[AsyncStateMachine(typeof(<<Debounce>b__0>d))]
		[Token(Token = "0x60010BD")]
		internal void <Debounce>b__0(T arg) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000313")]
	private sealed class <>c__DisplayClass3_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000CB0")]
		public Action action; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000CB1")]
		public Action<Object> debounced; //Field offset: 0x18

		[Address(RVA = "0xEAECFC", Offset = "0xEAECFC", Length = "0x8")]
		[Token(Token = "0x60010C0")]
		public <>c__DisplayClass3_0() { }

		[Address(RVA = "0xEAEE08", Offset = "0xEAEE08", Length = "0x20")]
		[Token(Token = "0x60010C1")]
		internal void <Debounce>b__0(object _) { }

		[Address(RVA = "0xEAEE28", Offset = "0xEAEE28", Length = "0x24")]
		[Token(Token = "0x60010C2")]
		internal void <Debounce>b__1() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000314")]
	private struct <RunAsync>d__4 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000CB2")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000CB3")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000CB4")]
		public Func<Task> func; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000CB5")]
		private YieldAwaiter <>u__1; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000CB6")]
		private TaskAwaiter <>u__2; //Field offset: 0x30

		[Address(RVA = "0xEAEE4C", Offset = "0xEAEE4C", Length = "0x324")]
		[Token(Token = "0x60010C3")]
		private override void MoveNext() { }

		[Address(RVA = "0xEAF170", Offset = "0xEAF170", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x60010C4")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	[Address(RVA = "0xEF0880", Offset = "0xEF0880", Length = "0xDC")]
	[Token(Token = "0x60010B4")]
	public static Action<T> Debounce(Action<T> action, float delay) { }

	[Address(RVA = "0xEAEBC8", Offset = "0xEAEBC8", Length = "0x134")]
	[Token(Token = "0x60010B5")]
	public static Action Debounce(Action action, float delay) { }

	[Address(RVA = "0xEAED04", Offset = "0xEAED04", Length = "0xC0")]
	[AsyncStateMachine(typeof(<RunAsync>d__4))]
	[Token(Token = "0x60010B6")]
	public static Task RunAsync(Func<Task> func) { }

	[Address(RVA = "0xEF095C", Offset = "0xEF095C", Length = "0xC8")]
	[Token(Token = "0x60010B2")]
	public static Action<T> Throttle(Action<T> action, float delay, bool leading) { }

	[Address(RVA = "0xEAEA84", Offset = "0xEAEA84", Length = "0x13C")]
	[Token(Token = "0x60010B3")]
	public static Action Throttle(Action action, float delay, bool leading) { }

}

