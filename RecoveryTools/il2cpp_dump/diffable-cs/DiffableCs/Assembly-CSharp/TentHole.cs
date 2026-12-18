//Type is in global namespace

[Token(Token = "0x2000091")]
public class TentHole : InteractWithInventoryItem
{
	[CompilerGenerated]
	[Token(Token = "0x2000092")]
	private sealed class <>c
	{
		[Token(Token = "0x400029A")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400029B")]
		public static Func<Boolean, Boolean> <>9__1_0; //Field offset: 0x8

		[Address(RVA = "0xE2814C", Offset = "0xE2814C", Length = "0x5C")]
		[Token(Token = "0x60002B1")]
		private static <>c() { }

		[Address(RVA = "0xE281A8", Offset = "0xE281A8", Length = "0x8")]
		[Token(Token = "0x60002B2")]
		public <>c() { }

		[Address(RVA = "0xE281B0", Offset = "0xE281B0", Length = "0x8")]
		[Token(Token = "0x60002B3")]
		internal bool <Start>b__1_0(bool x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000093")]
	private sealed class <CutTentHole>d__3 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400029C")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400029D")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400029E")]
		public TentHole <>4__this; //Field offset: 0x20

		[Token(Token = "0x17000067")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE28274", Offset = "0xE28274", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60002B7")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000068")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE282B4", Offset = "0xE282B4", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60002B9")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE280C4", Offset = "0xE280C4", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60002B4")]
		public <CutTentHole>d__3(int <>1__state) { }

		[Address(RVA = "0xE281BC", Offset = "0xE281BC", Length = "0xB8")]
		[Token(Token = "0x60002B6")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE28274", Offset = "0xE28274", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60002B7")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE282B4", Offset = "0xE282B4", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60002B9")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE2827C", Offset = "0xE2827C", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60002B8")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE281B8", Offset = "0xE281B8", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60002B5")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000299")]
	private Renderer m_Renderer; //Field offset: 0x78

	[Address(RVA = "0xE280EC", Offset = "0xE280EC", Length = "0x60")]
	[Token(Token = "0x60002B0")]
	public TentHole() { }

	[Address(RVA = "0xE28064", Offset = "0xE28064", Length = "0x60")]
	[IteratorStateMachine(typeof(<CutTentHole>d__3))]
	[Token(Token = "0x60002AF")]
	private IEnumerator CutTentHole() { }

	[Address(RVA = "0xE27EE8", Offset = "0xE27EE8", Length = "0x17C")]
	[Token(Token = "0x60002AE")]
	public virtual bool Operate(InventoryCell item) { }

	[Address(RVA = "0xE27D90", Offset = "0xE27D90", Length = "0x158")]
	[Token(Token = "0x60002AD")]
	public virtual void Start() { }

}

