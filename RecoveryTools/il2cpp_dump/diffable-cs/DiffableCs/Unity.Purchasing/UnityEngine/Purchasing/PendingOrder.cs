namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200005D")]
public class PendingOrder : Order
{

	[Address(RVA = "0x1884F80", Offset = "0x1884F80", Length = "0xD4")]
	[Token(Token = "0x6000102")]
	public PendingOrder(ICart cart, IOrderInfo info) { }

	[Address(RVA = "0x1885630", Offset = "0x1885630", Length = "0xD8")]
	[Token(Token = "0x6000103")]
	internal PendingOrder(ICart cart, IOrderInfo info, IAppleTransactionSubscriptionInfo subscriptionInfo) { }

	[Address(RVA = "0x1885054", Offset = "0x1885054", Length = "0x5DC")]
	[Token(Token = "0x6000104")]
	private List<IPurchasedProductInfo> FillPurchasedProductInfo(IAppleTransactionSubscriptionInfo appleTransactionSubscriptionInfo = null) { }

}

