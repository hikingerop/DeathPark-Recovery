namespace UnityEngine.Purchasing;

[Token(Token = "0x20000C1")]
public class ProductCatalogPayout
{
	[Token(Token = "0x20000C2")]
	internal enum ProductCatalogPayoutType
	{
		Other = 0,
		Currency = 1,
		Item = 2,
		Resource = 3,
	}

	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	[Token(Token = "0x4000190")]
	private string t; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x4000191")]
	private string st; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000192")]
	private string d; //Field offset: 0x20

	[Address(RVA = "0x1894F24", Offset = "0x1894F24", Length = "0x8C")]
	[Token(Token = "0x600026F")]
	public ProductCatalogPayout() { }

}

