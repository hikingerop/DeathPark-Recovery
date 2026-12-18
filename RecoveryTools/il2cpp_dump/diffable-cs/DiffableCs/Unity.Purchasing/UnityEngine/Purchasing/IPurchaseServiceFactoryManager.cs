namespace UnityEngine.Purchasing;

[Token(Token = "0x2000041")]
internal interface IPurchaseServiceFactoryManager
{

	[Token(Token = "0x60000B4")]
	public IPurchaseServiceFactory GetServiceFactory() { }

}

