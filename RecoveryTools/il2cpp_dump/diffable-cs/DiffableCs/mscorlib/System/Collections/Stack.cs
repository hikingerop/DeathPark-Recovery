namespace System.Collections;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(StackDebugView))]
[Token(Token = "0x2000592")]
public class Stack : ICollection, IEnumerable, ICloneable
{
	[Token(Token = "0x2000594")]
	public class StackDebugView
	{

	}

	[Token(Token = "0x2000593")]
	private class StackEnumerator : IEnumerator, ICloneable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001743")]
		private Stack _stack; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001744")]
		private int _index; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4001745")]
		private int _version; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001746")]
		private object _currentElement; //Field offset: 0x20

		[Token(Token = "0x17000659")]
		public override object Current
		{
			[Address(RVA = "0x124C2E8", Offset = "0x124C2E8", Length = "0x8C")]
			[Token(Token = "0x600295D")]
			 get { } //Length: 140
		}

		[Address(RVA = "0x124BFA4", Offset = "0x124BFA4", Length = "0x40")]
		[Token(Token = "0x600295A")]
		internal StackEnumerator(Stack stack) { }

		[Address(RVA = "0x124C200", Offset = "0x124C200", Length = "0x8")]
		[Token(Token = "0x600295B")]
		public override object Clone() { }

		[Address(RVA = "0x124C2E8", Offset = "0x124C2E8", Length = "0x8C")]
		[Token(Token = "0x600295D")]
		public override object get_Current() { }

		[Address(RVA = "0x124C208", Offset = "0x124C208", Length = "0xE0")]
		[Token(Token = "0x600295C")]
		public override bool MoveNext() { }

		[Address(RVA = "0x124C374", Offset = "0x124C374", Length = "0x7C")]
		[Token(Token = "0x600295E")]
		public override void Reset() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400173F")]
	private Object[] _array; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001740")]
	private int _size; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4001741")]
	private int _version; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001742")]
	private object _syncRoot; //Field offset: 0x20

	[Token(Token = "0x17000656")]
	public override int Count
	{
		[Address(RVA = "0x124BB68", Offset = "0x124BB68", Length = "0x8")]
		[Token(Token = "0x6002950")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000657")]
	public override bool IsSynchronized
	{
		[Address(RVA = "0x124BB70", Offset = "0x124BB70", Length = "0x8")]
		[Token(Token = "0x6002951")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000658")]
	public override object SyncRoot
	{
		[Address(RVA = "0x124BB78", Offset = "0x124BB78", Length = "0x70")]
		[Token(Token = "0x6002952")]
		 get { } //Length: 112
	}

	[Address(RVA = "0x124BA44", Offset = "0x124BA44", Length = "0x5C")]
	[Token(Token = "0x600294E")]
	public Stack() { }

	[Address(RVA = "0x124BAA0", Offset = "0x124BAA0", Length = "0xC8")]
	[Token(Token = "0x600294F")]
	public Stack(int initialCapacity) { }

	[Address(RVA = "0x124BBE8", Offset = "0x124BBE8", Length = "0x30")]
	[Token(Token = "0x6002953")]
	public override void Clear() { }

	[Address(RVA = "0x124BC18", Offset = "0x124BC18", Length = "0x8C")]
	[Token(Token = "0x6002954")]
	public override object Clone() { }

	[Address(RVA = "0x124BCA4", Offset = "0x124BCA4", Length = "0x2A8")]
	[Token(Token = "0x6002955")]
	public override void CopyTo(Array array, int index) { }

	[Address(RVA = "0x124BB68", Offset = "0x124BB68", Length = "0x8")]
	[Token(Token = "0x6002950")]
	public override int get_Count() { }

	[Address(RVA = "0x124BB70", Offset = "0x124BB70", Length = "0x8")]
	[Token(Token = "0x6002951")]
	public override bool get_IsSynchronized() { }

	[Address(RVA = "0x124BB78", Offset = "0x124BB78", Length = "0x70")]
	[Token(Token = "0x6002952")]
	public override object get_SyncRoot() { }

	[Address(RVA = "0x124BF4C", Offset = "0x124BF4C", Length = "0x58")]
	[Token(Token = "0x6002956")]
	public override IEnumerator GetEnumerator() { }

	[Address(RVA = "0x124BFE4", Offset = "0x124BFE4", Length = "0x84")]
	[Token(Token = "0x6002957")]
	public override object Peek() { }

	[Address(RVA = "0x124C068", Offset = "0x124C068", Length = "0x94")]
	[Token(Token = "0x6002958")]
	public override object Pop() { }

	[Address(RVA = "0x124C0FC", Offset = "0x124C0FC", Length = "0x104")]
	[Token(Token = "0x6002959")]
	public override void Push(object obj) { }

}

