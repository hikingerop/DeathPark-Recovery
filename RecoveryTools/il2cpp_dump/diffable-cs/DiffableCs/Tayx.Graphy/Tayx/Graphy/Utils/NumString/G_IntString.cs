namespace Tayx.Graphy.Utils.NumString;

[Extension]
[Token(Token = "0x200001A")]
public static class G_IntString
{
	[Token(Token = "0x40000A9")]
	private static String[] negativeBuffer; //Field offset: 0x0
	[Token(Token = "0x40000AA")]
	private static String[] positiveBuffer; //Field offset: 0x8

	[Token(Token = "0x1700002E")]
	public static bool Inited
	{
		[Address(RVA = "0x179A320", Offset = "0x179A320", Length = "0x98")]
		[Token(Token = "0x6000094")]
		 get { } //Length: 152
	}

	[Token(Token = "0x17000030")]
	public static int MaxValue
	{
		[Address(RVA = "0x179A424", Offset = "0x179A424", Length = "0x68")]
		[Token(Token = "0x6000096")]
		 get { } //Length: 104
	}

	[Token(Token = "0x1700002F")]
	public static int MinValue
	{
		[Address(RVA = "0x179A3B8", Offset = "0x179A3B8", Length = "0x6C")]
		[Token(Token = "0x6000095")]
		 get { } //Length: 108
	}

	[Address(RVA = "0x179A794", Offset = "0x179A794", Length = "0x80")]
	[Token(Token = "0x6000099")]
	private static G_IntString() { }

	[Address(RVA = "0x179A320", Offset = "0x179A320", Length = "0x98")]
	[Token(Token = "0x6000094")]
	public static bool get_Inited() { }

	[Address(RVA = "0x179A424", Offset = "0x179A424", Length = "0x68")]
	[Token(Token = "0x6000096")]
	public static int get_MaxValue() { }

	[Address(RVA = "0x179A3B8", Offset = "0x179A3B8", Length = "0x6C")]
	[Token(Token = "0x6000095")]
	public static int get_MinValue() { }

	[Address(RVA = "0x179A48C", Offset = "0x179A48C", Length = "0x1EC")]
	[Token(Token = "0x6000097")]
	public static void Init(int minNegativeValue, int maxPositiveValue) { }

	[Address(RVA = "0x179A678", Offset = "0x179A678", Length = "0x11C")]
	[Extension]
	[Token(Token = "0x6000098")]
	public static string ToStringNonAlloc(int value) { }

}

