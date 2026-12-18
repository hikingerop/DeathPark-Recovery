namespace UnityEngine.Purchasing.Interfaces;

[NullableContext(1)]
[Token(Token = "0x2000092")]
internal interface IGoogleQueryPurchasesUseCase
{

	[NullableContext(2)]
	[Token(Token = "0x6000283")]
	public Task<IGooglePurchase> GetPurchaseByToken(string purchaseToken) { }

	[Token(Token = "0x6000282")]
	public Task<List`1<IGooglePurchase>> QueryPurchases() { }

}

