namespace UnityEngine.Purchasing;

[Token(Token = "0x2000011")]
internal interface IProductServiceFactory
{

	[Token(Token = "0x600002C")]
	public IProductService Create(IStoreWrapper store) { }

}

