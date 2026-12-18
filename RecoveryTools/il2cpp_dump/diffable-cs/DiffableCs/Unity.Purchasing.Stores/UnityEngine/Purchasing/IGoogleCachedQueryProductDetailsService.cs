namespace UnityEngine.Purchasing;

[Token(Token = "0x2000021")]
internal interface IGoogleCachedQueryProductDetailsService
{

	[Token(Token = "0x6000079")]
	public void AddCachedQueriedProductDetails(IEnumerable<AndroidJavaObject> queriedProducts) { }

	[Token(Token = "0x6000077")]
	public bool Contains(ProductDefinition products) { }

	[Token(Token = "0x6000078")]
	public bool ContainsSku(string sku) { }

	[Token(Token = "0x6000076")]
	public IEnumerable<AndroidJavaObject> GetCachedQueriedProductDetails(IEnumerable<ProductDefinition> products) { }

	[Token(Token = "0x6000075")]
	public IEnumerable<AndroidJavaObject> GetCachedQueriedProducts() { }

}

