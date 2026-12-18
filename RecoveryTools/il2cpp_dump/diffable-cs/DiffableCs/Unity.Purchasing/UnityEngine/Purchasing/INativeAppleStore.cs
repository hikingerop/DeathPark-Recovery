namespace UnityEngine.Purchasing;

[Token(Token = "0x20000EF")]
internal interface INativeAppleStore : INativeStore
{

	[Token(Token = "0x60002EF")]
	public void AddTransactionObserver() { }

	[Token(Token = "0x60002F0")]
	public string AppReceipt() { }

	[Token(Token = "0x60002F2")]
	public void DeallocateMemory(IntPtr pointer) { }

	[Token(Token = "0x60002F1")]
	public void InterceptPromotionalPurchases() { }

	[Token(Token = "0x60002F3")]
	public void RefreshAppReceipt() { }

	[Token(Token = "0x60002EE")]
	public void RestoreTransactions() { }

	[Token(Token = "0x60002EC")]
	public void SetUnityPurchasingCallback(UnityPurchasingCallback asyncCallback) { }

	[Token(Token = "0x60002ED")]
	public void Sk1SetUnityPurchasingCallback(Sk1UnityPurchasingCallback asyncCallback) { }

}

