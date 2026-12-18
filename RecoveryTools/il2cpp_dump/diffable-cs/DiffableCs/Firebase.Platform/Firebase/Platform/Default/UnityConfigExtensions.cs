namespace Firebase.Platform.Default;

[Token(Token = "0x2000025")]
internal class UnityConfigExtensions : AppConfigExtensions
{
	[Token(Token = "0x4000044")]
	private static UnityConfigExtensions _instance; //Field offset: 0x0

	[Token(Token = "0x17000020")]
	public static IAppConfigExtensions DefaultInstance
	{
		[Address(RVA = "0xEE2C54", Offset = "0xEE2C54", Length = "0x58")]
		[Token(Token = "0x6000081")]
		 get { } //Length: 88
	}

	[Address(RVA = "0xEE6598", Offset = "0xEE6598", Length = "0x58")]
	[Token(Token = "0x6000083")]
	private static UnityConfigExtensions() { }

	[Address(RVA = "0xEE6540", Offset = "0xEE6540", Length = "0x58")]
	[Token(Token = "0x6000082")]
	public UnityConfigExtensions() { }

	[Address(RVA = "0xEE2C54", Offset = "0xEE2C54", Length = "0x58")]
	[Token(Token = "0x6000081")]
	public static IAppConfigExtensions get_DefaultInstance() { }

}

