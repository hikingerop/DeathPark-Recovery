namespace EuphoriaGames.DeathPark.RuStore;

[Token(Token = "0x200031A")]
public static class RuStorePayManager
{
	[CompilerGenerated]
	[Token(Token = "0x200031B")]
	private sealed class <>c
	{
		[Token(Token = "0x4000CD2")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000CD3")]
		public static Func<Product, String> <>9__10_0; //Field offset: 0x8
		[Token(Token = "0x4000CD4")]
		public static Func<IPurchase, String> <>9__10_1; //Field offset: 0x10

		[Address(RVA = "0xEB2758", Offset = "0xEB2758", Length = "0x5C")]
		[Token(Token = "0x60010F7")]
		private static <>c() { }

		[Address(RVA = "0xEB27B4", Offset = "0xEB27B4", Length = "0x8")]
		[Token(Token = "0x60010F8")]
		public <>c() { }

		[Address(RVA = "0xEB27BC", Offset = "0xEB27BC", Length = "0x1A0")]
		[Token(Token = "0x60010F9")]
		internal string <RegisterLoggingFormatters>b__10_0(Product product) { }

		[Address(RVA = "0xEB295C", Offset = "0xEB295C", Length = "0x294")]
		[Token(Token = "0x60010FA")]
		internal string <RegisterLoggingFormatters>b__10_1(IPurchase purchase) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200031C")]
	private sealed class <>c__DisplayClass23_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000CD5")]
		public string productId; //Field offset: 0x10

		[Address(RVA = "0xEB2BF0", Offset = "0xEB2BF0", Length = "0x8")]
		[Token(Token = "0x60010FB")]
		public <>c__DisplayClass23_0() { }

		[Address(RVA = "0xEB2BF8", Offset = "0xEB2BF8", Length = "0x70")]
		[Token(Token = "0x60010FC")]
		internal bool <FindPurchase>b__0(IPurchase p) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200031D")]
	private struct <CheckPurchasesAvailabilityQuiet>d__21 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000CD6")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000CD7")]
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000CD8")]
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x20

		[Address(RVA = "0xEB2C68", Offset = "0xEB2C68", Length = "0x430")]
		[Token(Token = "0x60010FD")]
		private override void MoveNext() { }

		[Address(RVA = "0xEB3098", Offset = "0xEB3098", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x60010FE")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200031E")]
	private struct <ConfirmPurchase>d__18 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000CD9")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000CDA")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000CDB")]
		public ProductPurchase purchase; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000CDC")]
		private TaskAwaiter <>u__1; //Field offset: 0x28

		[Address(RVA = "0xEB3114", Offset = "0xEB3114", Length = "0x308")]
		[Token(Token = "0x60010FF")]
		private override void MoveNext() { }

		[Address(RVA = "0xEB341C", Offset = "0xEB341C", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x6001100")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200031F")]
	private struct <EnsureAuthorized>d__30 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000CDD")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000CDE")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000CDF")]
		private TaskAwaiter<UserAuthorizationStatus> <>u__1; //Field offset: 0x20

		[Address(RVA = "0xEB3484", Offset = "0xEB3484", Length = "0x358")]
		[Token(Token = "0x6001101")]
		private override void MoveNext() { }

		[Address(RVA = "0xEB37DC", Offset = "0xEB37DC", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x6001102")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000320")]
	private struct <Initialize>d__9 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000CE0")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000CE1")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000CE2")]
		public String[] productIds; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000CE3")]
		public RuStorePayMode payMode; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000CE4")]
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000CE5")]
		private TaskAwaiter <>u__2; //Field offset: 0x38

		[Address(RVA = "0xEB3844", Offset = "0xEB3844", Length = "0x4D8")]
		[Token(Token = "0x6001103")]
		private override void MoveNext() { }

		[Address(RVA = "0xEB3D1C", Offset = "0xEB3D1C", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x6001104")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000321")]
	private struct <IsAuthorized>d__31 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000CE6")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000CE7")]
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000CE8")]
		private TaskAwaiter<UserAuthorizationStatus> <>u__1; //Field offset: 0x20

		[Address(RVA = "0xEB3D84", Offset = "0xEB3D84", Length = "0x55C")]
		[Token(Token = "0x6001105")]
		private override void MoveNext() { }

		[Address(RVA = "0xEB42E0", Offset = "0xEB42E0", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x6001106")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000322")]
	private struct <PurchaseProduct>d__17 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000CE9")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000CEA")]
		public AsyncTaskMethodBuilder<IPurchase> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000CEB")]
		public string productId; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000CEC")]
		public string orderId; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000CED")]
		private ProductPurchaseResult <result>5__2; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000CEE")]
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000CEF")]
		private TaskAwaiter <>u__2; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000CF0")]
		private int <>7__wrap2; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000CF1")]
		private RuStoreException <e>5__4; //Field offset: 0x50
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000CF2")]
		private TaskAwaiter<ProductPurchaseResult> <>u__3; //Field offset: 0x58
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000CF3")]
		private TaskAwaiter<IPurchase> <>u__4; //Field offset: 0x60

		[Address(RVA = "0xEB435C", Offset = "0xEB435C", Length = "0x113C")]
		[Token(Token = "0x6001107")]
		private override void MoveNext() { }

		[Address(RVA = "0xEB5498", Offset = "0xEB5498", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x6001108")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000323")]
	private struct <RetrieveProducts>d__25 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000CF4")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000CF5")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000CF6")]
		private TaskAwaiter<List`1<Product>> <>u__1; //Field offset: 0x20

		[Address(RVA = "0xEB5514", Offset = "0xEB5514", Length = "0x79C")]
		[Token(Token = "0x6001109")]
		private override void MoveNext() { }

		[Address(RVA = "0xEB5CB0", Offset = "0xEB5CB0", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x600110A")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000324")]
	private struct <RetrievePurchases>d__26 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000CF7")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000CF8")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000CF9")]
		public bool force; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000CFA")]
		private TaskAwaiter<Boolean> <>u__1; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000CFB")]
		private TaskAwaiter<List`1<IPurchase>> <>u__2; //Field offset: 0x30

		[Address(RVA = "0xEB5D18", Offset = "0xEB5D18", Length = "0xAB8")]
		[Token(Token = "0x600110B")]
		private override void MoveNext() { }

		[Address(RVA = "0xEB67D0", Offset = "0xEB67D0", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x600110C")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000325")]
	private struct <Test>d__33 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000CFC")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000CFD")]
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000CFE")]
		public string productId; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000CFF")]
		private TaskAwaiter<List`1<Product>> <>u__1; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000D00")]
		private TaskAwaiter<ProductPurchaseResult> <>u__2; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000D01")]
		private TaskAwaiter<List`1<IPurchase>> <>u__3; //Field offset: 0x38

		[Address(RVA = "0xEB6838", Offset = "0xEB6838", Length = "0xDE4")]
		[Token(Token = "0x600110D")]
		private override void MoveNext() { }

		[Address(RVA = "0xEB761C", Offset = "0xEB761C", Length = "0x68")]
		[DebuggerHidden]
		[Token(Token = "0x600110E")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Token(Token = "0x4000CC8")]
	private static readonly Logger Logger; //Field offset: 0x0
	[Token(Token = "0x4000CC9")]
	private static readonly List<Product> Products; //Field offset: 0x8
	[Token(Token = "0x4000CCA")]
	private static readonly List<IPurchase> Purchases; //Field offset: 0x10
	[Token(Token = "0x4000CCB")]
	private static String[] _productIds; //Field offset: 0x18
	[Token(Token = "0x4000CCC")]
	private static RuStorePayMode _payMode; //Field offset: 0x20
	[Token(Token = "0x4000CCD")]
	private static bool _isInitialized; //Field offset: 0x24
	[Token(Token = "0x4000CCE")]
	private static bool _isPurchasesAvailable; //Field offset: 0x25
	[Token(Token = "0x4000CCF")]
	private static bool _isProductsRetrieved; //Field offset: 0x26
	[Token(Token = "0x4000CD0")]
	private static bool _isPurchasesRetrieved; //Field offset: 0x27
	[Token(Token = "0x4000CD1")]
	private static int _attempt; //Field offset: 0x28

	[Address(RVA = "0xEB25FC", Offset = "0xEB25FC", Length = "0x15C")]
	[Token(Token = "0x60010F6")]
	private static RuStorePayManager() { }

	[Address(RVA = "0xEB1884", Offset = "0xEB1884", Length = "0xE0")]
	[AsyncStateMachine(typeof(<CheckPurchasesAvailabilityQuiet>d__21))]
	[Token(Token = "0x60010EA")]
	private static Task<Boolean> CheckPurchasesAvailabilityQuiet() { }

	[Address(RVA = "0xEB1738", Offset = "0xEB1738", Length = "0xBC")]
	[AsyncStateMachine(typeof(<ConfirmPurchase>d__18))]
	[Token(Token = "0x60010E7")]
	public static Task ConfirmPurchase(ProductPurchase purchase) { }

	[Address(RVA = "0xEB23A8", Offset = "0xEB23A8", Length = "0xB8")]
	[AsyncStateMachine(typeof(<EnsureAuthorized>d__30))]
	[Token(Token = "0x60010F3")]
	private static Task EnsureAuthorized() { }

	[Address(RVA = "0xEB0C64", Offset = "0xEB0C64", Length = "0x264")]
	[Token(Token = "0x60010EB")]
	public static Product FindProduct(string productId) { }

	[Address(RVA = "0xEB1268", Offset = "0xEB1268", Length = "0x114")]
	[Token(Token = "0x60010EC")]
	private static IPurchase FindPurchase(string productId) { }

	[Address(RVA = "0xEB137C", Offset = "0xEB137C", Length = "0x2C0")]
	[Token(Token = "0x60010E5")]
	public static ProductPurchase[] GetPaidPurchases() { }

	[Address(RVA = "0xEB0F7C", Offset = "0xEB0F7C", Length = "0x28C")]
	[Token(Token = "0x60010E3")]
	public static Nullable<Decimal> GetPriceDecimal(string productId) { }

	[Address(RVA = "0xEB0EC8", Offset = "0xEB0EC8", Length = "0xB4")]
	[Token(Token = "0x60010E2")]
	public static string GetPriceString(string productId) { }

	[Address(RVA = "0xEB1964", Offset = "0xEB1964", Length = "0x198")]
	[Token(Token = "0x60010ED")]
	public static string GetProductId(IPurchase purchase) { }

	[Address(RVA = "0xEB2138", Offset = "0xEB2138", Length = "0x270")]
	[Token(Token = "0x60010F2")]
	private static void HandlePurchase(SubscriptionPurchase purchase) { }

	[Address(RVA = "0xEB1DFC", Offset = "0xEB1DFC", Length = "0x33C")]
	[Token(Token = "0x60010F1")]
	private static void HandlePurchase(ProductPurchase purchase) { }

	[Address(RVA = "0xEB1C7C", Offset = "0xEB1C7C", Length = "0x180")]
	[Token(Token = "0x60010F0")]
	private static void HandlePurchase(IPurchase purchase) { }

	[Address(RVA = "0xEB0C04", Offset = "0xEB0C04", Length = "0x60")]
	[Token(Token = "0x60010E1")]
	public static bool HasProduct(string productId) { }

	[Address(RVA = "0xEB1208", Offset = "0xEB1208", Length = "0x60")]
	[Token(Token = "0x60010E4")]
	public static bool HasPurchase(string productId) { }

	[Address(RVA = "0xEB0914", Offset = "0xEB0914", Length = "0xCC")]
	[AsyncStateMachine(typeof(<Initialize>d__9))]
	[Token(Token = "0x60010DE")]
	public static Task Initialize(String[] productIds, RuStorePayMode payMode) { }

	[Address(RVA = "0xEB2460", Offset = "0xEB2460", Length = "0xE0")]
	[AsyncStateMachine(typeof(<IsAuthorized>d__31))]
	[Token(Token = "0x60010F4")]
	private static Task<Boolean> IsAuthorized() { }

	[Address(RVA = "0xEB187C", Offset = "0xEB187C", Length = "0x8")]
	[Token(Token = "0x60010E9")]
	public static bool IsPlatformSupported() { }

	[Address(RVA = "0xEB17F4", Offset = "0xEB17F4", Length = "0x88")]
	[Token(Token = "0x60010E8")]
	private static bool IsPurchaseSuccessful(IPurchase purchase) { }

	[Address(RVA = "0xEB0BA4", Offset = "0xEB0BA4", Length = "0x60")]
	[Token(Token = "0x60010E0")]
	public static bool IsRuStoreInstalled() { }

	[Address(RVA = "0xEB163C", Offset = "0xEB163C", Length = "0xFC")]
	[AsyncStateMachine(typeof(<PurchaseProduct>d__17))]
	[Token(Token = "0x60010E6")]
	public static Task<IPurchase> PurchaseProduct(string productId, string orderId = null) { }

	[Address(RVA = "0xEB09E0", Offset = "0xEB09E0", Length = "0x1C4")]
	[Token(Token = "0x60010DF")]
	private static void RegisterLoggingFormatters() { }

	[Address(RVA = "0xEB1AFC", Offset = "0xEB1AFC", Length = "0xB8")]
	[AsyncStateMachine(typeof(<RetrieveProducts>d__25))]
	[Token(Token = "0x60010EE")]
	private static Task RetrieveProducts() { }

	[Address(RVA = "0xEB1BB4", Offset = "0xEB1BB4", Length = "0xC8")]
	[AsyncStateMachine(typeof(<RetrievePurchases>d__26))]
	[Token(Token = "0x60010EF")]
	private static Task RetrievePurchases(bool force) { }

	[Address(RVA = "0xEB2540", Offset = "0xEB2540", Length = "0xBC")]
	[AsyncStateMachine(typeof(<Test>d__33))]
	[Token(Token = "0x60010F5")]
	public static Task Test(string productId) { }

}

