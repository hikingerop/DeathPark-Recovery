namespace UnityEngine.Purchasing.Utils;

[Token(Token = "0x200007C")]
internal class GooglePurchaseBuilder : IGooglePurchaseBuilder
{
	[CompilerGenerated]
	[Token(Token = "0x200007D")]
	private sealed class <>c__DisplayClass6_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400017E")]
		public IEnumerable<AndroidJavaObject> productDetails; //Field offset: 0x10

		[Address(RVA = "0x18CAFF4", Offset = "0x18CAFF4", Length = "0x8")]
		[Token(Token = "0x6000228")]
		public <>c__DisplayClass6_0() { }

		[Address(RVA = "0x18CAFFC", Offset = "0x18CAFFC", Length = "0xE8")]
		[Token(Token = "0x6000229")]
		internal AndroidJavaObject <TryFindAllProductDetails>b__0(string sku) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200007E")]
	private sealed class <>c__DisplayClass6_1
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400017F")]
		public string sku; //Field offset: 0x10

		[Address(RVA = "0x18CB0E4", Offset = "0x18CB0E4", Length = "0x8")]
		[Token(Token = "0x600022A")]
		public <>c__DisplayClass6_1() { }

		[Address(RVA = "0x18CB0EC", Offset = "0x18CB0EC", Length = "0x100")]
		[Token(Token = "0x600022B")]
		internal bool <TryFindAllProductDetails>b__1(AndroidJavaObject productDetail) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400017C")]
	private readonly IGoogleCachedQueryProductDetailsService m_CachedQueryProductDetailsService; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400017D")]
	private readonly ILogger m_Logger; //Field offset: 0x18

	[Address(RVA = "0x18C9EA4", Offset = "0x18C9EA4", Length = "0x2C")]
	[Preserve]
	[Token(Token = "0x6000223")]
	internal GooglePurchaseBuilder(IGoogleCachedQueryProductDetailsService cachedQueryProductDetailsService, ILogger logger) { }

	[Address(RVA = "0x18CA048", Offset = "0x18CA048", Length = "0x4E8")]
	[Token(Token = "0x6000226")]
	public IGooglePurchase BuildPurchase(AndroidJavaObject purchase) { }

	[Address(RVA = "0x18C9ED0", Offset = "0x18C9ED0", Length = "0x140")]
	[Token(Token = "0x6000224")]
	public override IEnumerable<IGooglePurchase> BuildPurchases(IEnumerable<AndroidJavaObject> purchases) { }

	[Address(RVA = "0x18CA010", Offset = "0x18CA010", Length = "0x38")]
	[Token(Token = "0x6000225")]
	private void LogWarningForException(Exception exception) { }

	[Address(RVA = "0x18CA530", Offset = "0x18CA530", Length = "0xD0")]
	[Token(Token = "0x6000227")]
	private static IEnumerable<AndroidJavaObject> TryFindAllProductDetails(IEnumerable<String> skus, IEnumerable<AndroidJavaObject> productDetails) { }

}

