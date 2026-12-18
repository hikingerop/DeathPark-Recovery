namespace System.Linq;

[Extension]
[Token(Token = "0x2000018")]
public static class Enumerable
{
	[CompilerGenerated]
	[Token(Token = "0x2000021")]
	private sealed class <>c__DisplayClass6_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000031")]
		public Func<TSource, Boolean> predicate1; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000032")]
		public Func<TSource, Boolean> predicate2; //Field offset: 0x0

		[Address(RVA = "0xF70BD0", Offset = "0xF70BD0", Length = "0x8")]
		[Token(Token = "0x60000CE")]
		public <>c__DisplayClass6_0`1() { }

		[Address(RVA = "0xF70BD8", Offset = "0xF70BD8", Length = "0x15C")]
		[Token(Token = "0x60000CF")]
		internal bool <CombinePredicates>b__0(TSource x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000022")]
	private sealed class <>c__DisplayClass7_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000033")]
		public Func<TMiddle, TResult> selector2; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000034")]
		public Func<TSource, TMiddle> selector1; //Field offset: 0x0

		[Address(RVA = "0xF71300", Offset = "0xF71300", Length = "0x8")]
		[Token(Token = "0x60000D0")]
		public <>c__DisplayClass7_0`3() { }

		[Address(RVA = "0xF71308", Offset = "0xF71308", Length = "0x160")]
		[Token(Token = "0x60000D1")]
		internal TResult <CombineSelectors>b__0(TSource x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200002C")]
	private sealed class <CastIterator>d__99 : IEnumerable<TResult>, IEnumerable, IEnumerator<TResult>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000082")]
		private int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000083")]
		private TResult <>2__current; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000084")]
		private int <>l__initialThreadId; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000085")]
		private IEnumerable source; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000086")]
		public IEnumerable <>3__source; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000087")]
		private IEnumerator <>7__wrap1; //Field offset: 0x0

		[Token(Token = "0x17000023")]
		private override TResult System.Collections.Generic.IEnumerator<TResult>.Current
		{
			[Address(RVA = "0xF7278C", Offset = "0xF7278C", Length = "0x44")]
			[DebuggerHidden]
			[Token(Token = "0x6000129")]
			private get { } //Length: 68
		}

		[Token(Token = "0x17000024")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xF72804", Offset = "0xF72804", Length = "0xA4")]
			[DebuggerHidden]
			[Token(Token = "0x600012B")]
			private get { } //Length: 164
		}

		[Address(RVA = "0xF720A0", Offset = "0xF720A0", Length = "0x94")]
		[DebuggerHidden]
		[Token(Token = "0x6000125")]
		public <CastIterator>d__99`1(int <>1__state) { }

		[Address(RVA = "0xF7267C", Offset = "0xF7267C", Length = "0x110")]
		[Token(Token = "0x6000128")]
		private void <>m__Finally1() { }

		[Address(RVA = "0xF72190", Offset = "0xF72190", Length = "0x4EC")]
		[Token(Token = "0x6000127")]
		private override bool MoveNext() { }

		[Address(RVA = "0xF728A8", Offset = "0xF728A8", Length = "0x134")]
		[DebuggerHidden]
		[Token(Token = "0x600012C")]
		private override IEnumerator<TResult> System.Collections.Generic.IEnumerable<TResult>.GetEnumerator() { }

		[Address(RVA = "0xF7278C", Offset = "0xF7278C", Length = "0x44")]
		[DebuggerHidden]
		[Token(Token = "0x6000129")]
		private override TResult System.Collections.Generic.IEnumerator<TResult>.get_Current() { }

		[Address(RVA = "0xF729DC", Offset = "0xF729DC", Length = "0x10")]
		[DebuggerHidden]
		[Token(Token = "0x600012D")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0xF72804", Offset = "0xF72804", Length = "0xA4")]
		[DebuggerHidden]
		[Token(Token = "0x600012B")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xF727D0", Offset = "0xF727D0", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x600012A")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xF72134", Offset = "0xF72134", Length = "0x5C")]
		[DebuggerHidden]
		[Token(Token = "0x6000126")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000026")]
	private sealed class <ConcatIterator>d__59 : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400004E")]
		private int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400004F")]
		private TSource <>2__current; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000050")]
		private int <>l__initialThreadId; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000051")]
		private IEnumerable<TSource> first; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000052")]
		public IEnumerable<TSource> <>3__first; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000053")]
		private IEnumerable<TSource> second; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000054")]
		public IEnumerable<TSource> <>3__second; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000055")]
		private IEnumerator<TSource> <>7__wrap1; //Field offset: 0x0

		[Token(Token = "0x17000017")]
		private override TSource System.Collections.Generic.IEnumerator<TSource>.Current
		{
			[Address(RVA = "0xF735D0", Offset = "0xF735D0", Length = "0x44")]
			[DebuggerHidden]
			[Token(Token = "0x60000F3")]
			private get { } //Length: 68
		}

		[Token(Token = "0x17000018")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xF73648", Offset = "0xF73648", Length = "0xA4")]
			[DebuggerHidden]
			[Token(Token = "0x60000F5")]
			private get { } //Length: 164
		}

		[Address(RVA = "0xF729EC", Offset = "0xF729EC", Length = "0x94")]
		[DebuggerHidden]
		[Token(Token = "0x60000EE")]
		public <ConcatIterator>d__59`1(int <>1__state) { }

		[Address(RVA = "0xF73390", Offset = "0xF73390", Length = "0x120")]
		[Token(Token = "0x60000F1")]
		private void <>m__Finally1() { }

		[Address(RVA = "0xF734B0", Offset = "0xF734B0", Length = "0x120")]
		[Token(Token = "0x60000F2")]
		private void <>m__Finally2() { }

		[Address(RVA = "0xF72B14", Offset = "0xF72B14", Length = "0x87C")]
		[Token(Token = "0x60000F0")]
		private override bool MoveNext() { }

		[Address(RVA = "0xF736EC", Offset = "0xF736EC", Length = "0x188")]
		[DebuggerHidden]
		[Token(Token = "0x60000F6")]
		private override IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }

		[Address(RVA = "0xF735D0", Offset = "0xF735D0", Length = "0x44")]
		[DebuggerHidden]
		[Token(Token = "0x60000F3")]
		private override TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }

		[Address(RVA = "0xF73874", Offset = "0xF73874", Length = "0x10")]
		[DebuggerHidden]
		[Token(Token = "0x60000F7")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0xF73648", Offset = "0xF73648", Length = "0xA4")]
		[DebuggerHidden]
		[Token(Token = "0x60000F5")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xF73614", Offset = "0xF73614", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x60000F4")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xF72A80", Offset = "0xF72A80", Length = "0x94")]
		[DebuggerHidden]
		[Token(Token = "0x60000EF")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000027")]
	private sealed class <DistinctIterator>d__68 : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000056")]
		private int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000057")]
		private TSource <>2__current; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000058")]
		private int <>l__initialThreadId; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000059")]
		private IEqualityComparer<TSource> comparer; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400005A")]
		public IEqualityComparer<TSource> <>3__comparer; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400005B")]
		private IEnumerable<TSource> source; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400005C")]
		public IEnumerable<TSource> <>3__source; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400005D")]
		private Set<TSource> <set>5__2; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400005E")]
		private IEnumerator<TSource> <>7__wrap2; //Field offset: 0x0

		[Token(Token = "0x17000019")]
		private override TSource System.Collections.Generic.IEnumerator<TSource>.Current
		{
			[Address(RVA = "0xF740F4", Offset = "0xF740F4", Length = "0x44")]
			[DebuggerHidden]
			[Token(Token = "0x60000FC")]
			private get { } //Length: 68
		}

		[Token(Token = "0x1700001A")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xF7416C", Offset = "0xF7416C", Length = "0xA4")]
			[DebuggerHidden]
			[Token(Token = "0x60000FE")]
			private get { } //Length: 164
		}

		[Address(RVA = "0xF73884", Offset = "0xF73884", Length = "0x94")]
		[DebuggerHidden]
		[Token(Token = "0x60000F8")]
		public <DistinctIterator>d__68`1(int <>1__state) { }

		[Address(RVA = "0xF73FD4", Offset = "0xF73FD4", Length = "0x120")]
		[Token(Token = "0x60000FB")]
		private void <>m__Finally1() { }

		[Address(RVA = "0xF73974", Offset = "0xF73974", Length = "0x660")]
		[Token(Token = "0x60000FA")]
		private override bool MoveNext() { }

		[Address(RVA = "0xF74210", Offset = "0xF74210", Length = "0x188")]
		[DebuggerHidden]
		[Token(Token = "0x60000FF")]
		private override IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }

		[Address(RVA = "0xF740F4", Offset = "0xF740F4", Length = "0x44")]
		[DebuggerHidden]
		[Token(Token = "0x60000FC")]
		private override TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }

		[Address(RVA = "0xF74398", Offset = "0xF74398", Length = "0x10")]
		[DebuggerHidden]
		[Token(Token = "0x6000100")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0xF7416C", Offset = "0xF7416C", Length = "0xA4")]
		[DebuggerHidden]
		[Token(Token = "0x60000FE")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xF74138", Offset = "0xF74138", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x60000FD")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xF73918", Offset = "0xF73918", Length = "0x5C")]
		[DebuggerHidden]
		[Token(Token = "0x60000F9")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000029")]
	private sealed class <ExceptIterator>d__77 : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400006A")]
		private int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400006B")]
		private TSource <>2__current; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400006C")]
		private int <>l__initialThreadId; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400006D")]
		private IEqualityComparer<TSource> comparer; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400006E")]
		public IEqualityComparer<TSource> <>3__comparer; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400006F")]
		private IEnumerable<TSource> second; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000070")]
		public IEnumerable<TSource> <>3__second; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000071")]
		private IEnumerable<TSource> first; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000072")]
		public IEnumerable<TSource> <>3__first; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000073")]
		private Set<TSource> <set>5__2; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000074")]
		private IEnumerator<TSource> <>7__wrap2; //Field offset: 0x0

		[Token(Token = "0x1700001D")]
		private override TSource System.Collections.Generic.IEnumerator<TSource>.Current
		{
			[Address(RVA = "0xF765D8", Offset = "0xF765D8", Length = "0x44")]
			[DebuggerHidden]
			[Token(Token = "0x600010F")]
			private get { } //Length: 68
		}

		[Token(Token = "0x1700001E")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xF76650", Offset = "0xF76650", Length = "0xA4")]
			[DebuggerHidden]
			[Token(Token = "0x6000111")]
			private get { } //Length: 164
		}

		[Address(RVA = "0xF759BC", Offset = "0xF759BC", Length = "0x94")]
		[DebuggerHidden]
		[Token(Token = "0x600010B")]
		public <ExceptIterator>d__77`1(int <>1__state) { }

		[Address(RVA = "0xF764B8", Offset = "0xF764B8", Length = "0x120")]
		[Token(Token = "0x600010E")]
		private void <>m__Finally1() { }

		[Address(RVA = "0xF75AAC", Offset = "0xF75AAC", Length = "0xA0C")]
		[Token(Token = "0x600010D")]
		private override bool MoveNext() { }

		[Address(RVA = "0xF766F4", Offset = "0xF766F4", Length = "0x1D4")]
		[DebuggerHidden]
		[Token(Token = "0x6000112")]
		private override IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }

		[Address(RVA = "0xF765D8", Offset = "0xF765D8", Length = "0x44")]
		[DebuggerHidden]
		[Token(Token = "0x600010F")]
		private override TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }

		[Address(RVA = "0xF768C8", Offset = "0xF768C8", Length = "0x10")]
		[DebuggerHidden]
		[Token(Token = "0x6000113")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0xF76650", Offset = "0xF76650", Length = "0xA4")]
		[DebuggerHidden]
		[Token(Token = "0x6000111")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xF7661C", Offset = "0xF7661C", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x6000110")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xF75A50", Offset = "0xF75A50", Length = "0x5C")]
		[DebuggerHidden]
		[Token(Token = "0x600010C")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200002B")]
	private sealed class <OfTypeIterator>d__97 : IEnumerable<TResult>, IEnumerable, IEnumerator<TResult>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400007C")]
		private int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400007D")]
		private TResult <>2__current; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400007E")]
		private int <>l__initialThreadId; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400007F")]
		private IEnumerable source; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000080")]
		public IEnumerable <>3__source; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000081")]
		private IEnumerator <>7__wrap1; //Field offset: 0x0

		[Token(Token = "0x17000021")]
		private override TResult System.Collections.Generic.IEnumerator<TResult>.Current
		{
			[Address(RVA = "0xF7AFAC", Offset = "0xF7AFAC", Length = "0x44")]
			[DebuggerHidden]
			[Token(Token = "0x6000120")]
			private get { } //Length: 68
		}

		[Token(Token = "0x17000022")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xF7B024", Offset = "0xF7B024", Length = "0xA4")]
			[DebuggerHidden]
			[Token(Token = "0x6000122")]
			private get { } //Length: 164
		}

		[Address(RVA = "0xF7A884", Offset = "0xF7A884", Length = "0x94")]
		[DebuggerHidden]
		[Token(Token = "0x600011C")]
		public <OfTypeIterator>d__97`1(int <>1__state) { }

		[Address(RVA = "0xF7AE9C", Offset = "0xF7AE9C", Length = "0x110")]
		[Token(Token = "0x600011F")]
		private void <>m__Finally1() { }

		[Address(RVA = "0xF7A974", Offset = "0xF7A974", Length = "0x528")]
		[Token(Token = "0x600011E")]
		private override bool MoveNext() { }

		[Address(RVA = "0xF7B0C8", Offset = "0xF7B0C8", Length = "0x134")]
		[DebuggerHidden]
		[Token(Token = "0x6000123")]
		private override IEnumerator<TResult> System.Collections.Generic.IEnumerable<TResult>.GetEnumerator() { }

		[Address(RVA = "0xF7AFAC", Offset = "0xF7AFAC", Length = "0x44")]
		[DebuggerHidden]
		[Token(Token = "0x6000120")]
		private override TResult System.Collections.Generic.IEnumerator<TResult>.get_Current() { }

		[Address(RVA = "0xF7B1FC", Offset = "0xF7B1FC", Length = "0x10")]
		[DebuggerHidden]
		[Token(Token = "0x6000124")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0xF7B024", Offset = "0xF7B024", Length = "0xA4")]
		[DebuggerHidden]
		[Token(Token = "0x6000122")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xF7AFF0", Offset = "0xF7AFF0", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x6000121")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xF7A918", Offset = "0xF7A918", Length = "0x5C")]
		[DebuggerHidden]
		[Token(Token = "0x600011D")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200002D")]
	private sealed class <RangeIterator>d__115 : IEnumerable<Int32>, IEnumerable, IEnumerator<Int32>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000088")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000089")]
		private int <>2__current; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400008A")]
		private int <>l__initialThreadId; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400008B")]
		private int start; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400008C")]
		public int <>3__start; //Field offset: 0x20
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400008D")]
		private int count; //Field offset: 0x24
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400008E")]
		public int <>3__count; //Field offset: 0x28
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400008F")]
		private int <i>5__2; //Field offset: 0x2C

		[Token(Token = "0x17000025")]
		private override int System.Collections.Generic.IEnumerator<System.Int32>.Current
		{
			[Address(RVA = "0x13AF568", Offset = "0x13AF568", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000131")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000026")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x13AF5A8", Offset = "0x13AF5A8", Length = "0x28")]
			[DebuggerHidden]
			[Token(Token = "0x6000133")]
			private get { } //Length: 40
		}

		[Address(RVA = "0x13AEBC8", Offset = "0x13AEBC8", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x600012E")]
		public <RangeIterator>d__115(int <>1__state) { }

		[Address(RVA = "0x13AF508", Offset = "0x13AF508", Length = "0x60")]
		[Token(Token = "0x6000130")]
		private override bool MoveNext() { }

		[Address(RVA = "0x13AF5D0", Offset = "0x13AF5D0", Length = "0xA4")]
		[DebuggerHidden]
		[Token(Token = "0x6000134")]
		private override IEnumerator<Int32> System.Collections.Generic.IEnumerable<System.Int32>.GetEnumerator() { }

		[Address(RVA = "0x13AF568", Offset = "0x13AF568", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000131")]
		private override int System.Collections.Generic.IEnumerator<System.Int32>.get_Current() { }

		[Address(RVA = "0x13AF674", Offset = "0x13AF674", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000135")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0x13AF5A8", Offset = "0x13AF5A8", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000133")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x13AF570", Offset = "0x13AF570", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000132")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x13AF504", Offset = "0x13AF504", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600012F")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200002A")]
	private sealed class <ReverseIterator>d__79 : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000075")]
		private int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000076")]
		private TSource <>2__current; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000077")]
		private int <>l__initialThreadId; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000078")]
		private IEnumerable<TSource> source; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000079")]
		public IEnumerable<TSource> <>3__source; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400007A")]
		private Buffer<TSource> <buffer>5__2; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400007B")]
		private int <i>5__3; //Field offset: 0x0

		[Token(Token = "0x1700001F")]
		private override TSource System.Collections.Generic.IEnumerator<TSource>.Current
		{
			[Address(RVA = "0xF7C230", Offset = "0xF7C230", Length = "0x44")]
			[DebuggerHidden]
			[Token(Token = "0x6000117")]
			private get { } //Length: 68
		}

		[Token(Token = "0x17000020")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xF7C2A8", Offset = "0xF7C2A8", Length = "0xA4")]
			[DebuggerHidden]
			[Token(Token = "0x6000119")]
			private get { } //Length: 164
		}

		[Address(RVA = "0xF7BE9C", Offset = "0xF7BE9C", Length = "0x94")]
		[DebuggerHidden]
		[Token(Token = "0x6000114")]
		public <ReverseIterator>d__79`1(int <>1__state) { }

		[Address(RVA = "0xF7BF34", Offset = "0xF7BF34", Length = "0x2FC")]
		[Token(Token = "0x6000116")]
		private override bool MoveNext() { }

		[Address(RVA = "0xF7C34C", Offset = "0xF7C34C", Length = "0x134")]
		[DebuggerHidden]
		[Token(Token = "0x600011A")]
		private override IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }

		[Address(RVA = "0xF7C230", Offset = "0xF7C230", Length = "0x44")]
		[DebuggerHidden]
		[Token(Token = "0x6000117")]
		private override TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }

		[Address(RVA = "0xF7C480", Offset = "0xF7C480", Length = "0x10")]
		[DebuggerHidden]
		[Token(Token = "0x600011B")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0xF7C2A8", Offset = "0xF7C2A8", Length = "0xA4")]
		[DebuggerHidden]
		[Token(Token = "0x6000119")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xF7C274", Offset = "0xF7C274", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x6000118")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xF7BF30", Offset = "0xF7BF30", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000115")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000020")]
	private sealed class <SelectIterator>d__5 : IEnumerable<TResult>, IEnumerable, IEnumerator<TResult>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000028")]
		private int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000029")]
		private TResult <>2__current; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400002A")]
		private int <>l__initialThreadId; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400002B")]
		private IEnumerable<TSource> source; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400002C")]
		public IEnumerable<TSource> <>3__source; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400002D")]
		private Func<TSource, Int32, TResult> selector; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400002E")]
		public Func<TSource, Int32, TResult> <>3__selector; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400002F")]
		private int <index>5__2; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000030")]
		private IEnumerator<TSource> <>7__wrap2; //Field offset: 0x0

		[Token(Token = "0x1700000F")]
		private override TResult System.Collections.Generic.IEnumerator<TResult>.Current
		{
			[Address(RVA = "0xF7D7CC", Offset = "0xF7D7CC", Length = "0x44")]
			[DebuggerHidden]
			[Token(Token = "0x60000C9")]
			private get { } //Length: 68
		}

		[Token(Token = "0x17000010")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xF7D844", Offset = "0xF7D844", Length = "0xA4")]
			[DebuggerHidden]
			[Token(Token = "0x60000CB")]
			private get { } //Length: 164
		}

		[Address(RVA = "0xF7CF10", Offset = "0xF7CF10", Length = "0x94")]
		[DebuggerHidden]
		[Token(Token = "0x60000C5")]
		public <SelectIterator>d__5`2(int <>1__state) { }

		[Address(RVA = "0xF7D6AC", Offset = "0xF7D6AC", Length = "0x120")]
		[Token(Token = "0x60000C8")]
		private void <>m__Finally1() { }

		[Address(RVA = "0xF7D000", Offset = "0xF7D000", Length = "0x6AC")]
		[Token(Token = "0x60000C7")]
		private override bool MoveNext() { }

		[Address(RVA = "0xF7D8E8", Offset = "0xF7D8E8", Length = "0x188")]
		[DebuggerHidden]
		[Token(Token = "0x60000CC")]
		private override IEnumerator<TResult> System.Collections.Generic.IEnumerable<TResult>.GetEnumerator() { }

		[Address(RVA = "0xF7D7CC", Offset = "0xF7D7CC", Length = "0x44")]
		[DebuggerHidden]
		[Token(Token = "0x60000C9")]
		private override TResult System.Collections.Generic.IEnumerator<TResult>.get_Current() { }

		[Address(RVA = "0xF7DA70", Offset = "0xF7DA70", Length = "0x10")]
		[DebuggerHidden]
		[Token(Token = "0x60000CD")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0xF7D844", Offset = "0xF7D844", Length = "0xA4")]
		[DebuggerHidden]
		[Token(Token = "0x60000CB")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xF7D810", Offset = "0xF7D810", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x60000CA")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xF7CFA4", Offset = "0xF7CFA4", Length = "0x5C")]
		[DebuggerHidden]
		[Token(Token = "0x60000C6")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000023")]
	private sealed class <SelectManyIterator>d__17 : IEnumerable<TResult>, IEnumerable, IEnumerator<TResult>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000035")]
		private int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000036")]
		private TResult <>2__current; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000037")]
		private int <>l__initialThreadId; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000038")]
		private IEnumerable<TSource> source; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000039")]
		public IEnumerable<TSource> <>3__source; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400003A")]
		private Func<TSource, IEnumerable`1<TResult>> selector; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400003B")]
		public Func<TSource, IEnumerable`1<TResult>> <>3__selector; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400003C")]
		private IEnumerator<TSource> <>7__wrap1; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400003D")]
		private IEnumerator<TResult> <>7__wrap2; //Field offset: 0x0

		[Token(Token = "0x17000011")]
		private override TResult System.Collections.Generic.IEnumerator<TResult>.Current
		{
			[Address(RVA = "0xF7E728", Offset = "0xF7E728", Length = "0x44")]
			[DebuggerHidden]
			[Token(Token = "0x60000D7")]
			private get { } //Length: 68
		}

		[Token(Token = "0x17000012")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xF7E7A0", Offset = "0xF7E7A0", Length = "0xA4")]
			[DebuggerHidden]
			[Token(Token = "0x60000D9")]
			private get { } //Length: 164
		}

		[Address(RVA = "0xF7DA80", Offset = "0xF7DA80", Length = "0x94")]
		[DebuggerHidden]
		[Token(Token = "0x60000D2")]
		public <SelectManyIterator>d__17`2(int <>1__state) { }

		[Address(RVA = "0xF7E4E8", Offset = "0xF7E4E8", Length = "0x120")]
		[Token(Token = "0x60000D5")]
		private void <>m__Finally1() { }

		[Address(RVA = "0xF7E608", Offset = "0xF7E608", Length = "0x120")]
		[Token(Token = "0x60000D6")]
		private void <>m__Finally2() { }

		[Address(RVA = "0xF7DC1C", Offset = "0xF7DC1C", Length = "0x8CC")]
		[Token(Token = "0x60000D4")]
		private override bool MoveNext() { }

		[Address(RVA = "0xF7E844", Offset = "0xF7E844", Length = "0x188")]
		[DebuggerHidden]
		[Token(Token = "0x60000DA")]
		private override IEnumerator<TResult> System.Collections.Generic.IEnumerable<TResult>.GetEnumerator() { }

		[Address(RVA = "0xF7E728", Offset = "0xF7E728", Length = "0x44")]
		[DebuggerHidden]
		[Token(Token = "0x60000D7")]
		private override TResult System.Collections.Generic.IEnumerator<TResult>.get_Current() { }

		[Address(RVA = "0xF7E9CC", Offset = "0xF7E9CC", Length = "0x10")]
		[DebuggerHidden]
		[Token(Token = "0x60000DB")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0xF7E7A0", Offset = "0xF7E7A0", Length = "0xA4")]
		[DebuggerHidden]
		[Token(Token = "0x60000D9")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xF7E76C", Offset = "0xF7E76C", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x60000D8")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xF7DB14", Offset = "0xF7DB14", Length = "0x108")]
		[DebuggerHidden]
		[Token(Token = "0x60000D3")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000025")]
	private sealed class <SkipIterator>d__31 : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000046")]
		private int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000047")]
		private TSource <>2__current; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000048")]
		private int <>l__initialThreadId; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000049")]
		private IEnumerable<TSource> source; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400004A")]
		public IEnumerable<TSource> <>3__source; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400004B")]
		private int count; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400004C")]
		public int <>3__count; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400004D")]
		private IEnumerator<TSource> <e>5__2; //Field offset: 0x0

		[Token(Token = "0x17000015")]
		private override TSource System.Collections.Generic.IEnumerator<TSource>.Current
		{
			[Address(RVA = "0xF7F248", Offset = "0xF7F248", Length = "0x44")]
			[DebuggerHidden]
			[Token(Token = "0x60000E9")]
			private get { } //Length: 68
		}

		[Token(Token = "0x17000016")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xF7F2C0", Offset = "0xF7F2C0", Length = "0xA4")]
			[DebuggerHidden]
			[Token(Token = "0x60000EB")]
			private get { } //Length: 164
		}

		[Address(RVA = "0xF7E9DC", Offset = "0xF7E9DC", Length = "0x94")]
		[DebuggerHidden]
		[Token(Token = "0x60000E5")]
		public <SkipIterator>d__31`1(int <>1__state) { }

		[Address(RVA = "0xF7F128", Offset = "0xF7F128", Length = "0x120")]
		[Token(Token = "0x60000E8")]
		private void <>m__Finally1() { }

		[Address(RVA = "0xF7EACC", Offset = "0xF7EACC", Length = "0x65C")]
		[Token(Token = "0x60000E7")]
		private override bool MoveNext() { }

		[Address(RVA = "0xF7F364", Offset = "0xF7F364", Length = "0x188")]
		[DebuggerHidden]
		[Token(Token = "0x60000EC")]
		private override IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }

		[Address(RVA = "0xF7F248", Offset = "0xF7F248", Length = "0x44")]
		[DebuggerHidden]
		[Token(Token = "0x60000E9")]
		private override TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }

		[Address(RVA = "0xF7F4EC", Offset = "0xF7F4EC", Length = "0x10")]
		[DebuggerHidden]
		[Token(Token = "0x60000ED")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0xF7F2C0", Offset = "0xF7F2C0", Length = "0xA4")]
		[DebuggerHidden]
		[Token(Token = "0x60000EB")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xF7F28C", Offset = "0xF7F28C", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x60000EA")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xF7EA70", Offset = "0xF7EA70", Length = "0x5C")]
		[DebuggerHidden]
		[Token(Token = "0x60000E6")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000024")]
	private sealed class <TakeIterator>d__25 : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400003E")]
		private int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400003F")]
		private TSource <>2__current; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000040")]
		private int <>l__initialThreadId; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000041")]
		private int count; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000042")]
		public int <>3__count; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000043")]
		private IEnumerable<TSource> source; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000044")]
		public IEnumerable<TSource> <>3__source; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000045")]
		private IEnumerator<TSource> <>7__wrap1; //Field offset: 0x0

		[Token(Token = "0x17000013")]
		private override TSource System.Collections.Generic.IEnumerator<TSource>.Current
		{
			[Address(RVA = "0xF80430", Offset = "0xF80430", Length = "0x44")]
			[DebuggerHidden]
			[Token(Token = "0x60000E0")]
			private get { } //Length: 68
		}

		[Token(Token = "0x17000014")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xF804A8", Offset = "0xF804A8", Length = "0xA4")]
			[DebuggerHidden]
			[Token(Token = "0x60000E2")]
			private get { } //Length: 164
		}

		[Address(RVA = "0xF7FC74", Offset = "0xF7FC74", Length = "0x94")]
		[DebuggerHidden]
		[Token(Token = "0x60000DC")]
		public <TakeIterator>d__25`1(int <>1__state) { }

		[Address(RVA = "0xF80310", Offset = "0xF80310", Length = "0x120")]
		[Token(Token = "0x60000DF")]
		private void <>m__Finally1() { }

		[Address(RVA = "0xF7FD64", Offset = "0xF7FD64", Length = "0x5AC")]
		[Token(Token = "0x60000DE")]
		private override bool MoveNext() { }

		[Address(RVA = "0xF8054C", Offset = "0xF8054C", Length = "0x188")]
		[DebuggerHidden]
		[Token(Token = "0x60000E3")]
		private override IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }

		[Address(RVA = "0xF80430", Offset = "0xF80430", Length = "0x44")]
		[DebuggerHidden]
		[Token(Token = "0x60000E0")]
		private override TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }

		[Address(RVA = "0xF806D4", Offset = "0xF806D4", Length = "0x10")]
		[DebuggerHidden]
		[Token(Token = "0x60000E4")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0xF804A8", Offset = "0xF804A8", Length = "0xA4")]
		[DebuggerHidden]
		[Token(Token = "0x60000E2")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xF80474", Offset = "0xF80474", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x60000E1")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xF7FD08", Offset = "0xF7FD08", Length = "0x5C")]
		[DebuggerHidden]
		[Token(Token = "0x60000DD")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000028")]
	private sealed class <UnionIterator>d__71 : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400005F")]
		private int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000060")]
		private TSource <>2__current; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000061")]
		private int <>l__initialThreadId; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000062")]
		private IEqualityComparer<TSource> comparer; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000063")]
		public IEqualityComparer<TSource> <>3__comparer; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000064")]
		private IEnumerable<TSource> first; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000065")]
		public IEnumerable<TSource> <>3__first; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000066")]
		private IEnumerable<TSource> second; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000067")]
		public IEnumerable<TSource> <>3__second; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000068")]
		private Set<TSource> <set>5__2; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000069")]
		private IEnumerator<TSource> <>7__wrap2; //Field offset: 0x0

		[Token(Token = "0x1700001B")]
		private override TSource System.Collections.Generic.IEnumerator<TSource>.Current
		{
			[Address(RVA = "0xF8175C", Offset = "0xF8175C", Length = "0x44")]
			[DebuggerHidden]
			[Token(Token = "0x6000106")]
			private get { } //Length: 68
		}

		[Token(Token = "0x1700001C")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xF817D4", Offset = "0xF817D4", Length = "0xA4")]
			[DebuggerHidden]
			[Token(Token = "0x6000108")]
			private get { } //Length: 164
		}

		[Address(RVA = "0xF8096C", Offset = "0xF8096C", Length = "0x94")]
		[DebuggerHidden]
		[Token(Token = "0x6000101")]
		public <UnionIterator>d__71`1(int <>1__state) { }

		[Address(RVA = "0xF8151C", Offset = "0xF8151C", Length = "0x120")]
		[Token(Token = "0x6000104")]
		private void <>m__Finally1() { }

		[Address(RVA = "0xF8163C", Offset = "0xF8163C", Length = "0x120")]
		[Token(Token = "0x6000105")]
		private void <>m__Finally2() { }

		[Address(RVA = "0xF80A94", Offset = "0xF80A94", Length = "0xA88")]
		[Token(Token = "0x6000103")]
		private override bool MoveNext() { }

		[Address(RVA = "0xF81878", Offset = "0xF81878", Length = "0x1D4")]
		[DebuggerHidden]
		[Token(Token = "0x6000109")]
		private override IEnumerator<TSource> System.Collections.Generic.IEnumerable<TSource>.GetEnumerator() { }

		[Address(RVA = "0xF8175C", Offset = "0xF8175C", Length = "0x44")]
		[DebuggerHidden]
		[Token(Token = "0x6000106")]
		private override TSource System.Collections.Generic.IEnumerator<TSource>.get_Current() { }

		[Address(RVA = "0xF81A4C", Offset = "0xF81A4C", Length = "0x10")]
		[DebuggerHidden]
		[Token(Token = "0x600010A")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0xF817D4", Offset = "0xF817D4", Length = "0xA4")]
		[DebuggerHidden]
		[Token(Token = "0x6000108")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xF817A0", Offset = "0xF817A0", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x6000107")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xF80A00", Offset = "0xF80A00", Length = "0x94")]
		[DebuggerHidden]
		[Token(Token = "0x6000102")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x2000019")]
	private abstract class Iterator : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000010")]
		private int threadId; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000011")]
		internal int state; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000012")]
		internal TSource current; //Field offset: 0x0

		[Token(Token = "0x1700000D")]
		public override TSource Current
		{
			[Address(RVA = "0x1002108", Offset = "0x1002108", Length = "0x40")]
			[Token(Token = "0x600009B")]
			 get { } //Length: 64
		}

		[Token(Token = "0x1700000E")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1002284", Offset = "0x1002284", Length = "0xB4")]
			[Token(Token = "0x60000A2")]
			private get { } //Length: 180
		}

		[Address(RVA = "0x100209C", Offset = "0x100209C", Length = "0x6C")]
		[Token(Token = "0x600009A")]
		public Iterator`1() { }

		[Token(Token = "0x600009C")]
		public abstract Iterator<TSource> Clone() { }

		[Address(RVA = "0x1002148", Offset = "0x1002148", Length = "0x74")]
		[Token(Token = "0x600009D")]
		public override void Dispose() { }

		[Address(RVA = "0x1002108", Offset = "0x1002108", Length = "0x40")]
		[Token(Token = "0x600009B")]
		public override TSource get_Current() { }

		[Address(RVA = "0x10021BC", Offset = "0x10021BC", Length = "0xC8")]
		[Token(Token = "0x600009E")]
		public override IEnumerator<TSource> GetEnumerator() { }

		[Token(Token = "0x600009F")]
		public abstract bool MoveNext() { }

		[Token(Token = "0x60000A0")]
		public abstract IEnumerable<TResult> Select(Func<TSource, TResult> selector) { }

		[Address(RVA = "0x1002338", Offset = "0x1002338", Length = "0x10")]
		[Token(Token = "0x60000A3")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0x1002284", Offset = "0x1002284", Length = "0xB4")]
		[Token(Token = "0x60000A2")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x1002348", Offset = "0x1002348", Length = "0x34")]
		[Token(Token = "0x60000A4")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Token(Token = "0x60000A1")]
		public abstract IEnumerable<TSource> Where(Func<TSource, Boolean> predicate) { }

	}

	[Token(Token = "0x200001B")]
	private class WhereArrayIterator : Iterator<TSource>
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000016")]
		private TSource[] source; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000017")]
		private Func<TSource, Boolean> predicate; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000018")]
		private int index; //Field offset: 0x0

		[Address(RVA = "0x10C7EA8", Offset = "0x10C7EA8", Length = "0x94")]
		[Token(Token = "0x60000AB")]
		public WhereArrayIterator`1(TSource[] source, Func<TSource, Boolean> predicate) { }

		[Address(RVA = "0x10C7F3C", Offset = "0x10C7F3C", Length = "0x98")]
		[Token(Token = "0x60000AC")]
		public virtual Iterator<TSource> Clone() { }

		[Address(RVA = "0x10C7FD4", Offset = "0x10C7FD4", Length = "0x2D8")]
		[Token(Token = "0x60000AD")]
		public virtual bool MoveNext() { }

		[Address(RVA = "0xEF0394", Offset = "0xEF0394", Length = "0xB4")]
		[Token(Token = "0x60000AE")]
		public virtual IEnumerable<TResult> Select(Func<TSource, TResult> selector) { }

		[Address(RVA = "0x10C82AC", Offset = "0x10C82AC", Length = "0xC4")]
		[Token(Token = "0x60000AF")]
		public virtual IEnumerable<TSource> Where(Func<TSource, Boolean> predicate) { }

	}

	[Token(Token = "0x200001A")]
	private class WhereEnumerableIterator : Iterator<TSource>
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000013")]
		private IEnumerable<TSource> source; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000014")]
		private Func<TSource, Boolean> predicate; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000015")]
		private IEnumerator<TSource> enumerator; //Field offset: 0x0

		[Address(RVA = "0x10C8370", Offset = "0x10C8370", Length = "0x94")]
		[Token(Token = "0x60000A5")]
		public WhereEnumerableIterator`1(IEnumerable<TSource> source, Func<TSource, Boolean> predicate) { }

		[Address(RVA = "0x10C8404", Offset = "0x10C8404", Length = "0x98")]
		[Token(Token = "0x60000A6")]
		public virtual Iterator<TSource> Clone() { }

		[Address(RVA = "0x10C849C", Offset = "0x10C849C", Length = "0x128")]
		[Token(Token = "0x60000A7")]
		public virtual void Dispose() { }

		[Address(RVA = "0x10C85C4", Offset = "0x10C85C4", Length = "0x410")]
		[Token(Token = "0x60000A8")]
		public virtual bool MoveNext() { }

		[Address(RVA = "0xEF0448", Offset = "0xEF0448", Length = "0xB4")]
		[Token(Token = "0x60000A9")]
		public virtual IEnumerable<TResult> Select(Func<TSource, TResult> selector) { }

		[Address(RVA = "0x10C89D4", Offset = "0x10C89D4", Length = "0xC4")]
		[Token(Token = "0x60000AA")]
		public virtual IEnumerable<TSource> Where(Func<TSource, Boolean> predicate) { }

	}

	[Token(Token = "0x200001C")]
	private class WhereListIterator : Iterator<TSource>
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000019")]
		private List<TSource> source; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400001A")]
		private Func<TSource, Boolean> predicate; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400001B")]
		private Enumerator<TSource> enumerator; //Field offset: 0x0

		[Address(RVA = "0x10C8A98", Offset = "0x10C8A98", Length = "0x94")]
		[Token(Token = "0x60000B0")]
		public WhereListIterator`1(List<TSource> source, Func<TSource, Boolean> predicate) { }

		[Address(RVA = "0x10C8B2C", Offset = "0x10C8B2C", Length = "0x98")]
		[Token(Token = "0x60000B1")]
		public virtual Iterator<TSource> Clone() { }

		[Address(RVA = "0x10C8BC4", Offset = "0x10C8BC4", Length = "0x334")]
		[Token(Token = "0x60000B2")]
		public virtual bool MoveNext() { }

		[Address(RVA = "0xEF04FC", Offset = "0xEF04FC", Length = "0xB4")]
		[Token(Token = "0x60000B3")]
		public virtual IEnumerable<TResult> Select(Func<TSource, TResult> selector) { }

		[Address(RVA = "0x10C8EF8", Offset = "0x10C8EF8", Length = "0xC4")]
		[Token(Token = "0x60000B4")]
		public virtual IEnumerable<TSource> Where(Func<TSource, Boolean> predicate) { }

	}

	[Token(Token = "0x200001E")]
	private class WhereSelectArrayIterator : Iterator<TResult>
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000020")]
		private TSource[] source; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000021")]
		private Func<TSource, Boolean> predicate; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000022")]
		private Func<TSource, TResult> selector; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000023")]
		private int index; //Field offset: 0x0

		[Address(RVA = "0x10C8FBC", Offset = "0x10C8FBC", Length = "0xCC")]
		[Token(Token = "0x60000BB")]
		public WhereSelectArrayIterator`2(TSource[] source, Func<TSource, Boolean> predicate, Func<TSource, TResult> selector) { }

		[Address(RVA = "0x10C9088", Offset = "0x10C9088", Length = "0xC4")]
		[Token(Token = "0x60000BC")]
		public virtual Iterator<TResult> Clone() { }

		[Address(RVA = "0x10C914C", Offset = "0x10C914C", Length = "0x360")]
		[Token(Token = "0x60000BD")]
		public virtual bool MoveNext() { }

		[Address(RVA = "0xEF05B0", Offset = "0xEF05B0", Length = "0xF0")]
		[Token(Token = "0x60000BE")]
		public virtual IEnumerable<TResult2> Select(Func<TResult, TResult2> selector) { }

		[Address(RVA = "0x10C94AC", Offset = "0x10C94AC", Length = "0x6C")]
		[Token(Token = "0x60000BF")]
		public virtual IEnumerable<TResult> Where(Func<TResult, Boolean> predicate) { }

	}

	[Token(Token = "0x200001D")]
	private class WhereSelectEnumerableIterator : Iterator<TResult>
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400001C")]
		private IEnumerable<TSource> source; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400001D")]
		private Func<TSource, Boolean> predicate; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400001E")]
		private Func<TSource, TResult> selector; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400001F")]
		private IEnumerator<TSource> enumerator; //Field offset: 0x0

		[Address(RVA = "0x10C9518", Offset = "0x10C9518", Length = "0xCC")]
		[Token(Token = "0x60000B5")]
		public WhereSelectEnumerableIterator`2(IEnumerable<TSource> source, Func<TSource, Boolean> predicate, Func<TSource, TResult> selector) { }

		[Address(RVA = "0x10C95E4", Offset = "0x10C95E4", Length = "0xC4")]
		[Token(Token = "0x60000B6")]
		public virtual Iterator<TResult> Clone() { }

		[Address(RVA = "0x10C96A8", Offset = "0x10C96A8", Length = "0x128")]
		[Token(Token = "0x60000B7")]
		public virtual void Dispose() { }

		[Address(RVA = "0x10C97D0", Offset = "0x10C97D0", Length = "0x4B8")]
		[Token(Token = "0x60000B8")]
		public virtual bool MoveNext() { }

		[Address(RVA = "0xEF06A0", Offset = "0xEF06A0", Length = "0xF0")]
		[Token(Token = "0x60000B9")]
		public virtual IEnumerable<TResult2> Select(Func<TResult, TResult2> selector) { }

		[Address(RVA = "0x10C9C88", Offset = "0x10C9C88", Length = "0x6C")]
		[Token(Token = "0x60000BA")]
		public virtual IEnumerable<TResult> Where(Func<TResult, Boolean> predicate) { }

	}

	[Token(Token = "0x200001F")]
	private class WhereSelectListIterator : Iterator<TResult>
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000024")]
		private List<TSource> source; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000025")]
		private Func<TSource, Boolean> predicate; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000026")]
		private Func<TSource, TResult> selector; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000027")]
		private Enumerator<TSource> enumerator; //Field offset: 0x0

		[Address(RVA = "0x10C9CF4", Offset = "0x10C9CF4", Length = "0xCC")]
		[Token(Token = "0x60000C0")]
		public WhereSelectListIterator`2(List<TSource> source, Func<TSource, Boolean> predicate, Func<TSource, TResult> selector) { }

		[Address(RVA = "0x10C9DC0", Offset = "0x10C9DC0", Length = "0xC4")]
		[Token(Token = "0x60000C1")]
		public virtual Iterator<TResult> Clone() { }

		[Address(RVA = "0x10C9E84", Offset = "0x10C9E84", Length = "0x3C0")]
		[Token(Token = "0x60000C2")]
		public virtual bool MoveNext() { }

		[Address(RVA = "0xEF0790", Offset = "0xEF0790", Length = "0xF0")]
		[Token(Token = "0x60000C3")]
		public virtual IEnumerable<TResult2> Select(Func<TResult, TResult2> selector) { }

		[Address(RVA = "0x10CA244", Offset = "0x10CA244", Length = "0x6C")]
		[Token(Token = "0x60000C4")]
		public virtual IEnumerable<TResult> Where(Func<TResult, Boolean> predicate) { }

	}


	[Address(RVA = "0xF14024", Offset = "0xF14024", Length = "0x3E8")]
	[Extension]
	[Token(Token = "0x6000090")]
	public static bool All(IEnumerable<TSource> source, Func<TSource, Boolean> predicate) { }

	[Address(RVA = "0xF1463C", Offset = "0xF1463C", Length = "0x3F0")]
	[Extension]
	[Token(Token = "0x600008F")]
	public static bool Any(IEnumerable<TSource> source, Func<TSource, Boolean> predicate) { }

	[Address(RVA = "0xF1440C", Offset = "0xF1440C", Length = "0x230")]
	[Extension]
	[Token(Token = "0x600008E")]
	public static bool Any(IEnumerable<TSource> source) { }

	[Address(RVA = "0xF14A2C", Offset = "0xF14A2C", Length = "0x90")]
	[Extension]
	[Token(Token = "0x600007C")]
	public static IEnumerable<TResult> Cast(IEnumerable source) { }

	[Address(RVA = "0xF14ABC", Offset = "0xF14ABC", Length = "0x94")]
	[IteratorStateMachine(typeof(<CastIterator>d__99`1))]
	[Token(Token = "0x600007D")]
	private static IEnumerable<TResult> CastIterator(IEnumerable source) { }

	[Address(RVA = "0xF14B50", Offset = "0xF14B50", Length = "0xA4")]
	[Token(Token = "0x600005E")]
	private static Func<TSource, Boolean> CombinePredicates(Func<TSource, Boolean> predicate1, Func<TSource, Boolean> predicate2) { }

	[Address(RVA = "0xF14BF4", Offset = "0xF14BF4", Length = "0xA8")]
	[Token(Token = "0x600005F")]
	private static Func<TSource, TResult> CombineSelectors(Func<TSource, TMiddle> selector1, Func<TMiddle, TResult> selector2) { }

	[Address(RVA = "0xF14C9C", Offset = "0xF14C9C", Length = "0x70")]
	[Extension]
	[Token(Token = "0x6000069")]
	public static IEnumerable<TSource> Concat(IEnumerable<TSource> first, IEnumerable<TSource> second) { }

	[Address(RVA = "0xF14D0C", Offset = "0xF14D0C", Length = "0xC8")]
	[IteratorStateMachine(typeof(<ConcatIterator>d__59`1))]
	[Token(Token = "0x600006A")]
	private static IEnumerable<TSource> ConcatIterator(IEnumerable<TSource> first, IEnumerable<TSource> second) { }

	[Address(RVA = "0xF14DD4", Offset = "0xF14DD4", Length = "0x1D8")]
	[Extension]
	[Token(Token = "0x6000093")]
	public static bool Contains(IEnumerable<TSource> source, TSource value) { }

	[Address(RVA = "0xF14FAC", Offset = "0xF14FAC", Length = "0x4DC")]
	[Extension]
	[Token(Token = "0x6000094")]
	public static bool Contains(IEnumerable<TSource> source, TSource value, IEqualityComparer<TSource> comparer) { }

	[Address(RVA = "0xF15488", Offset = "0xF15488", Length = "0x398")]
	[Extension]
	[Token(Token = "0x6000091")]
	public static int Count(IEnumerable<TSource> source) { }

	[Address(RVA = "0xF15820", Offset = "0xF15820", Length = "0x41C")]
	[Extension]
	[Token(Token = "0x6000092")]
	public static int Count(IEnumerable<TSource> source, Func<TSource, Boolean> predicate) { }

	[Address(RVA = "0xF15C3C", Offset = "0xF15C3C", Length = "0x5C")]
	[Extension]
	[Token(Token = "0x600006B")]
	public static IEnumerable<TSource> Distinct(IEnumerable<TSource> source) { }

	[Address(RVA = "0xF15C98", Offset = "0xF15C98", Length = "0x60")]
	[Extension]
	[Token(Token = "0x600006C")]
	public static IEnumerable<TSource> Distinct(IEnumerable<TSource> source, IEqualityComparer<TSource> comparer) { }

	[Address(RVA = "0xF15CF8", Offset = "0xF15CF8", Length = "0xC8")]
	[IteratorStateMachine(typeof(<DistinctIterator>d__68`1))]
	[Token(Token = "0x600006D")]
	private static IEnumerable<TSource> DistinctIterator(IEnumerable<TSource> source, IEqualityComparer<TSource> comparer) { }

	[Address(RVA = "0xF15DC0", Offset = "0xF15DC0", Length = "0x508")]
	[Extension]
	[Token(Token = "0x600008A")]
	public static TSource ElementAt(IEnumerable<TSource> source, int index) { }

	[Address(RVA = "0xF162C8", Offset = "0xF162C8", Length = "0x64")]
	[Token(Token = "0x600008D")]
	public static IEnumerable<TResult> Empty() { }

	[Address(RVA = "0xF1632C", Offset = "0xF1632C", Length = "0x74")]
	[Extension]
	[Token(Token = "0x6000070")]
	public static IEnumerable<TSource> Except(IEnumerable<TSource> first, IEnumerable<TSource> second) { }

	[Address(RVA = "0xF163A0", Offset = "0xF163A0", Length = "0xFC")]
	[IteratorStateMachine(typeof(<ExceptIterator>d__77`1))]
	[Token(Token = "0x6000071")]
	private static IEnumerable<TSource> ExceptIterator(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer) { }

	[Address(RVA = "0xF1649C", Offset = "0xF1649C", Length = "0x540")]
	[Extension]
	[Token(Token = "0x600007E")]
	public static TSource First(IEnumerable<TSource> source) { }

	[Address(RVA = "0xF169DC", Offset = "0xF169DC", Length = "0x4A8")]
	[Extension]
	[Token(Token = "0x600007F")]
	public static TSource First(IEnumerable<TSource> source, Func<TSource, Boolean> predicate) { }

	[Address(RVA = "0xF16E84", Offset = "0xF16E84", Length = "0x544")]
	[Extension]
	[Token(Token = "0x6000080")]
	public static TSource FirstOrDefault(IEnumerable<TSource> source) { }

	[Address(RVA = "0xF173C8", Offset = "0xF173C8", Length = "0x4B0")]
	[Extension]
	[Token(Token = "0x6000081")]
	public static TSource FirstOrDefault(IEnumerable<TSource> source, Func<TSource, Boolean> predicate) { }

	[Address(RVA = "0xF17878", Offset = "0xF17878", Length = "0x94")]
	[Extension]
	[Token(Token = "0x6000068")]
	public static IEnumerable<IGrouping`2<TKey, TSource>> GroupBy(IEnumerable<TSource> source, Func<TSource, TKey> keySelector) { }

	[Address(RVA = "0xF1790C", Offset = "0xF1790C", Length = "0x600")]
	[Extension]
	[Token(Token = "0x6000082")]
	public static TSource Last(IEnumerable<TSource> source) { }

	[Address(RVA = "0xF17F0C", Offset = "0xF17F0C", Length = "0x4D0")]
	[Extension]
	[Token(Token = "0x6000083")]
	public static TSource Last(IEnumerable<TSource> source, Func<TSource, Boolean> predicate) { }

	[Address(RVA = "0xF189E8", Offset = "0xF189E8", Length = "0x490")]
	[Extension]
	[Token(Token = "0x6000085")]
	public static TSource LastOrDefault(IEnumerable<TSource> source, Func<TSource, Boolean> predicate) { }

	[Address(RVA = "0xF183DC", Offset = "0xF183DC", Length = "0x60C")]
	[Extension]
	[Token(Token = "0x6000084")]
	public static TSource LastOrDefault(IEnumerable<TSource> source) { }

	[Address(RVA = "0x13AF200", Offset = "0x13AF200", Length = "0x304")]
	[Extension]
	[Token(Token = "0x6000098")]
	public static int Max(IEnumerable<Int32> source) { }

	[Address(RVA = "0xF18E78", Offset = "0xF18E78", Length = "0x48")]
	[Extension]
	[Token(Token = "0x6000099")]
	public static int Max(IEnumerable<TSource> source, Func<TSource, Int32> selector) { }

	[Address(RVA = "0x13AEEFC", Offset = "0x13AEEFC", Length = "0x304")]
	[Extension]
	[Token(Token = "0x6000097")]
	public static int Min(IEnumerable<Int32> source) { }

	[Address(RVA = "0xF18EC0", Offset = "0xF18EC0", Length = "0x58")]
	[Extension]
	[Token(Token = "0x600007A")]
	public static IEnumerable<TResult> OfType(IEnumerable source) { }

	[Address(RVA = "0xF18F18", Offset = "0xF18F18", Length = "0x94")]
	[IteratorStateMachine(typeof(<OfTypeIterator>d__97`1))]
	[Token(Token = "0x600007B")]
	private static IEnumerable<TResult> OfTypeIterator(IEnumerable source) { }

	[Address(RVA = "0xF18FAC", Offset = "0xF18FAC", Length = "0x70")]
	[Extension]
	[Token(Token = "0x6000066")]
	public static IOrderedEnumerable<TSource> OrderBy(IEnumerable<TSource> source, Func<TSource, TKey> keySelector) { }

	[Address(RVA = "0x13AEAFC", Offset = "0x13AEAFC", Length = "0x4C")]
	[Token(Token = "0x600008B")]
	public static IEnumerable<Int32> Range(int start, int count) { }

	[Address(RVA = "0x13AEB48", Offset = "0x13AEB48", Length = "0x80")]
	[IteratorStateMachine(typeof(<RangeIterator>d__115))]
	[Token(Token = "0x600008C")]
	private static IEnumerable<Int32> RangeIterator(int start, int count) { }

	[Address(RVA = "0xF1901C", Offset = "0xF1901C", Length = "0x58")]
	[Extension]
	[Token(Token = "0x6000072")]
	public static IEnumerable<TSource> Reverse(IEnumerable<TSource> source) { }

	[Address(RVA = "0xF19074", Offset = "0xF19074", Length = "0x94")]
	[IteratorStateMachine(typeof(<ReverseIterator>d__79`1))]
	[Token(Token = "0x6000073")]
	private static IEnumerable<TSource> ReverseIterator(IEnumerable<TSource> source) { }

	[Address(RVA = "0xF19108", Offset = "0xF19108", Length = "0x324")]
	[Extension]
	[Token(Token = "0x600005B")]
	public static IEnumerable<TResult> Select(IEnumerable<TSource> source, Func<TSource, TResult> selector) { }

	[Address(RVA = "0xF1942C", Offset = "0xF1942C", Length = "0x70")]
	[Extension]
	[Token(Token = "0x600005C")]
	public static IEnumerable<TResult> Select(IEnumerable<TSource> source, Func<TSource, Int32, TResult> selector) { }

	[Address(RVA = "0xF1949C", Offset = "0xF1949C", Length = "0xC8")]
	[IteratorStateMachine(typeof(<SelectIterator>d__5`2))]
	[Token(Token = "0x600005D")]
	private static IEnumerable<TResult> SelectIterator(IEnumerable<TSource> source, Func<TSource, Int32, TResult> selector) { }

	[Address(RVA = "0xF19564", Offset = "0xF19564", Length = "0x70")]
	[Extension]
	[Token(Token = "0x6000060")]
	public static IEnumerable<TResult> SelectMany(IEnumerable<TSource> source, Func<TSource, IEnumerable`1<TResult>> selector) { }

	[Address(RVA = "0xF195D4", Offset = "0xF195D4", Length = "0xC8")]
	[IteratorStateMachine(typeof(<SelectManyIterator>d__17`2))]
	[Token(Token = "0x6000061")]
	private static IEnumerable<TResult> SelectManyIterator(IEnumerable<TSource> source, Func<TSource, IEnumerable`1<TResult>> selector) { }

	[Address(RVA = "0xF196E0", Offset = "0xF196E0", Length = "0x76C")]
	[Extension]
	[Token(Token = "0x6000075")]
	public static bool SequenceEqual(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer) { }

	[Address(RVA = "0xF1969C", Offset = "0xF1969C", Length = "0x44")]
	[Extension]
	[Token(Token = "0x6000074")]
	public static bool SequenceEqual(IEnumerable<TSource> first, IEnumerable<TSource> second) { }

	[Address(RVA = "0xF19E4C", Offset = "0xF19E4C", Length = "0x644")]
	[Extension]
	[Token(Token = "0x6000086")]
	public static TSource Single(IEnumerable<TSource> source) { }

	[Address(RVA = "0xF1A490", Offset = "0xF1A490", Length = "0x518")]
	[Extension]
	[Token(Token = "0x6000087")]
	public static TSource Single(IEnumerable<TSource> source, Func<TSource, Boolean> predicate) { }

	[Address(RVA = "0xF1B02C", Offset = "0xF1B02C", Length = "0x530")]
	[Extension]
	[Token(Token = "0x6000089")]
	public static TSource SingleOrDefault(IEnumerable<TSource> source, Func<TSource, Boolean> predicate) { }

	[Address(RVA = "0xF1A9A8", Offset = "0xF1A9A8", Length = "0x684")]
	[Extension]
	[Token(Token = "0x6000088")]
	public static TSource SingleOrDefault(IEnumerable<TSource> source) { }

	[Address(RVA = "0xF1B55C", Offset = "0xF1B55C", Length = "0x60")]
	[Extension]
	[Token(Token = "0x6000064")]
	public static IEnumerable<TSource> Skip(IEnumerable<TSource> source, int count) { }

	[Address(RVA = "0xF1B5BC", Offset = "0xF1B5BC", Length = "0xC8")]
	[IteratorStateMachine(typeof(<SkipIterator>d__31`1))]
	[Token(Token = "0x6000065")]
	private static IEnumerable<TSource> SkipIterator(IEnumerable<TSource> source, int count) { }

	[Address(RVA = "0x13AEBFC", Offset = "0x13AEBFC", Length = "0x300")]
	[Extension]
	[Token(Token = "0x6000095")]
	public static int Sum(IEnumerable<Int32> source) { }

	[Address(RVA = "0xF1B684", Offset = "0xF1B684", Length = "0x48")]
	[Extension]
	[Token(Token = "0x6000096")]
	public static int Sum(IEnumerable<TSource> source, Func<TSource, Int32> selector) { }

	[Address(RVA = "0xF1B6CC", Offset = "0xF1B6CC", Length = "0x60")]
	[Extension]
	[Token(Token = "0x6000062")]
	public static IEnumerable<TSource> Take(IEnumerable<TSource> source, int count) { }

	[Address(RVA = "0xF1B72C", Offset = "0xF1B72C", Length = "0xC8")]
	[IteratorStateMachine(typeof(<TakeIterator>d__25`1))]
	[Token(Token = "0x6000063")]
	private static IEnumerable<TSource> TakeIterator(IEnumerable<TSource> source, int count) { }

	[Address(RVA = "0xF1B7F4", Offset = "0xF1B7F4", Length = "0xCC")]
	[Extension]
	[Token(Token = "0x6000067")]
	public static IOrderedEnumerable<TSource> ThenBy(IOrderedEnumerable<TSource> source, Func<TSource, TKey> keySelector) { }

	[Address(RVA = "0xF1B8C0", Offset = "0xF1B8C0", Length = "0x88")]
	[Extension]
	[Token(Token = "0x6000076")]
	public static TSource[] ToArray(IEnumerable<TSource> source) { }

	[Address(RVA = "0xF1B99C", Offset = "0xF1B99C", Length = "0x54C")]
	[Extension]
	[Token(Token = "0x6000079")]
	public static Dictionary<TKey, TElement> ToDictionary(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer) { }

	[Address(RVA = "0xF1B948", Offset = "0xF1B948", Length = "0x54")]
	[Extension]
	[Token(Token = "0x6000078")]
	public static Dictionary<TKey, TElement> ToDictionary(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector) { }

	[Address(RVA = "0xF1BEE8", Offset = "0xF1BEE8", Length = "0x80")]
	[Extension]
	[Token(Token = "0x6000077")]
	public static List<TSource> ToList(IEnumerable<TSource> source) { }

	[Address(RVA = "0xF1BF68", Offset = "0xF1BF68", Length = "0x74")]
	[Extension]
	[Token(Token = "0x600006E")]
	public static IEnumerable<TSource> Union(IEnumerable<TSource> first, IEnumerable<TSource> second) { }

	[Address(RVA = "0xF1BFDC", Offset = "0xF1BFDC", Length = "0xFC")]
	[IteratorStateMachine(typeof(<UnionIterator>d__71`1))]
	[Token(Token = "0x600006F")]
	private static IEnumerable<TSource> UnionIterator(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer) { }

	[Address(RVA = "0xF1C0D8", Offset = "0xF1C0D8", Length = "0x304")]
	[Extension]
	[Token(Token = "0x600005A")]
	public static IEnumerable<TSource> Where(IEnumerable<TSource> source, Func<TSource, Boolean> predicate) { }

}

