namespace System.Linq;

[DefaultMember("Item")]
[Token(Token = "0x2000033")]
public class Lookup : IEnumerable<IGrouping`2<TKey, TElement>>, IEnumerable
{
	[CompilerGenerated]
	[Token(Token = "0x2000036")]
	private sealed class <GetEnumerator>d__12 : IEnumerator<IGrouping`2<TKey, TElement>>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000A1")]
		private int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000A2")]
		private IGrouping<TKey, TElement> <>2__current; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000A3")]
		public Lookup<TKey, TElement> <>4__this; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000A4")]
		private Grouping<TKey, TElement> <g>5__2; //Field offset: 0x0

		[Token(Token = "0x1700002F")]
		private override IGrouping<TKey, TElement> System.Collections.Generic.IEnumerator<System.Linq.IGrouping<TKey,TElement>>.Current
		{
			[Address(RVA = "0xF775F4", Offset = "0xF775F4", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600015E")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000030")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xF77630", Offset = "0xF77630", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000160")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xF77530", Offset = "0xF77530", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x600015B")]
		public <GetEnumerator>d__12(int <>1__state) { }

		[Address(RVA = "0xF7755C", Offset = "0xF7755C", Length = "0x98")]
		[Token(Token = "0x600015D")]
		private override bool MoveNext() { }

		[Address(RVA = "0xF775F4", Offset = "0xF775F4", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600015E")]
		private override IGrouping<TKey, TElement> System.Collections.Generic.IEnumerator<System.Linq.IGrouping<TKey,TElement>>.get_Current() { }

		[Address(RVA = "0xF77630", Offset = "0xF77630", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000160")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xF775FC", Offset = "0xF775FC", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x600015F")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xF77558", Offset = "0xF77558", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600015C")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x2000034")]
	public class Grouping : IGrouping<TKey, TElement>, IEnumerable<TElement>, IEnumerable, IList<TElement>, ICollection<TElement>
	{
		[CompilerGenerated]
		[Token(Token = "0x2000035")]
		private sealed class <GetEnumerator>d__7 : IEnumerator<TElement>, IDisposable, IEnumerator
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400009D")]
			private int <>1__state; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400009E")]
			private TElement <>2__current; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400009F")]
			public Grouping<TKey, TElement> <>4__this; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000A0")]
			private int <i>5__2; //Field offset: 0x0

			[Token(Token = "0x1700002D")]
			private override TElement System.Collections.Generic.IEnumerator<TElement>.Current
			{
				[Address(RVA = "0xF78A24", Offset = "0xF78A24", Length = "0x44")]
				[DebuggerHidden]
				[Token(Token = "0x6000158")]
				private get { } //Length: 68
			}

			[Token(Token = "0x1700002E")]
			private override object System.Collections.IEnumerator.Current
			{
				[Address(RVA = "0xF78A9C", Offset = "0xF78A9C", Length = "0xA4")]
				[DebuggerHidden]
				[Token(Token = "0x600015A")]
				private get { } //Length: 164
			}

			[Address(RVA = "0xF78714", Offset = "0xF78714", Length = "0x54")]
			[DebuggerHidden]
			[Token(Token = "0x6000155")]
			public <GetEnumerator>d__7(int <>1__state) { }

			[Address(RVA = "0xF7876C", Offset = "0xF7876C", Length = "0x2B8")]
			[Token(Token = "0x6000157")]
			private override bool MoveNext() { }

			[Address(RVA = "0xF78A24", Offset = "0xF78A24", Length = "0x44")]
			[DebuggerHidden]
			[Token(Token = "0x6000158")]
			private override TElement System.Collections.Generic.IEnumerator<TElement>.get_Current() { }

			[Address(RVA = "0xF78A9C", Offset = "0xF78A9C", Length = "0xA4")]
			[DebuggerHidden]
			[Token(Token = "0x600015A")]
			private override object System.Collections.IEnumerator.get_Current() { }

			[Address(RVA = "0xF78A68", Offset = "0xF78A68", Length = "0x34")]
			[DebuggerHidden]
			[Token(Token = "0x6000159")]
			private override void System.Collections.IEnumerator.Reset() { }

			[Address(RVA = "0xF78768", Offset = "0xF78768", Length = "0x4")]
			[DebuggerHidden]
			[Token(Token = "0x6000156")]
			private override void System.IDisposable.Dispose() { }

		}

		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000097")]
		internal TKey key; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000098")]
		internal int hashCode; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000099")]
		internal TElement[] elements; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400009A")]
		internal int count; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400009B")]
		internal Grouping<TKey, TElement> hashNext; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400009C")]
		internal Grouping<TKey, TElement> next; //Field offset: 0x0

		[Token(Token = "0x17000029")]
		public override TKey Key
		{
			[Address(RVA = "0xFF3BFC", Offset = "0xFF3BFC", Length = "0x40")]
			[Token(Token = "0x6000147")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700002A")]
		private override int System.Collections.Generic.ICollection<TElement>.Count
		{
			[Address(RVA = "0xFF3C3C", Offset = "0xFF3C3C", Length = "0x28")]
			[Token(Token = "0x6000148")]
			private get { } //Length: 40
		}

		[Token(Token = "0x1700002B")]
		private override bool System.Collections.Generic.ICollection<TElement>.IsReadOnly
		{
			[Address(RVA = "0xFF3C64", Offset = "0xFF3C64", Length = "0x8")]
			[Token(Token = "0x6000149")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700002C")]
		private override TElement System.Collections.Generic.IList<TElement>.Item
		{
			[Address(RVA = "0xFF3FD8", Offset = "0xFF3FD8", Length = "0xCC")]
			[Token(Token = "0x6000152")]
			private get { } //Length: 204
			[Address(RVA = "0xFF40A4", Offset = "0xFF40A4", Length = "0x18")]
			[Token(Token = "0x6000153")]
			private set { } //Length: 24
		}

		[Address(RVA = "0xFF40BC", Offset = "0xFF40BC", Length = "0x8")]
		[Token(Token = "0x6000154")]
		public Grouping() { }

		[Address(RVA = "0xFF3958", Offset = "0xFF3958", Length = "0x1F8")]
		[Token(Token = "0x6000144")]
		internal void Add(TElement element) { }

		[Address(RVA = "0xFF3BFC", Offset = "0xFF3BFC", Length = "0x40")]
		[Token(Token = "0x6000147")]
		public override TKey get_Key() { }

		[Address(RVA = "0xFF3B50", Offset = "0xFF3B50", Length = "0x9C")]
		[IteratorStateMachine(typeof(<GetEnumerator>d__7))]
		[Token(Token = "0x6000145")]
		public override IEnumerator<TElement> GetEnumerator() { }

		[Address(RVA = "0xFF3C6C", Offset = "0xFF3C6C", Length = "0x18")]
		[Token(Token = "0x600014A")]
		private override void System.Collections.Generic.ICollection<TElement>.Add(TElement item) { }

		[Address(RVA = "0xFF3C84", Offset = "0xFF3C84", Length = "0x18")]
		[Token(Token = "0x600014B")]
		private override void System.Collections.Generic.ICollection<TElement>.Clear() { }

		[Address(RVA = "0xFF3C9C", Offset = "0xFF3C9C", Length = "0x140")]
		[Token(Token = "0x600014C")]
		private override bool System.Collections.Generic.ICollection<TElement>.Contains(TElement item) { }

		[Address(RVA = "0xFF3DDC", Offset = "0xFF3DDC", Length = "0x7C")]
		[Token(Token = "0x600014D")]
		private override void System.Collections.Generic.ICollection<TElement>.CopyTo(TElement[] array, int arrayIndex) { }

		[Address(RVA = "0xFF3C3C", Offset = "0xFF3C3C", Length = "0x28")]
		[Token(Token = "0x6000148")]
		private override int System.Collections.Generic.ICollection<TElement>.get_Count() { }

		[Address(RVA = "0xFF3C64", Offset = "0xFF3C64", Length = "0x8")]
		[Token(Token = "0x6000149")]
		private override bool System.Collections.Generic.ICollection<TElement>.get_IsReadOnly() { }

		[Address(RVA = "0xFF3E58", Offset = "0xFF3E58", Length = "0x18")]
		[Token(Token = "0x600014E")]
		private override bool System.Collections.Generic.ICollection<TElement>.Remove(TElement item) { }

		[Address(RVA = "0xFF3FD8", Offset = "0xFF3FD8", Length = "0xCC")]
		[Token(Token = "0x6000152")]
		private override TElement System.Collections.Generic.IList<TElement>.get_Item(int index) { }

		[Address(RVA = "0xFF3E70", Offset = "0xFF3E70", Length = "0x138")]
		[Token(Token = "0x600014F")]
		private override int System.Collections.Generic.IList<TElement>.IndexOf(TElement item) { }

		[Address(RVA = "0xFF3FA8", Offset = "0xFF3FA8", Length = "0x18")]
		[Token(Token = "0x6000150")]
		private override void System.Collections.Generic.IList<TElement>.Insert(int index, TElement item) { }

		[Address(RVA = "0xFF3FC0", Offset = "0xFF3FC0", Length = "0x18")]
		[Token(Token = "0x6000151")]
		private override void System.Collections.Generic.IList<TElement>.RemoveAt(int index) { }

		[Address(RVA = "0xFF40A4", Offset = "0xFF40A4", Length = "0x18")]
		[Token(Token = "0x6000153")]
		private override void System.Collections.Generic.IList<TElement>.set_Item(int index, TElement value) { }

		[Address(RVA = "0xFF3BEC", Offset = "0xFF3BEC", Length = "0x10")]
		[Token(Token = "0x6000146")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000093")]
	private IEqualityComparer<TKey> comparer; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000094")]
	private Grouping<TKey, TElement>[] groupings; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000095")]
	private Grouping<TKey, TElement> lastGrouping; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000096")]
	private int count; //Field offset: 0x0

	[Address(RVA = "0x1016110", Offset = "0x1016110", Length = "0x6C")]
	[Token(Token = "0x600013E")]
	private Lookup`2(IEqualityComparer<TKey> comparer) { }

	[Address(RVA = "0xEED0CC", Offset = "0xEED0CC", Length = "0x670")]
	[Token(Token = "0x600013D")]
	internal static Lookup<TKey, TElement> Create(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer) { }

	[Address(RVA = "0x101617C", Offset = "0x101617C", Length = "0x70")]
	[IteratorStateMachine(typeof(<GetEnumerator>d__12))]
	[Token(Token = "0x600013F")]
	public override IEnumerator<IGrouping`2<TKey, TElement>> GetEnumerator() { }

	[Address(RVA = "0x10163A4", Offset = "0x10163A4", Length = "0x54C")]
	[Token(Token = "0x6000142")]
	internal Grouping<TKey, TElement> GetGrouping(TKey key, bool create) { }

	[Address(RVA = "0x10161FC", Offset = "0x10161FC", Length = "0x1A8")]
	[Token(Token = "0x6000141")]
	internal int InternalGetHashCode(TKey key) { }

	[Address(RVA = "0x10168F0", Offset = "0x10168F0", Length = "0x15C")]
	[Token(Token = "0x6000143")]
	private void Resize() { }

	[Address(RVA = "0x10161EC", Offset = "0x10161EC", Length = "0x10")]
	[Token(Token = "0x6000140")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

