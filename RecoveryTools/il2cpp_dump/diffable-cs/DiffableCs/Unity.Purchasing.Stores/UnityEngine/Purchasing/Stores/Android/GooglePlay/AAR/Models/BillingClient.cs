namespace UnityEngine.Purchasing.Stores.Android.GooglePlay.AAR.Models;

[Token(Token = "0x2000088")]
internal sealed class BillingClient : BillingClientBase, IBillingClient, IBillingClientBase
{
	[CompilerGenerated]
	[Token(Token = "0x2000089")]
	private sealed class <>c__DisplayClass29_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400019B")]
		public string type; //Field offset: 0x10

		[Address(RVA = "0x18D1024", Offset = "0x18D1024", Length = "0x8")]
		[Token(Token = "0x600026A")]
		public <>c__DisplayClass29_0() { }

		[Address(RVA = "0x18D1C58", Offset = "0x18D1C58", Length = "0x8")]
		[Token(Token = "0x600026B")]
		internal AndroidJavaObject <QueryProductDetailsParamsProductList>b__0(string product) { }

	}

	[Token(Token = "0x4000192")]
	private static AndroidJavaClass s_PendingPurchasesParamsClass; //Field offset: 0x0
	[Token(Token = "0x4000193")]
	private static AndroidJavaClass s_QueryPurchasesParamsClass; //Field offset: 0x8
	[Token(Token = "0x4000194")]
	private static AndroidJavaClass s_AndroidQueryProductDetailsParamsClassName; //Field offset: 0x10
	[Token(Token = "0x4000195")]
	private static AndroidJavaClass s_AndroidProductClassName; //Field offset: 0x18
	[Token(Token = "0x4000196")]
	private static AndroidJavaClass s_ProductDetailsParamsClass; //Field offset: 0x20
	[Token(Token = "0x4000197")]
	private static AndroidJavaClass s_BillingFlowParamsClass; //Field offset: 0x28
	[Token(Token = "0x4000198")]
	private static AndroidJavaClass s_SubscriptionUpdateParamsClass; //Field offset: 0x30
	[Token(Token = "0x4000199")]
	private static AndroidJavaClass s_ConsumeParamsClass; //Field offset: 0x38
	[Token(Token = "0x400019A")]
	private static AndroidJavaClass s_AcknowledgePurchaseParamsClass; //Field offset: 0x40

	[Address(RVA = "0x18CE378", Offset = "0x18CE378", Length = "0x3FC")]
	[Preserve]
	[Token(Token = "0x6000252")]
	internal BillingClient(IGooglePurchasesUpdatedListener googlePurchasesUpdatedListener, IUtil util, ITelemetryDiagnostics telemetryDiagnostics) { }

	[Address(RVA = "0x18D0848", Offset = "0x18D0848", Length = "0x4F8")]
	[Token(Token = "0x6000257")]
	public override void AcknowledgePurchase(string purchaseToken, Action<IGoogleBillingResult> onAcknowledge) { }

	[Address(RVA = "0x18D1720", Offset = "0x18D1720", Length = "0x3F8")]
	[Token(Token = "0x6000262")]
	private static AndroidJavaObject BuildSubscriptionUpdateParams(string oldPurchaseToken, GooglePlayReplacementMode replacementMode) { }

	[Address(RVA = "0x18D02B4", Offset = "0x18D02B4", Length = "0x4F8")]
	[Token(Token = "0x6000256")]
	public override void ConsumeAsync(string purchaseToken, Action<IGoogleBillingResult> onConsume) { }

	[Address(RVA = "0x18D0D40", Offset = "0x18D0D40", Length = "0x9C")]
	[Token(Token = "0x6000266")]
	private static AndroidJavaClass GetAcknowledgePurchaseParamsClass() { }

	[Address(RVA = "0x18D14A4", Offset = "0x18D14A4", Length = "0x9C")]
	[Token(Token = "0x6000260")]
	private static AndroidJavaClass GetBillingFlowParamClass() { }

	[Address(RVA = "0x18D07AC", Offset = "0x18D07AC", Length = "0x9C")]
	[Token(Token = "0x6000265")]
	private static AndroidJavaClass GetConsumeParamsClass() { }

	[Address(RVA = "0x18D1BB4", Offset = "0x18D1BB4", Length = "0xA4")]
	[Token(Token = "0x6000269")]
	private static AndroidJavaClass GetPendingPurchasesParamsClass() { }

	[Address(RVA = "0x18CFED4", Offset = "0x18CFED4", Length = "0x9C")]
	[Token(Token = "0x600025E")]
	private static AndroidJavaClass GetProductDetailsParamsClass() { }

	[Address(RVA = "0x18D1408", Offset = "0x18D1408", Length = "0x9C")]
	[Token(Token = "0x600025D")]
	private static AndroidJavaClass GetProductParamsClass() { }

	[Address(RVA = "0x18D0E78", Offset = "0x18D0E78", Length = "0x9C")]
	[Token(Token = "0x6000268")]
	private static AndroidJavaClass GetQueryProductDetailsParamsParamsClass() { }

	[Address(RVA = "0x18D0DDC", Offset = "0x18D0DDC", Length = "0x9C")]
	[Token(Token = "0x6000259")]
	private static AndroidJavaClass GetQueryPurchasesParamsClass() { }

	[Address(RVA = "0x18D1B18", Offset = "0x18D1B18", Length = "0x9C")]
	[Token(Token = "0x6000261")]
	private static AndroidJavaClass GetSubscriptionUpdateParamClass() { }

	[Address(RVA = "0x18CF62C", Offset = "0x18CF62C", Length = "0x8A8")]
	[Token(Token = "0x6000255")]
	public override AndroidJavaObject LaunchBillingFlow(AndroidJavaObject productDetails, string oldPurchaseToken, Nullable<GooglePlayReplacementMode> replacementMode) { }

	[Address(RVA = "0x18CFF70", Offset = "0x18CFF70", Length = "0x344")]
	[Token(Token = "0x600025F")]
	private AndroidJavaObject MakeBillingFlowParams(AndroidJavaObject productDetailsParamsList, string oldPurchaseToken, Nullable<GooglePlayReplacementMode> replacementMode) { }

	[Address(RVA = "0x18CE844", Offset = "0x18CE844", Length = "0x320")]
	[Token(Token = "0x6000267")]
	private static AndroidJavaObject PendingPurchasesParams() { }

	[Address(RVA = "0x18CEFD0", Offset = "0x18CEFD0", Length = "0x248")]
	[Token(Token = "0x6000254")]
	public override void QueryProductDetailsAsync(List<String> products, string type, Action<IGoogleBillingResult, List`1<AndroidJavaObject>> onProductDetailsResponseAction) { }

	[Address(RVA = "0x18CF218", Offset = "0x18CF218", Length = "0x414")]
	[Token(Token = "0x600025A")]
	private static AndroidJavaObject QueryProductDetailsParams(List<String> products, string type) { }

	[Address(RVA = "0x18D102C", Offset = "0x18D102C", Length = "0x3DC")]
	[Token(Token = "0x600025C")]
	private static AndroidJavaObject QueryProductDetailsParamsProduct(string type, string product) { }

	[Address(RVA = "0x18D0F14", Offset = "0x18D0F14", Length = "0x110")]
	[Token(Token = "0x600025B")]
	private static AndroidJavaObject QueryProductDetailsParamsProductList(List<String> products, string type) { }

	[Address(RVA = "0x18CEB64", Offset = "0x18CEB64", Length = "0x13C")]
	[Token(Token = "0x6000253")]
	public override void QueryPurchasesAsync(string productType, Action<IGoogleBillingResult, IEnumerable`1<AndroidJavaObject>> onQueryPurchasesResponse) { }

	[Address(RVA = "0x18CECA0", Offset = "0x18CECA0", Length = "0x330")]
	[Token(Token = "0x6000258")]
	private static AndroidJavaObject QueryPurchasesParams(string productType) { }

	[Address(RVA = "0x18D1540", Offset = "0x18D1540", Length = "0xF0")]
	[Token(Token = "0x6000264")]
	private AndroidJavaObject SetObfuscatedAccountIdIfNeeded(AndroidJavaObject billingFlowParams) { }

	[Address(RVA = "0x18D1630", Offset = "0x18D1630", Length = "0xF0")]
	[Token(Token = "0x6000263")]
	private AndroidJavaObject SetObfuscatedProfileIdIfNeeded(AndroidJavaObject billingFlowParams) { }

}

