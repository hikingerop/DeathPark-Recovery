namespace GooglePlayGames.BasicApi.Nearby;

[Token(Token = "0x2000094")]
public struct ConnectionResponse
{
	[Token(Token = "0x2000095")]
	internal enum Status
	{
		Accepted = 0,
		Rejected = 1,
		ErrorInternal = 2,
		ErrorNetworkNotConnected = 3,
		ErrorEndpointNotConnected = 4,
		ErrorAlreadyConnected = 5,
	}

	[Token(Token = "0x40001B4")]
	private static readonly Byte[] EmptyPayload; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001B5")]
	private readonly long mLocalClientId; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40001B6")]
	private readonly string mRemoteEndpointId; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001B7")]
	private readonly Status mResponseStatus; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001B8")]
	private readonly Byte[] mPayload; //Field offset: 0x18

	[Token(Token = "0x17000079")]
	public long LocalClientId
	{
		[Address(RVA = "0x10F30D0", Offset = "0x10F30D0", Length = "0x8")]
		[Token(Token = "0x60002DC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700007C")]
	public Byte[] Payload
	{
		[Address(RVA = "0x10F30E8", Offset = "0x10F30E8", Length = "0x8")]
		[Token(Token = "0x60002DF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700007A")]
	public string RemoteEndpointId
	{
		[Address(RVA = "0x10F30D8", Offset = "0x10F30D8", Length = "0x8")]
		[Token(Token = "0x60002DD")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700007B")]
	public Status ResponseStatus
	{
		[Address(RVA = "0x10F30E0", Offset = "0x10F30E0", Length = "0x8")]
		[Token(Token = "0x60002DE")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x10F33A4", Offset = "0x10F33A4", Length = "0x68")]
	[Token(Token = "0x60002E6")]
	private static ConnectionResponse() { }

	[Address(RVA = "0x10F301C", Offset = "0x10F301C", Length = "0xB4")]
	[Token(Token = "0x60002DB")]
	private ConnectionResponse(long localClientId, string remoteEndpointId, Status code, Byte[] payload) { }

	[Address(RVA = "0x10F3300", Offset = "0x10F3300", Length = "0x20")]
	[Token(Token = "0x60002E4")]
	public static ConnectionResponse Accepted(long localClientId, string remoteEndpointId, Byte[] payload) { }

	[Address(RVA = "0x10F3320", Offset = "0x10F3320", Length = "0x84")]
	[Token(Token = "0x60002E5")]
	public static ConnectionResponse AlreadyConnected(long localClientId, string remoteEndpointId) { }

	[Address(RVA = "0x10F327C", Offset = "0x10F327C", Length = "0x84")]
	[Token(Token = "0x60002E3")]
	public static ConnectionResponse EndpointNotConnected(long localClientId, string remoteEndpointId) { }

	[Address(RVA = "0x10F30D0", Offset = "0x10F30D0", Length = "0x8")]
	[Token(Token = "0x60002DC")]
	public long get_LocalClientId() { }

	[Address(RVA = "0x10F30E8", Offset = "0x10F30E8", Length = "0x8")]
	[Token(Token = "0x60002DF")]
	public Byte[] get_Payload() { }

	[Address(RVA = "0x10F30D8", Offset = "0x10F30D8", Length = "0x8")]
	[Token(Token = "0x60002DD")]
	public string get_RemoteEndpointId() { }

	[Address(RVA = "0x10F30E0", Offset = "0x10F30E0", Length = "0x8")]
	[Token(Token = "0x60002DE")]
	public Status get_ResponseStatus() { }

	[Address(RVA = "0x10F31F8", Offset = "0x10F31F8", Length = "0x84")]
	[Token(Token = "0x60002E2")]
	public static ConnectionResponse InternalError(long localClientId, string remoteEndpointId) { }

	[Address(RVA = "0x10F3174", Offset = "0x10F3174", Length = "0x84")]
	[Token(Token = "0x60002E1")]
	public static ConnectionResponse NetworkNotConnected(long localClientId, string remoteEndpointId) { }

	[Address(RVA = "0x10F30F0", Offset = "0x10F30F0", Length = "0x84")]
	[Token(Token = "0x60002E0")]
	public static ConnectionResponse Rejected(long localClientId, string remoteEndpointId) { }

}

