namespace UnityEngine.Purchasing.Extension;

[NullableContext(1)]
[Token(Token = "0x2000127")]
internal interface IStore
{

	[Token(Token = "0x6000373")]
	public void Connect() { }

	[Token(Token = "0x6000374")]
	public void FetchProducts(IReadOnlyCollection<ProductDefinition> products) { }

	[Token(Token = "0x6000375")]
	public void FetchPurchases() { }

	[Token(Token = "0x6000377")]
	public void FinishTransaction(PendingOrder pendingOrder) { }

	[Token(Token = "0x6000376")]
	public void Purchase(ICart cart) { }

	[Token(Token = "0x600037D")]
	public void SetEntitlementCheckCallback(IStoreCheckEntitlementCallback entitlementCallback) { }

	[Token(Token = "0x600037E")]
	public void SetOnRevokedEntitlementCallback(IOnEntitlementRevokedCallback entitlementRevokedCallback) { }

	[Token(Token = "0x6000378")]
	public void SetProductsCallback(IStoreProductsCallback productsCallback) { }

	[Token(Token = "0x600037A")]
	public void SetPurchaseCallback(IStorePurchaseCallback purchaseCallback) { }

	[Token(Token = "0x600037B")]
	public void SetPurchaseConfirmCallback(IStorePurchaseConfirmCallback confirmCallback) { }

	[Token(Token = "0x6000379")]
	public void SetPurchaseFetchCallback(IStorePurchaseFetchCallback fetchPurchaseCallback) { }

	[Token(Token = "0x600037C")]
	public void SetStoreConnectionCallback(IStoreConnectCallback storeConnectCallback) { }

}

