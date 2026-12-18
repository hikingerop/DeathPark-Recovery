namespace UnityEngine.Purchasing;

[Token(Token = "0x200000D")]
internal interface IAnalyticsClient
{

	[Token(Token = "0x6000021")]
	public void OnPurchaseFailed(FailedOrder failedOrder) { }

	[Token(Token = "0x6000020")]
	public void OnPurchaseSucceeded(ConfirmedOrder confirmedOrder) { }

}

