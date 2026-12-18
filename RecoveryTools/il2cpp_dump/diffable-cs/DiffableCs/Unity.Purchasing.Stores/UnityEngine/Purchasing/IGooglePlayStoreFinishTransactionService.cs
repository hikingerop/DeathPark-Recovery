namespace UnityEngine.Purchasing;

[Token(Token = "0x2000055")]
internal interface IGooglePlayStoreFinishTransactionService
{

	[Token(Token = "0x6000134")]
	public void FinishTransaction(ProductDefinition product, string purchaseToken) { }

	[Token(Token = "0x6000133")]
	public void SetConfirmCallback(IStorePurchaseConfirmCallback confirmCallback) { }

	[Token(Token = "0x6000132")]
	public void SetProductCache(IProductCache productCache) { }

}

