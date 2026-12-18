namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000034")]
internal class MetricizedGooglePlayStoreService : GooglePlayStoreService
{
	[CompilerGenerated]
	[Token(Token = "0x2000035")]
	private sealed class <>c__DisplayClass2_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x40000A4")]
		public MetricizedGooglePlayStoreService <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		[Token(Token = "0x40000A5")]
		public IReadOnlyCollection<ProductDefinition> products; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		[Token(Token = "0x40000A6")]
		public Action<List`1<ProductDescription>> onProductsReceived; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		[Token(Token = "0x40000A7")]
		public Action<GoogleFetchProductException> onFetchProductsFailed; //Field offset: 0x28

		[Address(RVA = "0x18B00B8", Offset = "0x18B00B8", Length = "0x8")]
		[Token(Token = "0x60000AB")]
		public <>c__DisplayClass2_0() { }

		[Address(RVA = "0x18B0244", Offset = "0x18B0244", Length = "0x20")]
		[Token(Token = "0x60000AC")]
		internal void <FetchProducts>b__0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000036")]
	private sealed class <>c__DisplayClass3_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x40000A8")]
		public MetricizedGooglePlayStoreService <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Nullable(0)]
		[Token(Token = "0x40000A9")]
		public ProductDefinition product; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Nullable(0)]
		[Token(Token = "0x40000AA")]
		public Order currentOrder; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000AB")]
		public Nullable<GooglePlayReplacementMode> desiredReplacementMode; //Field offset: 0x28

		[Address(RVA = "0x18B0234", Offset = "0x18B0234", Length = "0x8")]
		[Token(Token = "0x60000AD")]
		public <>c__DisplayClass3_0() { }

		[Address(RVA = "0x18B0264", Offset = "0x18B0264", Length = "0x20")]
		[Token(Token = "0x60000AE")]
		internal void <Purchase>b__0() { }

	}

	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40000A3")]
	private readonly ITelemetryMetricsService m_TelemetryMetricsService; //Field offset: 0x58

	[Address(RVA = "0x18AFECC", Offset = "0x18AFECC", Length = "0x78")]
	[Preserve]
	[Token(Token = "0x60000A6")]
	internal MetricizedGooglePlayStoreService(IBillingClient billingClient, IGooglePlayStoreConnectionService connectionService, IQueryProductDetailsService queryProductDetailsService, IGoogleLastKnownProductService lastKnownProductService, IGooglePurchaseService purchaseService, IGoogleFinishTransactionUseCase finishTransactionUseCase, IGoogleQueryPurchasesUseCase queryPurchasesUseCase, IGooglePlayCheckEntitlementUseCase googleCheckEntitlementUseCase, ITelemetryDiagnostics telemetryDiagnostics, ITelemetryMetricsService telemetryMetricsService) { }

	[Address(RVA = "0x18B023C", Offset = "0x18B023C", Length = "0x4")]
	[CompilerGenerated]
	[DebuggerHidden]
	[Token(Token = "0x60000A9")]
	private void <>n__0(IReadOnlyCollection<ProductDefinition> products, Action<List`1<ProductDescription>> onProductsReceived, Action<GoogleFetchProductException> onFetchProductsFailed) { }

	[Address(RVA = "0x18B0240", Offset = "0x18B0240", Length = "0x4")]
	[CompilerGenerated]
	[DebuggerHidden]
	[Token(Token = "0x60000AA")]
	private void <>n__1(ProductDefinition product, Order currentOrder, Nullable<GooglePlayReplacementMode> desiredReplacementMode) { }

	[Address(RVA = "0x18AFF44", Offset = "0x18AFF44", Length = "0x174")]
	[Token(Token = "0x60000A7")]
	public virtual void FetchProducts(IReadOnlyCollection<ProductDefinition> products, Action<List`1<ProductDescription>> onProductsReceived, Action<GoogleFetchProductException> onFetchProductsFailed) { }

	[Address(RVA = "0x18B00C0", Offset = "0x18B00C0", Length = "0x174")]
	[Token(Token = "0x60000A8")]
	public virtual void Purchase(ProductDefinition product, Order currentOrder, Nullable<GooglePlayReplacementMode> desiredReplacementMode) { }

}

