namespace UnityEngine.Purchasing;

[Token(Token = "0x200009B")]
internal interface IStoreConnectionStateService
{

	[Token(Token = "0x60001DA")]
	public ConnectionState GetConnectionState() { }

	[Token(Token = "0x60001DB")]
	public void SetConnectionState(ConnectionState connectionState) { }

}

