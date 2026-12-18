namespace LipingShare.LCLib.Asn1Processor;

[Token(Token = "0x2000005")]
internal class Asn1Util
{
	[Token(Token = "0x4000014")]
	private static readonly Char[] hexDigits; //Field offset: 0x0

	[Address(RVA = "0x18A0FC0", Offset = "0x18A0FC0", Length = "0x94")]
	[Token(Token = "0x6000049")]
	private static Asn1Util() { }

	[Address(RVA = "0x18A0F94", Offset = "0x18A0F94", Length = "0x2C")]
	[Token(Token = "0x6000045")]
	public static int BytePrecision(ulong value) { }

	[Address(RVA = "0x189F3FC", Offset = "0x189F3FC", Length = "0x58")]
	[Token(Token = "0x6000041")]
	public static long BytesToLong(Byte[] bytes) { }

	[Address(RVA = "0x189F318", Offset = "0x189F318", Length = "0xE4")]
	[Token(Token = "0x6000042")]
	public static string BytesToString(Byte[] bytes) { }

	[Address(RVA = "0x189FE68", Offset = "0x189FE68", Length = "0xAC")]
	[Token(Token = "0x6000047")]
	public static long DerLengthDecode(Stream bt, ref bool isIndefiniteLength) { }

	[Address(RVA = "0x189DBA8", Offset = "0x189DBA8", Length = "0x130")]
	[Token(Token = "0x6000046")]
	public static int DERLengthEncode(Stream xdata, ulong length) { }

	[Address(RVA = "0x189F74C", Offset = "0x189F74C", Length = "0x194")]
	[Token(Token = "0x600003F")]
	public static string FormatString(string inStr, int lineLen, int groupLen) { }

	[Address(RVA = "0x189D7C4", Offset = "0x189D7C4", Length = "0x98")]
	[Token(Token = "0x6000040")]
	public static string GenStr(int len, char xch) { }

	[Address(RVA = "0x189E004", Offset = "0x189E004", Length = "0x408")]
	[Token(Token = "0x6000048")]
	public static string GetTagName(byte tag) { }

	[Address(RVA = "0x18A0F90", Offset = "0x18A0F90", Length = "0x4")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	[Token(Token = "0x6000043")]
	private static void ResetStaticsOnLoad() { }

	[Address(RVA = "0x189D1F0", Offset = "0x189D1F0", Length = "0x16C")]
	[Token(Token = "0x6000044")]
	public static string ToHexString(Byte[] bytes) { }

}

