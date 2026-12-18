namespace UnityEngine.Purchasing.Interfaces;

[NullableContext(1)]
[Token(Token = "0x2000120")]
internal interface IQueryProductDetailsService
{

	[Token(Token = "0x6000366")]
	public Task<List`1<ProductDescription>> QueryProductDescriptions(IReadOnlyCollection<ProductDefinition> products) { }

	[Token(Token = "0x6000365")]
	public Task<List`1<AndroidJavaObject>> QueryProductDetails(ProductDefinition product) { }

	[Token(Token = "0x6000367")]
	public Task QueryProductDetailsByRawSkus(IEnumerable<String> skus) { }

}

