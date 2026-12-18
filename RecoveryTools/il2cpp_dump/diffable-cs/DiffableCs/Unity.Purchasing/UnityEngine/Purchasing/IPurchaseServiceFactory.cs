namespace UnityEngine.Purchasing;

[Token(Token = "0x2000040")]
internal interface IPurchaseServiceFactory
{

	[Token(Token = "0x60000B3")]
	public IPurchaseService Create(IStoreWrapper store) { }

}

