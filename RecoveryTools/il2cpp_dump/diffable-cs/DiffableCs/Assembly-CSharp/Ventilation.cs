//Type is in global namespace

[Token(Token = "0x200009C")]
public class Ventilation : InteractWithInventoryItem
{
	[CompilerGenerated]
	[Token(Token = "0x200009D")]
	private sealed class <>c
	{
		[Token(Token = "0x40002BF")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40002C0")]
		public static Func<Boolean, Boolean> <>9__4_0; //Field offset: 0x8

		[Address(RVA = "0xE29D24", Offset = "0xE29D24", Length = "0x5C")]
		[Token(Token = "0x60002E5")]
		private static <>c() { }

		[Address(RVA = "0xE29D80", Offset = "0xE29D80", Length = "0x8")]
		[Token(Token = "0x60002E6")]
		public <>c() { }

		[Address(RVA = "0xE29D88", Offset = "0xE29D88", Length = "0x8")]
		[Token(Token = "0x60002E7")]
		internal bool <Start>b__4_0(bool x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200009E")]
	private sealed class <MoveVentilation>d__6 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002C1")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002C2")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40002C3")]
		public Ventilation <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40002C4")]
		private float <step>5__2; //Field offset: 0x28
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40002C5")]
		private float <t>5__3; //Field offset: 0x2C

		[Token(Token = "0x1700006D")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE29FBC", Offset = "0xE29FBC", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60002EB")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700006E")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE29FFC", Offset = "0xE29FFC", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60002ED")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE29C8C", Offset = "0xE29C8C", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60002E8")]
		public <MoveVentilation>d__6(int <>1__state) { }

		[Address(RVA = "0xE29D94", Offset = "0xE29D94", Length = "0x228")]
		[Token(Token = "0x60002EA")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE29FBC", Offset = "0xE29FBC", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60002EB")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE29FFC", Offset = "0xE29FFC", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60002ED")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE29FC4", Offset = "0xE29FC4", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60002EC")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE29D90", Offset = "0xE29D90", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60002E9")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x40002BB")]
	private float _speed; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40002BC")]
	private Vector3 _from; //Field offset: 0x78
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x40002BD")]
	private Vector3 _to; //Field offset: 0x84
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40002BE")]
	public float flipDirection; //Field offset: 0x90

	[Address(RVA = "0xE29CB4", Offset = "0xE29CB4", Length = "0x70")]
	[Token(Token = "0x60002E4")]
	public Ventilation() { }

	[Address(RVA = "0xE29C2C", Offset = "0xE29C2C", Length = "0x60")]
	[IteratorStateMachine(typeof(<MoveVentilation>d__6))]
	[Token(Token = "0x60002E3")]
	private IEnumerator MoveVentilation() { }

	[Address(RVA = "0xE29B30", Offset = "0xE29B30", Length = "0xFC")]
	[Token(Token = "0x60002E2")]
	public virtual bool Operate(InventoryCell item) { }

	[Address(RVA = "0xE299B8", Offset = "0xE299B8", Length = "0x178")]
	[Token(Token = "0x60002E1")]
	public virtual void Start() { }

}

