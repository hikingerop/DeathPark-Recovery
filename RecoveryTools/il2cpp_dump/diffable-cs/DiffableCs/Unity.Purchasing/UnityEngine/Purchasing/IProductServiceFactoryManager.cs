namespace UnityEngine.Purchasing;

[Token(Token = "0x2000012")]
internal interface IProductServiceFactoryManager
{

	[Token(Token = "0x600002D")]
	public IProductServiceFactory GetServiceFactory() { }

}

