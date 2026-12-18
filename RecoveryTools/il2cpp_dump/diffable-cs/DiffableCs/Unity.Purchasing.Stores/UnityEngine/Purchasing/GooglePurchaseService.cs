namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000014")]
internal class GooglePurchaseService : IGooglePurchaseService
{
	[CompilerGenerated]
	[Token(Token = "0x2000015")]
	private struct <Purchase>d__6 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400003D")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400003E")]
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x28")]
		[Nullable(0)]
		[Token(Token = "0x400003F")]
		public GooglePurchaseService <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Nullable(0)]
		[Token(Token = "0x4000040")]
		public ProductDefinition product; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Nullable(0)]
		[Token(Token = "0x4000041")]
		public Order currentOrder; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000042")]
		public Nullable<GooglePlayReplacementMode> desiredReplacementMode; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		[Token(Token = "0x4000043")]
		private TaskAwaiter<List`1<AndroidJavaObject>> <>u__1; //Field offset: 0x48

		[Address(RVA = "0x18A82BC", Offset = "0x18A82BC", Length = "0x288")]
		[Token(Token = "0x6000043")]
		private override void MoveNext() { }

		[Address(RVA = "0x18A8544", Offset = "0x18A8544", Length = "0xC")]
		[DebuggerHidden]
		[Token(Token = "0x6000044")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000038")]
	private readonly IBillingClient m_BillingClient; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000039")]
	private readonly IGooglePurchaseCallback m_GooglePurchaseCallback; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400003A")]
	private readonly IQueryProductDetailsService m_QueryProductDetailsService; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400003B")]
	private readonly ILogger m_Logger; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Nullable(2)]
	[Token(Token = "0x400003C")]
	private IProductCache m_ProductCache; //Field offset: 0x30

	[Address(RVA = "0x18A7528", Offset = "0x18A7528", Length = "0x40")]
	[Preserve]
	[Token(Token = "0x6000037")]
	internal GooglePurchaseService(IBillingClient billingClient, IGooglePurchaseCallback googlePurchaseCallback, IQueryProductDetailsService queryProductDetailsService, ILogger logger) { }

	[Address(RVA = "0x18A7F8C", Offset = "0x18A7F8C", Length = "0x328")]
	[Token(Token = "0x6000041")]
	private void HandleBillingFlowResult(IGoogleBillingResult billingResult, AndroidJavaObject sku) { }

	[Address(RVA = "0x18A7724", Offset = "0x18A7724", Length = "0x1A8")]
	[Token(Token = "0x6000040")]
	private void LaunchGoogleBillingFlow(AndroidJavaObject productToPurchase, Order currentOrder, Nullable<GooglePlayReplacementMode> desiredReplacementMode) { }

	[Address(RVA = "0x18A7618", Offset = "0x18A7618", Length = "0xA8")]
	[Token(Token = "0x6000039")]
	private void OnQueryProductDetailsResponse(List<AndroidJavaObject> productDetailsList, ProductDefinition productToBuy, Order currentOrder, Nullable<GooglePlayReplacementMode> desiredReplacementMode) { }

	[Address(RVA = "0x18A7568", Offset = "0x18A7568", Length = "0xB0")]
	[AsyncStateMachine(typeof(<Purchase>d__6))]
	[Token(Token = "0x6000038")]
	public override void Purchase(ProductDefinition product, Order currentOrder, Nullable<GooglePlayReplacementMode> desiredReplacementMode) { }

	[Address(RVA = "0x18A7BA4", Offset = "0x18A7BA4", Length = "0x298")]
	[Token(Token = "0x600003F")]
	private void PurchaseFailedInvalidOldProduct(ProductDefinition productToBuy, Order currentOrder) { }

	[Address(RVA = "0x18A792C", Offset = "0x18A792C", Length = "0x1B4")]
	[Token(Token = "0x600003D")]
	private void PurchaseFailedSkuNotFound(ProductDefinition productToBuy) { }

	[Address(RVA = "0x18A82B4", Offset = "0x18A82B4", Length = "0x8")]
	[NullableContext(2)]
	[Token(Token = "0x6000042")]
	public override void SetProductCache(IProductCache productCache) { }

	[Address(RVA = "0x18A7AE0", Offset = "0x18A7AE0", Length = "0xC4")]
	[NullableContext(2)]
	[Token(Token = "0x600003E")]
	private static bool ValidateCurrentOrder(Order currentOrder) { }

	[Address(RVA = "0x18A76C0", Offset = "0x18A76C0", Length = "0x64")]
	[Token(Token = "0x600003A")]
	private bool ValidateQueryProductDetailsResponseParams(List<AndroidJavaObject> skus, ProductDefinition productToBuy, Order currentOrder) { }

	[Address(RVA = "0x18A78CC", Offset = "0x18A78CC", Length = "0x60")]
	[Token(Token = "0x600003B")]
	private bool ValidateSkus(List<AndroidJavaObject> skus) { }

	[Address(RVA = "0x18A7E3C", Offset = "0x18A7E3C", Length = "0x150")]
	[Token(Token = "0x600003C")]
	private void VerifyAndWarnIfMoreThanOneSku(List<AndroidJavaObject> skus) { }

}

