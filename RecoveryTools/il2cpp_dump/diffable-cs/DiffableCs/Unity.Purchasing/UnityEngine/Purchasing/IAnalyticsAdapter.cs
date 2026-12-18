namespace UnityEngine.Purchasing;

[Token(Token = "0x200000C")]
internal interface IAnalyticsAdapter
{

	[Token(Token = "0x600001E")]
	public void SendTransactionEvent(CartItem item, string receipt) { }

	[Token(Token = "0x600001F")]
	public void SendTransactionFailedEvent(PurchaseFailureDescription failureDescription) { }

}

