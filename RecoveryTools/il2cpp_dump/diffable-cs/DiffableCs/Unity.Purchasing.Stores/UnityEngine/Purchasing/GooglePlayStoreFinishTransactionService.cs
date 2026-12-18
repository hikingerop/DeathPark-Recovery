namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200004D")]
internal class GooglePlayStoreFinishTransactionService : IGooglePlayStoreFinishTransactionService
{
	[CompilerGenerated]
	[Token(Token = "0x200004E")]
	private sealed class <>c__DisplayClass9_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x4000100")]
		public GooglePlayStoreFinishTransactionService <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Nullable(0)]
		[Token(Token = "0x4000101")]
		public ProductDefinition product; //Field offset: 0x18

		[Address(RVA = "0x18B7578", Offset = "0x18B7578", Length = "0x8")]
		[Token(Token = "0x6000125")]
		public <>c__DisplayClass9_0() { }

		[Address(RVA = "0x18B7580", Offset = "0x18B7580", Length = "0x24")]
		[Token(Token = "0x6000126")]
		internal void <FinishTransaction>b__0(IGoogleBillingResult billingResult, IGooglePurchase googlePurchase) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200004F")]
	private struct <FinishTransaction>d__9 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000102")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000103")]
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x28")]
		[Nullable(0)]
		[Token(Token = "0x4000104")]
		public GooglePlayStoreFinishTransactionService <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Nullable(0)]
		[Token(Token = "0x4000105")]
		public ProductDefinition product; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Nullable(0)]
		[Token(Token = "0x4000106")]
		public string purchaseToken; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Nullable(0)]
		[Token(Token = "0x4000107")]
		private <>c__DisplayClass9_0 <>8__1; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000108")]
		private TaskAwaiter <>u__1; //Field offset: 0x48

		[Address(RVA = "0x18B75A4", Offset = "0x18B75A4", Length = "0x464")]
		[Token(Token = "0x6000127")]
		private override void MoveNext() { }

		[Address(RVA = "0x18B7A08", Offset = "0x18B7A08", Length = "0xC")]
		[DebuggerHidden]
		[Token(Token = "0x6000128")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	[Token(Token = "0x40000FB")]
	private readonly HashSet<String> m_ProcessedPurchaseToken; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000FC")]
	private readonly IGooglePlayStoreService m_GooglePlayStoreService; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Nullable(2)]
	[Token(Token = "0x40000FD")]
	private IProductCache m_ProductCache; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Nullable(2)]
	[Token(Token = "0x40000FE")]
	private IStorePurchaseConfirmCallback m_ConfirmCallback; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000FF")]
	private int m_RetryCount; //Field offset: 0x30

	[Address(RVA = "0x18B6B70", Offset = "0x18B6B70", Length = "0x84")]
	[Preserve]
	[Token(Token = "0x600011D")]
	internal GooglePlayStoreFinishTransactionService(IGooglePlayStoreService googlePlayStoreService) { }

	[Address(RVA = "0x18B71FC", Offset = "0x18B71FC", Length = "0x12C")]
	[Token(Token = "0x6000123")]
	private void CallPurchaseSucceededUpdateReceipt(IGooglePurchase googlePurchase) { }

	[Address(RVA = "0x18B6C04", Offset = "0x18B6C04", Length = "0xA4")]
	[AsyncStateMachine(typeof(<FinishTransaction>d__9))]
	[Token(Token = "0x6000120")]
	public override void FinishTransaction(ProductDefinition product, string purchaseToken) { }

	[Address(RVA = "0x18B6CA8", Offset = "0x18B6CA8", Length = "0x554")]
	[Token(Token = "0x6000121")]
	private void HandleFinishTransaction(ProductDefinition product, IGoogleBillingResult billingResult, IGooglePurchase purchase) { }

	[Address(RVA = "0x18B7328", Offset = "0x18B7328", Length = "0x170")]
	[Token(Token = "0x6000124")]
	private static bool IsResponseCodeInRecoverableState(IGoogleBillingResult billingResult) { }

	[Address(RVA = "0x18B7498", Offset = "0x18B7498", Length = "0xE0")]
	[Token(Token = "0x6000122")]
	private void SendTransactionFailedCallback(PurchaseFailureDescription purchaseFailureDescription, string purchaseToken) { }

	[Address(RVA = "0x18B6BFC", Offset = "0x18B6BFC", Length = "0x8")]
	[Token(Token = "0x600011F")]
	public override void SetConfirmCallback(IStorePurchaseConfirmCallback confirmCallback) { }

	[Address(RVA = "0x18B6BF4", Offset = "0x18B6BF4", Length = "0x8")]
	[NullableContext(2)]
	[Token(Token = "0x600011E")]
	public override void SetProductCache(IProductCache productCache) { }

}

