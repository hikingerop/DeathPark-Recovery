namespace Firebase;

[Token(Token = "0x2000002")]
internal class ExceptionAggregator
{
	[ThreadStatic]
	[Token(Token = "0x4000001")]
	private static List<Exception> threadLocalExceptions; //Field offset: 0x80000000

	[Token(Token = "0x17000001")]
	private static List<Exception> Exceptions
	{
		[Address(RVA = "0xEE1FAC", Offset = "0xEE1FAC", Length = "0xA8")]
		[Token(Token = "0x6000001")]
		private get { } //Length: 168
	}

	[Address(RVA = "0xEE1FAC", Offset = "0xEE1FAC", Length = "0xA8")]
	[Token(Token = "0x6000001")]
	private static List<Exception> get_Exceptions() { }

	[Address(RVA = "0xEE2054", Offset = "0xEE2054", Length = "0x150")]
	[Token(Token = "0x6000002")]
	public static Exception GetAndClearPendingExceptions() { }

	[Address(RVA = "0xEE21D8", Offset = "0xEE21D8", Length = "0x3D0")]
	[Token(Token = "0x6000004")]
	public static Exception LogException(Exception exception) { }

	[Address(RVA = "0xEE21A4", Offset = "0xEE21A4", Length = "0x34")]
	[Token(Token = "0x6000003")]
	public static void ThrowAndClearPendingExceptions() { }

	[Address(RVA = "0xEE2770", Offset = "0xEE2770", Length = "0xD4")]
	[Token(Token = "0x6000005")]
	public static void Wrap(Action action) { }

}

