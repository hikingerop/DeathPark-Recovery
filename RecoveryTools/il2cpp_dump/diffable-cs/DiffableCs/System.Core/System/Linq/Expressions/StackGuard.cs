namespace System.Linq.Expressions;

[Token(Token = "0x20000BA")]
internal sealed class StackGuard
{
	[CompilerGenerated]
	[Token(Token = "0x20000BB")]
	private sealed class <>c__3
	{
		[Token(Token = "0x40001C1")]
		public static readonly <>c__3<T1, T2> <>9; //Field offset: 0x0
		[Token(Token = "0x40001C2")]
		public static Func<Object, Object> <>9__3_0; //Field offset: 0x0

		[Address(RVA = "0xF6ACDC", Offset = "0xF6ACDC", Length = "0xD8")]
		[Token(Token = "0x60004B7")]
		private static <>c__3`2() { }

		[Address(RVA = "0xF6ADB4", Offset = "0xF6ADB4", Length = "0x8")]
		[Token(Token = "0x60004B8")]
		public <>c__3`2() { }

		[Address(RVA = "0xF6ADBC", Offset = "0xF6ADBC", Length = "0x218")]
		[Token(Token = "0x60004B9")]
		internal object <RunOnEmptyStack>b__3_0(object s) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001C0")]
	private int _executionStackCount; //Field offset: 0x10

	[Address(RVA = "0x13D91D0", Offset = "0x13D91D0", Length = "0x8")]
	[Token(Token = "0x60004B6")]
	public StackGuard() { }

	[Address(RVA = "0xF52400", Offset = "0xF52400", Length = "0x2CC")]
	[Token(Token = "0x60004B4")]
	public void RunOnEmptyStack(Action<T1, T2> action, T1 arg1, T2 arg2) { }

	[Address(RVA = "0xF526CC", Offset = "0xF526CC", Length = "0x3FC")]
	[Token(Token = "0x60004B5")]
	private R RunOnEmptyStackCore(Func<Object, R> action, object state) { }

	[Address(RVA = "0x13D9170", Offset = "0x13D9170", Length = "0x60")]
	[Token(Token = "0x60004B3")]
	public bool TryEnterOnCurrentStack() { }

}

