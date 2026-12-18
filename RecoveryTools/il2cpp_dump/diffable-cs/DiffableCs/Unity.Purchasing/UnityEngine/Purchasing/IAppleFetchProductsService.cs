namespace UnityEngine.Purchasing;

[NullableContext(1)]
[Token(Token = "0x20000ED")]
internal interface IAppleFetchProductsService
{

	[Token(Token = "0x60002E8")]
	public Task<List`1<ProductDescription>> FetchProducts(IReadOnlyCollection<ProductDefinition> products) { }

	[Token(Token = "0x60002EA")]
	public void OnProductDetailsRetrieveFailed(string errorMessage) { }

	[Token(Token = "0x60002E9")]
	public void OnProductsFetched(string json) { }

	[Token(Token = "0x60002E7")]
	public void SetNativeStore(INativeAppleStore nativeStore) { }

}

