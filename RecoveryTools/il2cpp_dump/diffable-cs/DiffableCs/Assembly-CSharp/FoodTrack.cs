//Type is in global namespace

[Token(Token = "0x200007F")]
public class FoodTrack : InteractWithInventoryItem
{
	[CompilerGenerated]
	[Token(Token = "0x2000080")]
	private sealed class <>c
	{
		[Token(Token = "0x4000243")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000244")]
		public static Func<Boolean, Boolean> <>9__3_0; //Field offset: 0x8

		[Address(RVA = "0xE24F9C", Offset = "0xE24F9C", Length = "0x5C")]
		[Token(Token = "0x6000253")]
		private static <>c() { }

		[Address(RVA = "0xE24FF8", Offset = "0xE24FF8", Length = "0x8")]
		[Token(Token = "0x6000254")]
		public <>c() { }

		[Address(RVA = "0xE25000", Offset = "0xE25000", Length = "0x8")]
		[Token(Token = "0x6000255")]
		internal bool <Start>b__3_0(bool x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000081")]
	private sealed class <Rotate>d__5 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000245")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000246")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000247")]
		public FoodTrack <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000248")]
		private float <elapsed>5__2; //Field offset: 0x28

		[Token(Token = "0x17000059")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE250FC", Offset = "0xE250FC", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000259")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700005A")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE2513C", Offset = "0xE2513C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600025B")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE24F0C", Offset = "0xE24F0C", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000256")]
		public <Rotate>d__5(int <>1__state) { }

		[Address(RVA = "0xE2500C", Offset = "0xE2500C", Length = "0xF0")]
		[Token(Token = "0x6000258")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE250FC", Offset = "0xE250FC", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000259")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE2513C", Offset = "0xE2513C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600025B")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE25104", Offset = "0xE25104", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x600025A")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE25008", Offset = "0xE25008", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000257")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4000240")]
	private float _speed; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000241")]
	private Quaternion _from; //Field offset: 0x78
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000242")]
	private Quaternion _to; //Field offset: 0x88

	[Address(RVA = "0xE24F34", Offset = "0xE24F34", Length = "0x68")]
	[Token(Token = "0x6000252")]
	public FoodTrack() { }

	[Address(RVA = "0xE24DE4", Offset = "0xE24DE4", Length = "0xC8")]
	[Token(Token = "0x6000250")]
	public virtual bool Operate(InventoryCell item) { }

	[Address(RVA = "0xE24EAC", Offset = "0xE24EAC", Length = "0x60")]
	[IteratorStateMachine(typeof(<Rotate>d__5))]
	[Token(Token = "0x6000251")]
	private IEnumerator Rotate() { }

	[Address(RVA = "0xE24B58", Offset = "0xE24B58", Length = "0x28C")]
	[Token(Token = "0x600024F")]
	public virtual void Start() { }

}

