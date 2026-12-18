namespace Tayx.Graphy.Utils.NumString;

[Extension]
[Token(Token = "0x2000019")]
public static class G_FloatString
{
	[Token(Token = "0x40000A5")]
	private const string floatFormat = "0.0"; //Field offset: 0x0
	[Token(Token = "0x40000A6")]
	private static float decimalMultiplier; //Field offset: 0x0
	[Token(Token = "0x40000A7")]
	private static String[] negativeBuffer; //Field offset: 0x8
	[Token(Token = "0x40000A8")]
	private static String[] positiveBuffer; //Field offset: 0x10

	[Token(Token = "0x1700002B")]
	public static bool Inited
	{
		[Address(RVA = "0x1799AEC", Offset = "0x1799AEC", Length = "0x98")]
		[Token(Token = "0x6000088")]
		 get { } //Length: 152
	}

	[Token(Token = "0x1700002D")]
	public static float MaxValue
	{
		[Address(RVA = "0x1799C58", Offset = "0x1799C58", Length = "0x68")]
		[Token(Token = "0x600008A")]
		 get { } //Length: 104
	}

	[Token(Token = "0x1700002C")]
	public static float MinValue
	{
		[Address(RVA = "0x1799B84", Offset = "0x1799B84", Length = "0x70")]
		[Token(Token = "0x6000089")]
		 get { } //Length: 112
	}

	[Address(RVA = "0x179A28C", Offset = "0x179A28C", Length = "0x94")]
	[Token(Token = "0x6000093")]
	private static G_FloatString() { }

	[Address(RVA = "0x1799BF4", Offset = "0x1799BF4", Length = "0x64")]
	[Extension]
	[Token(Token = "0x6000092")]
	private static float FromIndex(int i) { }

	[Address(RVA = "0x1799AEC", Offset = "0x1799AEC", Length = "0x98")]
	[Token(Token = "0x6000088")]
	public static bool get_Inited() { }

	[Address(RVA = "0x1799C58", Offset = "0x1799C58", Length = "0x68")]
	[Token(Token = "0x600008A")]
	public static float get_MaxValue() { }

	[Address(RVA = "0x1799B84", Offset = "0x1799B84", Length = "0x70")]
	[Token(Token = "0x6000089")]
	public static float get_MinValue() { }

	[Address(RVA = "0x1799CC0", Offset = "0x1799CC0", Length = "0x24C")]
	[Token(Token = "0x600008B")]
	public static void Init(float minNegativeValue, float maxPositiveValue, int decimals = 1) { }

	[Address(RVA = "0x1799F0C", Offset = "0x1799F0C", Length = "0x1C")]
	[Token(Token = "0x6000090")]
	private static int Pow(int f, int p) { }

	[Address(RVA = "0x179A284", Offset = "0x179A284", Length = "0x8")]
	[Extension]
	[Token(Token = "0x600008F")]
	public static float ToFloat(int i) { }

	[Address(RVA = "0x1799F28", Offset = "0x1799F28", Length = "0xC0")]
	[Extension]
	[Token(Token = "0x6000091")]
	private static int ToIndex(float f) { }

	[Address(RVA = "0x179A268", Offset = "0x179A268", Length = "0x1C")]
	[Extension]
	[Token(Token = "0x600008E")]
	public static int ToInt(float f) { }

	[Address(RVA = "0x1799FE8", Offset = "0x1799FE8", Length = "0x140")]
	[Extension]
	[Token(Token = "0x600008C")]
	public static string ToStringNonAlloc(float value) { }

	[Address(RVA = "0x179A128", Offset = "0x179A128", Length = "0x140")]
	[Extension]
	[Token(Token = "0x600008D")]
	public static string ToStringNonAlloc(float value, string format) { }

}

