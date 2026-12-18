namespace UnityEngine.Purchasing;

[Token(Token = "0x2000045")]
internal interface IFetchPurchasesUseCase
{

	[Token(Token = "0x60000B7")]
	public void FetchPurchases(Action<Orders> fetchSuccessAction, Action<PurchasesFetchFailureDescription> fetchFailureAction) { }

}

