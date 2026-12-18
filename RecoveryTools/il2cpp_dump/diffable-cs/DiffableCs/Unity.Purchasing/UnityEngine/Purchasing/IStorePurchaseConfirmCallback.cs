namespace UnityEngine.Purchasing;

[Token(Token = "0x200003B")]
public interface IStorePurchaseConfirmCallback
{

	[Token(Token = "0x600009C")]
	public void OnConfirmOrderFailed(FailedOrder failedOrder) { }

	[Token(Token = "0x600009B")]
	public void OnConfirmOrderSucceeded(string transactionId) { }

}

