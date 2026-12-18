namespace UnityEngine.Purchasing;

[Token(Token = "0x20000A4")]
public enum ConnectionState
{
	Disconnected = 0,
	Connecting = 1,
	Connected = 2,
	Disconnecting = 3,
	Unavailable = 4,
}

