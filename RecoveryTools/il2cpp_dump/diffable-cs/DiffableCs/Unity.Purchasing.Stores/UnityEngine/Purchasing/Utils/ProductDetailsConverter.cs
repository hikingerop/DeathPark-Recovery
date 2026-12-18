namespace UnityEngine.Purchasing.Utils;

[Nullable(0)]
[NullableContext(1)]
[Preserve]
[Token(Token = "0x2000080")]
internal class ProductDetailsConverter : IProductDetailsConverter
{

	[Address(RVA = "0x18CDA38", Offset = "0x18CDA38", Length = "0x8")]
	[Token(Token = "0x6000231")]
	public ProductDetailsConverter() { }

	[Address(RVA = "0x18CC020", Offset = "0x18CC020", Length = "0x1A18")]
	[Token(Token = "0x6000230")]
	internal static ProductDescription BuildProductDescription(AndroidJavaObject productDetails, ProductType productType = 3) { }

	[Address(RVA = "0x18CB308", Offset = "0x18CB308", Length = "0xA9C")]
	[Token(Token = "0x600022D")]
	public override List<ProductDescription> ConvertOnQueryProductDetailsResponse(IEnumerable<AndroidJavaObject> productDetails, IReadOnlyCollection<ProductDefinition> productDefinitions) { }

	[Address(RVA = "0x18CBF80", Offset = "0x18CBF80", Length = "0xA0")]
	[Token(Token = "0x600022F")]
	public ProductDescription ConvertToProductDescription(AndroidJavaObject productDetails, ProductType productType) { }

	[Address(RVA = "0x18CBDA4", Offset = "0x18CBDA4", Length = "0x1DC")]
	[Token(Token = "0x600022E")]
	public string GetProductId(AndroidJavaObject productDetails) { }

}

