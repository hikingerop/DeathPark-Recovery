namespace UnityEngine.Purchasing.Services;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200014D")]
internal class AppleStoreExtendedProductService : ProductService
{
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40002B5")]
	private readonly IFetchStorePromotionOrderUseCase m_FetchStorePromotionOrderUseCase; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40002B6")]
	private readonly IFetchStorePromotionVisibilityUseCase m_FetchStorePromotionVisibilityUseCase; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40002B7")]
	private readonly IGetIntroductoryPriceDictionaryUseCase m_GetIntroductoryPriceDictionaryUseCase; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40002B8")]
	private readonly IGetProductDetailsUseCase m_GetProductDetailsUseCase; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40002B9")]
	private readonly ISetStorePromotionOrderUseCase m_SetStorePromotionOrderUseCase; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40002BA")]
	private readonly ISetStorePromotionVisibilityUseCase m_SetStorePromotionVisibilityUseCase; //Field offset: 0x60

	[Address(RVA = "0x18D5C14", Offset = "0x18D5C14", Length = "0xB0")]
	[Preserve]
	[Token(Token = "0x60003BB")]
	internal AppleStoreExtendedProductService(IFetchStorePromotionOrderUseCase fetchStorePromotionOrderUseCase, IFetchStorePromotionVisibilityUseCase fetchStorePromotionVisibilityUseCase, IGetIntroductoryPriceDictionaryUseCase getIntroductoryPriceDictionaryUseCase, IGetProductDetailsUseCase getProductDetailsUseCase, ISetStorePromotionOrderUseCase setStorePromotionOrderUseCase, ISetStorePromotionVisibilityUseCase setStorePromotionVisibilityUseCase, IFetchProductsUseCase fetchProductsUseCase, IStoreWrapper storeWrapper) { }

}

