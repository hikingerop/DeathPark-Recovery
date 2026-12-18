namespace Unity.IntegerTime;

[Extension]
[Token(Token = "0x200001B")]
public static class RationalTimeExtensions
{

	[Address(RVA = "0x19EDA94", Offset = "0x19EDA94", Length = "0x54")]
	[Extension]
	[FreeFunction("IntegerTime::RationalTime::ConvertRate", IsFreeFunction = True, ThrowsException = True)]
	[Token(Token = "0x600004B")]
	public static RationalTime Convert(RationalTime time, TicksPerSecond rate) { }

	[Address(RVA = "0x19EDFA0", Offset = "0x19EDFA0", Length = "0x54")]
	[Token(Token = "0x600004C")]
	private static void Convert_Injected(in RationalTime time, in TicksPerSecond rate, out RationalTime ret) { }

}

