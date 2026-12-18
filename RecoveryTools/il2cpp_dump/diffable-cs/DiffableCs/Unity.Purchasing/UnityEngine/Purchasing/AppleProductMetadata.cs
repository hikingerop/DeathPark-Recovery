namespace UnityEngine.Purchasing;

[Token(Token = "0x20000DF")]
public class AppleProductMetadata : ProductMetadata
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40001E9")]
	private readonly bool <isFamilyShareable>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40001EA")]
	private readonly IAppleSubscriptionInfo <subscriptionInfo>k__BackingField; //Field offset: 0x48

	[Address(RVA = "0x1897708", Offset = "0x1897708", Length = "0x2C")]
	[Token(Token = "0x60002DE")]
	internal AppleProductMetadata(ProductMetadata baseProductMetadata, bool isFamilyShareable, IAppleSubscriptionInfo subscriptionInfo = null) { }

	[Address(RVA = "0x1897734", Offset = "0x1897734", Length = "0x6C")]
	[Token(Token = "0x60002DF")]
	internal AppleProductMetadata(string priceString, string title, string description, string currencyCode, decimal localizedPrice, bool isFamilyShareable, IAppleSubscriptionInfo subscriptionInfo = null) { }

}

