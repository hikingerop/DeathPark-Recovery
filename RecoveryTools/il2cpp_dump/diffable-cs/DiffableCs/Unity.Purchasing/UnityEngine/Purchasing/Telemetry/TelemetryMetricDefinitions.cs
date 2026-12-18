namespace UnityEngine.Purchasing.Telemetry;

[Token(Token = "0x200010B")]
internal static class TelemetryMetricDefinitions
{
	[Token(Token = "0x4000251")]
	internal static readonly TelemetryMetricDefinition confirmSubscriptionPriceChangeName; //Field offset: 0x0
	[Token(Token = "0x4000252")]
	internal static readonly TelemetryMetricDefinition continuePromotionalPurchasesName; //Field offset: 0x10
	[Token(Token = "0x4000253")]
	internal static readonly TelemetryMetricDefinition dequeueQueryProductsTimeName; //Field offset: 0x20
	[Token(Token = "0x4000254")]
	internal static readonly TelemetryMetricDefinition dequeueQueryPurchasesTimeName; //Field offset: 0x30
	[Token(Token = "0x4000255")]
	internal static readonly TelemetryMetricDefinition fetchStorePromotionOrderName; //Field offset: 0x40
	[Token(Token = "0x4000256")]
	internal static readonly TelemetryMetricDefinition fetchStorePromotionVisibilityName; //Field offset: 0x50
	[Token(Token = "0x4000257")]
	internal static readonly TelemetryMetricDefinition initPurchaseName; //Field offset: 0x60
	[Token(Token = "0x4000258")]
	internal static readonly TelemetryMetricDefinition packageInitTimeName; //Field offset: 0x70
	[Token(Token = "0x4000259")]
	internal static readonly TelemetryMetricDefinition presentCodeRedemptionSheetName; //Field offset: 0x80
	[Token(Token = "0x400025A")]
	internal static readonly TelemetryMetricDefinition refreshAppReceiptName; //Field offset: 0x90
	[Token(Token = "0x400025B")]
	internal static readonly TelemetryMetricDefinition restoreTransactionName; //Field offset: 0xA0
	[Token(Token = "0x400025C")]
	internal static readonly TelemetryMetricDefinition fetchProductsName; //Field offset: 0xB0
	[Token(Token = "0x400025D")]
	internal static readonly TelemetryMetricDefinition setStorePromotionOrderName; //Field offset: 0xC0
	[Token(Token = "0x400025E")]
	internal static readonly TelemetryMetricDefinition setStorePromotionVisibilityName; //Field offset: 0xD0
	[Token(Token = "0x400025F")]
	internal static readonly TelemetryMetricDefinition upgradeDowngradeSubscriptionName; //Field offset: 0xE0

	[Address(RVA = "0x189B894", Offset = "0x189B894", Length = "0x278")]
	[Token(Token = "0x6000331")]
	private static TelemetryMetricDefinitions() { }

}

