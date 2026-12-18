namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200000F")]
internal class GooglePlayStoreService : IGooglePlayStoreService
{
	[CompilerGenerated]
	[Token(Token = "0x2000010")]
	private struct <FetchProducts>d__10 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400001F")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000020")]
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x28")]
		[Nullable(0)]
		[Token(Token = "0x4000021")]
		public GooglePlayStoreService <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		[Token(Token = "0x4000022")]
		public IReadOnlyCollection<ProductDefinition> products; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		[Token(Token = "0x4000023")]
		public Action<List`1<ProductDescription>> onProductsReceived; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		[Token(Token = "0x4000024")]
		public Action<GoogleFetchProductException> onFetchProductsFailed; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		[Token(Token = "0x4000025")]
		private TaskAwaiter<List`1<ProductDescription>> <>u__1; //Field offset: 0x48

		[Address(RVA = "0x18A685C", Offset = "0x18A685C", Length = "0x414")]
		[Token(Token = "0x600002F")]
		private override void MoveNext() { }

		[Address(RVA = "0x18A6C70", Offset = "0x18A6C70", Length = "0xC")]
		[DebuggerHidden]
		[Token(Token = "0x6000030")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000011")]
	private struct <FetchPurchases>d__14 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000026")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000027")]
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x28")]
		[Nullable(0)]
		[Token(Token = "0x4000028")]
		public GooglePlayStoreService <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		[Token(Token = "0x4000029")]
		public Action<List`1<IGooglePurchase>> onQueryPurchaseSucceed; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		[Token(Token = "0x400002A")]
		public Action<String> onQueryPurchaseFailed; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400002B")]
		private TaskAwaiter <>u__1; //Field offset: 0x40

		[Address(RVA = "0x18A6C7C", Offset = "0x18A6C7C", Length = "0x280")]
		[Token(Token = "0x6000031")]
		private override void MoveNext() { }

		[Address(RVA = "0x18A6EFC", Offset = "0x18A6EFC", Length = "0xC")]
		[DebuggerHidden]
		[Token(Token = "0x6000032")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000012")]
	private struct <FinishTransaction>d__13 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400002C")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400002D")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Nullable(0)]
		[Token(Token = "0x400002E")]
		public GooglePlayStoreService <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Nullable(0)]
		[Token(Token = "0x400002F")]
		public ProductDefinition product; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Nullable(0)]
		[Token(Token = "0x4000030")]
		public string purchaseToken; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		[Token(Token = "0x4000031")]
		public Action<IGoogleBillingResult, IGooglePurchase> onTransactionFinished; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000032")]
		private TaskAwaiter <>u__1; //Field offset: 0x40

		[Address(RVA = "0x18A6F08", Offset = "0x18A6F08", Length = "0x288")]
		[Token(Token = "0x6000033")]
		private override void MoveNext() { }

		[Address(RVA = "0x18A7190", Offset = "0x18A7190", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x6000034")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000013")]
	private struct <TryFetchPurchases>d__15 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000033")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000034")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Nullable(0)]
		[Token(Token = "0x4000035")]
		public GooglePlayStoreService <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		[Token(Token = "0x4000036")]
		public Action<List`1<IGooglePurchase>> onQueryPurchaseSucceed; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		[Token(Token = "0x4000037")]
		private TaskAwaiter<List`1<IGooglePurchase>> <>u__1; //Field offset: 0x30

		[Address(RVA = "0x18A71F8", Offset = "0x18A71F8", Length = "0x2C8")]
		[Token(Token = "0x6000035")]
		private override void MoveNext() { }

		[Address(RVA = "0x18A74C0", Offset = "0x18A74C0", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x6000036")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000016")]
	private readonly IQueryProductDetailsService m_QueryProductDetailsService; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000017")]
	private readonly IGoogleLastKnownProductService m_GoogleLastKnownProductService; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000018")]
	private readonly IGooglePurchaseService m_GooglePurchaseService; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000019")]
	private readonly IGoogleFinishTransactionUseCase m_GoogleFinishTransactionUseCase; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400001A")]
	private readonly ITelemetryDiagnostics m_TelemetryDiagnostics; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400001B")]
	private readonly IGoogleQueryPurchasesUseCase m_GoogleQueryPurchasesUseCase; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400001C")]
	private readonly IGooglePlayCheckEntitlementUseCase m_GoogleCheckEntitlementUseCase; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400001D")]
	private readonly IBillingClient m_BillingClient; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400001E")]
	private readonly IGooglePlayStoreConnectionService m_GooglePlayStoreConnectionService; //Field offset: 0x50

	[Address(RVA = "0x18A61CC", Offset = "0x18A61CC", Length = "0x74")]
	[Token(Token = "0x6000028")]
	internal GooglePlayStoreService(IBillingClient billingClient, IGooglePlayStoreConnectionService connectionService, IQueryProductDetailsService queryProductDetailsService, IGoogleLastKnownProductService lastKnownProductService, IGooglePurchaseService purchaseService, IGoogleFinishTransactionUseCase finishTransactionUseCase, IGoogleQueryPurchasesUseCase queryPurchasesUseCase, IGooglePlayCheckEntitlementUseCase googleCheckEntitlementUseCase, ITelemetryDiagnostics telemetryDiagnostics) { }

	[Address(RVA = "0x18A6240", Offset = "0x18A6240", Length = "0xB0")]
	[AsyncStateMachine(typeof(<FetchProducts>d__10))]
	[Token(Token = "0x6000029")]
	public override void FetchProducts(IReadOnlyCollection<ProductDefinition> products, Action<List`1<ProductDescription>> onProductsReceived, Action<GoogleFetchProductException> onFetchProductsFailed) { }

	[Address(RVA = "0x18A66E8", Offset = "0x18A66E8", Length = "0xA4")]
	[AsyncStateMachine(typeof(<FetchPurchases>d__14))]
	[Token(Token = "0x600002D")]
	public override void FetchPurchases(Action<List`1<IGooglePurchase>> onQueryPurchaseSucceed, Action<String> onQueryPurchaseFailed) { }

	[Address(RVA = "0x18A6604", Offset = "0x18A6604", Length = "0xE4")]
	[AsyncStateMachine(typeof(<FinishTransaction>d__13))]
	[Token(Token = "0x600002C")]
	public override Task FinishTransaction(ProductDefinition product, string purchaseToken, Action<IGoogleBillingResult, IGooglePurchase> onTransactionFinished) { }

	[Address(RVA = "0x18A62F0", Offset = "0x18A62F0", Length = "0x14")]
	[Token(Token = "0x600002A")]
	public override void Purchase(ProductDefinition product) { }

	[Address(RVA = "0x18A6304", Offset = "0x18A6304", Length = "0x300")]
	[Token(Token = "0x600002B")]
	public override void Purchase(ProductDefinition product, Order currentOrder, Nullable<GooglePlayReplacementMode> desiredReplacementMode) { }

	[Address(RVA = "0x18A678C", Offset = "0x18A678C", Length = "0xD0")]
	[AsyncStateMachine(typeof(<TryFetchPurchases>d__15))]
	[Token(Token = "0x600002E")]
	private Task TryFetchPurchases(Action<List`1<IGooglePurchase>> onQueryPurchaseSucceed) { }

}

