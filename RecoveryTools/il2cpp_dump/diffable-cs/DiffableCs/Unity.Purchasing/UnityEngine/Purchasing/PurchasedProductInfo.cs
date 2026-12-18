namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200005E")]
internal class PurchasedProductInfo : IPurchasedProductInfo
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000070")]
	private readonly string <productId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Nullable(2)]
	[Token(Token = "0x4000071")]
	private SubscriptionInfo <subscriptionInfo>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x1700002D")]
	public override string productId
	{
		[Address(RVA = "0x1885A84", Offset = "0x1885A84", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000107")]
		 get { } //Length: 8
	}

	[Nullable(2)]
	[Token(Token = "0x1700002E")]
	public private override SubscriptionInfo subscriptionInfo
	{
		[Address(RVA = "0x1885A8C", Offset = "0x1885A8C", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x6000108")]
		 get { } //Length: 8
		[Address(RVA = "0x1885A94", Offset = "0x1885A94", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x6000109")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1884A6C", Offset = "0x1884A6C", Length = "0xB0")]
	[Token(Token = "0x6000105")]
	public PurchasedProductInfo(string productId, string receipt, ProductType productType, IAppleTransactionSubscriptionInfo subscriptionInfo) { }

	[Address(RVA = "0x1885A84", Offset = "0x1885A84", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000107")]
	public override string get_productId() { }

	[Address(RVA = "0x1885A8C", Offset = "0x1885A8C", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(2)]
	[Token(Token = "0x6000108")]
	public override SubscriptionInfo get_subscriptionInfo() { }

	[Address(RVA = "0x1885A94", Offset = "0x1885A94", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(2)]
	[Token(Token = "0x6000109")]
	private void set_subscriptionInfo(SubscriptionInfo value) { }

	[Address(RVA = "0x1885748", Offset = "0x1885748", Length = "0x98")]
	[Token(Token = "0x6000106")]
	private void TryInitSubscriptionInfo(SubscriptionInfoHelper subscriptionInfoHelper) { }

}

