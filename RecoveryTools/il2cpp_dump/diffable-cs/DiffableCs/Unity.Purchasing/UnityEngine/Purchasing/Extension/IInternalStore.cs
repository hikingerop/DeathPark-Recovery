namespace UnityEngine.Purchasing.Extension;

[Token(Token = "0x2000122")]
internal interface IInternalStore : IStore
{

	[Token(Token = "0x600036A")]
	public void SetStoreConnectionState(ConnectionState connectionState) { }

}

