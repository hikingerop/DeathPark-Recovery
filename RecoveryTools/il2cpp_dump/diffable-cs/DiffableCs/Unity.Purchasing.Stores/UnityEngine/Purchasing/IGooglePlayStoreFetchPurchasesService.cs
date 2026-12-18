namespace UnityEngine.Purchasing;

[Token(Token = "0x2000054")]
internal interface IGooglePlayStoreFetchPurchasesService
{

	[Token(Token = "0x6000131")]
	public void FetchPurchases() { }

	[Token(Token = "0x600012F")]
	public void SetProductCache(IProductCache productCache) { }

	[Token(Token = "0x6000130")]
	public void SetPurchaseFetchCallback(IStorePurchaseFetchCallback fetchCallback) { }

}

