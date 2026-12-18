namespace UnityEngine.Purchasing.Interfaces;

[Token(Token = "0x200011D")]
internal interface IBillingClientStateListener
{

	[Token(Token = "0x6000354")]
	public void RegisterOnConnected(Action onConnected) { }

	[Token(Token = "0x6000355")]
	public void RegisterOnDisconnected(Action<GoogleBillingResponseCode> onDisconnected) { }

}

