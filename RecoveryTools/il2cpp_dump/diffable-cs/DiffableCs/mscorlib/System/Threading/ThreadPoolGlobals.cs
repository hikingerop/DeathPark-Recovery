namespace System.Threading;

[Token(Token = "0x200020B")]
internal static class ThreadPoolGlobals
{
	[Token(Token = "0x4000988")]
	public static int processorCount; //Field offset: 0x0
	[Token(Token = "0x4000989")]
	public static bool vmTpInitialized; //Field offset: 0x4
	[Token(Token = "0x400098A")]
	public static bool enableWorkerTracking; //Field offset: 0x5
	[Token(Token = "0x400098B")]
	public static readonly ThreadPoolWorkQueue workQueue; //Field offset: 0x8

	[Address(RVA = "0x1301924", Offset = "0x1301924", Length = "0x84")]
	[Token(Token = "0x6001251")]
	private static ThreadPoolGlobals() { }

}

