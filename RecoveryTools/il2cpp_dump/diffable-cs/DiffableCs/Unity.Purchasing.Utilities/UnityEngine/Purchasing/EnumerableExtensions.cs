namespace UnityEngine.Purchasing;

[Extension]
[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200000C")]
internal static class EnumerableExtensions
{
	[CompilerGenerated]
	[Token(Token = "0x200000D")]
	private sealed class <>c__0
	{
		[Nullable(0)]
		[Token(Token = "0x400000D")]
		public static readonly <>c__0<T> <>9; //Field offset: 0x0
		[Nullable(0)]
		[Token(Token = "0x400000E")]
		public static Func<T, Boolean> <>9__0_0; //Field offset: 0x0

		[Address(RVA = "0xF69C4C", Offset = "0xF69C4C", Length = "0xD8")]
		[Token(Token = "0x600001D")]
		private static <>c__0`1() { }

		[Address(RVA = "0xF69D24", Offset = "0xF69D24", Length = "0x8")]
		[Token(Token = "0x600001E")]
		public <>c__0`1() { }

		[Address(RVA = "0xF69D2C", Offset = "0xF69D2C", Length = "0x98")]
		[NullableContext(0)]
		[Token(Token = "0x600001F")]
		internal bool <NonNull>b__0_0(T obj) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200000E")]
	private sealed class <IgnoreExceptions>d__1 : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400000F")]
		private int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Nullable(0)]
		[Token(Token = "0x4000010")]
		private T <>2__current; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000011")]
		private int <>l__initialThreadId; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Nullable(0)]
		[Token(Token = "0x4000012")]
		private IEnumerable<T> enumerable; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Nullable(0)]
		[Token(Token = "0x4000013")]
		public IEnumerable<T> <>3__enumerable; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		[Token(Token = "0x4000014")]
		private Action<TException> onException; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		[Token(Token = "0x4000015")]
		public Action<TException> <>3__onException; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Nullable(0)]
		[Token(Token = "0x4000016")]
		private IEnumerator<T> <enumerator>5__2; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000017")]
		private bool <hasNext>5__3; //Field offset: 0x0

		[Token(Token = "0x17000005")]
		private override T System.Collections.Generic.IEnumerator<T>.Current
		{
			[Address(RVA = "0xF7A5D0", Offset = "0xF7A5D0", Length = "0x44")]
			[DebuggerHidden]
			[Token(Token = "0x6000024")]
			private get { } //Length: 68
		}

		[Token(Token = "0x17000006")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xF7A648", Offset = "0xF7A648", Length = "0xA4")]
			[DebuggerHidden]
			[Token(Token = "0x6000026")]
			private get { } //Length: 164
		}

		[Address(RVA = "0xF79CEC", Offset = "0xF79CEC", Length = "0x94")]
		[DebuggerHidden]
		[Token(Token = "0x6000020")]
		public <IgnoreExceptions>d__1`2(int <>1__state) { }

		[Address(RVA = "0xF7A4B0", Offset = "0xF7A4B0", Length = "0x120")]
		[Token(Token = "0x6000023")]
		private void <>m__Finally1() { }

		[Address(RVA = "0xF79DDC", Offset = "0xF79DDC", Length = "0x6D4")]
		[Token(Token = "0x6000022")]
		private override bool MoveNext() { }

		[Address(RVA = "0xF7A6EC", Offset = "0xF7A6EC", Length = "0x188")]
		[DebuggerHidden]
		[Token(Token = "0x6000027")]
		private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

		[Address(RVA = "0xF7A5D0", Offset = "0xF7A5D0", Length = "0x44")]
		[DebuggerHidden]
		[Token(Token = "0x6000024")]
		private override T System.Collections.Generic.IEnumerator<T>.get_Current() { }

		[Address(RVA = "0xF7A874", Offset = "0xF7A874", Length = "0x10")]
		[DebuggerHidden]
		[Token(Token = "0x6000028")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0xF7A648", Offset = "0xF7A648", Length = "0xA4")]
		[DebuggerHidden]
		[Token(Token = "0x6000026")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xF7A614", Offset = "0xF7A614", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x6000025")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xF79D80", Offset = "0xF79D80", Length = "0x5C")]
		[DebuggerHidden]
		[Token(Token = "0x6000021")]
		private override void System.IDisposable.Dispose() { }

	}


	[Address(RVA = "0xF20B9C", Offset = "0xF20B9C", Length = "0xC8")]
	[Extension]
	[IteratorStateMachine(typeof(<IgnoreExceptions>d__1`2))]
	[Token(Token = "0x600001C")]
	public static IEnumerable<T> IgnoreExceptions(IEnumerable<T> enumerable, Action<TException> onException = null) { }

	[Address(RVA = "0xF20C64", Offset = "0xF20C64", Length = "0x144")]
	[Extension]
	[Token(Token = "0x600001B")]
	public static IEnumerable<T> NonNull(IEnumerable<T> enumerable) { }

}

