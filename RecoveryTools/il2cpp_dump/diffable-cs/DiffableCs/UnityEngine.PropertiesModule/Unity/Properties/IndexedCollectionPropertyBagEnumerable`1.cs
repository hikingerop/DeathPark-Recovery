namespace Unity.Properties;

[IsReadOnly]
[Token(Token = "0x2000032")]
internal struct IndexedCollectionPropertyBagEnumerable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000045")]
	private readonly IIndexedCollectionPropertyBagEnumerator<TContainer> m_Impl; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000046")]
	private readonly TContainer m_Container; //Field offset: 0x0

	[Address(RVA = "0xFFBDF0", Offset = "0xFFBDF0", Length = "0x170")]
	[Token(Token = "0x60000A3")]
	public IndexedCollectionPropertyBagEnumerable`1(IIndexedCollectionPropertyBagEnumerator<TContainer> impl, TContainer container) { }

	[Address(RVA = "0xFFBF60", Offset = "0xFFBF60", Length = "0x1F4")]
	[Token(Token = "0x60000A4")]
	public IndexedCollectionPropertyBagEnumerator<TContainer> GetEnumerator() { }

}

