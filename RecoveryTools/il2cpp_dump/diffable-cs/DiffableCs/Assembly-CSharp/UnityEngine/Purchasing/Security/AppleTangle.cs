namespace UnityEngine.Purchasing.Security;

[Token(Token = "0x2000286")]
public class AppleTangle
{
	[Token(Token = "0x4000A8A")]
	private static Byte[] data; //Field offset: 0x0
	[Token(Token = "0x4000A8B")]
	private static Int32[] order; //Field offset: 0x8
	[Token(Token = "0x4000A8C")]
	private static int key; //Field offset: 0x10
	[Token(Token = "0x4000A8D")]
	public static readonly bool IsPopulated; //Field offset: 0x14

	[Address(RVA = "0xE94450", Offset = "0xE94450", Length = "0xF4")]
	[Token(Token = "0x6000DF5")]
	private static AppleTangle() { }

	[Address(RVA = "0xE94448", Offset = "0xE94448", Length = "0x8")]
	[Token(Token = "0x6000DF4")]
	public AppleTangle() { }

	[Address(RVA = "0xE943BC", Offset = "0xE943BC", Length = "0x8C")]
	[Token(Token = "0x6000DF3")]
	public static Byte[] Data() { }

}

