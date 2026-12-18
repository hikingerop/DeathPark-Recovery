namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200006D")]
public class PurchaseService : IPurchaseService
{
	[CompilerGenerated]
	[Token(Token = "0x200006E")]
	private sealed class <>c
	{
		[Nullable(0)]
		[Token(Token = "0x40000B0")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		[Token(Token = "0x40000B1")]
		public static Action<PurchasesFetchFailureDescription> <>9__51_0; //Field offset: 0x8

		[Address(RVA = "0x188B81C", Offset = "0x188B81C", Length = "0x5C")]
		[Token(Token = "0x600015B")]
		private static <>c() { }

		[Address(RVA = "0x188B878", Offset = "0x188B878", Length = "0x8")]
		[Token(Token = "0x600015C")]
		public <>c() { }

		[Address(RVA = "0x188B880", Offset = "0x188B880", Length = "0x4")]
		[Token(Token = "0x600015D")]
		internal void <TryFetchPurchases>b__51_0(PurchasesFetchFailureDescription _) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200006F")]
	private sealed class <>c__DisplayClass42_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x40000B2")]
		public PendingOrder order; //Field offset: 0x10

		[Address(RVA = "0x188A110", Offset = "0x188A110", Length = "0x8")]
		[Token(Token = "0x600015E")]
		public <>c__DisplayClass42_0() { }

		[Address(RVA = "0x188B884", Offset = "0x188B884", Length = "0x12C")]
		[NullableContext(0)]
		[Token(Token = "0x600015F")]
		internal bool <RemovePendingOrders>b__0(PendingOrder pendingOrder) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000070")]
	private sealed class <>c__DisplayClass43_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x40000B3")]
		public ICart pendingOrderItems; //Field offset: 0x10

		[Address(RVA = "0x188A118", Offset = "0x188A118", Length = "0x8")]
		[Token(Token = "0x6000160")]
		public <>c__DisplayClass43_0() { }

		[Address(RVA = "0x188B9B0", Offset = "0x188B9B0", Length = "0x20")]
		[NullableContext(0)]
		[Token(Token = "0x6000161")]
		internal bool <RemoveDeferredOrders>b__0(DeferredOrder deferredOrder) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000071")]
	private sealed class <>c__DisplayClass63_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x40000B4")]
		public PurchaseService <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		[Token(Token = "0x40000B5")]
		public Action<Boolean, String> callback; //Field offset: 0x18

		[Address(RVA = "0x188B54C", Offset = "0x188B54C", Length = "0x8")]
		[Token(Token = "0x6000162")]
		public <>c__DisplayClass63_0() { }

		[Address(RVA = "0x188B9D0", Offset = "0x188B9D0", Length = "0x64")]
		[NullableContext(2)]
		[Token(Token = "0x6000163")]
		internal void <RestoreTransactions>b__1(bool success, string error) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400009E")]
	private readonly IFetchPurchasesUseCase m_FetchPurchasesUseCase; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400009F")]
	private readonly IPurchaseUseCase m_PurchaseUseCase; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000A0")]
	private readonly IConfirmOrderUseCase m_ConfirmOrderUseCase; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000A1")]
	private readonly ICheckEntitlementUseCase m_CheckEntitlementUseCase; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000A2")]
	internal readonly IPurchaseCache m_PurchaseCache; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000A3")]
	private readonly IStoreWrapper m_StoreWrapper; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000A4")]
	private readonly IAnalyticsClient m_AnalyticsClient; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000A5")]
	private bool m_ProcessFetchedPendingOrders; //Field offset: 0x48
	[FieldOffset(Offset = "0x49")]
	[Token(Token = "0x40000A6")]
	private bool m_IsBuiltinStore; //Field offset: 0x49
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40000A7")]
	private readonly IReadOnlyList<String> BuiltinStores; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40000A8")]
	private readonly HashSet<String> m_PurchasesProcessedInSession; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40000A9")]
	private bool m_AnyPurchaseStarted; //Field offset: 0x60
	[CompilerGenerated]
	[FieldOffset(Offset = "0x68")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x40000AA")]
	private Action<PendingOrder> OnPurchasePending; //Field offset: 0x68
	[CompilerGenerated]
	[FieldOffset(Offset = "0x70")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x40000AB")]
	private Action<Order> OnPurchaseConfirmed; //Field offset: 0x70
	[CompilerGenerated]
	[FieldOffset(Offset = "0x78")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x40000AC")]
	private Action<FailedOrder> OnPurchaseFailed; //Field offset: 0x78
	[CompilerGenerated]
	[FieldOffset(Offset = "0x80")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x40000AD")]
	private Action<DeferredOrder> OnPurchaseDeferred; //Field offset: 0x80
	[CompilerGenerated]
	[FieldOffset(Offset = "0x88")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x40000AE")]
	private Action<Orders> OnPurchasesFetched; //Field offset: 0x88
	[CompilerGenerated]
	[FieldOffset(Offset = "0x90")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x40000AF")]
	private Action<PurchasesFetchFailureDescription> OnPurchasesFetchFailed; //Field offset: 0x90

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x14000010")]
	public override event Action<Order> OnPurchaseConfirmed
	{
		[Address(RVA = "0x1888990", Offset = "0x1888990", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000135")]
		 add { } //Length: 176
		[Address(RVA = "0x1888A40", Offset = "0x1888A40", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000136")]
		 remove { } //Length: 176
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x14000012")]
	public override event Action<DeferredOrder> OnPurchaseDeferred
	{
		[Address(RVA = "0x1888C50", Offset = "0x1888C50", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000139")]
		 add { } //Length: 176
		[Address(RVA = "0x1888D00", Offset = "0x1888D00", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x600013A")]
		 remove { } //Length: 176
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x14000011")]
	public override event Action<FailedOrder> OnPurchaseFailed
	{
		[Address(RVA = "0x1888AF0", Offset = "0x1888AF0", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000137")]
		 add { } //Length: 176
		[Address(RVA = "0x1888BA0", Offset = "0x1888BA0", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000138")]
		 remove { } //Length: 176
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x1400000F")]
	public override event Action<PendingOrder> OnPurchasePending
	{
		[Address(RVA = "0x1888830", Offset = "0x1888830", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000133")]
		 add { } //Length: 176
		[Address(RVA = "0x18888E0", Offset = "0x18888E0", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000134")]
		 remove { } //Length: 176
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x14000013")]
	public override event Action<Orders> OnPurchasesFetched
	{
		[Address(RVA = "0x1888DB0", Offset = "0x1888DB0", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x600013B")]
		 add { } //Length: 176
		[Address(RVA = "0x1888E60", Offset = "0x1888E60", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x600013C")]
		 remove { } //Length: 176
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x14000014")]
	public override event Action<PurchasesFetchFailureDescription> OnPurchasesFetchFailed
	{
		[Address(RVA = "0x1888F10", Offset = "0x1888F10", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x600013D")]
		 add { } //Length: 176
		[Address(RVA = "0x1888FC0", Offset = "0x1888FC0", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x600013E")]
		 remove { } //Length: 176
	}

	[Nullable(2)]
	[Token(Token = "0x17000033")]
	public override IAppleStoreExtendedPurchaseService Apple
	{
		[Address(RVA = "0x1889070", Offset = "0x1889070", Length = "0x48")]
		[NullableContext(2)]
		[Token(Token = "0x6000140")]
		 get { } //Length: 72
	}

	[Address(RVA = "0x18817C0", Offset = "0x18817C0", Length = "0x4BC")]
	[Token(Token = "0x600013F")]
	internal PurchaseService(IFetchPurchasesUseCase fetchPurchasesUseCase, IPurchaseUseCase purchaseUseCase, IConfirmOrderUseCase confirmOrderUseCase, ICheckEntitlementUseCase checkEntitlementUseCase, IStoreWrapper storeWrapper, IAnalyticsClient analyticsClient) { }

	[Address(RVA = "0x188B6C4", Offset = "0x188B6C4", Length = "0x158")]
	[CompilerGenerated]
	[Token(Token = "0x600015A")]
	private void <ConfirmPurchase>b__46_0(PendingOrder pendingOrder, Order resultOrder) { }

	[Address(RVA = "0x1888990", Offset = "0x1888990", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000135")]
	public override void add_OnPurchaseConfirmed(Action<Order> value) { }

	[Address(RVA = "0x1888C50", Offset = "0x1888C50", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000139")]
	public override void add_OnPurchaseDeferred(Action<DeferredOrder> value) { }

	[Address(RVA = "0x1888AF0", Offset = "0x1888AF0", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000137")]
	public override void add_OnPurchaseFailed(Action<FailedOrder> value) { }

	[Address(RVA = "0x1888830", Offset = "0x1888830", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000133")]
	public override void add_OnPurchasePending(Action<PendingOrder> value) { }

	[Address(RVA = "0x1888DB0", Offset = "0x1888DB0", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x600013B")]
	public override void add_OnPurchasesFetched(Action<Orders> value) { }

	[Address(RVA = "0x1888F10", Offset = "0x1888F10", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x600013D")]
	public override void add_OnPurchasesFetchFailed(Action<PurchasesFetchFailureDescription> value) { }

	[Address(RVA = "0x188A2C4", Offset = "0x188A2C4", Length = "0x1FC")]
	[Token(Token = "0x6000148")]
	public override void ConfirmPurchase(PendingOrder order) { }

	[Address(RVA = "0x188A4C0", Offset = "0x188A4C0", Length = "0x200")]
	[Token(Token = "0x6000149")]
	private FailedOrder ConfirmPurchaseValidations(PendingOrder order) { }

	[Address(RVA = "0x188A840", Offset = "0x188A840", Length = "0xD0")]
	[Token(Token = "0x600014C")]
	public override void FetchPurchases() { }

	[Address(RVA = "0x1889070", Offset = "0x1889070", Length = "0x48")]
	[NullableContext(2)]
	[Token(Token = "0x6000140")]
	public override IAppleStoreExtendedPurchaseService get_Apple() { }

	[Address(RVA = "0x188B624", Offset = "0x188B624", Length = "0xA0")]
	[Token(Token = "0x6000158")]
	public override ReadOnlyObservableCollection<Order> GetPurchases() { }

	[Address(RVA = "0x1881ED0", Offset = "0x1881ED0", Length = "0xB0")]
	[Token(Token = "0x6000159")]
	internal bool IsStoreConnected() { }

	[Address(RVA = "0x188A6C0", Offset = "0x188A6C0", Length = "0x1C")]
	[Token(Token = "0x600014B")]
	private void OnConfirmFailed(FailedOrder failedOrder) { }

	[Address(RVA = "0x188A6DC", Offset = "0x188A6DC", Length = "0x164")]
	[Token(Token = "0x600014A")]
	private void OnConfirmSucceeded(PendingOrder pendingOrder, ConfirmedOrder confirmedOrder) { }

	[Address(RVA = "0x188B370", Offset = "0x188B370", Length = "0x1C")]
	[Token(Token = "0x6000155")]
	private void OnFetchFailure(PurchasesFetchFailureDescription fetchFailed) { }

	[Address(RVA = "0x188A910", Offset = "0x188A910", Length = "0x44")]
	[Token(Token = "0x600014E")]
	private void OnFetchSuccess(Orders fetchedPurchases) { }

	[Address(RVA = "0x188A954", Offset = "0x188A954", Length = "0x97C")]
	[Token(Token = "0x600014F")]
	internal void OnFetchSuccessProcessAndCache(Orders fetchedPurchases) { }

	[Address(RVA = "0x188A01C", Offset = "0x188A01C", Length = "0xF4")]
	[Token(Token = "0x6000154")]
	private void ProcessPendingOrder(PendingOrder fetchedPurchase) { }

	[Address(RVA = "0x1889260", Offset = "0x1889260", Length = "0x1EC")]
	[Token(Token = "0x6000142")]
	public override void Purchase(ICart cart) { }

	[Address(RVA = "0x188A1F4", Offset = "0x188A1F4", Length = "0xD0")]
	[Token(Token = "0x6000147")]
	private void PurchaseDeferred(DeferredOrder order) { }

	[Address(RVA = "0x188A120", Offset = "0x188A120", Length = "0xD4")]
	[Token(Token = "0x6000146")]
	internal void PurchaseFailed(FailedOrder order) { }

	[Address(RVA = "0x18890B8", Offset = "0x18890B8", Length = "0x1A8")]
	[Token(Token = "0x6000141")]
	public override void PurchaseProduct(Product product) { }

	[Address(RVA = "0x1889510", Offset = "0x1889510", Length = "0x1B4")]
	[Token(Token = "0x6000143")]
	internal void PurchaseSucceeded(PendingOrder order) { }

	[Address(RVA = "0x1888A40", Offset = "0x1888A40", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000136")]
	public override void remove_OnPurchaseConfirmed(Action<Order> value) { }

	[Address(RVA = "0x1888D00", Offset = "0x1888D00", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x600013A")]
	public override void remove_OnPurchaseDeferred(Action<DeferredOrder> value) { }

	[Address(RVA = "0x1888BA0", Offset = "0x1888BA0", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000138")]
	public override void remove_OnPurchaseFailed(Action<FailedOrder> value) { }

	[Address(RVA = "0x18888E0", Offset = "0x18888E0", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000134")]
	public override void remove_OnPurchasePending(Action<PendingOrder> value) { }

	[Address(RVA = "0x1888E60", Offset = "0x1888E60", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x600013C")]
	public override void remove_OnPurchasesFetched(Action<Orders> value) { }

	[Address(RVA = "0x1888FC0", Offset = "0x1888FC0", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x600013E")]
	public override void remove_OnPurchasesFetchFailed(Action<PurchasesFetchFailureDescription> value) { }

	[Address(RVA = "0x18896C4", Offset = "0x18896C4", Length = "0x3E4")]
	[Token(Token = "0x6000145")]
	private void RemoveDeferredOrders(PendingOrder pendingOrder) { }

	[Address(RVA = "0x1889AA8", Offset = "0x1889AA8", Length = "0x494")]
	[Token(Token = "0x6000144")]
	private void RemovePendingOrders(PendingOrder order) { }

	[Address(RVA = "0x188B38C", Offset = "0x188B38C", Length = "0x1C0")]
	[NullableContext(2)]
	[Token(Token = "0x6000156")]
	public override void RestoreTransactions(Action<Boolean, String> callback) { }

	[Address(RVA = "0x188B554", Offset = "0x188B554", Length = "0xD0")]
	[NullableContext(2)]
	[Token(Token = "0x6000157")]
	protected override void RestoreTransactionsInternal(Action<Boolean, String> callback) { }

	[Address(RVA = "0x188B2D0", Offset = "0x188B2D0", Length = "0x28")]
	[Token(Token = "0x6000150")]
	private bool ShouldRouteFetchedPurchasesToOnPurchasePending(string transactionId) { }

	[Address(RVA = "0x1889F3C", Offset = "0x1889F3C", Length = "0xE0")]
	[Token(Token = "0x6000151")]
	private bool ShouldSkipProcessingPendingOrder(PendingOrder order) { }

	[Address(RVA = "0x188B2F8", Offset = "0x188B2F8", Length = "0x20")]
	[Token(Token = "0x6000152")]
	private bool ShouldUseFetchedPendingPurchaseReroute() { }

	[Address(RVA = "0x1881F80", Offset = "0x1881F80", Length = "0x2B8")]
	[Token(Token = "0x600014D")]
	internal void TryFetchPurchases(Action<Orders> successCallback, Action<PurchasesFetchFailureDescription> failureCallback) { }

	[Address(RVA = "0x188B318", Offset = "0x188B318", Length = "0x58")]
	[Token(Token = "0x6000153")]
	private bool WasPurchaseAlreadyProcessed(string transactionId) { }

}

