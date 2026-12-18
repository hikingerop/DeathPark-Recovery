namespace Firebase.Unity;

[Token(Token = "0x2000007")]
internal class UnityLoggingService : ILoggingService
{
	[Token(Token = "0x400000B")]
	private static UnityLoggingService _instance; //Field offset: 0x0

	[Token(Token = "0x17000004")]
	public static UnityLoggingService Instance
	{
		[Address(RVA = "0xEE2A78", Offset = "0xEE2A78", Length = "0x58")]
		[Token(Token = "0x6000015")]
		 get { } //Length: 88
	}

	[Address(RVA = "0xEE2AD8", Offset = "0xEE2AD8", Length = "0x5C")]
	[Token(Token = "0x6000017")]
	private static UnityLoggingService() { }

	[Address(RVA = "0xEE2AD0", Offset = "0xEE2AD0", Length = "0x8")]
	[Token(Token = "0x6000016")]
	public UnityLoggingService() { }

	[Address(RVA = "0xEE2A78", Offset = "0xEE2A78", Length = "0x58")]
	[Token(Token = "0x6000015")]
	public static UnityLoggingService get_Instance() { }

}

