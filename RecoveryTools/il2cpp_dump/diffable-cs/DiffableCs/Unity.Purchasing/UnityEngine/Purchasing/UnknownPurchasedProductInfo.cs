namespace UnityEngine.Purchasing;

[Token(Token = "0x200006C")]
internal class UnknownPurchasedProductInfo : IPurchasedProductInfo
{

	[Nullable(1)]
	[Token(Token = "0x17000031")]
	public override string productId
	{
		[Address(RVA = "0x18887E8", Offset = "0x18887E8", Length = "0x40")]
		[NullableContext(1)]
		[Token(Token = "0x6000130")]
		 get { } //Length: 64
	}

	[Nullable(2)]
	[Token(Token = "0x17000032")]
	public override SubscriptionInfo subscriptionInfo
	{
		[Address(RVA = "0x1888828", Offset = "0x1888828", Length = "0x8")]
		[NullableContext(2)]
		[Token(Token = "0x6000131")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1884B1C", Offset = "0x1884B1C", Length = "0x8")]
	[Token(Token = "0x6000132")]
	public UnknownPurchasedProductInfo() { }

	[Address(RVA = "0x18887E8", Offset = "0x18887E8", Length = "0x40")]
	[NullableContext(1)]
	[Token(Token = "0x6000130")]
	public override string get_productId() { }

	[Address(RVA = "0x1888828", Offset = "0x1888828", Length = "0x8")]
	[NullableContext(2)]
	[Token(Token = "0x6000131")]
	public override SubscriptionInfo get_subscriptionInfo() { }

}

