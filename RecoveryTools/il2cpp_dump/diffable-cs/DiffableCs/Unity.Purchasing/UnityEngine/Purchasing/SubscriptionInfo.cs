namespace UnityEngine.Purchasing;

[Token(Token = "0x2000061")]
public class SubscriptionInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000078")]
	private readonly Result m_IsFreeTrial; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000079")]
	private readonly Result m_IsAutoRenewingSubscription; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400007A")]
	private readonly bool m_IsAutoRenewingProduct; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400007B")]
	private readonly Result m_IsIntroductoryPricePeriod; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400007C")]
	private readonly string m_ProductId; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400007D")]
	private readonly DateTime m_PurchaseDate; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400007E")]
	private readonly DateTime m_SubscriptionExpireDate; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400007F")]
	private readonly DateTime m_SubscriptionCancelDate; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000080")]
	internal readonly string m_SubscriptionRenewalProductId; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000081")]
	private readonly string m_IntroductoryPrice; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000082")]
	private readonly TimeSpan m_IntroductoryPricePeriod; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000083")]
	private readonly long m_IntroductoryPriceCycles; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000084")]
	private readonly TimeSpan m_FreeTrialPeriod; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000085")]
	private readonly TimeSpan m_SubscriptionPeriod; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000086")]
	private readonly string m_FreeTrialPeriodString; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000087")]
	private readonly string m_SKUDetails; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000088")]
	private readonly bool m_SupportsTimeBasedFields; //Field offset: 0x80
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x4000089")]
	private readonly Result m_IsAutoRenewCancelled; //Field offset: 0x84

	[Address(RVA = "0x1885ADC", Offset = "0x1885ADC", Length = "0x1D8")]
	[Token(Token = "0x600010D")]
	public SubscriptionInfo(AppleInAppPurchaseReceipt r, string introJson) { }

	[Address(RVA = "0x188618C", Offset = "0x188618C", Length = "0x76C")]
	[Token(Token = "0x600010E")]
	internal SubscriptionInfo(IAppleTransactionSubscriptionInfo transactionSubscriptionInfo, string introJson, string productId) { }

	[Address(RVA = "0x18868F8", Offset = "0x18868F8", Length = "0x7C8")]
	[Token(Token = "0x6000110")]
	public SubscriptionInfo(string skuDetails, bool isAutoRenewing, DateTime purchaseDate, bool isFreeTrial, bool hasIntroductoryPriceTrial, bool purchaseHistorySupported, string updateMetadata) { }

	[Address(RVA = "0x18874F8", Offset = "0x18874F8", Length = "0xB4")]
	[Token(Token = "0x6000115")]
	private static TimeSpan AccumulateIntroductoryDuration(TimeSpanUnits units, long cycles) { }

	[Address(RVA = "0x18875AC", Offset = "0x18875AC", Length = "0x260")]
	[Token(Token = "0x6000117")]
	private static double ComputeExtraTime(string metadata, double newSKUPeriodInSeconds) { }

	[Address(RVA = "0x18872F0", Offset = "0x18872F0", Length = "0xBC")]
	[Token(Token = "0x6000116")]
	private static TimeSpan ComputePeriodTimeSpan(TimeSpanUnits units) { }

	[Address(RVA = "0x1887ADC", Offset = "0x1887ADC", Length = "0x8")]
	[Token(Token = "0x6000113")]
	public DateTime GetExpireDate() { }

	[Address(RVA = "0x1887A10", Offset = "0x1887A10", Length = "0xCC")]
	[Token(Token = "0x6000112")]
	public Result IsCancelled() { }

	[Address(RVA = "0x1887950", Offset = "0x1887950", Length = "0xC0")]
	[Token(Token = "0x6000111")]
	public Result IsExpired() { }

	[Address(RVA = "0x188780C", Offset = "0x188780C", Length = "0x144")]
	[Token(Token = "0x6000114")]
	private static DateTime NextBillingDate(DateTime billingBeginDate, TimeSpanUnits units) { }

	[Address(RVA = "0x18870C0", Offset = "0x18870C0", Length = "0x230")]
	[Token(Token = "0x6000119")]
	private static TimeSpanUnits ParsePeriodTimeSpanUnits(string timeSpan) { }

	[Address(RVA = "0x18873AC", Offset = "0x18873AC", Length = "0x14C")]
	[Token(Token = "0x6000118")]
	private static TimeSpan ParseTimeSpan(string periodString) { }

	[Address(RVA = "0x1885CB8", Offset = "0x1885CB8", Length = "0x4D4")]
	[Token(Token = "0x600010F")]
	private static ValueTuple<String, TimeSpan, Int64> TryParseAppleIntroOffer(string introJson) { }

}

