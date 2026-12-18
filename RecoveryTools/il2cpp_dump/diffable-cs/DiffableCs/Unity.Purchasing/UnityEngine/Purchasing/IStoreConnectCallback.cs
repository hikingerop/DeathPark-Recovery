namespace UnityEngine.Purchasing;

[NullableContext(1)]
[Token(Token = "0x200009A")]
public interface IStoreConnectCallback
{

	[Token(Token = "0x60001D9")]
	public void OnStoreConnectionFailed(StoreConnectionFailureDescription failureDescription) { }

	[Token(Token = "0x60001D8")]
	public void OnStoreConnectionSucceeded() { }

}

