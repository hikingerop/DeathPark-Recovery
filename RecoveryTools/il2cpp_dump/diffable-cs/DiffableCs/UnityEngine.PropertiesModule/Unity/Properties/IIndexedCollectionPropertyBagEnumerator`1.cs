namespace Unity.Properties;

[Token(Token = "0x2000034")]
internal interface IIndexedCollectionPropertyBagEnumerator
{

	[Token(Token = "0x60000AB")]
	public int GetCount(ref TContainer container) { }

	[Token(Token = "0x60000AC")]
	public IProperty<TContainer> GetSharedProperty() { }

	[Token(Token = "0x60000AD")]
	public IndexedCollectionSharedPropertyState GetSharedPropertyState() { }

	[Token(Token = "0x60000AE")]
	public void SetSharedPropertyState(IndexedCollectionSharedPropertyState state) { }

}

