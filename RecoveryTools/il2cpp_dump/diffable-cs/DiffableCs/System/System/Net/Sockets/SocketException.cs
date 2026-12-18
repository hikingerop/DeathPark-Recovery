namespace System.Net.Sockets;

[Token(Token = "0x20002A5")]
public class SocketException : Win32Exception
{
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000B77")]
	private EndPoint m_EndPoint; //Field offset: 0x90

	[Token(Token = "0x170003E4")]
	public virtual string Message
	{
		[Address(RVA = "0x16D329C", Offset = "0x16D329C", Length = "0x90")]
		[Token(Token = "0x60011DD")]
		 get { } //Length: 144
	}

	[Token(Token = "0x170003E5")]
	public SocketError SocketErrorCode
	{
		[Address(RVA = "0x16D1138", Offset = "0x16D1138", Length = "0x8")]
		[Token(Token = "0x60011DE")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x16C7718", Offset = "0x16C7718", Length = "0x20")]
	[Token(Token = "0x60011D8")]
	public SocketException() { }

	[Address(RVA = "0x16D328C", Offset = "0x16D328C", Length = "0x8")]
	[Token(Token = "0x60011D9")]
	internal SocketException(int error, string message) { }

	[Address(RVA = "0x16C3720", Offset = "0x16C3720", Length = "0x8")]
	[Token(Token = "0x60011DA")]
	public SocketException(int errorCode) { }

	[Address(RVA = "0x16C835C", Offset = "0x16C835C", Length = "0x8")]
	[Token(Token = "0x60011DB")]
	internal SocketException(SocketError socketError) { }

	[Address(RVA = "0x16D3294", Offset = "0x16D3294", Length = "0x8")]
	[Token(Token = "0x60011DC")]
	protected SocketException(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[Address(RVA = "0x16D329C", Offset = "0x16D329C", Length = "0x90")]
	[Token(Token = "0x60011DD")]
	public virtual string get_Message() { }

	[Address(RVA = "0x16D1138", Offset = "0x16D1138", Length = "0x8")]
	[Token(Token = "0x60011DE")]
	public SocketError get_SocketErrorCode() { }

	[Address(RVA = "0x16D3288", Offset = "0x16D3288", Length = "0x4")]
	[Token(Token = "0x60011D7")]
	private static int WSAGetLastError_icall() { }

}

