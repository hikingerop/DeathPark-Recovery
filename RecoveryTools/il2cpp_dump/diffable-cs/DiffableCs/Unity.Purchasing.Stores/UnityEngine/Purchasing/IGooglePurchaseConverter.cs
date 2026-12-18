namespace UnityEngine.Purchasing;

[NullableContext(1)]
[Token(Token = "0x2000045")]
internal interface IGooglePurchaseConverter
{

	[Token(Token = "0x60000FF")]
	public Order CreateOrderFromPurchase(IGooglePurchase purchase, IProductCache productCache) { }

}

