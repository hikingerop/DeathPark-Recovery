namespace UnityEngine.Purchasing;

[Obsolete("This API is deprecated. Please upgrade to the new APIs introduced in IAP v5. For more information, visit the IAP manual: https://docs.unity.com/ugs/en-us/manual/iap/manual/upgrade-to-iap-v5", False)]
[Token(Token = "0x2000079")]
public class SubscriptionManager : SubscriptionInfoHelper
{

	[Address(RVA = "0x18C9630", Offset = "0x18C9630", Length = "0x8")]
	[Obsolete("This API is deprecated. Please upgrade to the new APIs introduced in IAP v5. For more information, visit the IAP manual: https://docs.unity.com/ugs/en-us/manual/iap/manual/upgrade-to-iap-v5", False)]
	[Token(Token = "0x6000219")]
	public SubscriptionManager(Product product, string intro_json) { }

	[Address(RVA = "0x18C9638", Offset = "0x18C9638", Length = "0x8")]
	[Token(Token = "0x600021A")]
	public SubscriptionInfo getSubscriptionInfo() { }

}

