namespace System.Threading;

[Token(Token = "0x20001DA")]
internal static class PlatformHelper
{
	[Token(Token = "0x40008FF")]
	private static int s_processorCount; //Field offset: 0x0
	[Token(Token = "0x4000900")]
	private static int s_lastProcessorCountRefreshTicks; //Field offset: 0x4
	[Token(Token = "0x4000901")]
	internal static readonly bool IsSingleProcessor; //Field offset: 0x8

	[Token(Token = "0x1700018F")]
	internal static int ProcessorCount
	{
		[Address(RVA = "0x12F9430", Offset = "0x12F9430", Length = "0xEC")]
		[Token(Token = "0x6001124")]
		internal get { } //Length: 236
	}

	[Address(RVA = "0x12F951C", Offset = "0x12F951C", Length = "0x54")]
	[Token(Token = "0x6001125")]
	private static PlatformHelper() { }

	[Address(RVA = "0x12F9430", Offset = "0x12F9430", Length = "0xEC")]
	[Token(Token = "0x6001124")]
	internal static int get_ProcessorCount() { }

}

