namespace Firebase.Platform;

[Token(Token = "0x2000014")]
internal class DebugLogger : ILoggingService
{
	[Token(Token = "0x400001C")]
	private static DebugLogger _instance; //Field offset: 0x0

	[Token(Token = "0x17000008")]
	public static DebugLogger Instance
	{
		[Address(RVA = "0xEE39C0", Offset = "0xEE39C0", Length = "0x58")]
		[Token(Token = "0x600002E")]
		 get { } //Length: 88
	}

	[Address(RVA = "0xEE3A20", Offset = "0xEE3A20", Length = "0x5C")]
	[Token(Token = "0x6000030")]
	private static DebugLogger() { }

	[Address(RVA = "0xEE3A18", Offset = "0xEE3A18", Length = "0x8")]
	[Token(Token = "0x600002F")]
	public DebugLogger() { }

	[Address(RVA = "0xEE39C0", Offset = "0xEE39C0", Length = "0x58")]
	[Token(Token = "0x600002E")]
	public static DebugLogger get_Instance() { }

}

