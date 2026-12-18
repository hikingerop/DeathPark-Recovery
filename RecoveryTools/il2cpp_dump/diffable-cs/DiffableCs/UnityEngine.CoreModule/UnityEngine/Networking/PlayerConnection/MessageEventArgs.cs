namespace UnityEngine.Networking.PlayerConnection;

[Token(Token = "0x2000296")]
public class MessageEventArgs
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006EC")]
	public int playerId; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006ED")]
	public Byte[] data; //Field offset: 0x18

	[Address(RVA = "0x1A471B8", Offset = "0x1A471B8", Length = "0x8")]
	[Token(Token = "0x6000D9D")]
	public MessageEventArgs() { }

}

