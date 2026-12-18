namespace UnityEngine.Purchasing.Security;

[Token(Token = "0x2000287")]
public class GooglePlayTangle
{
	[Token(Token = "0x4000A8E")]
	private static Byte[] data; //Field offset: 0x0
	[Token(Token = "0x4000A8F")]
	private static Int32[] order; //Field offset: 0x8
	[Token(Token = "0x4000A90")]
	private static int key; //Field offset: 0x10
	[Token(Token = "0x4000A91")]
	public static readonly bool IsPopulated; //Field offset: 0x14

	[Address(RVA = "0xE945D8", Offset = "0xE945D8", Length = "0xF4")]
	[Token(Token = "0x6000DF8")]
	private static GooglePlayTangle() { }

	[Address(RVA = "0xE945D0", Offset = "0xE945D0", Length = "0x8")]
	[Token(Token = "0x6000DF7")]
	public GooglePlayTangle() { }

	[Address(RVA = "0xE94544", Offset = "0xE94544", Length = "0x8C")]
	[Token(Token = "0x6000DF6")]
	public static Byte[] Data() { }

}

