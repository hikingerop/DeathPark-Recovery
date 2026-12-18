namespace EuphoriaGames.DeathPark.RuStore;

[Token(Token = "0x2000316")]
public static class RuStorePayClientAsync
{
	[CompilerGenerated]
	[Token(Token = "0x2000317")]
	private sealed class <>c
	{
		[Token(Token = "0x4000CB9")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000CBA")]
		public static Converter<String, ProductId> <>9__5_0; //Field offset: 0x8

		[Address(RVA = "0xEB07E4", Offset = "0xEB07E4", Length = "0x5C")]
		[Token(Token = "0x60010D8")]
		private static <>c() { }

		[Address(RVA = "0xEB0840", Offset = "0xEB0840", Length = "0x8")]
		[Token(Token = "0x60010D9")]
		public <>c() { }

		[Address(RVA = "0xEB0848", Offset = "0xEB0848", Length = "0x5C")]
		[Token(Token = "0x60010DA")]
		internal ProductId <GetProducts>b__5_0(string id) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000318")]
	private sealed class <>c__DisplayClass1_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000CBB")]
		public RuStorePurchaseAvailabilityPromise promise; //Field offset: 0x10

		[Address(RVA = "0xEAFA24", Offset = "0xEAFA24", Length = "0x8")]
		[Token(Token = "0x60010DB")]
		public <>c__DisplayClass1_0() { }

		[Address(RVA = "0xEB08A4", Offset = "0xEB08A4", Length = "0x58")]
		[NullableContext(1)]
		[Token(Token = "0x60010DC")]
		internal void <CheckPurchasesAvailability>b__0(RuStoreError error) { }

		[Address(RVA = "0xEB08FC", Offset = "0xEB08FC", Length = "0x18")]
		[NullableContext(1)]
		[Token(Token = "0x60010DD")]
		internal void <CheckPurchasesAvailability>b__1(PurchaseAvailabilityResult result) { }

	}

	[Token(Token = "0x4000CB8")]
	private const int CheckPurchasesAvailabilityTimeout = 5000; //Field offset: 0x0

	[Address(RVA = "0xEAF874", Offset = "0xEAF874", Length = "0x1B0")]
	[Token(Token = "0x60010CF")]
	public static Task<Boolean> CheckPurchasesAvailability() { }

	[Address(RVA = "0xEB04E8", Offset = "0xEB04E8", Length = "0x180")]
	[Token(Token = "0x60010D6")]
	public static Task ConfirmPurchase(string purchaseId) { }

	[Address(RVA = "0xEB0668", Offset = "0xEB0668", Length = "0x17C")]
	[Token(Token = "0x60010D7")]
	public static Task DeletePurchase(string purchaseId) { }

	[Address(RVA = "0xEAFEAC", Offset = "0xEAFEAC", Length = "0x24C")]
	[Token(Token = "0x60010D3")]
	public static Task<List`1<Product>> GetProducts(String[] productIds) { }

	[Address(RVA = "0xEAFD04", Offset = "0xEAFD04", Length = "0x1A8")]
	[Token(Token = "0x60010D2")]
	public static Task<IPurchase> GetPurchase(string purchaseId) { }

	[Address(RVA = "0xEAFB98", Offset = "0xEAFB98", Length = "0x16C")]
	[Token(Token = "0x60010D1")]
	public static Task<List`1<IPurchase>> GetPurchases() { }

	[Address(RVA = "0xEAFA2C", Offset = "0xEAFA2C", Length = "0x16C")]
	[Token(Token = "0x60010D0")]
	public static Task<UserAuthorizationStatus> GetUserAuthorizationStatus() { }

	[Address(RVA = "0xEB00F8", Offset = "0xEB00F8", Length = "0x1DC")]
	[Token(Token = "0x60010D4")]
	public static Task<ProductPurchaseResult> PurchaseProduct(string productId) { }

	[Address(RVA = "0xEB02D4", Offset = "0xEB02D4", Length = "0x214")]
	[Token(Token = "0x60010D5")]
	public static Task<ProductPurchaseResult> PurchaseProduct(string productId, string orderId) { }

}

