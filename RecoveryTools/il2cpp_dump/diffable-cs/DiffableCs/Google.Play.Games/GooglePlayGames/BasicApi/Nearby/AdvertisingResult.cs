namespace GooglePlayGames.BasicApi.Nearby;

[Token(Token = "0x2000092")]
public struct AdvertisingResult
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001B0")]
	private readonly ResponseStatus mStatus; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40001B1")]
	private readonly string mLocalEndpointName; //Field offset: 0x8

	[Token(Token = "0x17000076")]
	public string LocalEndpointName
	{
		[Address(RVA = "0x10F2E64", Offset = "0x10F2E64", Length = "0x8")]
		[Token(Token = "0x60002D7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000075")]
	public ResponseStatus Status
	{
		[Address(RVA = "0x10F2E5C", Offset = "0x10F2E5C", Length = "0x8")]
		[Token(Token = "0x60002D6")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000074")]
	public bool Succeeded
	{
		[Address(RVA = "0x10F2E4C", Offset = "0x10F2E4C", Length = "0x10")]
		[Token(Token = "0x60002D5")]
		 get { } //Length: 16
	}

	[Address(RVA = "0x10F2DD8", Offset = "0x10F2DD8", Length = "0x74")]
	[Token(Token = "0x60002D4")]
	public AdvertisingResult(ResponseStatus status, string localEndpointName) { }

	[Address(RVA = "0x10F2E64", Offset = "0x10F2E64", Length = "0x8")]
	[Token(Token = "0x60002D7")]
	public string get_LocalEndpointName() { }

	[Address(RVA = "0x10F2E5C", Offset = "0x10F2E5C", Length = "0x8")]
	[Token(Token = "0x60002D6")]
	public ResponseStatus get_Status() { }

	[Address(RVA = "0x10F2E4C", Offset = "0x10F2E4C", Length = "0x10")]
	[Token(Token = "0x60002D5")]
	public bool get_Succeeded() { }

}

