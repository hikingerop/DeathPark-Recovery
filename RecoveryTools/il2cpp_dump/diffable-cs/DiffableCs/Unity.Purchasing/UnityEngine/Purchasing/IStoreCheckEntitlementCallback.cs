namespace UnityEngine.Purchasing;

[Token(Token = "0x2000039")]
public interface IStoreCheckEntitlementCallback
{

	[Token(Token = "0x6000097")]
	public void OnCheckEntitlement(ProductDefinition productDefinition, EntitlementStatus status, string message = null) { }

}

