namespace UnityEngine.Purchasing.Interfaces;

[Token(Token = "0x200008E")]
internal interface IGooglePurchaseCallback
{

	[Token(Token = "0x600027A")]
	public void NotifyDeferredProrationUpgradeDowngradeSubscription(string sku) { }

	[Token(Token = "0x6000279")]
	public void NotifyDeferredPurchase(IGooglePurchase purchase) { }

	[Token(Token = "0x600027B")]
	public void NotifyUpgradeDowngradeSubscription(string sku) { }

	[Token(Token = "0x6000278")]
	public void OnPurchaseFailed(PurchaseFailureDescription purchaseFailureDescription) { }

	[Token(Token = "0x6000277")]
	public void OnPurchaseSuccessful(IGooglePurchase purchase) { }

	[Token(Token = "0x6000276")]
	public void SetChangeSubscriptionCallback(IGooglePlayChangeSubscriptionCallback changeSubscriptionCallback) { }

	[Token(Token = "0x6000274")]
	public void SetPurchaseCallback(IStorePurchaseCallback purchaseCallback) { }

	[Token(Token = "0x6000275")]
	public void SetPurchaseFetchCallback(IStorePurchaseFetchCallback fetchCallback) { }

}

