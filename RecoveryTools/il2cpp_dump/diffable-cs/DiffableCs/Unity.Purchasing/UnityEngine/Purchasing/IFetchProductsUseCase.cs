namespace UnityEngine.Purchasing;

[NullableContext(1)]
[Token(Token = "0x2000022")]
internal interface IFetchProductsUseCase
{

	[Token(Token = "0x6000068")]
	public void FetchProducts(List<ProductDefinition> productDefinitions, Action<List`1<Product>> fetchSuccessAction, Action<List`1<ProductDefinition>, String> fetchFailureAction, IRetryPolicy retryPolicy) { }

}

