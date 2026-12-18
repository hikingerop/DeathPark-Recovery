//Type is in global namespace

[Token(Token = "0x2000082")]
public class Horse : InteractWithInventoryItem
{
	[CompilerGenerated]
	[Token(Token = "0x2000083")]
	private sealed class <>c
	{
		[Token(Token = "0x4000250")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000251")]
		public static Func<Boolean, Boolean> <>9__7_0; //Field offset: 0x8

		[Address(RVA = "0xE258E4", Offset = "0xE258E4", Length = "0x5C")]
		[Token(Token = "0x6000262")]
		private static <>c() { }

		[Address(RVA = "0xE25940", Offset = "0xE25940", Length = "0x8")]
		[Token(Token = "0x6000263")]
		public <>c() { }

		[Address(RVA = "0xE25948", Offset = "0xE25948", Length = "0x8")]
		[Token(Token = "0x6000264")]
		internal bool <Start>b__7_0(bool x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000084")]
	private sealed class <WashHorse>d__9 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000252")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000253")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000254")]
		public Horse <>4__this; //Field offset: 0x20

		[Token(Token = "0x1700005B")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE25C10", Offset = "0xE25C10", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000268")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700005C")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE25C50", Offset = "0xE25C50", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600026A")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE25578", Offset = "0xE25578", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000265")]
		public <WashHorse>d__9(int <>1__state) { }

		[Address(RVA = "0xE25954", Offset = "0xE25954", Length = "0x2BC")]
		[Token(Token = "0x6000267")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE25C10", Offset = "0xE25C10", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000268")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE25C50", Offset = "0xE25C50", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600026A")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE25C18", Offset = "0xE25C18", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000269")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE25950", Offset = "0xE25950", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000266")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x71")]
	[Token(Token = "0x4000249")]
	private bool _isSkip; //Field offset: 0x71
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400024A")]
	private Renderer m_Renderer; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400024B")]
	public Material code; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x400024C")]
	public PlayableDirector directorHorse; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400024D")]
	public PlayableDirector directorHorsePenny; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400024E")]
	public Camera cameraHorse; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x400024F")]
	public Button skip; //Field offset: 0xA0

	[Address(RVA = "0xE25884", Offset = "0xE25884", Length = "0x60")]
	[Token(Token = "0x6000261")]
	public Horse() { }

	[Address(RVA = "0xE255A0", Offset = "0xE255A0", Length = "0x150")]
	[Token(Token = "0x600025F")]
	private void CutsceneStopped(PlayableDirector obj) { }

	[Address(RVA = "0xE256F0", Offset = "0xE256F0", Length = "0x194")]
	[Token(Token = "0x6000260")]
	private void OnSkipClick() { }

	[Address(RVA = "0xE25388", Offset = "0xE25388", Length = "0x190")]
	[Token(Token = "0x600025D")]
	public virtual bool Operate(InventoryCell item) { }

	[Address(RVA = "0xE25144", Offset = "0xE25144", Length = "0x244")]
	[Token(Token = "0x600025C")]
	public virtual void Start() { }

	[Address(RVA = "0xE25518", Offset = "0xE25518", Length = "0x60")]
	[IteratorStateMachine(typeof(<WashHorse>d__9))]
	[Token(Token = "0x600025E")]
	private IEnumerator WashHorse() { }

}

