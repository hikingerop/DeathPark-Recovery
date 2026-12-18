namespace UnityEngine.Purchasing;

[Token(Token = "0x2000002")]
internal class iOSStoreBindings : INativeAppleStore, INativeStore
{

	[Address(RVA = "0x187C158", Offset = "0x187C158", Length = "0x8")]
	[Token(Token = "0x600000E")]
	public iOSStoreBindings() { }

	[Address(RVA = "0x187BF98", Offset = "0x187BF98", Length = "0x38")]
	[Token(Token = "0x6000006")]
	public override void AddTransactionObserver() { }

	[Address(RVA = "0x187BF28", Offset = "0x187BF28", Length = "0x38")]
	[Token(Token = "0x6000004")]
	public override string AppReceipt() { }

	[Address(RVA = "0x187BF60", Offset = "0x187BF60", Length = "0x38")]
	[Token(Token = "0x6000005")]
	public override void Connect() { }

	[Address(RVA = "0x187C0E8", Offset = "0x187C0E8", Length = "0x38")]
	[Token(Token = "0x600000C")]
	public override void DeallocateMemory(IntPtr pointer) { }

	[Address(RVA = "0x187C008", Offset = "0x187C008", Length = "0x38")]
	[Token(Token = "0x6000008")]
	public override void FetchExistingPurchases() { }

	[Address(RVA = "0x187BFD0", Offset = "0x187BFD0", Length = "0x38")]
	[Token(Token = "0x6000007")]
	public override void FetchProducts(string json) { }

	[Address(RVA = "0x187C078", Offset = "0x187C078", Length = "0x38")]
	[Token(Token = "0x600000A")]
	public override void FinishTransaction(string productJSON, string transactionID) { }

	[Address(RVA = "0x187C0B0", Offset = "0x187C0B0", Length = "0x38")]
	[Token(Token = "0x600000B")]
	public override void InterceptPromotionalPurchases() { }

	[Address(RVA = "0x187C040", Offset = "0x187C040", Length = "0x38")]
	[Token(Token = "0x6000009")]
	public override void Purchase(string productJSON, string developerPayload) { }

	[Address(RVA = "0x187C120", Offset = "0x187C120", Length = "0x38")]
	[Token(Token = "0x600000D")]
	public override void RefreshAppReceipt() { }

	[Address(RVA = "0x187BEF0", Offset = "0x187BEF0", Length = "0x38")]
	[Token(Token = "0x6000003")]
	public override void RestoreTransactions() { }

	[Address(RVA = "0x187BE80", Offset = "0x187BE80", Length = "0x38")]
	[Token(Token = "0x6000001")]
	public override void SetUnityPurchasingCallback(UnityPurchasingCallback AsyncCallback) { }

	[Address(RVA = "0x187BEB8", Offset = "0x187BEB8", Length = "0x38")]
	[Token(Token = "0x6000002")]
	public override void Sk1SetUnityPurchasingCallback(Sk1UnityPurchasingCallback asyncCallback) { }

}

