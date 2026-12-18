namespace UnityEngine.Purchasing.Interfaces;

[NullableContext(1)]
[Token(Token = "0x200008F")]
internal interface IGooglePurchaseService
{

	[Token(Token = "0x600027C")]
	public void Purchase(ProductDefinition product, Order currentOrder, Nullable<GooglePlayReplacementMode> desiredReplacementMode) { }

	[Token(Token = "0x600027D")]
	public void SetProductCache(IProductCache productCache) { }

}

