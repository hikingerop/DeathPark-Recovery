namespace UnityEngine.Purchasing;

[Token(Token = "0x20000C6")]
internal class ProductCatalogImpl : IProductCatalogImpl
{

	[Address(RVA = "0x18951CC", Offset = "0x18951CC", Length = "0x8")]
	[Token(Token = "0x600027B")]
	public ProductCatalogImpl() { }

	[Address(RVA = "0x1895420", Offset = "0x1895420", Length = "0x104")]
	[Token(Token = "0x600027A")]
	public override ProductCatalog LoadDefaultCatalog() { }

}

