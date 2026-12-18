namespace Firebase.Unity;

[Preserve]
[Token(Token = "0x2000009")]
internal class UnitySynchronizationContext : SynchronizationContext
{
	[CompilerGenerated]
	[Token(Token = "0x200000D")]
	private sealed class <>c__DisplayClass14_0
	{

		[Address(RVA = "0xEE38AC", Offset = "0xEE38AC", Length = "0x8")]
		[Token(Token = "0x6000029")]
		public <>c__DisplayClass14_0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200000E")]
	private sealed class <>c__DisplayClass14_1
	{

		[Address(RVA = "0xEE38B4", Offset = "0xEE38B4", Length = "0x8")]
		[Token(Token = "0x600002A")]
		public <>c__DisplayClass14_1() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200000F")]
	private sealed class <>c__DisplayClass16_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000019")]
		public SendOrPostCallback d; //Field offset: 0x10

		[Address(RVA = "0xEE338C", Offset = "0xEE338C", Length = "0x8")]
		[Token(Token = "0x600002B")]
		public <>c__DisplayClass16_0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000010")]
	private sealed class <>c__DisplayClass16_1
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400001A")]
		public ManualResetEvent newSignal; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400001B")]
		public <>c__DisplayClass16_0 CS$<>8__locals1; //Field offset: 0x18

		[Address(RVA = "0xEE3394", Offset = "0xEE3394", Length = "0x8")]
		[Token(Token = "0x600002C")]
		public <>c__DisplayClass16_1() { }

		[Address(RVA = "0xEE38BC", Offset = "0xEE38BC", Length = "0x104")]
		[Token(Token = "0x600002D")]
		internal void <Send>b__0(object x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200000C")]
	private sealed class <SignaledCoroutine>d__13
	{

	}

	[Token(Token = "0x200000A")]
	private class SynchronizationContextBehavoir : MonoBehaviour
	{
		[CompilerGenerated]
		[Token(Token = "0x200000B")]
		private sealed class <Start>d__3 : IEnumerator<Object>, IEnumerator, IDisposable
		{
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000012")]
			private int <>1__state; //Field offset: 0x10
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000013")]
			private object <>2__current; //Field offset: 0x18
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000014")]
			public SynchronizationContextBehavoir <>4__this; //Field offset: 0x20
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x4000015")]
			private Tuple<SendOrPostCallback, Object> <entry>5__1; //Field offset: 0x28
			[FieldOffset(Offset = "0x30")]
			[Token(Token = "0x4000016")]
			private Queue<Tuple`2<SendOrPostCallback, Object>> <>s__2; //Field offset: 0x30
			[FieldOffset(Offset = "0x38")]
			[Token(Token = "0x4000017")]
			private bool <>s__3; //Field offset: 0x38
			[FieldOffset(Offset = "0x40")]
			[Token(Token = "0x4000018")]
			private Exception <e>5__4; //Field offset: 0x40

			[Token(Token = "0x17000006")]
			private override object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[Address(RVA = "0xEE3864", Offset = "0xEE3864", Length = "0x8")]
				[DebuggerHidden]
				[Token(Token = "0x6000026")]
				private get { } //Length: 8
			}

			[Token(Token = "0x17000007")]
			private override object System.Collections.IEnumerator.Current
			{
				[Address(RVA = "0xEE38A4", Offset = "0xEE38A4", Length = "0x8")]
				[DebuggerHidden]
				[Token(Token = "0x6000028")]
				private get { } //Length: 8
			}

			[Address(RVA = "0xEE3494", Offset = "0xEE3494", Length = "0x28")]
			[DebuggerHidden]
			[Token(Token = "0x6000023")]
			public <Start>d__3(int <>1__state) { }

			[Address(RVA = "0xEE34C8", Offset = "0xEE34C8", Length = "0x39C")]
			[Token(Token = "0x6000025")]
			private override bool MoveNext() { }

			[Address(RVA = "0xEE3864", Offset = "0xEE3864", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000026")]
			private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

			[Address(RVA = "0xEE38A4", Offset = "0xEE38A4", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000028")]
			private override object System.Collections.IEnumerator.get_Current() { }

			[Address(RVA = "0xEE386C", Offset = "0xEE386C", Length = "0x38")]
			[DebuggerHidden]
			[Token(Token = "0x6000027")]
			private override void System.Collections.IEnumerator.Reset() { }

			[Address(RVA = "0xEE34C4", Offset = "0xEE34C4", Length = "0x4")]
			[DebuggerHidden]
			[Token(Token = "0x6000024")]
			private override void System.IDisposable.Dispose() { }

		}

		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000011")]
		private Queue<Tuple`2<SendOrPostCallback, Object>> callbackQueue; //Field offset: 0x20

		[Token(Token = "0x17000005")]
		public Queue<Tuple`2<SendOrPostCallback, Object>> CallbackQueue
		{
			[Address(RVA = "0xEE2D38", Offset = "0xEE2D38", Length = "0x78")]
			[Token(Token = "0x6000020")]
			 get { } //Length: 120
		}

		[Address(RVA = "0xEE34BC", Offset = "0xEE34BC", Length = "0x8")]
		[Token(Token = "0x6000022")]
		public SynchronizationContextBehavoir() { }

		[Address(RVA = "0xEE2D38", Offset = "0xEE2D38", Length = "0x78")]
		[Token(Token = "0x6000020")]
		public Queue<Tuple`2<SendOrPostCallback, Object>> get_CallbackQueue() { }

		[Address(RVA = "0xEE3434", Offset = "0xEE3434", Length = "0x60")]
		[IteratorStateMachine(typeof(<Start>d__3))]
		[Preserve]
		[Token(Token = "0x6000021")]
		private IEnumerator Start() { }

	}

	[Token(Token = "0x400000C")]
	private static UnitySynchronizationContext _instance; //Field offset: 0x0
	[Token(Token = "0x4000010")]
	private static Dictionary<Int32, ManualResetEvent> signalDictionary; //Field offset: 0x8
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400000D")]
	private Queue<Tuple`2<SendOrPostCallback, Object>> queue; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400000E")]
	private SynchronizationContextBehavoir behavior; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400000F")]
	private int mainThreadId; //Field offset: 0x28

	[Address(RVA = "0xEE339C", Offset = "0xEE339C", Length = "0x98")]
	[Token(Token = "0x600001F")]
	private static UnitySynchronizationContext() { }

	[Address(RVA = "0xEE2CAC", Offset = "0xEE2CAC", Length = "0x8C")]
	[Token(Token = "0x6000019")]
	private UnitySynchronizationContext(GameObject gameObject) { }

	[Address(RVA = "0xEE2DB0", Offset = "0xEE2DB0", Length = "0x8C")]
	[Token(Token = "0x600001A")]
	public static void Create(GameObject gameObject) { }

	[Address(RVA = "0xEE2E3C", Offset = "0xEE2E3C", Length = "0x58")]
	[Token(Token = "0x600001B")]
	public static void Destroy() { }

	[Address(RVA = "0xEE2E94", Offset = "0xEE2E94", Length = "0x240")]
	[Token(Token = "0x600001C")]
	private ManualResetEvent GetThreadEvent() { }

	[Address(RVA = "0xEE30D4", Offset = "0xEE30D4", Length = "0x154")]
	[Token(Token = "0x600001D")]
	public virtual void Post(SendOrPostCallback d, object state) { }

	[Address(RVA = "0xEE3228", Offset = "0xEE3228", Length = "0x164")]
	[Token(Token = "0x600001E")]
	public virtual void Send(SendOrPostCallback d, object state) { }

}

