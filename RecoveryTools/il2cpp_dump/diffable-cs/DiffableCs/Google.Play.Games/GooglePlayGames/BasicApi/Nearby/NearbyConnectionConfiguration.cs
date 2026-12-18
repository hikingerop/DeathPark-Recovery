namespace GooglePlayGames.BasicApi.Nearby;

[Token(Token = "0x200009C")]
public struct NearbyConnectionConfiguration
{
	[Token(Token = "0x40001C7")]
	public const int MaxUnreliableMessagePayloadLength = 1168; //Field offset: 0x0
	[Token(Token = "0x40001C8")]
	public const int MaxReliableMessagePayloadLength = 4096; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001C9")]
	private readonly Action<InitializationStatus> mInitializationCallback; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40001CA")]
	private readonly long mLocalClientId; //Field offset: 0x8

	[Token(Token = "0x17000081")]
	public Action<InitializationStatus> InitializationCallback
	{
		[Address(RVA = "0x10F3A7C", Offset = "0x10F3A7C", Length = "0x8")]
		[Token(Token = "0x6000312")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000080")]
	public long LocalClientId
	{
		[Address(RVA = "0x10F3A74", Offset = "0x10F3A74", Length = "0x8")]
		[Token(Token = "0x6000311")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x10F3A04", Offset = "0x10F3A04", Length = "0x70")]
	[Token(Token = "0x6000310")]
	public NearbyConnectionConfiguration(Action<InitializationStatus> callback, long localClientId) { }

	[Address(RVA = "0x10F3A7C", Offset = "0x10F3A7C", Length = "0x8")]
	[Token(Token = "0x6000312")]
	public Action<InitializationStatus> get_InitializationCallback() { }

	[Address(RVA = "0x10F3A74", Offset = "0x10F3A74", Length = "0x8")]
	[Token(Token = "0x6000311")]
	public long get_LocalClientId() { }

}

