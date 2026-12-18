namespace System.Dynamic.Utils;

[DefaultMember("Item")]
[Token(Token = "0x200027A")]
internal sealed class CacheDict
{
	[Token(Token = "0x200027B")]
	private sealed class Entry
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000483")]
		internal readonly int _hash; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000484")]
		internal readonly TKey _key; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000485")]
		internal readonly TValue _value; //Field offset: 0x0

		[Address(RVA = "0xFD3710", Offset = "0xFD3710", Length = "0x178")]
		[Token(Token = "0x6000C62")]
		internal Entry(int hash, TKey key, TValue value) { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000481")]
	private readonly int _mask; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000482")]
	private readonly Entry<TKey, TValue>[] _entries; //Field offset: 0x0

	[Token(Token = "0x17000285")]
	internal TKey Item
	{
		[Address(RVA = "0xFA171C", Offset = "0xFA171C", Length = "0x158")]
		[Token(Token = "0x6000C61")]
		internal set { } //Length: 344
	}

	[Address(RVA = "0xFA0EF8", Offset = "0xFA0EF8", Length = "0x68")]
	[Token(Token = "0x6000C5D")]
	internal CacheDict`2(int size) { }

	[Address(RVA = "0xFA12C4", Offset = "0xFA12C4", Length = "0x458")]
	[Token(Token = "0x6000C60")]
	internal void Add(TKey key, TValue value) { }

	[Address(RVA = "0xFA0F60", Offset = "0xFA0F60", Length = "0x20")]
	[Token(Token = "0x6000C5E")]
	private static int AlignSize(int size) { }

	[Address(RVA = "0xFA171C", Offset = "0xFA171C", Length = "0x158")]
	[Token(Token = "0x6000C61")]
	internal void set_Item(TKey key, TValue value) { }

	[Address(RVA = "0xFA0F80", Offset = "0xFA0F80", Length = "0x344")]
	[Token(Token = "0x6000C5F")]
	internal bool TryGetValue(TKey key, out TValue value) { }

}

