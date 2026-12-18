namespace GooglePlayGames.OurUtils;

[Token(Token = "0x2000070")]
public static class PlatformUtils
{

	[Token(Token = "0x17000041")]
	public static bool Supported
	{
		[Address(RVA = "0x10F06A4", Offset = "0x10F06A4", Length = "0x8")]
		[Token(Token = "0x6000210")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x10F06A4", Offset = "0x10F06A4", Length = "0x8")]
	[Token(Token = "0x6000210")]
	public static bool get_Supported() { }

}

