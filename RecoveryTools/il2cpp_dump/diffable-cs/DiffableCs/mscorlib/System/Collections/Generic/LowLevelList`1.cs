namespace System.Collections.Generic;

[DebuggerDisplay("Count = {Count}")]
[DefaultMember("Item")]
[Token(Token = "0x20005E4")]
internal class LowLevelList
{
	[Token(Token = "0x4001807")]
	private static readonly T[] s_emptyArray; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001804")]
	protected T[] _items; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001805")]
	protected int _size; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001806")]
	protected int _version; //Field offset: 0x0

	[Token(Token = "0x17000724")]
	public int Capacity
	{
		[Address(RVA = "0x1017FE4", Offset = "0x1017FE4", Length = "0x18")]
		[Token(Token = "0x6002C5A")]
		 get { } //Length: 24
		[Address(RVA = "0x1017FFC", Offset = "0x1017FFC", Length = "0x11C")]
		[Token(Token = "0x6002C5B")]
		 set { } //Length: 284
	}

	[Token(Token = "0x17000725")]
	public override int Count
	{
		[Address(RVA = "0x1018118", Offset = "0x1018118", Length = "0x8")]
		[Token(Token = "0x6002C5C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000726")]
	public override T Item
	{
		[Address(RVA = "0x1018120", Offset = "0x1018120", Length = "0x98")]
		[Token(Token = "0x6002C5D")]
		 get { } //Length: 152
		[Address(RVA = "0x10181B8", Offset = "0x10181B8", Length = "0xEC")]
		[Token(Token = "0x6002C5E")]
		 set { } //Length: 236
	}

	[Address(RVA = "0x10194BC", Offset = "0x10194BC", Length = "0xC0")]
	[Token(Token = "0x6002C6C")]
	private static LowLevelList`1() { }

	[Address(RVA = "0x1017E94", Offset = "0x1017E94", Length = "0x74")]
	[Token(Token = "0x6002C58")]
	public LowLevelList`1() { }

	[Address(RVA = "0x1017F08", Offset = "0x1017F08", Length = "0xDC")]
	[Token(Token = "0x6002C59")]
	public LowLevelList`1(int capacity) { }

	[Address(RVA = "0x10182A4", Offset = "0x10182A4", Length = "0x104")]
	[Token(Token = "0x6002C5F")]
	public override void Add(T item) { }

	[Address(RVA = "0x10183F0", Offset = "0x10183F0", Length = "0x1C")]
	[Token(Token = "0x6002C61")]
	public void AddRange(IEnumerable<T> collection) { }

	[Address(RVA = "0x101840C", Offset = "0x101840C", Length = "0x3C")]
	[Token(Token = "0x6002C62")]
	public override void Clear() { }

	[Address(RVA = "0x1018448", Offset = "0x1018448", Length = "0x1DC")]
	[Token(Token = "0x6002C63")]
	public override bool Contains(T item) { }

	[Address(RVA = "0x1018624", Offset = "0x1018624", Length = "0x20")]
	[Token(Token = "0x6002C64")]
	public override void CopyTo(T[] array, int arrayIndex) { }

	[Address(RVA = "0x10183A8", Offset = "0x10183A8", Length = "0x48")]
	[Token(Token = "0x6002C60")]
	private void EnsureCapacity(int min) { }

	[Address(RVA = "0x1017FE4", Offset = "0x1017FE4", Length = "0x18")]
	[Token(Token = "0x6002C5A")]
	public int get_Capacity() { }

	[Address(RVA = "0x1018118", Offset = "0x1018118", Length = "0x8")]
	[Token(Token = "0x6002C5C")]
	public override int get_Count() { }

	[Address(RVA = "0x1018120", Offset = "0x1018120", Length = "0x98")]
	[Token(Token = "0x6002C5D")]
	public override T get_Item(int index) { }

	[Address(RVA = "0x1018644", Offset = "0x1018644", Length = "0xF4")]
	[Token(Token = "0x6002C65")]
	public override int IndexOf(T item) { }

	[Address(RVA = "0x1018738", Offset = "0x1018738", Length = "0x16C")]
	[Token(Token = "0x6002C66")]
	public override void Insert(int index, T item) { }

	[Address(RVA = "0x10188A4", Offset = "0x10188A4", Length = "0x670")]
	[Token(Token = "0x6002C67")]
	public void InsertRange(int index, IEnumerable<T> collection) { }

	[Address(RVA = "0x1018F14", Offset = "0x1018F14", Length = "0x110")]
	[Token(Token = "0x6002C68")]
	public override bool Remove(T item) { }

	[Address(RVA = "0x1019024", Offset = "0x1019024", Length = "0x314")]
	[Token(Token = "0x6002C69")]
	public int RemoveAll(Predicate<T> match) { }

	[Address(RVA = "0x1019338", Offset = "0x1019338", Length = "0x11C")]
	[Token(Token = "0x6002C6A")]
	public override void RemoveAt(int index) { }

	[Address(RVA = "0x1017FFC", Offset = "0x1017FFC", Length = "0x11C")]
	[Token(Token = "0x6002C5B")]
	public void set_Capacity(int value) { }

	[Address(RVA = "0x10181B8", Offset = "0x10181B8", Length = "0xEC")]
	[Token(Token = "0x6002C5E")]
	public override void set_Item(int index, T value) { }

	[Address(RVA = "0x1019454", Offset = "0x1019454", Length = "0x68")]
	[Token(Token = "0x6002C6B")]
	public T[] ToArray() { }

}

