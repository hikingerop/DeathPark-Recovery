namespace UnityEngine.Purchasing;

[Token(Token = "0x2000047")]
internal class GooglePlayStoreCheckEntitlementService : IGooglePlayStoreCheckEntitlementService
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000EB")]
	private readonly IGooglePlayStoreService m_GooglePlayStoreService; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000EC")]
	private IStoreCheckEntitlementCallback m_EntitlementCallback; //Field offset: 0x18

	[Address(RVA = "0x18B570C", Offset = "0x18B570C", Length = "0x28")]
	[Preserve]
	[Token(Token = "0x6000101")]
	internal GooglePlayStoreCheckEntitlementService(IGooglePlayStoreService googlePlayStoreService) { }

	[Address(RVA = "0x18B5734", Offset = "0x18B5734", Length = "0x8")]
	[Token(Token = "0x6000102")]
	public override void SetCheckEntitlementCallback(IStoreCheckEntitlementCallback entitlementCallback) { }

}

