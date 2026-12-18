namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000016")]
internal class GooglePurchasesUpdatedHandler : IGooglePurchasesUpdatedHandler
{
	[CompilerGenerated]
	[Token(Token = "0x2000017")]
	private sealed class <>c__DisplayClass10_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x4000049")]
		public GooglePurchasesUpdatedHandler <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Nullable(0)]
		[Token(Token = "0x400004A")]
		public IGoogleBillingResult billingResult; //Field offset: 0x18

		[Address(RVA = "0x18A9948", Offset = "0x18A9948", Length = "0x8")]
		[Token(Token = "0x6000059")]
		public <>c__DisplayClass10_0() { }

		[Address(RVA = "0x18AB5B4", Offset = "0x18AB5B4", Length = "0xC0")]
		[Token(Token = "0x600005A")]
		internal void <HandleExistingPurchasesErrorCase>b__0(IGooglePurchase purchase) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000018")]
	private struct <HandleUserCancelledPurchaseFailure>d__12 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400004B")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400004C")]
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x28")]
		[Nullable(0)]
		[Token(Token = "0x400004D")]
		public GooglePurchasesUpdatedHandler <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Nullable(0)]
		[Token(Token = "0x400004E")]
		public IGoogleBillingResult billingResult; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		[Token(Token = "0x400004F")]
		private TaskAwaiter<List`1<IGooglePurchase>> <>u__1; //Field offset: 0x38

		[Address(RVA = "0x18AB674", Offset = "0x18AB674", Length = "0x274")]
		[Token(Token = "0x600005B")]
		private override void MoveNext() { }

		[Address(RVA = "0x18AB8E8", Offset = "0x18AB8E8", Length = "0xC")]
		[DebuggerHidden]
		[Token(Token = "0x600005C")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000044")]
	private readonly IGoogleLastKnownProductService m_LastKnownProductService; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000045")]
	private readonly IGooglePurchaseStateEnumProvider m_GooglePurchaseStateEnumProvider; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000046")]
	private readonly IGoogleQueryPurchasesUseCase m_GoogleQueryPurchasesUseCase; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000047")]
	private readonly IGooglePurchaseCallback m_GooglePurchaseCallback; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Nullable(2)]
	[Token(Token = "0x4000048")]
	private IProductCache m_ProductCache; //Field offset: 0x30

	[Address(RVA = "0x18A8550", Offset = "0x18A8550", Length = "0x40")]
	[Preserve]
	[Token(Token = "0x6000045")]
	internal GooglePurchasesUpdatedHandler(IGoogleLastKnownProductService googleLastKnownProductService, IGooglePurchaseCallback googlePurchaseCallback, IGooglePurchaseStateEnumProvider googlePurchaseStateEnumProvider, IGoogleQueryPurchasesUseCase googleQueryPurchasesUseCase) { }

	[Address(RVA = "0x18AB484", Offset = "0x18AB484", Length = "0x130")]
	[CompilerGenerated]
	[NullableContext(0)]
	[Token(Token = "0x6000058")]
	private bool <HandleUserCancelledPurchaseFailure>b__13_0(IGooglePurchase purchase) { }

	[Address(RVA = "0x18A8898", Offset = "0x18A8898", Length = "0x1BC")]
	[Token(Token = "0x600004E")]
	private void ApplyOnPurchases(List<IGooglePurchase> purchases, Action<IGooglePurchase> action) { }

	[Address(RVA = "0x18A8814", Offset = "0x18A8814", Length = "0x84")]
	[Token(Token = "0x6000049")]
	private void HandleErrorCases(IGoogleBillingResult billingResult, List<IGooglePurchase> purchases) { }

	[Address(RVA = "0x18A9750", Offset = "0x18A9750", Length = "0x1F8")]
	[Token(Token = "0x600004A")]
	private void HandleExistingPurchasesErrorCase(List<IGooglePurchase> purchases, IGoogleBillingResult billingResult) { }

	[Address(RVA = "0x18A8A54", Offset = "0x18A8A54", Length = "0xCFC")]
	[Token(Token = "0x600004B")]
	private void HandleNoPurchasesErrorCase(IGoogleBillingResult billingResult) { }

	[Address(RVA = "0x18AA590", Offset = "0x18AA590", Length = "0x3D8")]
	[Token(Token = "0x6000050")]
	private void HandlePurchasedProduct(IGooglePurchase googlePurchase) { }

	[Address(RVA = "0x18A8750", Offset = "0x18A8750", Length = "0xC4")]
	[Token(Token = "0x6000048")]
	private void HandleResultOkCases(IGoogleBillingResult result, List<IGooglePurchase> purchases) { }

	[Address(RVA = "0x18A8674", Offset = "0x18A8674", Length = "0xDC")]
	[Token(Token = "0x6000047")]
	public override void HandleUpdatedPurchases(IGoogleBillingResult result, List<IGooglePurchase> purchases) { }

	[Address(RVA = "0x18A9950", Offset = "0x18A9950", Length = "0x98")]
	[AsyncStateMachine(typeof(<HandleUserCancelledPurchaseFailure>d__12))]
	[Token(Token = "0x600004C")]
	private void HandleUserCancelledPurchaseFailure(IGoogleBillingResult billingResult) { }

	[Address(RVA = "0x18A99E8", Offset = "0x18A99E8", Length = "0x150")]
	[Token(Token = "0x600004D")]
	private void HandleUserCancelledPurchaseFailure(IGoogleBillingResult billingResult, List<IGooglePurchase> googlePurchases) { }

	[Address(RVA = "0x18AA968", Offset = "0x18AA968", Length = "0x148")]
	[Token(Token = "0x6000051")]
	private bool IsDeferredSubscriptionChange(IGooglePurchase googlePurchase) { }

	[Address(RVA = "0x18AAAB0", Offset = "0x18AAAB0", Length = "0x194")]
	[Token(Token = "0x6000052")]
	private bool IsLastReplacementModeDeferred() { }

	[Address(RVA = "0x18AAF14", Offset = "0x18AAF14", Length = "0x2D0")]
	[Token(Token = "0x6000055")]
	private void OnPurchaseAlreadyOwned(IGooglePurchase googlePurchase) { }

	[Address(RVA = "0x18A9FC4", Offset = "0x18A9FC4", Length = "0x5CC")]
	[Token(Token = "0x6000053")]
	private void OnPurchaseCancelled(IGoogleBillingResult billingResult) { }

	[Address(RVA = "0x18AAC44", Offset = "0x18AAC44", Length = "0x2D0")]
	[Token(Token = "0x6000054")]
	private void OnPurchaseCancelled(IGooglePurchase googlePurchase) { }

	[Address(RVA = "0x18AB1E4", Offset = "0x18AB1E4", Length = "0x298")]
	[Token(Token = "0x6000056")]
	private void OnPurchaseFailedForUnknownReason(IGooglePurchase googlePurchase, string debugMessage) { }

	[Address(RVA = "0x18A9B38", Offset = "0x18A9B38", Length = "0x48C")]
	[Token(Token = "0x600004F")]
	private void OnPurchaseOk(IGooglePurchase googlePurchase) { }

	[Address(RVA = "0x18AB47C", Offset = "0x18AB47C", Length = "0x8")]
	[NullableContext(2)]
	[Token(Token = "0x6000057")]
	public override void SetProductCache(IProductCache productCache) { }

	[Address(RVA = "0x18A8590", Offset = "0x18A8590", Length = "0xE4")]
	[Token(Token = "0x6000046")]
	public void SubscribeToPurchasesUpdatedEvent(IGooglePurchasesUpdatedListener purchasesUpdatedListener) { }

}

