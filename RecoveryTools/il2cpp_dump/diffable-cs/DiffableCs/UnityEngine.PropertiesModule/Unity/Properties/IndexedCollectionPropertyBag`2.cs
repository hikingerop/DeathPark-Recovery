namespace Unity.Properties;

[Token(Token = "0x2000036")]
public class IndexedCollectionPropertyBag : PropertyBag<TList>, IListPropertyBag<TList, TElement>, ICollectionPropertyBag<TList, TElement>, IPropertyBag<TList>, IPropertyBag, ICollectionPropertyBagAccept<TList>, IListPropertyBagAccept<TList>, IListPropertyAccept<TList>, IIndexedProperties<TList>, IConstructorWithCount<TList>, IConstructor, IIndexedCollectionPropertyBagEnumerator<TList>
{
	[Token(Token = "0x2000037")]
	private class ListElementProperty : Property<TList, TElement>, IListElementProperty
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400004E")]
		internal int m_Index; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400004F")]
		internal bool m_IsReadOnly; //Field offset: 0x0

		[Token(Token = "0x17000025")]
		public override int Index
		{
			[Address(RVA = "0x1011438", Offset = "0x1011438", Length = "0x8")]
			[Token(Token = "0x60000BC")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000027")]
		public virtual bool IsReadOnly
		{
			[Address(RVA = "0x1011460", Offset = "0x1011460", Length = "0x8")]
			[Token(Token = "0x60000BE")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000026")]
		public virtual string Name
		{
			[Address(RVA = "0x1011440", Offset = "0x1011440", Length = "0x20")]
			[Token(Token = "0x60000BD")]
			 get { } //Length: 32
		}

		[Address(RVA = "0x10116F8", Offset = "0x10116F8", Length = "0x10")]
		[Token(Token = "0x60000C1")]
		public ListElementProperty() { }

		[Address(RVA = "0x1011438", Offset = "0x1011438", Length = "0x8")]
		[Token(Token = "0x60000BC")]
		public override int get_Index() { }

		[Address(RVA = "0x1011460", Offset = "0x1011460", Length = "0x8")]
		[Token(Token = "0x60000BE")]
		public virtual bool get_IsReadOnly() { }

		[Address(RVA = "0x1011440", Offset = "0x1011440", Length = "0x20")]
		[Token(Token = "0x60000BD")]
		public virtual string get_Name() { }

		[Address(RVA = "0x1011468", Offset = "0x1011468", Length = "0x130")]
		[Token(Token = "0x60000BF")]
		public virtual TElement GetValue(ref TList container) { }

		[Address(RVA = "0x1011598", Offset = "0x1011598", Length = "0x160")]
		[Token(Token = "0x60000C0")]
		public virtual void SetValue(ref TList container, TElement value) { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400004D")]
	private readonly ListElementProperty<TList, TElement> m_Property; //Field offset: 0x0

	[Address(RVA = "0xFFD118", Offset = "0xFFD118", Length = "0x98")]
	[Token(Token = "0x60000BB")]
	public IndexedCollectionPropertyBag`2() { }

	[Address(RVA = "0xFFCA14", Offset = "0xFFCA14", Length = "0xBC")]
	[Token(Token = "0x60000AF")]
	public virtual PropertyCollection<TList> GetProperties() { }

	[Address(RVA = "0xFFCAD0", Offset = "0xFFCAD0", Length = "0x184")]
	[Token(Token = "0x60000B0")]
	public virtual PropertyCollection<TList> GetProperties(ref TList container) { }

	[Address(RVA = "0xFFCFB4", Offset = "0xFFCFB4", Length = "0x20")]
	[Token(Token = "0x60000B6")]
	protected override TList InstantiateWithCount(int count) { }

	[Address(RVA = "0xFFCC54", Offset = "0xFFCC54", Length = "0x15C")]
	[Token(Token = "0x60000B1")]
	public override bool TryGetProperty(ref TList container, int index, out IProperty<TList>& property) { }

	[Address(RVA = "0xFFCDB0", Offset = "0xFFCDB0", Length = "0xAC")]
	[Token(Token = "0x60000B2")]
	private override void Unity.Properties.ICollectionPropertyBagAccept<TList>.Accept(ICollectionPropertyBagVisitor visitor, ref TList container) { }

	[Address(RVA = "0xFFCF08", Offset = "0xFFCF08", Length = "0xAC")]
	[Token(Token = "0x60000B5")]
	private override TList Unity.Properties.IConstructorWithCount<TList>.InstantiateWithCount(int count) { }

	[Address(RVA = "0xFFCFD4", Offset = "0xFFCFD4", Length = "0xE0")]
	[Token(Token = "0x60000B7")]
	private override int Unity.Properties.IIndexedCollectionPropertyBagEnumerator<TList>.GetCount(ref TList container) { }

	[Address(RVA = "0xFFD0B4", Offset = "0xFFD0B4", Length = "0x8")]
	[Token(Token = "0x60000B8")]
	private override IProperty<TList> Unity.Properties.IIndexedCollectionPropertyBagEnumerator<TList>.GetSharedProperty() { }

	[Address(RVA = "0xFFD0BC", Offset = "0xFFD0BC", Length = "0x3C")]
	[Token(Token = "0x60000B9")]
	private override IndexedCollectionSharedPropertyState Unity.Properties.IIndexedCollectionPropertyBagEnumerator<TList>.GetSharedPropertyState() { }

	[Address(RVA = "0xFFD0F8", Offset = "0xFFD0F8", Length = "0x20")]
	[Token(Token = "0x60000BA")]
	private override void Unity.Properties.IIndexedCollectionPropertyBagEnumerator<TList>.SetSharedPropertyState(IndexedCollectionSharedPropertyState state) { }

	[Address(RVA = "0xEEC984", Offset = "0xEEC984", Length = "0x158")]
	[Token(Token = "0x60000B4")]
	private override void Unity.Properties.IListPropertyAccept<TList>.Accept(IListPropertyVisitor visitor, Property<TContainer, TList> property, ref TContainer container, ref TList list) { }

	[Address(RVA = "0xFFCE5C", Offset = "0xFFCE5C", Length = "0xAC")]
	[Token(Token = "0x60000B3")]
	private override void Unity.Properties.IListPropertyBagAccept<TList>.Accept(IListPropertyBagVisitor visitor, ref TList list) { }

}

