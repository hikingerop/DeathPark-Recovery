namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000018")]
internal class ProductService : IProductService
{
	[Token(Token = "0x4000010")]
	private static readonly IRetryPolicy k_DefaultRetryPolicy; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000011")]
	private readonly IFetchProductsUseCase m_FetchProductsUseCase; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000012")]
	private readonly IStoreWrapper m_StoreWrapper; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000013")]
	private readonly IProductCache m_ProductCache; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	[Token(Token = "0x4000014")]
	private Action<List`1<Product>> OnProductsFetched; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x4000015")]
	private Action<ProductFetchFailed> OnProductsFetchFailed; //Field offset: 0x30

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	[Token(Token = "0x14000003")]
	public override event Action<List`1<Product>> OnProductsFetched
	{
		[Address(RVA = "0x187F0D4", Offset = "0x187F0D4", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000039")]
		 add { } //Length: 176
		[Address(RVA = "0x187F184", Offset = "0x187F184", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x600003A")]
		 remove { } //Length: 176
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x14000004")]
	public override event Action<ProductFetchFailed> OnProductsFetchFailed
	{
		[Address(RVA = "0x187F234", Offset = "0x187F234", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x600003B")]
		 add { } //Length: 176
		[Address(RVA = "0x187F2E4", Offset = "0x187F2E4", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x600003C")]
		 remove { } //Length: 176
	}

	[Address(RVA = "0x187FA80", Offset = "0x187FA80", Length = "0x78")]
	[Token(Token = "0x6000043")]
	private static ProductService() { }

	[Address(RVA = "0x187F394", Offset = "0x187F394", Length = "0xCC")]
	[Token(Token = "0x600003D")]
	internal ProductService(IFetchProductsUseCase fetchProductsUseCase, IStoreWrapper storeWrapper) { }

	[Address(RVA = "0x187F0D4", Offset = "0x187F0D4", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000039")]
	public override void add_OnProductsFetched(Action<List`1<Product>> value) { }

	[Address(RVA = "0x187F234", Offset = "0x187F234", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x600003B")]
	public override void add_OnProductsFetchFailed(Action<ProductFetchFailed> value) { }

	[Address(RVA = "0x187F6A0", Offset = "0x187F6A0", Length = "0x160")]
	[Token(Token = "0x6000042")]
	private void CheckStoreConnectionState() { }

	[Address(RVA = "0x187F460", Offset = "0x187F460", Length = "0x240")]
	[Token(Token = "0x600003E")]
	public override void FetchProducts(List<ProductDefinition> productDefinitions, IRetryPolicy retryPolicy) { }

	[Address(RVA = "0x187F8D0", Offset = "0x187F8D0", Length = "0xA0")]
	[Token(Token = "0x600003F")]
	public override ReadOnlyObservableCollection<Product> GetProducts() { }

	[Address(RVA = "0x187F970", Offset = "0x187F970", Length = "0x110")]
	[Token(Token = "0x6000040")]
	private void HandleProductsFetched(List<Product> fetchedProducts) { }

	[Address(RVA = "0x187F800", Offset = "0x187F800", Length = "0xD0")]
	[Token(Token = "0x6000041")]
	private void HandleProductsFetchFailed(List<ProductDefinition> fetchedProducts, string reason) { }

	[Address(RVA = "0x187F184", Offset = "0x187F184", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x600003A")]
	public override void remove_OnProductsFetched(Action<List`1<Product>> value) { }

	[Address(RVA = "0x187F2E4", Offset = "0x187F2E4", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x600003C")]
	public override void remove_OnProductsFetchFailed(Action<ProductFetchFailed> value) { }

}

