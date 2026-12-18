namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200004A")]
internal class GooglePlayStoreFetchPurchasesService : IGooglePlayStoreFetchPurchasesService
{
	[CompilerGenerated]
	[Token(Token = "0x200004B")]
	private sealed class <>c
	{
		[Nullable(0)]
		[Token(Token = "0x40000F7")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		[Token(Token = "0x40000F8")]
		public static Func<IGooglePurchase, Boolean> <>9__17_0; //Field offset: 0x8

		[Address(RVA = "0x18B6998", Offset = "0x18B6998", Length = "0x5C")]
		[Token(Token = "0x6000117")]
		private static <>c() { }

		[Address(RVA = "0x18B69F4", Offset = "0x18B69F4", Length = "0x8")]
		[Token(Token = "0x6000118")]
		public <>c() { }

		[Address(RVA = "0x18B69FC", Offset = "0x18B69FC", Length = "0xA0")]
		[Token(Token = "0x6000119")]
		internal bool <PurchaseIsPending>b__17_0(IGooglePurchase purchase) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200004C")]
	private sealed class <>c__DisplayClass14_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x40000F9")]
		public GooglePlayStoreFetchPurchasesService <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Nullable(0)]
		[Token(Token = "0x40000FA")]
		public List<IGooglePurchase> deferredPurchases; //Field offset: 0x18

		[Address(RVA = "0x18B624C", Offset = "0x18B624C", Length = "0x8")]
		[Token(Token = "0x600011A")]
		public <>c__DisplayClass14_0() { }

		[Address(RVA = "0x18B6A9C", Offset = "0x18B6A9C", Length = "0xB8")]
		[NullableContext(0)]
		[Token(Token = "0x600011B")]
		internal Order <OnPurchasesFetched>b__0(IGooglePurchase purchase) { }

		[Address(RVA = "0x18B6B54", Offset = "0x18B6B54", Length = "0x1C")]
		[Token(Token = "0x600011C")]
		internal void <OnPurchasesFetched>b__1() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000F2")]
	private readonly IGooglePlayStoreService m_GooglePlayStoreService; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000F3")]
	private readonly IGooglePurchaseConverter m_PurchaseConverter; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Nullable(2)]
	[Token(Token = "0x40000F4")]
	private IProductCache m_ProductCache; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Nullable(2)]
	[Token(Token = "0x40000F5")]
	private IStorePurchaseFetchCallback m_FetchCallback; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000F6")]
	private IUtil m_Util; //Field offset: 0x30

	[Address(RVA = "0x18B5E0C", Offset = "0x18B5E0C", Length = "0x3C")]
	[Preserve]
	[Token(Token = "0x600010D")]
	internal GooglePlayStoreFetchPurchasesService(IGooglePlayStoreService googlePlayStoreService, IGooglePlayStoreFinishTransactionService transactionService, IGooglePurchaseConverter purchaseConverter, IUtil util) { }

	[Address(RVA = "0x18B5E58", Offset = "0x18B5E58", Length = "0x144")]
	[Token(Token = "0x6000110")]
	public override void FetchPurchases() { }

	[Address(RVA = "0x18B5F9C", Offset = "0x18B5F9C", Length = "0x2B0")]
	[Token(Token = "0x6000111")]
	private void OnPurchasesFetched(List<IGooglePurchase> purchases) { }

	[Address(RVA = "0x18B635C", Offset = "0x18B635C", Length = "0xC8")]
	[Token(Token = "0x6000113")]
	private static Func<IGooglePurchase, Boolean> PurchaseIsPending() { }

	[Address(RVA = "0x18B6254", Offset = "0x18B6254", Length = "0x108")]
	[NullableContext(2)]
	[Token(Token = "0x6000112")]
	private void PurchaseRetrievalFailedForUnknownReasons(string message = null) { }

	[Address(RVA = "0x18B5E48", Offset = "0x18B5E48", Length = "0x8")]
	[Token(Token = "0x600010E")]
	public override void SetProductCache(IProductCache productCache) { }

	[Address(RVA = "0x18B5E50", Offset = "0x18B5E50", Length = "0x8")]
	[Token(Token = "0x600010F")]
	public override void SetPurchaseFetchCallback(IStorePurchaseFetchCallback fetchCallback) { }

	[Address(RVA = "0x18B67F0", Offset = "0x18B67F0", Length = "0x1A8")]
	[Token(Token = "0x6000116")]
	private void UpdateDeferredProduct(IGooglePurchase deferredPurchase, string sku) { }

	[Address(RVA = "0x18B65CC", Offset = "0x18B65CC", Length = "0x224")]
	[Token(Token = "0x6000115")]
	private void UpdateDeferredProductsByPurchase(IGooglePurchase deferredPurchase) { }

	[Address(RVA = "0x18B6424", Offset = "0x18B6424", Length = "0x1A8")]
	[Token(Token = "0x6000114")]
	private void UpdateDeferredProductsByPurchases(List<IGooglePurchase> deferredPurchases) { }

}

