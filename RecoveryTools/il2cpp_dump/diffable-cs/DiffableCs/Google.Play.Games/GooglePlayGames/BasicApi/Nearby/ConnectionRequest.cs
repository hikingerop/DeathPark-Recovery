namespace GooglePlayGames.BasicApi.Nearby;

[Token(Token = "0x2000093")]
public struct ConnectionRequest
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001B2")]
	private readonly EndpointDetails mRemoteEndpoint; //Field offset: 0x0
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001B3")]
	private readonly Byte[] mPayload; //Field offset: 0x18

	[Token(Token = "0x17000078")]
	public Byte[] Payload
	{
		[Address(RVA = "0x10F3014", Offset = "0x10F3014", Length = "0x8")]
		[Token(Token = "0x60002DA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000077")]
	public EndpointDetails RemoteEndpoint
	{
		[Address(RVA = "0x10F3000", Offset = "0x10F3000", Length = "0x14")]
		[Token(Token = "0x60002D9")]
		 get { } //Length: 20
	}

	[Address(RVA = "0x10F2E6C", Offset = "0x10F2E6C", Length = "0xF0")]
	[Token(Token = "0x60002D8")]
	public ConnectionRequest(string remoteEndpointId, string remoteEndpointName, string serviceId, Byte[] payload) { }

	[Address(RVA = "0x10F3014", Offset = "0x10F3014", Length = "0x8")]
	[Token(Token = "0x60002DA")]
	public Byte[] get_Payload() { }

	[Address(RVA = "0x10F3000", Offset = "0x10F3000", Length = "0x14")]
	[Token(Token = "0x60002D9")]
	public EndpointDetails get_RemoteEndpoint() { }

}

