namespace EuphoriaGames.DeathPark.Billing;

[Token(Token = "0x2000332")]
public static class UnityBillingManager
{
	[CompilerGenerated]
	[Token(Token = "0x2000333")]
	private sealed class <>c
	{
		[Token(Token = "0x4000D18")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000D19")]
		public static Func<Product, String> <>9__19_0; //Field offset: 0x8
		[Token(Token = "0x4000D1A")]
		public static Func<CartItem, String> <>9__19_3; //Field offset: 0x10
		[Token(Token = "0x4000D1B")]
		public static Func<Order, String> <>9__19_1; //Field offset: 0x18
		[Token(Token = "0x4000D1C")]
		public static Func<Orders, String> <>9__19_2; //Field offset: 0x20

		[Address(RVA = "0xEBB630", Offset = "0xEBB630", Length = "0x5C")]
		[Token(Token = "0x6001145")]
		private static <>c() { }

		[Address(RVA = "0xEBB68C", Offset = "0xEBB68C", Length = "0x8")]
		[Token(Token = "0x6001146")]
		public <>c() { }

		[Address(RVA = "0xEBBDF8", Offset = "0xEBBDF8", Length = "0x18")]
		[Token(Token = "0x600114B")]
		internal void <.cctor>b__44_0(Promise it) { }

		[Address(RVA = "0xEBBE10", Offset = "0xEBBE10", Length = "0x18")]
		[Token(Token = "0x600114C")]
		internal void <.cctor>b__44_1(Promise it) { }

		[Address(RVA = "0xEBBE28", Offset = "0xEBBE28", Length = "0x18")]
		[Token(Token = "0x600114D")]
		internal void <.cctor>b__44_2(Promise it) { }

		[Address(RVA = "0xEBBE40", Offset = "0xEBBE40", Length = "0x50")]
		[Token(Token = "0x600114E")]
		internal void <.cctor>b__44_3(BillingPurchasePromise it) { }

		[Address(RVA = "0xEBBE90", Offset = "0xEBBE90", Length = "0x18")]
		[Token(Token = "0x600114F")]
		internal void <.cctor>b__44_4(Promise it) { }

		[Address(RVA = "0xEBB694", Offset = "0xEBB694", Length = "0x144")]
		[Token(Token = "0x6001147")]
		internal string <RegisterLoggingFormatters>b__19_0(Product product) { }

		[Address(RVA = "0xEBB7D8", Offset = "0xEBB7D8", Length = "0x294")]
		[Token(Token = "0x6001148")]
		internal string <RegisterLoggingFormatters>b__19_1(Order order) { }

		[Address(RVA = "0xEBBAFC", Offset = "0xEBBAFC", Length = "0x2FC")]
		[Token(Token = "0x600114A")]
		internal string <RegisterLoggingFormatters>b__19_2(Orders orders) { }

		[Address(RVA = "0xEBBA6C", Offset = "0xEBBA6C", Length = "0x90")]
		[Token(Token = "0x6001149")]
		internal string <RegisterLoggingFormatters>b__19_3(CartItem item) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000334")]
	private sealed class <>c__DisplayClass32_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000D1D")]
		public EnumErrorPromise<PurchaseFailureReason> promise; //Field offset: 0x10

		[Address(RVA = "0xEBBEA8", Offset = "0xEBBEA8", Length = "0x8")]
		[Token(Token = "0x6001150")]
		public <>c__DisplayClass32_0() { }

		[Address(RVA = "0xEBBEB0", Offset = "0xEBBEB0", Length = "0x154")]
		[NullableContext(2)]
		[Token(Token = "0x6001151")]
		internal void <RestorePurchases>b__0(bool result, string errorMessage) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000335")]
	private struct <ConfirmPurchase>d__31 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000D1E")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000D1F")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000D20")]
		public PendingOrder order; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000D21")]
		private TaskAwaiter <>u__1; //Field offset: 0x28

		[Address(RVA = "0xEBC004", Offset = "0xEBC004", Length = "0x570")]
		[Token(Token = "0x6001152")]
		private override void MoveNext() { }

		[Address(RVA = "0xEBC574", Offset = "0xEBC574", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x6001153")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000336")]
	private struct <FetchPurchasesBestEffort>d__22 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000D22")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000D23")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000D24")]
		public string caller; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000D25")]
		private TaskAwaiter <>u__1; //Field offset: 0x28

		[Address(RVA = "0xEBC5DC", Offset = "0xEBC5DC", Length = "0x4E4")]
		[Token(Token = "0x6001154")]
		private override void MoveNext() { }

		[Address(RVA = "0xEBCAC0", Offset = "0xEBCAC0", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x6001155")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000337")]
	private struct <InitializeInternal>d__18 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000D26")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000D27")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000D28")]
		public List<ProductDefinition> definitions; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000D29")]
		private TaskAwaiter <>u__1; //Field offset: 0x28

		[Address(RVA = "0xEBCB28", Offset = "0xEBCB28", Length = "0x840")]
		[Token(Token = "0x6001156")]
		private override void MoveNext() { }

		[Address(RVA = "0xEBD368", Offset = "0xEBD368", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x6001157")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000338")]
	private struct <PurchaseProduct>d__29 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000D2A")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000D2B")]
		public AsyncTaskMethodBuilder<PendingOrder> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000D2C")]
		public string storeId; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000D2D")]
		private TaskAwaiter<PendingOrder> <>u__1; //Field offset: 0x28

		[Address(RVA = "0xEBD3D0", Offset = "0xEBD3D0", Length = "0x2D8")]
		[Token(Token = "0x6001158")]
		private override void MoveNext() { }

		[Address(RVA = "0xEBD6A8", Offset = "0xEBD6A8", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x6001159")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000339")]
	private struct <PurchaseProduct>d__30 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000D2E")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000D2F")]
		public AsyncTaskMethodBuilder<PendingOrder> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000D30")]
		public Product product; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000D31")]
		private TaskAwaiter <>u__1; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000D32")]
		private TaskAwaiter<PendingOrder> <>u__2; //Field offset: 0x30

		[Address(RVA = "0xEBD724", Offset = "0xEBD724", Length = "0x628")]
		[Token(Token = "0x600115A")]
		private override void MoveNext() { }

		[Address(RVA = "0xEBDD4C", Offset = "0xEBDD4C", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x600115B")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200033A")]
	private struct <RestorePurchases>d__32 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000D33")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000D34")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000D35")]
		private <>c__DisplayClass32_0 <>8__1; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000D36")]
		private TaskAwaiter <>u__1; //Field offset: 0x28

		[Address(RVA = "0xEBDDC8", Offset = "0xEBDDC8", Length = "0x520")]
		[Token(Token = "0x600115C")]
		private override void MoveNext() { }

		[Address(RVA = "0xEBE2E8", Offset = "0xEBE2E8", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x600115D")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Token(Token = "0x4000D0B")]
	private static readonly Logger Logger; //Field offset: 0x0
	[Token(Token = "0x4000D17")]
	private const int ReconnectTimeoutMs = 5000; //Field offset: 0x0
	[Token(Token = "0x4000D0C")]
	public static readonly UnityEvent<PendingOrder> OnPurchaseSucceed; //Field offset: 0x8
	[Token(Token = "0x4000D0D")]
	private static StoreController _storeController; //Field offset: 0x10
	[Token(Token = "0x4000D0E")]
	private static bool _isProductsFetched; //Field offset: 0x18
	[Token(Token = "0x4000D0F")]
	private static bool _isPurchasesFetched; //Field offset: 0x19
	[Token(Token = "0x4000D10")]
	private static bool _isFetchingPurchases; //Field offset: 0x1A
	[Token(Token = "0x4000D11")]
	private static bool _isConnected; //Field offset: 0x1B
	[Token(Token = "0x4000D12")]
	private static Promise _connectPromise; //Field offset: 0x20
	[Token(Token = "0x4000D13")]
	private static Promise _fetchProductsPromise; //Field offset: 0x28
	[Token(Token = "0x4000D14")]
	private static Promise _fetchPurchasesPromise; //Field offset: 0x30
	[Token(Token = "0x4000D15")]
	private static BillingPurchasePromise _purchasePromise; //Field offset: 0x38
	[Token(Token = "0x4000D16")]
	private static Promise _confirmPromise; //Field offset: 0x40

	[Token(Token = "0x170002F9")]
	private static Product[] Products
	{
		[Address(RVA = "0xEB84C4", Offset = "0xEB84C4", Length = "0x114")]
		[Token(Token = "0x6001127")]
		private get { } //Length: 276
	}

	[Token(Token = "0x170002FA")]
	private static Order[] Purchases
	{
		[Address(RVA = "0xEB85D8", Offset = "0xEB85D8", Length = "0x114")]
		[Token(Token = "0x6001128")]
		private get { } //Length: 276
	}

	[Address(RVA = "0xEBB220", Offset = "0xEBB220", Length = "0x410")]
	[Token(Token = "0x6001144")]
	private static UnityBillingManager() { }

	[Address(RVA = "0xEB98D0", Offset = "0xEB98D0", Length = "0xBC")]
	[AsyncStateMachine(typeof(<ConfirmPurchase>d__31))]
	[Token(Token = "0x6001137")]
	public static Task ConfirmPurchase(PendingOrder order) { }

	[Address(RVA = "0xEB8C7C", Offset = "0xEB8C7C", Length = "0x100")]
	[Token(Token = "0x600112C")]
	private static Task ConnectAsync(int timeoutMs = 0) { }

	[Address(RVA = "0xEB8D7C", Offset = "0xEB8D7C", Length = "0xBC")]
	[Token(Token = "0x600112D")]
	private static Task FetchProductsAsync(List<ProductDefinition> definitions) { }

	[Address(RVA = "0xEB8EF4", Offset = "0xEB8EF4", Length = "0xA8")]
	[Token(Token = "0x600112F")]
	private static Task FetchPurchasesAsync() { }

	[Address(RVA = "0xEB8E38", Offset = "0xEB8E38", Length = "0xBC")]
	[AsyncStateMachine(typeof(<FetchPurchasesBestEffort>d__22))]
	[Token(Token = "0x600112E")]
	private static Task FetchPurchasesBestEffort(string caller) { }

	[Address(RVA = "0xEB945C", Offset = "0xEB945C", Length = "0xC4")]
	[Token(Token = "0x6001139")]
	private static Product FindProduct(string storeId) { }

	[Address(RVA = "0xEB84C4", Offset = "0xEB84C4", Length = "0x114")]
	[Token(Token = "0x6001127")]
	private static Product[] get_Products() { }

	[Address(RVA = "0xEB85D8", Offset = "0xEB85D8", Length = "0x114")]
	[Token(Token = "0x6001128")]
	private static Order[] get_Purchases() { }

	[Address(RVA = "0xEB958C", Offset = "0xEB958C", Length = "0x6C")]
	[Token(Token = "0x6001133")]
	public static string GetCurrencyCode(string storeId) { }

	[Address(RVA = "0xEB95F8", Offset = "0xEB95F8", Length = "0xFC")]
	[Token(Token = "0x6001134")]
	public static Nullable<Decimal> GetPriceDecimal(string storeId) { }

	[Address(RVA = "0xEB9520", Offset = "0xEB9520", Length = "0x6C")]
	[Token(Token = "0x6001132")]
	public static string GetPriceString(string storeId) { }

	[Address(RVA = "0xEB93F4", Offset = "0xEB93F4", Length = "0x68")]
	[Token(Token = "0x6001131")]
	public static bool HasProduct(string storeId) { }

	[Address(RVA = "0xEB8F9C", Offset = "0xEB8F9C", Length = "0x458")]
	[Token(Token = "0x6001130")]
	public static bool HasPurchase(string storeId) { }

	[Address(RVA = "0xEB86EC", Offset = "0xEB86EC", Length = "0x258")]
	[Token(Token = "0x6001129")]
	public static Task Initialize(List<ProductDefinition> definitions) { }

	[Address(RVA = "0xEB8944", Offset = "0xEB8944", Length = "0xBC")]
	[AsyncStateMachine(typeof(<InitializeInternal>d__18))]
	[Token(Token = "0x600112A")]
	private static Task InitializeInternal(List<ProductDefinition> definitions) { }

	[Address(RVA = "0xEB9CBC", Offset = "0xEB9CBC", Length = "0x410")]
	[Token(Token = "0x600113C")]
	private static void OnProductsFetched(List<Product> products) { }

	[Address(RVA = "0xEBA0CC", Offset = "0xEBA0CC", Length = "0x16C")]
	[Token(Token = "0x600113D")]
	private static void OnProductsFetchFailed(ProductFetchFailed failure) { }

	[Address(RVA = "0xEBAB0C", Offset = "0xEBAB0C", Length = "0x230")]
	[Token(Token = "0x6001141")]
	private static void OnPurchaseConfirmed(Order order) { }

	[Address(RVA = "0xEBAFA8", Offset = "0xEBAFA8", Length = "0x278")]
	[Token(Token = "0x6001143")]
	private static void OnPurchaseDeferred(DeferredOrder order) { }

	[Address(RVA = "0xEBAD3C", Offset = "0xEBAD3C", Length = "0x26C")]
	[Token(Token = "0x6001142")]
	private static void OnPurchaseFailed(FailedOrder order) { }

	[Address(RVA = "0xEBA84C", Offset = "0xEBA84C", Length = "0x2C0")]
	[Token(Token = "0x6001140")]
	private static void OnPurchasePending(PendingOrder order) { }

	[Address(RVA = "0xEBA238", Offset = "0xEBA238", Length = "0x3FC")]
	[Token(Token = "0x600113E")]
	private static void OnPurchasesFetched(Orders orders) { }

	[Address(RVA = "0xEBA634", Offset = "0xEBA634", Length = "0x218")]
	[Token(Token = "0x600113F")]
	private static void OnPurchasesFetchFailed(PurchasesFetchFailureDescription failure) { }

	[Address(RVA = "0xEB9A44", Offset = "0xEB9A44", Length = "0x108")]
	[Token(Token = "0x600113A")]
	private static void OnStoreConnected() { }

	[Address(RVA = "0xEB9B4C", Offset = "0xEB9B4C", Length = "0x170")]
	[Token(Token = "0x600113B")]
	private static void OnStoreDisconnected(StoreConnectionFailureDescription failure) { }

	[Address(RVA = "0xEB97E0", Offset = "0xEB97E0", Length = "0xF0")]
	[AsyncStateMachine(typeof(<PurchaseProduct>d__30))]
	[Token(Token = "0x6001136")]
	public static Task<PendingOrder> PurchaseProduct(Product product) { }

	[Address(RVA = "0xEB96F4", Offset = "0xEB96F4", Length = "0xEC")]
	[AsyncStateMachine(typeof(<PurchaseProduct>d__29))]
	[Token(Token = "0x6001135")]
	public static Task<PendingOrder> PurchaseProduct(string storeId) { }

	[Address(RVA = "0xEB8A00", Offset = "0xEB8A00", Length = "0x27C")]
	[Token(Token = "0x600112B")]
	private static void RegisterLoggingFormatters() { }

	[Address(RVA = "0xEB998C", Offset = "0xEB998C", Length = "0xB8")]
	[AsyncStateMachine(typeof(<RestorePurchases>d__32))]
	[Token(Token = "0x6001138")]
	public static Task RestorePurchases() { }

}

