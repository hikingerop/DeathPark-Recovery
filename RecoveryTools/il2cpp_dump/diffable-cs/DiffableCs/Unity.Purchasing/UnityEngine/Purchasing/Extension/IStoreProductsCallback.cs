namespace UnityEngine.Purchasing.Extension;

[Token(Token = "0x2000121")]
public interface IStoreProductsCallback
{

	[Token(Token = "0x6000368")]
	public void OnProductsFetched(IReadOnlyList<ProductDescription> products) { }

	[Token(Token = "0x6000369")]
	public void OnProductsFetchFailed(ProductFetchFailureDescription failureDescription) { }

}

