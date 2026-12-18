namespace UnityEngine.Purchasing.GoogleBilling.Interfaces;

[Token(Token = "0x2000116")]
internal interface IBillingClientBase
{

	[Token(Token = "0x600034C")]
	public void StartConnection(IBillingClientStateListener billingClientStateListener) { }

}

