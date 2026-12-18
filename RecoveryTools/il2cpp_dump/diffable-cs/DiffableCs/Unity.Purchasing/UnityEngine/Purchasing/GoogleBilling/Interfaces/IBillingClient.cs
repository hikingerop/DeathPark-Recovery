namespace UnityEngine.Purchasing.GoogleBilling.Interfaces;

[Token(Token = "0x2000115")]
internal interface IBillingClient : IBillingClientBase
{

	[Token(Token = "0x600034B")]
	public void AcknowledgePurchase(string purchaseToken, Action<IGoogleBillingResult> onAcknowledge) { }

	[Token(Token = "0x600034A")]
	public void ConsumeAsync(string purchaseToken, Action<IGoogleBillingResult> onConsume) { }

	[Token(Token = "0x6000349")]
	public AndroidJavaObject LaunchBillingFlow(AndroidJavaObject productDetails, string oldPurchaseToken, Nullable<GooglePlayReplacementMode> replacementMode) { }

	[Token(Token = "0x6000348")]
	public void QueryProductDetailsAsync(List<String> skus, string type, Action<IGoogleBillingResult, List`1<AndroidJavaObject>> onProductDetailsResponseAction) { }

	[Token(Token = "0x6000347")]
	public void QueryPurchasesAsync(string skuType, Action<IGoogleBillingResult, IEnumerable`1<AndroidJavaObject>> onQueryPurchasesResponse) { }

}

