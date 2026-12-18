namespace Firebase.Platform.Default;

[Token(Token = "0x2000024")]
internal class SystemClock : IClockService
{
	[Token(Token = "0x4000043")]
	public static readonly IClockService Instance; //Field offset: 0x0

	[Address(RVA = "0xEE64E4", Offset = "0xEE64E4", Length = "0x5C")]
	[Token(Token = "0x6000080")]
	private static SystemClock() { }

	[Address(RVA = "0xEE64DC", Offset = "0xEE64DC", Length = "0x8")]
	[Token(Token = "0x600007F")]
	protected SystemClock() { }

}

