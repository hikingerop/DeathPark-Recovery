namespace UnityEngine.Purchasing.Interfaces;

[NullableContext(1)]
[Token(Token = "0x200011E")]
internal interface IGooglePlayStoreService
{

	[Token(Token = "0x6000356")]
	public void FetchProducts(IReadOnlyCollection<ProductDefinition> products, Action<List`1<ProductDescription>> onProductsReceived, Action<GoogleFetchProductException> onFetchProductsFailed) { }

	[Token(Token = "0x6000359")]
	public void FetchPurchases(Action<List`1<IGooglePurchase>> onQueryPurchaseSucceed, Action<String> onQueryPurchaseFailed) { }

	[Token(Token = "0x6000358")]
	public Task FinishTransaction(ProductDefinition product, string purchaseToken, Action<IGoogleBillingResult, IGooglePurchase> onTransactionFinished) { }

	[Token(Token = "0x6000357")]
	public void Purchase(ProductDefinition product) { }

}

