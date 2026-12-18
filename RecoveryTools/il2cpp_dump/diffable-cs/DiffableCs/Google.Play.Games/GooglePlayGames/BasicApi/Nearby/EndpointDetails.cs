namespace GooglePlayGames.BasicApi.Nearby;

[Token(Token = "0x2000097")]
public struct EndpointDetails
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001C0")]
	private readonly string mEndpointId; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40001C1")]
	private readonly string mName; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001C2")]
	private readonly string mServiceId; //Field offset: 0x10

	[Token(Token = "0x1700007D")]
	public string EndpointId
	{
		[Address(RVA = "0x10F39EC", Offset = "0x10F39EC", Length = "0x8")]
		[Token(Token = "0x60002FA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700007E")]
	public string Name
	{
		[Address(RVA = "0x10F39F4", Offset = "0x10F39F4", Length = "0x8")]
		[Token(Token = "0x60002FB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700007F")]
	public string ServiceId
	{
		[Address(RVA = "0x10F39FC", Offset = "0x10F39FC", Length = "0x8")]
		[Token(Token = "0x60002FC")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x10F2F5C", Offset = "0x10F2F5C", Length = "0xA4")]
	[Token(Token = "0x60002F9")]
	public EndpointDetails(string endpointId, string name, string serviceId) { }

	[Address(RVA = "0x10F39EC", Offset = "0x10F39EC", Length = "0x8")]
	[Token(Token = "0x60002FA")]
	public string get_EndpointId() { }

	[Address(RVA = "0x10F39F4", Offset = "0x10F39F4", Length = "0x8")]
	[Token(Token = "0x60002FB")]
	public string get_Name() { }

	[Address(RVA = "0x10F39FC", Offset = "0x10F39FC", Length = "0x8")]
	[Token(Token = "0x60002FC")]
	public string get_ServiceId() { }

}

