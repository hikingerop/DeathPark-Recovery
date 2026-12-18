namespace UnityEngine.Purchasing.Interfaces;

[Token(Token = "0x2000095")]
internal interface IGooglePlayStoreCheckEntitlementService
{

	[Token(Token = "0x6000286")]
	public void SetCheckEntitlementCallback(IStoreCheckEntitlementCallback entitlementCallback) { }

}

