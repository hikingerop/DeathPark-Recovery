namespace UnityEngine.Purchasing;

[Obsolete("This API is deprecated. Please upgrade to the new APIs introduced in IAP v5. For more information, visit the IAP manual: https://docs.unity.com/ugs/en-us/manual/iap/manual/upgrade-to-iap-v5", False)]
[Token(Token = "0x20000CC")]
public class UnityPurchasing
{
	[Token(Token = "0x40001A4")]
	internal static ConfigurationBuilder m_ConfigurationBuilder; //Field offset: 0x0
	[Token(Token = "0x40001A5")]
	internal static IStoreListener m_StoreListener; //Field offset: 0x8
	[Token(Token = "0x40001A6")]
	internal static bool shouldFetchProductsAtInit; //Field offset: 0x10
	[Token(Token = "0x40001A7")]
	private static bool isInitialized; //Field offset: 0x11
	[Token(Token = "0x40001A8")]
	internal static PurchasingManager m_PurchasingManager; //Field offset: 0x18

	[Address(RVA = "0x18958B0", Offset = "0x18958B0", Length = "0x4C")]
	[Token(Token = "0x6000283")]
	private static UnityPurchasing() { }

	[Address(RVA = "0x1895840", Offset = "0x1895840", Length = "0x70")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	[Token(Token = "0x6000282")]
	private static void ResetStaticsOnLoad() { }

}

