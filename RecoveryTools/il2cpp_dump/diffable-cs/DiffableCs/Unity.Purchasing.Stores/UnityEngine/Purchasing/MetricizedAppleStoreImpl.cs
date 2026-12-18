namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200005F")]
internal class MetricizedAppleStoreImpl : AppleStoreImpl
{
	[CompilerGenerated]
	[Token(Token = "0x2000060")]
	private sealed class <>c__DisplayClass2_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x400013B")]
		public MetricizedAppleStoreImpl <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		[Token(Token = "0x400013C")]
		public IReadOnlyCollection<ProductDefinition> products; //Field offset: 0x18

		[Address(RVA = "0x18BEF18", Offset = "0x18BEF18", Length = "0x8")]
		[Token(Token = "0x600018D")]
		public <>c__DisplayClass2_0() { }

		[Address(RVA = "0x18BF094", Offset = "0x18BF094", Length = "0x1C")]
		[Token(Token = "0x600018E")]
		internal void <FetchProducts>b__0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000061")]
	private sealed class <>c__DisplayClass3_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x400013D")]
		public MetricizedAppleStoreImpl <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Nullable(0)]
		[Token(Token = "0x400013E")]
		public ICart cart; //Field offset: 0x18

		[Address(RVA = "0x18BF084", Offset = "0x18BF084", Length = "0x8")]
		[Token(Token = "0x600018F")]
		public <>c__DisplayClass3_0() { }

		[Address(RVA = "0x18BF0B0", Offset = "0x18BF0B0", Length = "0x1C")]
		[Token(Token = "0x6000190")]
		internal void <Purchase>b__0() { }

	}

	[FieldOffset(Offset = "0x138")]
	[Token(Token = "0x400013A")]
	private readonly ITelemetryMetricsService m_TelemetryMetricsService; //Field offset: 0x138

	[Address(RVA = "0x18BED90", Offset = "0x18BED90", Length = "0x24")]
	[Preserve]
	[Token(Token = "0x6000188")]
	internal MetricizedAppleStoreImpl(ICartValidator cartValidator, IAppleFetchProductsService fetchProductsService, ITransactionLog transactionLog, IUtil util, ILogger logger, ITelemetryDiagnostics telemetryDiagnostics, ITelemetryMetricsService telemetryMetricsService) { }

	[Address(RVA = "0x18BF08C", Offset = "0x18BF08C", Length = "0x4")]
	[CompilerGenerated]
	[DebuggerHidden]
	[Token(Token = "0x600018B")]
	private void <>n__0(IReadOnlyCollection<ProductDefinition> products) { }

	[Address(RVA = "0x18BF090", Offset = "0x18BF090", Length = "0x4")]
	[CompilerGenerated]
	[DebuggerHidden]
	[Token(Token = "0x600018C")]
	private void <>n__1(ICart cart) { }

	[Address(RVA = "0x18BEDB4", Offset = "0x18BEDB4", Length = "0x164")]
	[Token(Token = "0x6000189")]
	public virtual void FetchProducts(IReadOnlyCollection<ProductDefinition> products) { }

	[Address(RVA = "0x18BEF20", Offset = "0x18BEF20", Length = "0x164")]
	[Token(Token = "0x600018A")]
	public virtual void Purchase(ICart cart) { }

}

