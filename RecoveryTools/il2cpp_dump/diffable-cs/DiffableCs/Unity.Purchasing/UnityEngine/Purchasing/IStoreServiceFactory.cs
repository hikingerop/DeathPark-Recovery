namespace UnityEngine.Purchasing;

[NullableContext(1)]
[Token(Token = "0x200009F")]
internal interface IStoreServiceFactory
{

	[Token(Token = "0x60001E3")]
	public IStoreService Create(IStoreWrapper store, IRetryPolicy retryPolicy) { }

}

