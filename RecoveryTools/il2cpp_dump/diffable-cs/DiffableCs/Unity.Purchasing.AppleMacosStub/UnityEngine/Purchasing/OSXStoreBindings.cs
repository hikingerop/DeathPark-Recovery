namespace UnityEngine.Purchasing;

[Token(Token = "0x2000002")]
internal class OSXStoreBindings : INativeAppleStore, INativeStore
{

	[Address(RVA = "0x187BE78", Offset = "0x187BE78", Length = "0x8")]
	[Token(Token = "0x600000E")]
	public OSXStoreBindings() { }

	[Address(RVA = "0x187BCB8", Offset = "0x187BCB8", Length = "0x38")]
	[Token(Token = "0x6000006")]
	public override void AddTransactionObserver() { }

	[Address(RVA = "0x187BC48", Offset = "0x187BC48", Length = "0x38")]
	[Token(Token = "0x6000004")]
	public override string AppReceipt() { }

	[Address(RVA = "0x187BC80", Offset = "0x187BC80", Length = "0x38")]
	[Token(Token = "0x6000005")]
	public override void Connect() { }

	[Address(RVA = "0x187BE08", Offset = "0x187BE08", Length = "0x38")]
	[Token(Token = "0x600000C")]
	public override void DeallocateMemory(IntPtr pointer) { }

	[Address(RVA = "0x187BD28", Offset = "0x187BD28", Length = "0x38")]
	[Token(Token = "0x6000008")]
	public override void FetchExistingPurchases() { }

	[Address(RVA = "0x187BCF0", Offset = "0x187BCF0", Length = "0x38")]
	[Token(Token = "0x6000007")]
	public override void FetchProducts(string json) { }

	[Address(RVA = "0x187BD98", Offset = "0x187BD98", Length = "0x38")]
	[Token(Token = "0x600000A")]
	public override void FinishTransaction(string productJSON, string transactionID) { }

	[Address(RVA = "0x187BDD0", Offset = "0x187BDD0", Length = "0x38")]
	[Token(Token = "0x600000B")]
	public override void InterceptPromotionalPurchases() { }

	[Address(RVA = "0x187BD60", Offset = "0x187BD60", Length = "0x38")]
	[Token(Token = "0x6000009")]
	public override void Purchase(string productJSON, string developerPayload) { }

	[Address(RVA = "0x187BE40", Offset = "0x187BE40", Length = "0x38")]
	[Token(Token = "0x600000D")]
	public override void RefreshAppReceipt() { }

	[Address(RVA = "0x187BC10", Offset = "0x187BC10", Length = "0x38")]
	[Token(Token = "0x6000003")]
	public override void RestoreTransactions() { }

	[Address(RVA = "0x187BBA0", Offset = "0x187BBA0", Length = "0x38")]
	[Token(Token = "0x6000001")]
	public override void SetUnityPurchasingCallback(UnityPurchasingCallback AsyncCallback) { }

	[Address(RVA = "0x187BBD8", Offset = "0x187BBD8", Length = "0x38")]
	[Token(Token = "0x6000002")]
	public override void Sk1SetUnityPurchasingCallback(Sk1UnityPurchasingCallback asyncCallback) { }

}

