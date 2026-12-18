namespace UnityEngine.Purchasing;

[Token(Token = "0x2000027")]
internal interface IGooglePlayChangeSubscriptionCallback : IStorePurchaseCallback
{

	[Token(Token = "0x6000072")]
	public void OnSubscriptionChange(string storeSpecificId) { }

	[Token(Token = "0x6000071")]
	public void OnSubscriptionChangeDeferredUntilRenewal(string storeSpecificId) { }

}

