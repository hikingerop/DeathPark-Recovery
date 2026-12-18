namespace UnityEngine;

[Token(Token = "0x2000134")]
internal interface IPlayerEditorConnectionNative
{

	[Token(Token = "0x6000918")]
	public void DisconnectAll() { }

	[Token(Token = "0x6000917")]
	public void Initialize() { }

	[Token(Token = "0x600091E")]
	public bool IsConnected() { }

	[Token(Token = "0x600091B")]
	public void Poll() { }

	[Token(Token = "0x600091C")]
	public void RegisterInternal(Guid messageId) { }

	[Token(Token = "0x6000919")]
	public void SendMessage(Guid messageId, Byte[] data, int playerId) { }

	[Token(Token = "0x600091A")]
	public bool TrySendMessage(Guid messageId, Byte[] data, int playerId) { }

	[Token(Token = "0x600091D")]
	public void UnregisterInternal(Guid messageId) { }

}

