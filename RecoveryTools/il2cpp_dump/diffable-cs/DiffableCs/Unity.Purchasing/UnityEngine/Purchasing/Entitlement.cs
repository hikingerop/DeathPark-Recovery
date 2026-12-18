namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x2000051")]
public class Entitlement
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000050")]
	private readonly Product <Product>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000051")]
	private Order <Order>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000052")]
	private readonly EntitlementStatus <Status>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000053")]
	private readonly string <ErrorMessage>k__BackingField; //Field offset: 0x28

	[Token(Token = "0x17000018")]
	internal Order Order
	{
		[Address(RVA = "0x1884B8C", Offset = "0x1884B8C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000DF")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x1884B94", Offset = "0x1884B94", Length = "0x44")]
	[Token(Token = "0x60000E0")]
	internal Entitlement(Product product, Order order, EntitlementStatus status, string message = null) { }

	[Address(RVA = "0x1884B8C", Offset = "0x1884B8C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000DF")]
	internal void set_Order(Order value) { }

}

