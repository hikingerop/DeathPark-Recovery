//Type is in global namespace

[Token(Token = "0x2000151")]
public static class JsonHelper
{

	[Token(Token = "0x1700011F")]
	public static string DeviceId
	{
		[Address(RVA = "0xE456E8", Offset = "0xE456E8", Length = "0x8")]
		[Token(Token = "0x6000665")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000120")]
	public static int PlatformTypeId
	{
		[Address(RVA = "0xE456F0", Offset = "0xE456F0", Length = "0x8")]
		[Token(Token = "0x6000666")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE456E8", Offset = "0xE456E8", Length = "0x8")]
	[Token(Token = "0x6000665")]
	public static string get_DeviceId() { }

	[Address(RVA = "0xE456F0", Offset = "0xE456F0", Length = "0x8")]
	[Token(Token = "0x6000666")]
	public static int get_PlatformTypeId() { }

	[Address(RVA = "0xE456F8", Offset = "0xE456F8", Length = "0x864")]
	[Token(Token = "0x6000667")]
	public static string GetPlayerInfo() { }

	[Address(RVA = "0xE45FE4", Offset = "0xE45FE4", Length = "0x78")]
	[Token(Token = "0x6000669")]
	public static string GetPlayerProduct(int productId) { }

	[Address(RVA = "0xE45F5C", Offset = "0xE45F5C", Length = "0x88")]
	[Token(Token = "0x6000668")]
	public static string GetPlayerReview(int rating, string review) { }

	[Address(RVA = "0xF2BE54", Offset = "0xF2BE54", Length = "0xA8")]
	[Token(Token = "0x600066A")]
	public static T GetResponse(string messageJson) { }

}

