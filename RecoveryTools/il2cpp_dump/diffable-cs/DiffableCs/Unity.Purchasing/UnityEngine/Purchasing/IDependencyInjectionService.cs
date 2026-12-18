namespace UnityEngine.Purchasing;

[NullableContext(1)]
[Token(Token = "0x20000B8")]
internal interface IDependencyInjectionService
{

	[Token(Token = "0x600025F")]
	public void AddInstance(object instance) { }

	[Token(Token = "0x6000260")]
	public void AddService() { }

	[Token(Token = "0x6000261")]
	public T GetInstance() { }

}

