namespace UnityEngine.Purchasing.Interfaces;

[Token(Token = "0x200008D")]
internal interface IGooglePurchaseBuilder
{

	[Token(Token = "0x6000273")]
	public IEnumerable<IGooglePurchase> BuildPurchases(IEnumerable<AndroidJavaObject> purchases) { }

}

