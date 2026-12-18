namespace UnityEngine.Purchasing;

[Token(Token = "0x20000C3")]
public class ProductCatalogItem
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000198")]
	public string id; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x4000199")]
	private List<StoreID> storeIDs; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400019A")]
	public LocalizedProductDescription defaultDescription; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400019B")]
	public Price googlePrice; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x400019C")]
	private List<LocalizedProductDescription> descriptions; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x400019D")]
	private List<ProductCatalogPayout> payouts; //Field offset: 0x38

	[Address(RVA = "0x1894FB0", Offset = "0x1894FB0", Length = "0x174")]
	[Token(Token = "0x6000270")]
	public ProductCatalogItem() { }

}

