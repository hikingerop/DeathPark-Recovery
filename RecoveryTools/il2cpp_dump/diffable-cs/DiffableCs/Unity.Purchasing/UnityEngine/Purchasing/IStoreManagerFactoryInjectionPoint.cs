namespace UnityEngine.Purchasing;

[Token(Token = "0x200009D")]
internal interface IStoreManagerFactoryInjectionPoint
{

	[Token(Token = "0x60001DD")]
	public void SetStoreFactory(IStoreFactory storeFactory) { }

}

