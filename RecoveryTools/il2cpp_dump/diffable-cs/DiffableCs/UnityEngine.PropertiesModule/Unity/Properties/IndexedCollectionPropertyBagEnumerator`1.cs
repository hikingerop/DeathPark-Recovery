namespace Unity.Properties;

[Token(Token = "0x2000033")]
internal struct IndexedCollectionPropertyBagEnumerator : IEnumerator<IProperty`1<TContainer>>, IEnumerator, IDisposable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000047")]
	private readonly IIndexedCollectionPropertyBagEnumerator<TContainer> m_Impl; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000048")]
	private readonly IndexedCollectionSharedPropertyState m_Previous; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000049")]
	private TContainer m_Container; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400004A")]
	private int m_Position; //Field offset: 0x0

	[Token(Token = "0x17000023")]
	public override IProperty<TContainer> Current
	{
		[Address(RVA = "0xFFC3F8", Offset = "0xFFC3F8", Length = "0xE0")]
		[Token(Token = "0x60000A6")]
		 get { } //Length: 224
	}

	[Token(Token = "0x17000024")]
	private override object System.Collections.IEnumerator.Current
	{
		[Address(RVA = "0xFFC4D8", Offset = "0xFFC4D8", Length = "0x38")]
		[Token(Token = "0x60000A7")]
		private get { } //Length: 56
	}

	[Address(RVA = "0xFFC154", Offset = "0xFFC154", Length = "0x2A4")]
	[Token(Token = "0x60000A5")]
	internal IndexedCollectionPropertyBagEnumerator`1(IIndexedCollectionPropertyBagEnumerator<TContainer> impl, TContainer container) { }

	[Address(RVA = "0xFFCA10", Offset = "0xFFCA10", Length = "0x4")]
	[Token(Token = "0x60000AA")]
	public override void Dispose() { }

	[Address(RVA = "0xFFC3F8", Offset = "0xFFC3F8", Length = "0xE0")]
	[Token(Token = "0x60000A6")]
	public override IProperty<TContainer> get_Current() { }

	[Address(RVA = "0xFFC510", Offset = "0xFFC510", Length = "0x3A0")]
	[Token(Token = "0x60000A8")]
	public override bool MoveNext() { }

	[Address(RVA = "0xFFC8B0", Offset = "0xFFC8B0", Length = "0x160")]
	[Token(Token = "0x60000A9")]
	public override void Reset() { }

	[Address(RVA = "0xFFC4D8", Offset = "0xFFC4D8", Length = "0x38")]
	[Token(Token = "0x60000A7")]
	private override object System.Collections.IEnumerator.get_Current() { }

}

