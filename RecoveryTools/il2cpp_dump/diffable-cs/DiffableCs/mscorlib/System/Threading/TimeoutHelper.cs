namespace System.Threading;

[Token(Token = "0x20001DB")]
internal static class TimeoutHelper
{

	[Address(RVA = "0x12F8CBC", Offset = "0x12F8CBC", Length = "0x8")]
	[Token(Token = "0x6001126")]
	public static uint GetTime() { }

	[Address(RVA = "0x12F8DBC", Offset = "0x12F8DBC", Length = "0x38")]
	[Token(Token = "0x6001127")]
	public static int UpdateTimeOut(uint startTime, int originalWaitMillisecondsTimeout) { }

}

