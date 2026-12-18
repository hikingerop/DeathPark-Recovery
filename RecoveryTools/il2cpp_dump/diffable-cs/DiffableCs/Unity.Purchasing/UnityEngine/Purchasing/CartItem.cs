namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200004B")]
public class CartItem
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000048")]
	private readonly Product <Product>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000049")]
	private readonly int <Quantity>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000012")]
	public Product Product
	{
		[Address(RVA = "0x18840CC", Offset = "0x18840CC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000CD")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000013")]
	public int Quantity
	{
		[Address(RVA = "0x18840D4", Offset = "0x18840D4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000CE")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1882D00", Offset = "0x1882D00", Length = "0x8")]
	[Token(Token = "0x60000CF")]
	public CartItem(Product product) { }

	[Address(RVA = "0x18840DC", Offset = "0x18840DC", Length = "0x80")]
	[Token(Token = "0x60000D0")]
	public CartItem(Product product, int quantity) { }

	[Address(RVA = "0x18841D4", Offset = "0x18841D4", Length = "0x9C")]
	[Token(Token = "0x60000D3")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x18840CC", Offset = "0x18840CC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000CD")]
	public Product get_Product() { }

	[Address(RVA = "0x18840D4", Offset = "0x18840D4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000CE")]
	public int get_Quantity() { }

	[Address(RVA = "0x18841B8", Offset = "0x18841B8", Length = "0x1C")]
	[Token(Token = "0x60000D2")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x188415C", Offset = "0x188415C", Length = "0x5C")]
	[Token(Token = "0x60000D1")]
	public static CartItem op_Implicit(Product product) { }

}

