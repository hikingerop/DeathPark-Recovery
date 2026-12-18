namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000049")]
internal class GooglePlayStoreFetchProductsService : IGooglePlayStoreFetchProductsService
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000F0")]
	private readonly IGooglePlayStoreService m_GooglePlayStoreService; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Nullable(2)]
	[Token(Token = "0x40000F1")]
	private IStoreProductsCallback m_ProductsCallback; //Field offset: 0x18

	[Address(RVA = "0x18B5B24", Offset = "0x18B5B24", Length = "0x28")]
	[Preserve]
	[Token(Token = "0x6000108")]
	internal GooglePlayStoreFetchProductsService(IGooglePlayStoreService googlePlayStoreService) { }

	[Address(RVA = "0x18B5B4C", Offset = "0x18B5B4C", Length = "0x148")]
	[Token(Token = "0x6000109")]
	public override void FetchProducts(IReadOnlyCollection<ProductDefinition> products) { }

	[Address(RVA = "0x18B5D44", Offset = "0x18B5D44", Length = "0xC0")]
	[Token(Token = "0x600010B")]
	private void OnFetchProductsFailed(GoogleFetchProductException exception) { }

	[Address(RVA = "0x18B5C94", Offset = "0x18B5C94", Length = "0xB0")]
	[Token(Token = "0x600010A")]
	private void OnProductsFetched(List<ProductDescription> retrievedProducts) { }

	[Address(RVA = "0x18B5E04", Offset = "0x18B5E04", Length = "0x8")]
	[Token(Token = "0x600010C")]
	public override void SetProductsCallback(IStoreProductsCallback productsCallback) { }

}

