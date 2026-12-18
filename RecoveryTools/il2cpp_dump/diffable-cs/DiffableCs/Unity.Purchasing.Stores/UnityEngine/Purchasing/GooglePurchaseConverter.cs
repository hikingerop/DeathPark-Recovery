namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000044")]
internal class GooglePurchaseConverter : IGooglePurchaseConverter
{

	[Address(RVA = "0x18B4CD4", Offset = "0x18B4CD4", Length = "0x8")]
	[Preserve]
	[Token(Token = "0x60000FA")]
	internal GooglePurchaseConverter(IProductDetailsConverter productDetailsConverter) { }

	[Address(RVA = "0x18B5094", Offset = "0x18B5094", Length = "0x288")]
	[Token(Token = "0x60000FD")]
	public override ICart CreateCartFromPurchase(IGooglePurchase purchase, IProductCache productCache) { }

	[Address(RVA = "0x18B4CDC", Offset = "0x18B4CDC", Length = "0x3B8")]
	[Token(Token = "0x60000FB")]
	public override Order CreateOrderFromPurchase(IGooglePurchase purchase, IProductCache productCache) { }

	[Address(RVA = "0x18B5514", Offset = "0x18B5514", Length = "0x1D0")]
	[Token(Token = "0x60000FE")]
	private Product DefaultProduct(IGooglePurchase purchase) { }

	[Address(RVA = "0x18B531C", Offset = "0x18B531C", Length = "0x1F8")]
	[Token(Token = "0x60000FC")]
	private static ProductType GetProductType(ICart cart) { }

}

