namespace System.Linq;

[Token(Token = "0x200003A")]
internal abstract class OrderedEnumerable : IOrderedEnumerable<TElement>, IEnumerable<TElement>, IEnumerable
{
	[CompilerGenerated]
	[Token(Token = "0x200003B")]
	private sealed class <GetEnumerator>d__1 : IEnumerator<TElement>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000B2")]
		private int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000B3")]
		private TElement <>2__current; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000B4")]
		public OrderedEnumerable<TElement> <>4__this; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000B5")]
		private Buffer<TElement> <buffer>5__2; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000B6")]
		private Int32[] <map>5__3; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000B7")]
		private int <i>5__4; //Field offset: 0x0

		[Token(Token = "0x17000031")]
		private override TElement System.Collections.Generic.IEnumerator<TElement>.Current
		{
			[Address(RVA = "0xF77414", Offset = "0xF77414", Length = "0x44")]
			[DebuggerHidden]
			[Token(Token = "0x6000171")]
			private get { } //Length: 68
		}

		[Token(Token = "0x17000032")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xF7748C", Offset = "0xF7748C", Length = "0xA4")]
			[DebuggerHidden]
			[Token(Token = "0x6000173")]
			private get { } //Length: 164
		}

		[Address(RVA = "0xF76F58", Offset = "0xF76F58", Length = "0x54")]
		[DebuggerHidden]
		[Token(Token = "0x600016E")]
		public <GetEnumerator>d__1(int <>1__state) { }

		[Address(RVA = "0xF76FB0", Offset = "0xF76FB0", Length = "0x464")]
		[Token(Token = "0x6000170")]
		private override bool MoveNext() { }

		[Address(RVA = "0xF77414", Offset = "0xF77414", Length = "0x44")]
		[DebuggerHidden]
		[Token(Token = "0x6000171")]
		private override TElement System.Collections.Generic.IEnumerator<TElement>.get_Current() { }

		[Address(RVA = "0xF7748C", Offset = "0xF7748C", Length = "0xA4")]
		[DebuggerHidden]
		[Token(Token = "0x6000173")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xF77458", Offset = "0xF77458", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x6000172")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xF76FAC", Offset = "0xF76FAC", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600016F")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000B1")]
	internal IEnumerable<TElement> source; //Field offset: 0x0

	[Address(RVA = "0x102BBD0", Offset = "0x102BBD0", Length = "0x8")]
	[Token(Token = "0x600016D")]
	protected OrderedEnumerable`1() { }

	[Token(Token = "0x600016A")]
	internal abstract EnumerableSorter<TElement> GetEnumerableSorter(EnumerableSorter<TElement> next) { }

	[Address(RVA = "0x102BB24", Offset = "0x102BB24", Length = "0x9C")]
	[IteratorStateMachine(typeof(<GetEnumerator>d__1))]
	[Token(Token = "0x6000169")]
	public override IEnumerator<TElement> GetEnumerator() { }

	[Address(RVA = "0x102BBC0", Offset = "0x102BBC0", Length = "0x10")]
	[Token(Token = "0x600016B")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0xEED894", Offset = "0xEED894", Length = "0x98")]
	[Token(Token = "0x600016C")]
	private override IOrderedEnumerable<TElement> System.Linq.IOrderedEnumerable<TElement>.CreateOrderedEnumerable(Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending) { }

}

