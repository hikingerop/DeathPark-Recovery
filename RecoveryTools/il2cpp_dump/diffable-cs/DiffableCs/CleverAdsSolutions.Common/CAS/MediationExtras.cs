namespace CAS;

[Token(Token = "0x2000024")]
public class MediationExtras
{
	[Token(Token = "0x4000080")]
	public static string tenjinSDKKey; //Field offset: 0x0
	[Token(Token = "0x4000081")]
	[WikiPage("https://docs.page/cleveradssolutions/docs/Unity/Additional-Meta-AudienceNetwork-steps")]
	public static string facebookAdvertiserTracking; //Field offset: 0x8
	[Token(Token = "0x4000082")]
	[WikiPage("https://docs.page/cleveradssolutions/docs/Unity/Additional-Meta-AudienceNetwork-steps")]
	public static string facebookDataProcessing; //Field offset: 0x10

	[Address(RVA = "0xEBF7C8", Offset = "0xEBF7C8", Length = "0xA4")]
	[Token(Token = "0x6000080")]
	private static MediationExtras() { }

}

