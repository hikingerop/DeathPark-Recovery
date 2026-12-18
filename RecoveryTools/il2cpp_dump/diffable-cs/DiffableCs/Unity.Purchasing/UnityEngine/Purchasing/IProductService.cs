namespace UnityEngine.Purchasing;

[NullableContext(1)]
[Token(Token = "0x2000010")]
public interface IProductService
{

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	[Token(Token = "0x14000001")]
	public event Action<List`1<Product>> OnProductsFetched
	{
		[CompilerGenerated]
		[Token(Token = "0x6000028")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x6000029")]
		 remove { } //Length: 0
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x14000002")]
	public event Action<ProductFetchFailed> OnProductsFetchFailed
	{
		[CompilerGenerated]
		[Token(Token = "0x600002A")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x600002B")]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	[Token(Token = "0x6000028")]
	public void add_OnProductsFetched(Action<List`1<Product>> value) { }

	[CompilerGenerated]
	[Token(Token = "0x600002A")]
	public void add_OnProductsFetchFailed(Action<ProductFetchFailed> value) { }

	[Token(Token = "0x6000026")]
	public void FetchProducts(List<ProductDefinition> productDefinitions, IRetryPolicy retryPolicy = null) { }

	[Token(Token = "0x6000027")]
	public ReadOnlyObservableCollection<Product> GetProducts() { }

	[CompilerGenerated]
	[Token(Token = "0x6000029")]
	public void remove_OnProductsFetched(Action<List`1<Product>> value) { }

	[CompilerGenerated]
	[Token(Token = "0x600002B")]
	public void remove_OnProductsFetchFailed(Action<ProductFetchFailed> value) { }

}

