namespace UnityEngine.Purchasing;

[Token(Token = "0x2000046")]
internal class GooglePlayStoreChangeSubscriptionService : IGooglePlayStoreChangeSubscriptionService
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000EA")]
	private readonly IGooglePlayStoreService m_GooglePlayStoreService; //Field offset: 0x10

	[Address(RVA = "0x18B56E4", Offset = "0x18B56E4", Length = "0x28")]
	[Preserve]
	[Token(Token = "0x6000100")]
	internal GooglePlayStoreChangeSubscriptionService(IGooglePlayStoreService googlePlayStoreService) { }

}

