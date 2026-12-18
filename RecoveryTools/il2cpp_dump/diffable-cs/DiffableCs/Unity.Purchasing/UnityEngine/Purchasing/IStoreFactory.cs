namespace UnityEngine.Purchasing;

[NullableContext(1)]
[Token(Token = "0x200009C")]
internal interface IStoreFactory
{

	[Token(Token = "0x60001DC")]
	public IStoreWrapper CreateStore(string storeName) { }

}

