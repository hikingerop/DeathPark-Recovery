namespace UnityEngine.Purchasing;

[Token(Token = "0x2000042")]
internal interface IPurchaseServiceFactoryManagerInjectionPoint
{

	[Token(Token = "0x60000B5")]
	public void SetServiceFactory(IPurchaseServiceFactory serviceFactory) { }

}

