namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000057")]
internal class AppleStoreImpl : JsonStore, IAppleStoreCallbacks, IAppleAppReceiptViewer
{
	[CompilerGenerated]
	[Token(Token = "0x2000058")]
	private sealed class <>c
	{
		[Nullable(0)]
		[Token(Token = "0x4000121")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		[Token(Token = "0x4000122")]
		public static Func<KeyValuePair`2<String, Object>, String> <>9__63_0; //Field offset: 0x8
		[Nullable(0)]
		[Token(Token = "0x4000123")]
		public static Func<KeyValuePair`2<String, Object>, String> <>9__63_1; //Field offset: 0x10
		[Nullable(0)]
		[Token(Token = "0x4000124")]
		public static Comparison<AppleInAppPurchaseReceipt> <>9__91_1; //Field offset: 0x18

		[Address(RVA = "0x18BDE20", Offset = "0x18BDE20", Length = "0x5C")]
		[Token(Token = "0x6000177")]
		private static <>c() { }

		[Address(RVA = "0x18BDE7C", Offset = "0x18BDE7C", Length = "0x8")]
		[Token(Token = "0x6000178")]
		public <>c() { }

		[Address(RVA = "0x18BE010", Offset = "0x18BE010", Length = "0x88")]
		[NullableContext(0)]
		[Token(Token = "0x600017B")]
		internal int <FindMostRecentReceipt>b__91_1(AppleInAppPurchaseReceipt b, AppleInAppPurchaseReceipt a) { }

		[Address(RVA = "0x18BDE84", Offset = "0x18BDE84", Length = "0xB8")]
		[NullableContext(0)]
		[Token(Token = "0x6000179")]
		internal string <OnFetchStorePromotionVisibilitySucceeded>b__63_0(KeyValuePair<String, Object> k) { }

		[Address(RVA = "0x18BDF3C", Offset = "0x18BDF3C", Length = "0xD4")]
		[NullableContext(0)]
		[Token(Token = "0x600017A")]
		internal string <OnFetchStorePromotionVisibilitySucceeded>b__63_1(KeyValuePair<String, Object> k) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000059")]
	private sealed class <>c__DisplayClass27_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x4000125")]
		public INativeAppleStore apple; //Field offset: 0x10

		[Address(RVA = "0x18B82A4", Offset = "0x18B82A4", Length = "0x8")]
		[Token(Token = "0x600017C")]
		public <>c__DisplayClass27_0() { }

		[Address(RVA = "0x18BE098", Offset = "0x18BE098", Length = "0xA4")]
		[Token(Token = "0x600017D")]
		internal void <SetNativeStore>b__0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200005A")]
	private sealed class <>c__DisplayClass65_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000126")]
		public IntPtr subjectPtr; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000127")]
		public IntPtr payloadPtr; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000128")]
		public int entitlementStatus; //Field offset: 0x20

		[Address(RVA = "0x18BAF84", Offset = "0x18BAF84", Length = "0x8")]
		[Token(Token = "0x600017E")]
		public <>c__DisplayClass65_0() { }

		[Address(RVA = "0x18BE13C", Offset = "0x18BE13C", Length = "0x64")]
		[Token(Token = "0x600017F")]
		internal void <MessageCallback>b__0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200005B")]
	private sealed class <>c__DisplayClass88_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x4000129")]
		public string subject; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Nullable(0)]
		[Token(Token = "0x400012A")]
		public string payload; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Nullable(0)]
		[Token(Token = "0x400012B")]
		public string receipt; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Nullable(0)]
		[Token(Token = "0x400012C")]
		public string transactionId; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Nullable(0)]
		[Token(Token = "0x400012D")]
		public string originalTransactionId; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400012E")]
		public bool isRestored; //Field offset: 0x38

		[Address(RVA = "0x18BCC54", Offset = "0x18BCC54", Length = "0x8")]
		[Token(Token = "0x6000180")]
		public <>c__DisplayClass88_0() { }

		[Address(RVA = "0x18BE1A0", Offset = "0x18BE1A0", Length = "0x6C")]
		[Token(Token = "0x6000181")]
		internal void <Sk1MessageCallback>b__0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200005C")]
	private sealed class <>c__DisplayClass91_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(0)]
		[Token(Token = "0x400012F")]
		public string productId; //Field offset: 0x10

		[Address(RVA = "0x18BDA1C", Offset = "0x18BDA1C", Length = "0x8")]
		[Token(Token = "0x6000182")]
		public <>c__DisplayClass91_0() { }

		[Address(RVA = "0x18BE20C", Offset = "0x18BE20C", Length = "0x20")]
		[NullableContext(0)]
		[Token(Token = "0x6000183")]
		internal bool <FindMostRecentReceipt>b__0(AppleInAppPurchaseReceipt r) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200005D")]
	private struct <FetchProducts>d__34 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000130")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000131")]
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x28")]
		[Nullable(0)]
		[Token(Token = "0x4000132")]
		public AppleStoreImpl <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		[Token(Token = "0x4000133")]
		public IReadOnlyCollection<ProductDefinition> products; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		[Token(Token = "0x4000134")]
		private TaskAwaiter<List`1<ProductDescription>> <>u__1; //Field offset: 0x38

		[Address(RVA = "0x18BE22C", Offset = "0x18BE22C", Length = "0x5A8")]
		[Token(Token = "0x6000184")]
		private override void MoveNext() { }

		[Address(RVA = "0x18BE7D4", Offset = "0x18BE7D4", Length = "0xC")]
		[DebuggerHidden]
		[Token(Token = "0x6000185")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200005E")]
	private struct <OnPurchaseSucceeded>d__78 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000135")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000136")]
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x28")]
		[Nullable(0)]
		[Token(Token = "0x4000137")]
		public AppleStoreImpl <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Nullable(0)]
		[Token(Token = "0x4000138")]
		public string purchaseDetailsJson; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Nullable(0)]
		[Token(Token = "0x4000139")]
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x38

		[Address(RVA = "0x18BE7E0", Offset = "0x18BE7E0", Length = "0x5A4")]
		[Token(Token = "0x6000186")]
		private override void MoveNext() { }

		[Address(RVA = "0x18BED84", Offset = "0x18BED84", Length = "0xC")]
		[DebuggerHidden]
		[Token(Token = "0x6000187")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(2)]
	[Token(Token = "0x4000118")]
	private static IUtil s_Util; //Field offset: 0x0
	[Nullable(2)]
	[Token(Token = "0x4000119")]
	private static AppleStoreImpl s_Instance; //Field offset: 0x8
	[Nullable(2)]
	[Token(Token = "0x400011A")]
	private static Action s_QuittingHandler; //Field offset: 0x10
	[FieldOffset(Offset = "0x90")]
	[Nullable(2)]
	[Token(Token = "0x400010A")]
	private Action<Boolean, String> m_RestoreCallback; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x400010B")]
	private Action<String> m_FetchStorePromotionOrderError; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	[Token(Token = "0x400010C")]
	private Action<List`1<Product>> m_FetchStorePromotionOrderSuccess; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x400010D")]
	private Action<String> m_FetchStorePromotionVisibilityError; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x400010E")]
	private Action<String, AppleStorePromotionVisibility> m_FetchStorePromotionVisibilitySuccess; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x400010F")]
	private Action<String> m_RefreshAppReceiptSuccessCallback; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x4000110")]
	private Action<String> m_RefreshAppReceiptErrorCallback; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Nullable(2)]
	[Token(Token = "0x4000111")]
	private TaskCompletionSource<Boolean> m_RefreshAppReceiptTask; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000112")]
	private bool m_RefreshAppReceipt; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x4000113")]
	private Action<AppleStorefront> m_FetchStorefrontSuccessCallback; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x4000114")]
	private Action<String> m_FetchStorefrontErrorCallback; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Nullable(2)]
	[Token(Token = "0x4000115")]
	private INativeAppleStore m_Native; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x4000116")]
	internal readonly IAppleFetchProductsService m_FetchProductsService; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x4000117")]
	private readonly ITransactionLog m_TransactionLog; //Field offset: 0xF8
	[FieldOffset(Offset = "0x100")]
	[Nullable(2)]
	[Token(Token = "0x400011B")]
	private string m_LastPurchaseTransactionId; //Field offset: 0x100
	[FieldOffset(Offset = "0x108")]
	[Nullable(2)]
	[Token(Token = "0x400011C")]
	private string appReceipt; //Field offset: 0x108
	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x400011D")]
	private bool m_IsTransactionObserverEnabled; //Field offset: 0x110
	[FieldOffset(Offset = "0x114")]
	[Token(Token = "0x400011E")]
	private Guid m_AppAccountToken; //Field offset: 0x114
	[CompilerGenerated]
	[FieldOffset(Offset = "0x128")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	[Token(Token = "0x400011F")]
	private Action<Product> OnPromotionalPurchaseIntercepted; //Field offset: 0x128
	[CompilerGenerated]
	[FieldOffset(Offset = "0x130")]
	[Token(Token = "0x4000120")]
	private bool <simulateAskToBuy>k__BackingField; //Field offset: 0x130

	[Token(Token = "0x17000004")]
	public override bool simulateAskToBuy
	{
		[Address(RVA = "0x18B9604", Offset = "0x18B9604", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000145")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x18B7DC8", Offset = "0x18B7DC8", Length = "0xEC")]
	[Token(Token = "0x6000136")]
	protected AppleStoreImpl(ICartValidator cartValidator, IAppleFetchProductsService fetchProductsService, ITransactionLog transactionLog, IUtil util, ILogger logger, ITelemetryDiagnostics telemetryDiagnostics) { }

	[Address(RVA = "0x18BDAE4", Offset = "0x18BDAE4", Length = "0x20")]
	[CompilerGenerated]
	[Token(Token = "0x6000176")]
	internal static bool <IsRestored>g__IsNonSubscriptionRestored|95_1(string transactionId, string originalTransactionId) { }

	[Address(RVA = "0x18BDB04", Offset = "0x18BDB04", Length = "0x218")]
	[CompilerGenerated]
	[Token(Token = "0x6000175")]
	internal static bool <IsRestored>g__IsSubscriptionRestored|95_0(AppleInAppPurchaseReceipt productReceipt, Product previousProduct) { }

	[Address(RVA = "0x18B82B4", Offset = "0x18B82B4", Length = "0xE8")]
	[NullableContext(2)]
	[Token(Token = "0x600013A")]
	public override string AppReceipt() { }

	[Address(RVA = "0x18B839C", Offset = "0x18B839C", Length = "0x11C")]
	[Token(Token = "0x600013B")]
	public virtual void Connect() { }

	[Address(RVA = "0x18BB740", Offset = "0x18BB740", Length = "0x11C")]
	[Token(Token = "0x6000159")]
	private string ConvertPtrToString(IntPtr subjectPtr) { }

	[Address(RVA = "0x18B8E08", Offset = "0x18B8E08", Length = "0x4A4")]
	[Token(Token = "0x6000142")]
	private List<Order> CreateConfirmedOrdersForSK1(ReadOnlyObservableCollection<Product> products, AppleReceipt appleReceipt) { }

	[Address(RVA = "0x18B9A28", Offset = "0x18B9A28", Length = "0x180")]
	[Token(Token = "0x6000149")]
	private List<Order> CreateOrdersFromFetchedPurchases(Dictionary<String, Dictionary`2<String, Object>> fetchedPurchases) { }

	[Address(RVA = "0x18BC4B0", Offset = "0x18BC4B0", Length = "0x184")]
	[Token(Token = "0x6000167")]
	private void EnsureConfirmedOrderIsFinished(ConfirmedOrder confirmedOrder) { }

	[Address(RVA = "0x18B8928", Offset = "0x18B8928", Length = "0x98")]
	[AsyncStateMachine(typeof(<FetchProducts>d__34))]
	[Token(Token = "0x600013F")]
	public virtual void FetchProducts(IReadOnlyCollection<ProductDefinition> products) { }

	[Address(RVA = "0x18B89C0", Offset = "0x18B89C0", Length = "0xEC")]
	[Token(Token = "0x6000140")]
	public virtual void FetchPurchases() { }

	[Address(RVA = "0x18B92AC", Offset = "0x18B92AC", Length = "0x1C0")]
	[NullableContext(2)]
	[Token(Token = "0x600016C")]
	private static AppleInAppPurchaseReceipt FindMostRecentReceipt(AppleReceipt appleReceipt, string productId) { }

	[Address(RVA = "0x18B84B8", Offset = "0x18B84B8", Length = "0xC8")]
	[Token(Token = "0x600013C")]
	protected virtual void FinishTransaction(ProductDefinition productDefinition, string transactionId) { }

	[Address(RVA = "0x18BDA24", Offset = "0x18BDA24", Length = "0xC0")]
	[Token(Token = "0x600016D")]
	private static AppleInAppPurchaseReceipt FirstNonCancelledReceipt(AppleInAppPurchaseReceipt[] foundReceipts) { }

	[Address(RVA = "0x18B94B4", Offset = "0x18B94B4", Length = "0x148")]
	[Token(Token = "0x6000166")]
	private ConfirmedOrder GenerateAppleConfirmedOrder(string id, string transactionID, string originalTransactionId, OwnershipType ownershipType, Nullable<Guid> appAccountToken, string signatureJws, IAppleTransactionSubscriptionInfo subscriptionInfo) { }

	[Address(RVA = "0x18B973C", Offset = "0x18B973C", Length = "0x140")]
	[Token(Token = "0x6000164")]
	private DeferredOrder GenerateAppleDeferredOrder(string id, string transactionID, string originalTransactionId, OwnershipType ownershipType, Nullable<Guid> appAccountToken, string signatureJws) { }

	[Address(RVA = "0x18BA4BC", Offset = "0x18BA4BC", Length = "0x148")]
	[Token(Token = "0x6000165")]
	private PendingOrder GenerateApplePendingOrder(string id, string transactionID, string originalTransactionId, OwnershipType ownershipType, Nullable<Guid> appAccountToken, string signatureJws, IAppleTransactionSubscriptionInfo subscriptionInfo) { }

	[Address(RVA = "0x18B9BA8", Offset = "0x18B9BA8", Length = "0x560")]
	[Token(Token = "0x600014A")]
	private List<Order> GenerateOrdersFromProducts(Dictionary<String, Object> transactions, bool isPending) { }

	[Address(RVA = "0x18B9604", Offset = "0x18B9604", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000145")]
	public override bool get_simulateAskToBuy() { }

	[Address(RVA = "0x18B8CB4", Offset = "0x18B8CB4", Length = "0x130")]
	[NullableContext(2)]
	[Token(Token = "0x600016E")]
	private static AppleReceipt GetAppleReceiptFromBase64String(string receipt) { }

	[Address(RVA = "0x18B82AC", Offset = "0x18B82AC", Length = "0x8")]
	[NullableContext(2)]
	[Token(Token = "0x6000139")]
	public INativeAppleStore GetNativeStore() { }

	[Address(RVA = "0x18B8DE4", Offset = "0x18B8DE4", Length = "0x24")]
	[NullableContext(2)]
	[Token(Token = "0x6000143")]
	private static bool HasInAppPurchaseReceipts(AppleReceipt appleReceipt) { }

	[Address(RVA = "0x18BC6E0", Offset = "0x18BC6E0", Length = "0x574")]
	[Token(Token = "0x6000168")]
	private void InvokeDuplicateTransactionError(ConfirmedOrder confirmedOrder) { }

	[Address(RVA = "0x18BD9A0", Offset = "0x18BD9A0", Length = "0x7C")]
	[Token(Token = "0x6000170")]
	private bool IsRestored(string productId, AppleInAppPurchaseReceipt productReceipt, string transactionId, string originalTransactionId) { }

	[Address(RVA = "0x18BD850", Offset = "0x18BD850", Length = "0x150")]
	[NullableContext(2)]
	[Token(Token = "0x600016F")]
	private static bool IsValidPurchaseStateSk1(AppleInAppPurchaseReceipt mostRecentReceipt) { }

	[Address(RVA = "0x18B7AE8", Offset = "0x18B7AE8", Length = "0x158")]
	[MonoPInvokeCallback(typeof(UnityPurchasingCallback))]
	[Token(Token = "0x6000157")]
	private static void MessageCallback(IntPtr subjectPtr, IntPtr payloadPtr, int entitlementStatus) { }

	[Address(RVA = "0x18BBEA0", Offset = "0x18BBEA0", Length = "0x80")]
	[Token(Token = "0x600015B")]
	private void OnAppReceiptRefreshedFailed(string error) { }

	[Address(RVA = "0x18BBE18", Offset = "0x18BBE18", Length = "0x88")]
	[Token(Token = "0x600015A")]
	private void OnAppReceiptRetrieved(string receipt) { }

	[Address(RVA = "0x18BBBB8", Offset = "0x18BBBB8", Length = "0x260")]
	[Token(Token = "0x600015E")]
	private void OnCheckEntitlement(string productId, int entitlementStatus) { }

	[Address(RVA = "0x18BA838", Offset = "0x18BA838", Length = "0x6C")]
	[Token(Token = "0x6000151")]
	private void OnEntitlementRevoked(string purchaseDetailsJson) { }

	[Address(RVA = "0x18BD66C", Offset = "0x18BD66C", Length = "0x1E4")]
	[Token(Token = "0x6000174")]
	private void OnEntitlementsRevokedSk1(string productIds) { }

	[Address(RVA = "0x18BC0B4", Offset = "0x18BC0B4", Length = "0x1C")]
	[Token(Token = "0x600015D")]
	private void OnFetchStorefrontFailed(string error) { }

	[Address(RVA = "0x18BBF20", Offset = "0x18BBF20", Length = "0x194")]
	[Token(Token = "0x600015C")]
	private void OnFetchStorefrontSucceeded(string json) { }

	[Address(RVA = "0x18BAC6C", Offset = "0x18BAC6C", Length = "0x1C")]
	[Token(Token = "0x6000154")]
	private void OnFetchStorePromotionOrderFailed(string error) { }

	[Address(RVA = "0x18BA954", Offset = "0x18BA954", Length = "0x318")]
	[Token(Token = "0x6000153")]
	private void OnFetchStorePromotionOrderSucceeded(string productIds) { }

	[Address(RVA = "0x18BAF68", Offset = "0x18BAF68", Length = "0x1C")]
	[Token(Token = "0x6000156")]
	private void OnFetchStorePromotionVisibilityFailed(string error) { }

	[Address(RVA = "0x18BAC88", Offset = "0x18BAC88", Length = "0x2E0")]
	[Token(Token = "0x6000155")]
	private void OnFetchStorePromotionVisibilitySucceeded(string result) { }

	[Address(RVA = "0x18B987C", Offset = "0x18B987C", Length = "0xE0")]
	[Token(Token = "0x6000147")]
	private void OnPromotionalPurchaseAttempted(string productId) { }

	[Address(RVA = "0x18B960C", Offset = "0x18B960C", Length = "0x130")]
	[Token(Token = "0x6000146")]
	public virtual void OnPurchaseDeferred(string productDetails) { }

	[Address(RVA = "0x18BD544", Offset = "0x18BD544", Length = "0x128")]
	[Token(Token = "0x6000173")]
	private void OnPurchaseDeferredSk1(string productId) { }

	[Address(RVA = "0x18BD424", Offset = "0x18BD424", Length = "0x120")]
	[Token(Token = "0x6000172")]
	private void OnPurchaseFailedSk1(string json) { }

	[Address(RVA = "0x18B995C", Offset = "0x18B995C", Length = "0xCC")]
	[Token(Token = "0x6000148")]
	public virtual void OnPurchasesFetched(string json) { }

	[Address(RVA = "0x18B8AAC", Offset = "0x18B8AAC", Length = "0x208")]
	[Token(Token = "0x6000141")]
	private void OnPurchasesFetchedStoreKit1() { }

	[Address(RVA = "0x18BD25C", Offset = "0x18BD25C", Length = "0x1C8")]
	[Token(Token = "0x600016B")]
	private void OnPurchaseSucceeded(string id, string receipt, string transactionId, string originalTransactionId, bool isRestored) { }

	[Address(RVA = "0x18BB85C", Offset = "0x18BB85C", Length = "0x98")]
	[AsyncStateMachine(typeof(<OnPurchaseSucceeded>d__78))]
	[Token(Token = "0x600015F")]
	private void OnPurchaseSucceeded(string purchaseDetailsJson) { }

	[Address(RVA = "0x18BA808", Offset = "0x18BA808", Length = "0x30")]
	[Token(Token = "0x6000150")]
	private void OnTransactionsRestoredFail(string error) { }

	[Address(RVA = "0x18BA7D4", Offset = "0x18BA7D4", Length = "0x34")]
	[Token(Token = "0x600014F")]
	private void OnTransactionsRestoredSuccess() { }

	[Address(RVA = "0x18BA430", Offset = "0x18BA430", Length = "0x8C")]
	[Token(Token = "0x600014E")]
	private static OwnershipType OwnershipTypeFromString(string ownershipTypeString) { }

	[Address(RVA = "0x18BAF8C", Offset = "0x18BAF8C", Length = "0x7B4")]
	[Token(Token = "0x6000158")]
	private void ProcessCallbackMessage(IntPtr subjectPtr, IntPtr payloadPtr, int entitlementStatus) { }

	[Address(RVA = "0x18BC468", Offset = "0x18BC468", Length = "0x48")]
	[Token(Token = "0x6000163")]
	private void ProcessLoggedPurchase(string id, string transactionId, string originalTransactionId, string expirationDate, OwnershipType ownershipType, Nullable<Guid> appAccountToken, string signatureJws, IAppleTransactionSubscriptionInfo subscriptionInfo) { }

	[Address(RVA = "0x18BCC5C", Offset = "0x18BCC5C", Length = "0x600")]
	[Token(Token = "0x600016A")]
	private void ProcessMessage(string subject, string payload, string receipt, string transactionId, string originalTransactionId, bool isRestored) { }

	[Address(RVA = "0x18BC338", Offset = "0x18BC338", Length = "0x130")]
	[Token(Token = "0x6000162")]
	private void ProcessNewPurchase(string id, string transactionId, string originalTransactionId, string expirationDate, OwnershipType ownershipType, Nullable<Guid> appAccountToken, string signatureJws, IAppleTransactionSubscriptionInfo subscriptionInfo) { }

	[Address(RVA = "0x18BC1D8", Offset = "0x18BC1D8", Length = "0x160")]
	[Token(Token = "0x6000161")]
	private void ProcessValidPurchase(string id, string transactionId, string originalTransactionId, string expirationDate, OwnershipType ownershipType, Nullable<Guid> appAccountToken, string signatureJws, IAppleTransactionSubscriptionInfo subscriptionInfo) { }

	[Address(RVA = "0x18B865C", Offset = "0x18B865C", Length = "0x194")]
	[Token(Token = "0x600013D")]
	public virtual void Purchase(ICart cart) { }

	[Address(RVA = "0x18B87F0", Offset = "0x18B87F0", Length = "0x138")]
	[Token(Token = "0x600013E")]
	private string PurchaseOptions() { }

	[Address(RVA = "0x18BC0D0", Offset = "0x18BC0D0", Length = "0x108")]
	[Token(Token = "0x6000160")]
	private Task<Boolean> RefreshAppReceiptAsync() { }

	[Address(RVA = "0x18B7EF8", Offset = "0x18B7EF8", Length = "0x98")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	[Token(Token = "0x6000137")]
	private static void ResetStaticsOnLoad() { }

	[Address(RVA = "0x18BA8A4", Offset = "0x18BA8A4", Length = "0xB0")]
	[Token(Token = "0x6000152")]
	private void RevokeEntitlement(string productId) { }

	[Address(RVA = "0x18B7F90", Offset = "0x18B7F90", Length = "0x314")]
	[Token(Token = "0x6000138")]
	public void SetNativeStore(INativeAppleStore apple) { }

	[Address(RVA = "0x18B95FC", Offset = "0x18B95FC", Length = "0x8")]
	[NullableContext(2)]
	[Token(Token = "0x6000144")]
	public override void SetRestoreTransactionsCallback(Action<Boolean, String> successCallback) { }

	[Address(RVA = "0x18B7C40", Offset = "0x18B7C40", Length = "0x188")]
	[MonoPInvokeCallback(typeof(UnityPurchasingCallback))]
	[Token(Token = "0x6000169")]
	private static void Sk1MessageCallback(string subject, string payload, string receipt, string transactionId, string originalTransactionId, bool isRestored) { }

	[Address(RVA = "0x18BA6F0", Offset = "0x18BA6F0", Length = "0xE4")]
	[NullableContext(2)]
	[Token(Token = "0x600014C")]
	private static Nullable<DateTime> TryGetDateTimeFromSecondsString(string secondsString) { }

	[Address(RVA = "0x18BA604", Offset = "0x18BA604", Length = "0xEC")]
	[NullableContext(2)]
	[Token(Token = "0x600014D")]
	private static AppleStoreProductType TryGetProductTypeForTransaction(string productTypeString) { }

	[Address(RVA = "0x18BA108", Offset = "0x18BA108", Length = "0x328")]
	[Token(Token = "0x600014B")]
	private static IAppleTransactionSubscriptionInfo TryGetSubscriptionInfoFromPayload(Dictionary<String, Object> purchaseDetails) { }

	[Address(RVA = "0x18B946C", Offset = "0x18B946C", Length = "0x48")]
	[Token(Token = "0x6000171")]
	private void UpdateAppleProductFields(string id, string originalTransactionId, bool isRestored) { }

}

