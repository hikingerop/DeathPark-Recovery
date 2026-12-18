namespace Firebase.Platform.Default;

[Token(Token = "0x2000023")]
internal class AppConfigExtensions : IAppConfigExtensions
{
	[Token(Token = "0x400003E")]
	private static readonly Uri DefaultUpdateUrl; //Field offset: 0x0
	[Token(Token = "0x400003F")]
	private static readonly string Default; //Field offset: 0x8
	[Token(Token = "0x4000040")]
	private static readonly object Sync; //Field offset: 0x10
	[Token(Token = "0x4000041")]
	private static AppConfigExtensions _instance; //Field offset: 0x18
	[Token(Token = "0x4000042")]
	private static readonly Dictionary<Int32, Dictionary`2<String, String>> SStringState; //Field offset: 0x20

	[Token(Token = "0x1700001F")]
	public static IAppConfigExtensions Instance
	{
		[Address(RVA = "0xEE3BEC", Offset = "0xEE3BEC", Length = "0x58")]
		[Token(Token = "0x600007C")]
		 get { } //Length: 88
	}

	[Address(RVA = "0xEE6380", Offset = "0xEE6380", Length = "0x15C")]
	[Token(Token = "0x600007E")]
	private static AppConfigExtensions() { }

	[Address(RVA = "0xEE6378", Offset = "0xEE6378", Length = "0x8")]
	[Token(Token = "0x600007D")]
	protected AppConfigExtensions() { }

	[Address(RVA = "0xEE3BEC", Offset = "0xEE3BEC", Length = "0x58")]
	[Token(Token = "0x600007C")]
	public static IAppConfigExtensions get_Instance() { }

}

