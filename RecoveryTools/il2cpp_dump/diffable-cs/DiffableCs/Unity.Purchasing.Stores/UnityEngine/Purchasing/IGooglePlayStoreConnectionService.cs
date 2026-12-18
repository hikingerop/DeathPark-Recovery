namespace UnityEngine.Purchasing;

[Token(Token = "0x2000052")]
internal interface IGooglePlayStoreConnectionService
{

	[Token(Token = "0x600012B")]
	public void Connect() { }

	[Token(Token = "0x600012C")]
	public void SetConnectionCallback(IStoreConnectCallback storeConnectCallback) { }

}

