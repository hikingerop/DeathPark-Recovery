namespace UnityEngine.Purchasing;

[Token(Token = "0x2000065")]
public class SubscriptionInfoHelper
{
	[CompilerGenerated]
	[Token(Token = "0x2000066")]
	private sealed class <>c
	{
		[Token(Token = "0x400009B")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400009C")]
		public static Comparison<AppleInAppPurchaseReceipt> <>9__10_0; //Field offset: 0x8
		[Token(Token = "0x400009D")]
		public static Func<Object, String> <>9__11_0; //Field offset: 0x10

		[Address(RVA = "0x18886BC", Offset = "0x18886BC", Length = "0x5C")]
		[Token(Token = "0x6000122")]
		private static <>c() { }

		[Address(RVA = "0x1888718", Offset = "0x1888718", Length = "0x8")]
		[Token(Token = "0x6000123")]
		public <>c() { }

		[Address(RVA = "0x1888720", Offset = "0x1888720", Length = "0x88")]
		[Token(Token = "0x6000124")]
		internal int <FindMostRecentReceipt>b__10_0(AppleInAppPurchaseReceipt b, AppleInAppPurchaseReceipt a) { }

		[Address(RVA = "0x18887A8", Offset = "0x18887A8", Length = "0x28")]
		[Token(Token = "0x6000125")]
		internal string <GetGooglePlayStoreSubInfo>b__11_0(object obj) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000097")]
	private readonly string m_Receipt; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000098")]
	private readonly string m_ProductId; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000099")]
	private readonly string m_IntroJson; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400009A")]
	private readonly IAppleTransactionSubscriptionInfo m_AppleTransactionSubscriptionInfo; //Field offset: 0x28

	[Address(RVA = "0x1887AE4", Offset = "0x1887AE4", Length = "0x4C")]
	[Token(Token = "0x600011B")]
	public SubscriptionInfoHelper(Product product, string introJson) { }

	[Address(RVA = "0x1885708", Offset = "0x1885708", Length = "0x40")]
	[Token(Token = "0x600011C")]
	internal SubscriptionInfoHelper(string receipt, string id, string introJson, IAppleTransactionSubscriptionInfo subscriptionInfo) { }

	[Address(RVA = "0x1888594", Offset = "0x1888594", Length = "0x128")]
	[Token(Token = "0x6000120")]
	private static AppleInAppPurchaseReceipt FindMostRecentReceipt(List<AppleInAppPurchaseReceipt> receipts) { }

	[Address(RVA = "0x1888184", Offset = "0x1888184", Length = "0x70")]
	[Token(Token = "0x600011E")]
	private SubscriptionInfo GetAppleAppStoreSubInfo() { }

	[Address(RVA = "0x18881F8", Offset = "0x18881F8", Length = "0x394")]
	[Token(Token = "0x600011F")]
	private SubscriptionInfo GetAppleAppStoreSubInfoFromReceipt(string payload, string productId) { }

	[Address(RVA = "0x1887B34", Offset = "0x1887B34", Length = "0x650")]
	[Token(Token = "0x6000121")]
	private static SubscriptionInfo GetGooglePlayStoreSubInfo(string payload) { }

	[Address(RVA = "0x18857E0", Offset = "0x18857E0", Length = "0x2A4")]
	[Token(Token = "0x600011D")]
	public SubscriptionInfo GetSubscriptionInfo() { }

}

