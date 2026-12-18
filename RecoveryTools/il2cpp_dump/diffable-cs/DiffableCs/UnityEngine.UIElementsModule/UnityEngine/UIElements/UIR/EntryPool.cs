namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x200051D")]
internal class EntryPool
{
	[CompilerGenerated]
	[Token(Token = "0x200051E")]
	private sealed class <>c
	{
		[Token(Token = "0x40010DA")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1BCA134", Offset = "0x1BCA134", Length = "0x5C")]
		[Token(Token = "0x60024AB")]
		private static <>c() { }

		[Address(RVA = "0x1BCA190", Offset = "0x1BCA190", Length = "0x8")]
		[Token(Token = "0x60024AC")]
		public <>c() { }

		[Address(RVA = "0x1BCA198", Offset = "0x1BCA198", Length = "0x54")]
		[Token(Token = "0x60024AD")]
		internal Entry <.cctor>b__8_0() { }

		[Address(RVA = "0x1BCA1EC", Offset = "0x1BCA1EC", Length = "0x18")]
		[Token(Token = "0x60024AE")]
		internal void <.cctor>b__8_1(Entry e) { }

	}

	[Token(Token = "0x40010D5")]
	private const int k_StackSize = 128; //Field offset: 0x0
	[Token(Token = "0x40010D8")]
	private static readonly Func<Entry> k_CreateAction; //Field offset: 0x0
	[Token(Token = "0x40010D9")]
	private static readonly Action<Entry> k_ResetAction; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40010D6")]
	private Stack<Entry>[] m_ThreadEntries; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40010D7")]
	private ImplicitPool<Entry> m_SharedPool; //Field offset: 0x18

	[Address(RVA = "0x1BCA00C", Offset = "0x1BCA00C", Length = "0x128")]
	[Token(Token = "0x60024AA")]
	private static EntryPool() { }

	[Address(RVA = "0x1BC9BC0", Offset = "0x1BC9BC0", Length = "0x1B0")]
	[Token(Token = "0x60024A7")]
	public EntryPool(int maxCapacity = 1024) { }

	[Address(RVA = "0x1BC9D70", Offset = "0x1BC9D70", Length = "0x1E0")]
	[Token(Token = "0x60024A8")]
	public Entry Get() { }

	[Address(RVA = "0x1BC9F50", Offset = "0x1BC9F50", Length = "0xBC")]
	[Token(Token = "0x60024A9")]
	public void ReturnAll() { }

}

