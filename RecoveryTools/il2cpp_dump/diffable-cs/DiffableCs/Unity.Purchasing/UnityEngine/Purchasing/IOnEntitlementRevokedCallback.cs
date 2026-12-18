namespace UnityEngine.Purchasing;

[Token(Token = "0x2000038")]
public interface IOnEntitlementRevokedCallback
{

	[Token(Token = "0x6000096")]
	public void onEntitlementRevoked(string productId) { }

}

