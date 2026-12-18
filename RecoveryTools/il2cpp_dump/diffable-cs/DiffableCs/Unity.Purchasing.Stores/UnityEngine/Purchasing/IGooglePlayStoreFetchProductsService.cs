namespace UnityEngine.Purchasing;

[Token(Token = "0x2000053")]
internal interface IGooglePlayStoreFetchProductsService
{

	[Token(Token = "0x600012D")]
	public void FetchProducts(IReadOnlyCollection<ProductDefinition> products) { }

	[Token(Token = "0x600012E")]
	public void SetProductsCallback(IStoreProductsCallback productsCallback) { }

}

