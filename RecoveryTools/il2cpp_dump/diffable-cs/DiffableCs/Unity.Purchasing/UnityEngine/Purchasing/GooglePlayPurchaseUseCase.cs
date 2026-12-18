namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200002A")]
internal class GooglePlayPurchaseUseCase : PurchaseUseCase, IGooglePlayChangeSubscriptionUseCase, IGooglePlayChangeSubscriptionCallback, IStorePurchaseCallback
{
	[CompilerGenerated]
	[Token(Token = "0x200002B")]
	private sealed class <>c__DisplayClass16_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x4000032")]
		public string productId; //Field offset: 0x10

		[Address(RVA = "0x1883048", Offset = "0x1883048", Length = "0x8")]
		[Token(Token = "0x600007B")]
		public <>c__DisplayClass16_0() { }

		[Address(RVA = "0x1883050", Offset = "0x1883050", Length = "0x34")]
		[NullableContext(0)]
		[Token(Token = "0x600007C")]
		internal bool <GetMatchingRequest>b__0(SubscriptionChangeRequest request) { }

	}

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400002F")]
	private readonly List<SubscriptionChangeRequest> m_PendingRequests; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000030")]
	private IProductCache m_ProductCache; //Field offset: 0x38
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x4000031")]
	private Action<DeferredPaymentUntilRenewalDateOrder> OnDeferredPaymentUntilRenewalDate; //Field offset: 0x40

	[Address(RVA = "0x18824DC", Offset = "0x18824DC", Length = "0x158")]
	[Token(Token = "0x6000075")]
	internal GooglePlayPurchaseUseCase(IGooglePlayStore storeResponsible, IProductCache productCache) { }

	[Address(RVA = "0x1882984", Offset = "0x1882984", Length = "0xE8")]
	[Token(Token = "0x600007A")]
	private SubscriptionChangeRequest GetMatchingRequest(string productId) { }

	[Address(RVA = "0x1882CE4", Offset = "0x1882CE4", Length = "0x1C")]
	[Token(Token = "0x6000078")]
	internal void InvokeOnDeferredPaymentUntilRenewalDate(DeferredPaymentUntilRenewalDateOrder pendingPurchase) { }

	[Address(RVA = "0x1882E74", Offset = "0x1882E74", Length = "0x1D4")]
	[Token(Token = "0x6000079")]
	public override void OnSubscriptionChange(string storeSpecificId) { }

	[Address(RVA = "0x1882A6C", Offset = "0x1882A6C", Length = "0x24C")]
	[Token(Token = "0x6000077")]
	public override void OnSubscriptionChangeDeferredUntilRenewal(string storeSpecificId) { }

	[Address(RVA = "0x188279C", Offset = "0x188279C", Length = "0x1E8")]
	[Token(Token = "0x6000076")]
	private void OnSubscriptionChangeFailed(FailedOrder order) { }

}

