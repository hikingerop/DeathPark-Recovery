namespace UnityEngine.ProBuilder.Poly2Tri;

[DefaultMember("Item")]
[Token(Token = "0x2000018")]
internal struct FixedArray3 : IEnumerable<T>, IEnumerable
{
	[CompilerGenerated]
	[Token(Token = "0x2000019")]
	private sealed class <Enumerate>d__10 : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000044")]
		private int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000045")]
		private T <>2__current; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000046")]
		private int <>l__initialThreadId; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000047")]
		public FixedArray3<T> <>4__this; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000048")]
		public FixedArray3<T> <>3__<>4__this; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000049")]
		private int <i>5__2; //Field offset: 0x0

		[Token(Token = "0x1700001C")]
		private override T System.Collections.Generic.IEnumerator<T>.Current
		{
			[Address(RVA = "0xF74B54", Offset = "0xF74B54", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60000A3")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700001D")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xF74B90", Offset = "0xF74B90", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60000A5")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xF74AA0", Offset = "0xF74AA0", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x60000A0")]
		public <Enumerate>d__10(int <>1__state) { }

		[Address(RVA = "0xF74AD8", Offset = "0xF74AD8", Length = "0x7C")]
		[Token(Token = "0x60000A2")]
		private override bool MoveNext() { }

		[Address(RVA = "0xF74B98", Offset = "0xF74B98", Length = "0x98")]
		[DebuggerHidden]
		[Token(Token = "0x60000A6")]
		private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		[Address(RVA = "0xF74B54", Offset = "0xF74B54", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60000A3")]
		private override T System.Collections.Generic.IEnumerator<T>.get_Current() { }

		[Address(RVA = "0xF74C30", Offset = "0xF74C30", Length = "0x10")]
		[DebuggerHidden]
		[Token(Token = "0x60000A7")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0xF74B90", Offset = "0xF74B90", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60000A5")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xF74B5C", Offset = "0xF74B5C", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x60000A4")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xF74AD4", Offset = "0xF74AD4", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60000A1")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000041")]
	public T _0; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000042")]
	public T _1; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000043")]
	public T _2; //Field offset: 0x0

	[Token(Token = "0x1700001B")]
	public T Item
	{
		[Address(RVA = "0xFECE28", Offset = "0xFECE28", Length = "0x5C")]
		[Token(Token = "0x6000098")]
		 get { } //Length: 92
		[Address(RVA = "0xFECE84", Offset = "0xFECE84", Length = "0x5C")]
		[Token(Token = "0x6000099")]
		 set { } //Length: 92
	}

	[Address(RVA = "0xFECFC8", Offset = "0xFECFC8", Length = "0xC")]
	[Token(Token = "0x600009C")]
	public void Clear() { }

	[Address(RVA = "0xFECEE0", Offset = "0xFECEE0", Length = "0x78")]
	[Token(Token = "0x600009A")]
	public bool Contains(T value) { }

	[Address(RVA = "0xFECFD4", Offset = "0xFECFD4", Length = "0xA4")]
	[IteratorStateMachine(typeof(<Enumerate>d__10))]
	[Token(Token = "0x600009D")]
	private IEnumerable<T> Enumerate() { }

	[Address(RVA = "0xFECE28", Offset = "0xFECE28", Length = "0x5C")]
	[Token(Token = "0x6000098")]
	public T get_Item(int index) { }

	[Address(RVA = "0xFED078", Offset = "0xFED078", Length = "0xD8")]
	[Token(Token = "0x600009E")]
	public override IEnumerator<T> GetEnumerator() { }

	[Address(RVA = "0xFECF58", Offset = "0xFECF58", Length = "0x70")]
	[Token(Token = "0x600009B")]
	public int IndexOf(T value) { }

	[Address(RVA = "0xFECE84", Offset = "0xFECE84", Length = "0x5C")]
	[Token(Token = "0x6000099")]
	public void set_Item(int index, T value) { }

	[Address(RVA = "0xFED150", Offset = "0xFED150", Length = "0x38")]
	[Token(Token = "0x600009F")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

