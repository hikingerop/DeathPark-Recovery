namespace Unity.Properties;

[Token(Token = "0x2000030")]
public interface ISetPropertyBag : ICollectionPropertyBag<TSet, TElement>, IPropertyBag<TSet>, IPropertyBag, ICollectionPropertyBagAccept<TSet>, ISetPropertyBagAccept<TSet>, IKeyedProperties<TSet, Object>
{

}

