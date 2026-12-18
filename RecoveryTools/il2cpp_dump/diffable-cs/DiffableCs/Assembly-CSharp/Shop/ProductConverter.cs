namespace Shop;

[Token(Token = "0x20002A9")]
public static class ProductConverter
{

	[Address(RVA = "0xE9B348", Offset = "0xE9B348", Length = "0xC0")]
	[Token(Token = "0x6000E97")]
	public static Product[] GetAllProducts() { }

	[Address(RVA = "0xE9B408", Offset = "0xE9B408", Length = "0x104")]
	[Token(Token = "0x6000E98")]
	public static Nullable<Product> GetProductByPurchaseId(string id) { }

}

