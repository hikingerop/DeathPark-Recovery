namespace GooglePlayGames.BasicApi.Nearby;

[Token(Token = "0x2000099")]
public interface IMessageListener
{

	[Token(Token = "0x600030C")]
	public void OnMessageReceived(string remoteEndpointId, Byte[] data, bool isReliableMessage) { }

	[Token(Token = "0x600030D")]
	public void OnRemoteEndpointDisconnected(string remoteEndpointId) { }

}

