namespace UnityEngine.Purchasing.Interfaces;

[Token(Token = "0x200008A")]
internal interface IGoogleFinishTransactionUseCase
{

	[Token(Token = "0x600026C")]
	public Task FinishTransaction(ProductDefinition product, string purchaseToken, Action<IGoogleBillingResult, IGooglePurchase> onTransactionFinished) { }

}

