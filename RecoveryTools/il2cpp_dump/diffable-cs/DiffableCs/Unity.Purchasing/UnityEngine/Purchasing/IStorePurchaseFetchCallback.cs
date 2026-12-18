namespace UnityEngine.Purchasing;

[NullableContext(1)]
[Token(Token = "0x200003C")]
public interface IStorePurchaseFetchCallback
{

	[Token(Token = "0x600009D")]
	public void OnAllPurchasesRetrieved(IReadOnlyList<Order> orders) { }

	[Token(Token = "0x600009E")]
	public void OnPurchasesRetrievalFailed(PurchasesFetchFailureDescription failureReason) { }

}

