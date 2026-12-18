namespace UnityEngine.Purchasing.Interfaces;

[Token(Token = "0x2000091")]
internal interface IGooglePurchasesUpdatedListener
{

	[Token(Token = "0x14000002")]
	public event Action<IGoogleBillingResult, List`1<IGooglePurchase>> OnPurchaseUpdated
	{
		[CompilerGenerated]
		[Token(Token = "0x6000280")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x6000281")]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	[Token(Token = "0x6000280")]
	public void add_OnPurchaseUpdated(Action<IGoogleBillingResult, List`1<IGooglePurchase>> value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000281")]
	public void remove_OnPurchaseUpdated(Action<IGoogleBillingResult, List`1<IGooglePurchase>> value) { }

}

