namespace UnityEngine.Purchasing;

[Obsolete("This API is deprecated. Please upgrade to the new APIs introduced in IAP v5. For more information, visit the IAP manual: https://docs.unity.com/ugs/en-us/manual/iap/manual/upgrade-to-iap-v5", False)]
[Token(Token = "0x20000C7")]
public class ConfigurationBuilder
{
	[Token(Token = "0x40001A1")]
	private static ConfigurationBuilder instance; //Field offset: 0x0

	[Address(RVA = "0x1895524", Offset = "0x1895524", Length = "0x48")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	[Token(Token = "0x600027C")]
	private static void ResetStaticsOnLoad() { }

}

