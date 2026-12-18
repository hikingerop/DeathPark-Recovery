namespace RuStore.PayClient;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000048")]
public class RuStorePayClient
{
	[CompilerGenerated]
	[Token(Token = "0x2000049")]
	private sealed class <>c
	{
		[Nullable(0)]
		[Token(Token = "0x40000B9")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		[Token(Token = "0x40000BA")]
		public static Converter<ProductId, String> <>9__11_0; //Field offset: 0x8

		[Address(RVA = "0x13A2C9C", Offset = "0x13A2C9C", Length = "0x5C")]
		[Token(Token = "0x60000D5")]
		private static <>c() { }

		[Address(RVA = "0x13A2CF8", Offset = "0x13A2CF8", Length = "0x8")]
		[Token(Token = "0x60000D6")]
		public <>c() { }

		[Address(RVA = "0x13A2D00", Offset = "0x13A2D00", Length = "0x7C")]
		[NullableContext(0)]
		[Token(Token = "0x60000D7")]
		internal string <GetProducts>b__11_0(ProductId p) { }

	}

	[Token(Token = "0x40000B6")]
	public static string PluginVersion; //Field offset: 0x0
	[Nullable(2)]
	[Token(Token = "0x40000B7")]
	private static RuStorePayClient instance; //Field offset: 0x8
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Nullable(2)]
	[Token(Token = "0x40000B8")]
	private readonly AndroidJavaObject <clientWrapper>k__BackingField; //Field offset: 0x10

	[Nullable(2)]
	[Token(Token = "0x17000066")]
	private AndroidJavaObject clientWrapper
	{
		[Address(RVA = "0x13A0D94", Offset = "0x13A0D94", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x60000C3")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000067")]
	public static RuStorePayClient Instance
	{
		[Address(RVA = "0x13A0D9C", Offset = "0x13A0D9C", Length = "0x9C")]
		[Token(Token = "0x60000C4")]
		 get { } //Length: 156
	}

	[Address(RVA = "0x13A2C3C", Offset = "0x13A2C3C", Length = "0x60")]
	[Token(Token = "0x60000D4")]
	private static RuStorePayClient() { }

	[Address(RVA = "0x13A0E38", Offset = "0x13A0E38", Length = "0x1B8")]
	[Token(Token = "0x60000C5")]
	private RuStorePayClient() { }

	[Address(RVA = "0x13A2A44", Offset = "0x13A2A44", Length = "0x194")]
	[Token(Token = "0x60000D2")]
	public void CancelTwoStepPurchase(PurchaseId purchaseId, Action<RuStoreError> onFailure, Action onSuccess) { }

	[Address(RVA = "0x13A27D8", Offset = "0x13A27D8", Length = "0x208")]
	[Token(Token = "0x60000D1")]
	public void ConfirmTwoStepPurchase(PurchaseId purchaseId, DeveloperPayload developerPayload, Action<RuStoreError> onFailure, Action onSuccess) { }

	[Address(RVA = "0x13A0D94", Offset = "0x13A0D94", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(2)]
	[Token(Token = "0x60000C3")]
	private AndroidJavaObject get_clientWrapper() { }

	[Address(RVA = "0x13A0D9C", Offset = "0x13A0D9C", Length = "0x9C")]
	[Token(Token = "0x60000C4")]
	public static RuStorePayClient get_Instance() { }

	[Address(RVA = "0x13A15DC", Offset = "0x13A15DC", Length = "0x21C")]
	[Token(Token = "0x60000C9")]
	public void GetProducts(ProductId[] productsId, Action<RuStoreError> onFailure, Action<List`1<Product>> onSuccess) { }

	[Address(RVA = "0x13A1BEC", Offset = "0x13A1BEC", Length = "0x194")]
	[Token(Token = "0x60000CC")]
	public void GetPurchase(PurchaseId purchaseId, Action<RuStoreError> onFailure, Action<IPurchase> onSuccess) { }

	[Address(RVA = "0x13A124C", Offset = "0x13A124C", Length = "0x110")]
	[Token(Token = "0x60000C7")]
	public void GetPurchaseAvailability(Action<RuStoreError> onFailure, Action<PurchaseAvailabilityResult> onSuccess) { }

	[Address(RVA = "0x13A1878", Offset = "0x13A1878", Length = "0x14")]
	[Token(Token = "0x60000CA")]
	public void GetPurchases(Action<RuStoreError> onFailure, Action<List`1<IPurchase>> onSuccess) { }

	[Address(RVA = "0x13A188C", Offset = "0x13A188C", Length = "0x2E0")]
	[Token(Token = "0x60000CB")]
	public void GetPurchases(Nullable<ProductType> productType, Enum purchaseStatus, Action<RuStoreError> onFailure, Action<List`1<IPurchase>> onSuccess) { }

	[Address(RVA = "0x13A10D8", Offset = "0x13A10D8", Length = "0x110")]
	[Token(Token = "0x60000C6")]
	public void GetUserAuthorizationStatus(Action<RuStoreError> onFailure, Action<UserAuthorizationStatus> onSuccess) { }

	[Address(RVA = "0x13A0FF0", Offset = "0x13A0FF0", Length = "0xE8")]
	[Token(Token = "0x60000D3")]
	private bool IsPlatformSupported(Action<RuStoreError> onFailure = null) { }

	[Address(RVA = "0x13A13DC", Offset = "0x13A13DC", Length = "0x68")]
	[Obsolete("Deprecated. Use RuStoreCore.Instance.IsRuStoreInstalled instead.")]
	[Token(Token = "0x60000C8")]
	public bool IsRuStoreInstalled() { }

	[Address(RVA = "0x13A1E00", Offset = "0x13A1E00", Length = "0x14")]
	[Token(Token = "0x60000CD")]
	public void Purchase(ProductPurchaseParams parameters, PreferredPurchaseType preferredPurchaseType, Action<RuStoreError> onFailure, Action<ProductPurchaseResult> onSuccess, PurchaseEventListener purchaseEventListener = null) { }

	[Address(RVA = "0x13A1E14", Offset = "0x13A1E14", Length = "0x4C8")]
	[Token(Token = "0x60000CE")]
	public void Purchase(ProductPurchaseParams parameters, PreferredPurchaseType preferredPurchaseType, SdkTheme sdkTheme, Action<RuStoreError> onFailure, Action<ProductPurchaseResult> onSuccess, PurchaseEventListener purchaseEventListener = null) { }

	[Address(RVA = "0x13A2364", Offset = "0x13A2364", Length = "0x14")]
	[Token(Token = "0x60000CF")]
	public void PurchaseTwoStep(ProductPurchaseParams parameters, Action<RuStoreError> onFailure, Action<ProductPurchaseResult> onSuccess, PurchaseEventListener purchaseEventListener = null) { }

	[Address(RVA = "0x13A2378", Offset = "0x13A2378", Length = "0x460")]
	[Token(Token = "0x60000D0")]
	public void PurchaseTwoStep(ProductPurchaseParams parameters, SdkTheme sdkTheme, Action<RuStoreError> onFailure, Action<ProductPurchaseResult> onSuccess, PurchaseEventListener purchaseEventListener = null) { }

}

