namespace UnityEngine.Purchasing;

[Token(Token = "0x20000E1")]
internal class AppleSubscriptionInfo : IAppleSubscriptionInfo
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001EB")]
	private readonly IAppleOffer <IntroductoryOffer>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001EC")]
	private readonly ReadOnlyCollection<IAppleOffer> <PromotionalOffers>k__BackingField; //Field offset: 0x18

	[Address(RVA = "0x187E5B4", Offset = "0x187E5B4", Length = "0x2C")]
	[Token(Token = "0x60002E0")]
	internal AppleSubscriptionInfo(IAppleOffer introductoryOffer, ReadOnlyCollection<IAppleOffer> promotionalOffers) { }

}

