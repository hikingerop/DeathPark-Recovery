namespace UnityEngine.Purchasing.Interfaces;

[Token(Token = "0x2000090")]
internal interface IGooglePurchaseStateEnumProvider
{

	[Token(Token = "0x600027F")]
	public int Pending() { }

	[Token(Token = "0x600027E")]
	public int Purchased() { }

}

