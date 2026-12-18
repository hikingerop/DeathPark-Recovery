namespace System.Collections.Generic;

[DefaultMember("Item")]
[Token(Token = "0x20005D8")]
internal class LowLevelDictionary
{
	[Token(Token = "0x20005DA")]
	private sealed class DefaultComparer : IEqualityComparer<T>
	{

		[Address(RVA = "0xFBBC80", Offset = "0xFBBC80", Length = "0x8")]
		[Token(Token = "0x6002C25")]
		public DefaultComparer`1() { }

		[Address(RVA = "0xFBB900", Offset = "0xFBB900", Length = "0x2C8")]
		[Token(Token = "0x6002C23")]
		public override bool Equals(T x, T y) { }

		[Address(RVA = "0xFBBBC8", Offset = "0xFBBBC8", Length = "0xB8")]
		[Token(Token = "0x6002C24")]
		public override int GetHashCode(T obj) { }

	}

	[Token(Token = "0x20005D9")]
	private sealed class Entry
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017EF")]
		public TKey _key; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017F0")]
		public TValue _value; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017F1")]
		public Entry<TKey, TValue> _next; //Field offset: 0x0

		[Address(RVA = "0xFD3888", Offset = "0xFD3888", Length = "0x8")]
		[Token(Token = "0x6002C22")]
		public Entry() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017EB")]
	private Entry<TKey, TValue>[] _buckets; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017EC")]
	private int _numEntries; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017ED")]
	private int _version; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40017EE")]
	private IEqualityComparer<TKey> _comparer; //Field offset: 0x0

	[Token(Token = "0x17000719")]
	public TKey Item
	{
		[Address(RVA = "0x1016B24", Offset = "0x1016B24", Length = "0x2C8")]
		[Token(Token = "0x6002C1B")]
		 set { } //Length: 712
	}

	[Address(RVA = "0x1016A4C", Offset = "0x1016A4C", Length = "0x8C")]
	[Token(Token = "0x6002C19")]
	public LowLevelDictionary`2() { }

	[Address(RVA = "0x1016AD8", Offset = "0x1016AD8", Length = "0x4C")]
	[Token(Token = "0x6002C1A")]
	public LowLevelDictionary`2(int capacity, IEqualityComparer<TKey> comparer) { }

	[Address(RVA = "0x1016DEC", Offset = "0x1016DEC", Length = "0x54")]
	[Token(Token = "0x6002C1C")]
	public void Clear(int capacity = 17) { }

	[Address(RVA = "0x1017764", Offset = "0x1017764", Length = "0x38C")]
	[Token(Token = "0x6002C20")]
	private void ExpandBuckets() { }

	[Address(RVA = "0x1017228", Offset = "0x1017228", Length = "0x27C")]
	[Token(Token = "0x6002C1E")]
	private Entry<TKey, TValue> Find(TKey key) { }

	[Address(RVA = "0x1017AF0", Offset = "0x1017AF0", Length = "0x17C")]
	[Token(Token = "0x6002C21")]
	private int GetBucket(TKey key, int numBuckets = 0) { }

	[Address(RVA = "0x1016E40", Offset = "0x1016E40", Length = "0x3E8")]
	[Token(Token = "0x6002C1D")]
	public bool Remove(TKey key) { }

	[Address(RVA = "0x1016B24", Offset = "0x1016B24", Length = "0x2C8")]
	[Token(Token = "0x6002C1B")]
	public void set_Item(TKey key, TValue value) { }

	[Address(RVA = "0x10174A4", Offset = "0x10174A4", Length = "0x2C0")]
	[Token(Token = "0x6002C1F")]
	private Entry<TKey, TValue> UncheckedAdd(TKey key, TValue value) { }

}

