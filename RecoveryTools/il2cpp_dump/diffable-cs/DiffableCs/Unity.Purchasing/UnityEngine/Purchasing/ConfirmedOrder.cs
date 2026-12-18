namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200004D")]
public class ConfirmedOrder : Order
{

	[Address(RVA = "0x1884280", Offset = "0x1884280", Length = "0xD4")]
	[Token(Token = "0x60000D6")]
	public ConfirmedOrder(ICart cart, IOrderInfo info) { }

	[Address(RVA = "0x188495C", Offset = "0x188495C", Length = "0xD8")]
	[Token(Token = "0x60000D7")]
	internal ConfirmedOrder(ICart cart, IOrderInfo info, IAppleTransactionSubscriptionInfo subscriptionInfo) { }

	[Address(RVA = "0x1884A34", Offset = "0x1884A34", Length = "0x38")]
	[Token(Token = "0x60000D8")]
	internal ConfirmedOrder(PendingOrder pendingOrder) { }

	[Address(RVA = "0x1884380", Offset = "0x1884380", Length = "0x5DC")]
	[Token(Token = "0x60000D9")]
	private List<IPurchasedProductInfo> FillPurchasedProductInfo(IAppleTransactionSubscriptionInfo appleTransactionSubscriptionInfo = null) { }

}

