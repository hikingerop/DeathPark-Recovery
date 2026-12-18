namespace UnityEngine.Purchasing;

[Token(Token = "0x20000A0")]
internal interface IStoreServiceFactoryManager
{

	[Token(Token = "0x60001E4")]
	public IStoreServiceFactory GetServiceFactory() { }

}

