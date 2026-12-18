namespace UnityEngine.Purchasing;

[Token(Token = "0x200003A")]
public interface IStorePurchaseCallback
{

	[Token(Token = "0x600009A")]
	public void OnPurchaseDeferred(DeferredOrder deferredOrder) { }

	[Token(Token = "0x6000099")]
	public void OnPurchaseFailed(FailedOrder failedOrder) { }

	[Token(Token = "0x6000098")]
	public void OnPurchaseSucceeded(PendingOrder order) { }

}

