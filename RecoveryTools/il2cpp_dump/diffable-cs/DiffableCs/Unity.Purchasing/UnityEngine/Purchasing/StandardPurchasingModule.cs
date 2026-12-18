namespace UnityEngine.Purchasing;

[Obsolete("This API is deprecated. Please upgrade to the new APIs introduced in IAP v5. For more information, visit the IAP manual: https://docs.unity.com/ugs/en-us/manual/iap/manual/upgrade-to-iap-v5", False)]
[Token(Token = "0x20000CB")]
public class StandardPurchasingModule
{
	[Token(Token = "0x40001A3")]
	private static StandardPurchasingModule instance; //Field offset: 0x0

	[Address(RVA = "0x18957F8", Offset = "0x18957F8", Length = "0x48")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	[Token(Token = "0x6000281")]
	private static void ResetStaticsOnLoad() { }

}

