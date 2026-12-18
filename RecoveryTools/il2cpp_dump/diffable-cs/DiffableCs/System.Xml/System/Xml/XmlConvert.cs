namespace System.Xml;

[Token(Token = "0x20000C7")]
public class XmlConvert
{
	[Token(Token = "0x4000558")]
	private static XmlCharType xmlCharType; //Field offset: 0x0
	[Token(Token = "0x4000559")]
	internal static Char[] crt; //Field offset: 0x8
	[Token(Token = "0x400055A")]
	private static readonly int c_EncodedCharLength; //Field offset: 0x10
	[Token(Token = "0x400055B")]
	private static Regex c_EncodeCharPattern; //Field offset: 0x18
	[Token(Token = "0x400055C")]
	private static Regex c_DecodeCharPattern; //Field offset: 0x20
	[Token(Token = "0x400055D")]
	private static String[] s_allDateTimeFormats; //Field offset: 0x28
	[Token(Token = "0x400055E")]
	internal static readonly Char[] WhitespaceChars; //Field offset: 0x30

	[Token(Token = "0x170002C8")]
	private static String[] AllDateTimeFormats
	{
		[Address(RVA = "0x165515C", Offset = "0x165515C", Length = "0x98")]
		[Token(Token = "0x6000ACD")]
		private get { } //Length: 152
	}

	[Address(RVA = "0x1656DD4", Offset = "0x1656DD4", Length = "0xE8")]
	[Token(Token = "0x6000AF0")]
	private static XmlConvert() { }

	[Address(RVA = "0x16551F4", Offset = "0x16551F4", Length = "0x410")]
	[Token(Token = "0x6000ACE")]
	private static void CreateAllDateTimeFormats() { }

	[Address(RVA = "0x16563D8", Offset = "0x16563D8", Length = "0xC0")]
	[Token(Token = "0x6000AE1")]
	internal static Exception CreateException(string res, ExceptionType exceptionType, int lineNo, int linePos) { }

	[Address(RVA = "0x1656770", Offset = "0x1656770", Length = "0x130")]
	[Token(Token = "0x6000AE2")]
	internal static Exception CreateException(string res, string arg, ExceptionType exceptionType, int lineNo, int linePos) { }

	[Address(RVA = "0x16568A0", Offset = "0x16568A0", Length = "0x74")]
	[Token(Token = "0x6000AE3")]
	internal static Exception CreateException(string res, String[] args, ExceptionType exceptionType) { }

	[Address(RVA = "0x1651E34", Offset = "0x1651E34", Length = "0xD0")]
	[Token(Token = "0x6000AE4")]
	internal static Exception CreateException(string res, String[] args, ExceptionType exceptionType, int lineNo, int linePos) { }

	[Address(RVA = "0x1656C90", Offset = "0x1656C90", Length = "0x94")]
	[Token(Token = "0x6000AED")]
	internal static Exception CreateInvalidCharException(char invChar, char nextChar, ExceptionType exceptionType) { }

	[Address(RVA = "0x1656C28", Offset = "0x1656C28", Length = "0x68")]
	[Token(Token = "0x6000AEC")]
	internal static Exception CreateInvalidCharException(char invChar, char nextChar) { }

	[Address(RVA = "0x165660C", Offset = "0x165660C", Length = "0x9C")]
	[Token(Token = "0x6000AEB")]
	internal static Exception CreateInvalidCharException(string data, int invCharPos, ExceptionType exceptionType) { }

	[Address(RVA = "0x1656A60", Offset = "0x1656A60", Length = "0x58")]
	[Token(Token = "0x6000AE8")]
	internal static Exception CreateInvalidHighSurrogateCharException(char hi) { }

	[Address(RVA = "0x1656B24", Offset = "0x1656B24", Length = "0x104")]
	[Token(Token = "0x6000AEA")]
	internal static Exception CreateInvalidHighSurrogateCharException(char hi, ExceptionType exceptionType, int lineNo, int linePos) { }

	[Address(RVA = "0x1656AB8", Offset = "0x1656AB8", Length = "0x6C")]
	[Token(Token = "0x6000AE9")]
	internal static Exception CreateInvalidHighSurrogateCharException(char hi, ExceptionType exceptionType) { }

	[Address(RVA = "0x1656D24", Offset = "0x1656D24", Length = "0xB0")]
	[Token(Token = "0x6000AEF")]
	internal static ArgumentException CreateInvalidNameArgumentException(string name, string argumentName) { }

	[Address(RVA = "0x1651B0C", Offset = "0x1651B0C", Length = "0xC4")]
	[Token(Token = "0x6000AEE")]
	internal static Exception CreateInvalidNameCharException(string name, int index, ExceptionType exceptionType) { }

	[Address(RVA = "0x1656498", Offset = "0x1656498", Length = "0x174")]
	[Token(Token = "0x6000AE7")]
	internal static Exception CreateInvalidSurrogatePairException(char low, char hi, ExceptionType exceptionType, int lineNo, int linePos) { }

	[Address(RVA = "0x16569EC", Offset = "0x16569EC", Length = "0x74")]
	[Token(Token = "0x6000AE6")]
	internal static Exception CreateInvalidSurrogatePairException(char low, char hi, ExceptionType exceptionType) { }

	[Address(RVA = "0x1656984", Offset = "0x1656984", Length = "0x68")]
	[Token(Token = "0x6000AE5")]
	internal static Exception CreateInvalidSurrogatePairException(char low, char hi) { }

	[Address(RVA = "0x1650F6C", Offset = "0x1650F6C", Length = "0x900")]
	[Token(Token = "0x6000A8C")]
	public static string DecodeName(string name) { }

	[Address(RVA = "0x16561E0", Offset = "0x16561E0", Length = "0x8")]
	[Token(Token = "0x6000ADF")]
	private static long DoubleToInt64Bits(double value) { }

	[Address(RVA = "0x1650F10", Offset = "0x1650F10", Length = "0x5C")]
	[Token(Token = "0x6000A8B")]
	public static string EncodeLocalName(string name) { }

	[Address(RVA = "0x16504E0", Offset = "0x16504E0", Length = "0x5C")]
	[Token(Token = "0x6000A8A")]
	public static string EncodeName(string name) { }

	[Address(RVA = "0x165053C", Offset = "0x165053C", Length = "0x9D4")]
	[Token(Token = "0x6000A8D")]
	private static string EncodeName(string name, bool first, bool local) { }

	[Address(RVA = "0x1651898", Offset = "0x1651898", Length = "0x58")]
	[Token(Token = "0x6000A8F")]
	internal static Byte[] FromBinHexString(string s) { }

	[Address(RVA = "0x16518F0", Offset = "0x16518F0", Length = "0x6C")]
	[Token(Token = "0x6000A90")]
	internal static Byte[] FromBinHexString(string s, bool allowOddCount) { }

	[Address(RVA = "0x165186C", Offset = "0x165186C", Length = "0x2C")]
	[Token(Token = "0x6000A8E")]
	private static int FromHex(char digit) { }

	[Address(RVA = "0x165515C", Offset = "0x165515C", Length = "0x98")]
	[Token(Token = "0x6000ACD")]
	private static String[] get_AllDateTimeFormats() { }

	[Address(RVA = "0x1652928", Offset = "0x1652928", Length = "0x74")]
	[Token(Token = "0x6000ADE")]
	internal static bool IsNegativeZero(double value) { }

	[Address(RVA = "0x1656170", Offset = "0x1656170", Length = "0x70")]
	[Token(Token = "0x6000ADD")]
	internal static String[] SplitString(string value) { }

	[Address(RVA = "0x1655FC8", Offset = "0x1655FC8", Length = "0xD0")]
	[Token(Token = "0x6000AD9")]
	internal static bool StrEqual(Char[] chars, int strPos1, int strLen1, string str2) { }

	[Address(RVA = "0x1652DBC", Offset = "0x1652DBC", Length = "0xD8")]
	[Token(Token = "0x6000AD5")]
	private static DateTime SwitchToLocalTime(DateTime value) { }

	[Address(RVA = "0x1652E94", Offset = "0x1652E94", Length = "0xD8")]
	[Token(Token = "0x6000AD6")]
	private static DateTime SwitchToUtcTime(DateTime value) { }

	[Address(RVA = "0x165195C", Offset = "0x165195C", Length = "0x60")]
	[Token(Token = "0x6000A91")]
	internal static string ToBinHexString(Byte[] inArray) { }

	[Address(RVA = "0x1653018", Offset = "0x1653018", Length = "0x1C0")]
	[Token(Token = "0x6000AAE")]
	public static bool ToBoolean(string s) { }

	[Address(RVA = "0x165405C", Offset = "0x165405C", Length = "0x28")]
	[Token(Token = "0x6000ABE")]
	public static byte ToByte(string s) { }

	[Address(RVA = "0x1653464", Offset = "0x1653464", Length = "0xBC")]
	[Token(Token = "0x6000AB0")]
	public static char ToChar(string s) { }

	[Address(RVA = "0x1655660", Offset = "0x1655660", Length = "0xA4")]
	[Token(Token = "0x6000AD0")]
	public static DateTime ToDateTime(string s, String[] formats) { }

	[Address(RVA = "0x1655704", Offset = "0x1655704", Length = "0x23C")]
	[Token(Token = "0x6000AD1")]
	public static DateTime ToDateTime(string s, XmlDateTimeSerializationMode dateTimeOption) { }

	[Address(RVA = "0x1655604", Offset = "0x1655604", Length = "0x5C")]
	[Obsolete("Use XmlConvert.ToDateTime() that takes in XmlDateTimeSerializationMode")]
	[Token(Token = "0x6000ACF")]
	public static DateTime ToDateTime(string s) { }

	[Address(RVA = "0x1655940", Offset = "0x1655940", Length = "0xC8")]
	[Token(Token = "0x6000AD2")]
	public static DateTimeOffset ToDateTimeOffset(string s) { }

	[Address(RVA = "0x165367C", Offset = "0x165367C", Length = "0x70")]
	[Token(Token = "0x6000AB2")]
	public static decimal ToDecimal(string s) { }

	[Address(RVA = "0x1654998", Offset = "0x1654998", Length = "0x118")]
	[Token(Token = "0x6000AC8")]
	public static double ToDouble(string s) { }

	[Address(RVA = "0x1655A08", Offset = "0x1655A08", Length = "0x2C")]
	[Token(Token = "0x6000AD3")]
	public static Guid ToGuid(string s) { }

	[Address(RVA = "0x1653BE8", Offset = "0x1653BE8", Length = "0x28")]
	[Token(Token = "0x6000AB8")]
	public static short ToInt16(string s) { }

	[Address(RVA = "0x1653D64", Offset = "0x1653D64", Length = "0x28")]
	[Token(Token = "0x6000ABA")]
	public static int ToInt32(string s) { }

	[Address(RVA = "0x1653EE0", Offset = "0x1653EE0", Length = "0x28")]
	[Token(Token = "0x6000ABC")]
	public static long ToInt64(string s) { }

	[Address(RVA = "0x1653874", Offset = "0x1653874", Length = "0x70")]
	[Token(Token = "0x6000AB4")]
	internal static decimal ToInteger(string s) { }

	[Address(RVA = "0x1653A6C", Offset = "0x1653A6C", Length = "0x28")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000AB6")]
	public static sbyte ToSByte(string s) { }

	[Address(RVA = "0x165464C", Offset = "0x165464C", Length = "0x118")]
	[Token(Token = "0x6000AC6")]
	public static float ToSingle(string s) { }

	[Address(RVA = "0x1652638", Offset = "0x1652638", Length = "0x9C")]
	[Token(Token = "0x6000A9E")]
	public static string ToString(decimal value) { }

	[Address(RVA = "0x1652594", Offset = "0x1652594", Length = "0x68")]
	[Token(Token = "0x6000A9C")]
	public static string ToString(bool value) { }

	[Address(RVA = "0x16526D4", Offset = "0x16526D4", Length = "0x2C")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000A9F")]
	public static string ToString(sbyte value) { }

	[Address(RVA = "0x16525FC", Offset = "0x16525FC", Length = "0x3C")]
	[Token(Token = "0x6000A9D")]
	public static string ToString(char value) { }

	[Address(RVA = "0x1652AF0", Offset = "0x1652AF0", Length = "0xA4")]
	[Token(Token = "0x6000AAA")]
	public static string ToString(DateTime value, string format) { }

	[Address(RVA = "0x165282C", Offset = "0x165282C", Length = "0xFC")]
	[Token(Token = "0x6000AA7")]
	public static string ToString(float value) { }

	[Address(RVA = "0x165299C", Offset = "0x165299C", Length = "0xFC")]
	[Token(Token = "0x6000AA8")]
	public static string ToString(double value) { }

	[Address(RVA = "0x1652A98", Offset = "0x1652A98", Length = "0x58")]
	[Token(Token = "0x6000AA9")]
	public static string ToString(TimeSpan value) { }

	[Address(RVA = "0x16527AC", Offset = "0x16527AC", Length = "0x2C")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000AA4")]
	public static string ToString(ushort value) { }

	[Address(RVA = "0x1652B94", Offset = "0x1652B94", Length = "0x228")]
	[Token(Token = "0x6000AAB")]
	public static string ToString(DateTime value, XmlDateTimeSerializationMode dateTimeOption) { }

	[Address(RVA = "0x1652780", Offset = "0x1652780", Length = "0x2C")]
	[Token(Token = "0x6000AA3")]
	public static string ToString(byte value) { }

	[Address(RVA = "0x1652804", Offset = "0x1652804", Length = "0x28")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000AA6")]
	public static string ToString(ulong value) { }

	[Address(RVA = "0x1652FF4", Offset = "0x1652FF4", Length = "0x24")]
	[Token(Token = "0x6000AAD")]
	public static string ToString(Guid value) { }

	[Address(RVA = "0x1652F6C", Offset = "0x1652F6C", Length = "0x88")]
	[Token(Token = "0x6000AAC")]
	public static string ToString(DateTimeOffset value) { }

	[Address(RVA = "0x165272C", Offset = "0x165272C", Length = "0x2C")]
	[Token(Token = "0x6000AA1")]
	public static string ToString(int value) { }

	[Address(RVA = "0x1652700", Offset = "0x1652700", Length = "0x2C")]
	[Token(Token = "0x6000AA0")]
	public static string ToString(short value) { }

	[Address(RVA = "0x1652758", Offset = "0x1652758", Length = "0x28")]
	[Token(Token = "0x6000AA2")]
	public static string ToString(long value) { }

	[Address(RVA = "0x16527D8", Offset = "0x16527D8", Length = "0x2C")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000AA5")]
	public static string ToString(uint value) { }

	[Address(RVA = "0x1654F04", Offset = "0x1654F04", Length = "0x1AC")]
	[Token(Token = "0x6000ACB")]
	public static TimeSpan ToTimeSpan(string s) { }

	[Address(RVA = "0x16541D8", Offset = "0x16541D8", Length = "0x28")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000AC0")]
	public static ushort ToUInt16(string s) { }

	[Address(RVA = "0x1654354", Offset = "0x1654354", Length = "0x28")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000AC2")]
	public static uint ToUInt32(string s) { }

	[Address(RVA = "0x16544D0", Offset = "0x16544D0", Length = "0x28")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000AC4")]
	public static ulong ToUInt64(string s) { }

	[Address(RVA = "0x1655C10", Offset = "0x1655C10", Length = "0x1AC")]
	[Token(Token = "0x6000AD7")]
	internal static Uri ToUri(string s) { }

	[Address(RVA = "0x1654CE4", Offset = "0x1654CE4", Length = "0x220")]
	[Token(Token = "0x6000ACA")]
	internal static double ToXPathDouble(object o) { }

	[Address(RVA = "0x16531D8", Offset = "0x16531D8", Length = "0x6C")]
	[Token(Token = "0x6000ADA")]
	internal static string TrimString(string value) { }

	[Address(RVA = "0x1656104", Offset = "0x1656104", Length = "0x6C")]
	[Token(Token = "0x6000ADC")]
	internal static string TrimStringEnd(string value) { }

	[Address(RVA = "0x1656098", Offset = "0x1656098", Length = "0x6C")]
	[Token(Token = "0x6000ADB")]
	internal static string TrimStringStart(string value) { }

	[Address(RVA = "0x1653244", Offset = "0x1653244", Length = "0x220")]
	[Token(Token = "0x6000AAF")]
	internal static Exception TryToBoolean(string s, out bool result) { }

	[Address(RVA = "0x1654084", Offset = "0x1654084", Length = "0x154")]
	[Token(Token = "0x6000ABF")]
	internal static Exception TryToByte(string s, out byte result) { }

	[Address(RVA = "0x1653520", Offset = "0x1653520", Length = "0x15C")]
	[Token(Token = "0x6000AB1")]
	internal static Exception TryToChar(string s, out char result) { }

	[Address(RVA = "0x16536EC", Offset = "0x16536EC", Length = "0x188")]
	[Token(Token = "0x6000AB3")]
	internal static Exception TryToDecimal(string s, out decimal result) { }

	[Address(RVA = "0x1654AB0", Offset = "0x1654AB0", Length = "0x234")]
	[Token(Token = "0x6000AC9")]
	internal static Exception TryToDouble(string s, out double result) { }

	[Address(RVA = "0x1655A34", Offset = "0x1655A34", Length = "0x1DC")]
	[Token(Token = "0x6000AD4")]
	internal static Exception TryToGuid(string s, out Guid result) { }

	[Address(RVA = "0x1653C10", Offset = "0x1653C10", Length = "0x154")]
	[Token(Token = "0x6000AB9")]
	internal static Exception TryToInt16(string s, out short result) { }

	[Address(RVA = "0x1653D8C", Offset = "0x1653D8C", Length = "0x154")]
	[Token(Token = "0x6000ABB")]
	internal static Exception TryToInt32(string s, out int result) { }

	[Address(RVA = "0x1653F08", Offset = "0x1653F08", Length = "0x154")]
	[Token(Token = "0x6000ABD")]
	internal static Exception TryToInt64(string s, out long result) { }

	[Address(RVA = "0x16538E4", Offset = "0x16538E4", Length = "0x188")]
	[Token(Token = "0x6000AB5")]
	internal static Exception TryToInteger(string s, out decimal result) { }

	[Address(RVA = "0x1653A94", Offset = "0x1653A94", Length = "0x154")]
	[Token(Token = "0x6000AB7")]
	internal static Exception TryToSByte(string s, out sbyte result) { }

	[Address(RVA = "0x1654764", Offset = "0x1654764", Length = "0x234")]
	[Token(Token = "0x6000AC7")]
	internal static Exception TryToSingle(string s, out float result) { }

	[Address(RVA = "0x16550B0", Offset = "0x16550B0", Length = "0xAC")]
	[Token(Token = "0x6000ACC")]
	internal static Exception TryToTimeSpan(string s, out TimeSpan result) { }

	[Address(RVA = "0x1654200", Offset = "0x1654200", Length = "0x154")]
	[Token(Token = "0x6000AC1")]
	internal static Exception TryToUInt16(string s, out ushort result) { }

	[Address(RVA = "0x165437C", Offset = "0x165437C", Length = "0x154")]
	[Token(Token = "0x6000AC3")]
	internal static Exception TryToUInt32(string s, out uint result) { }

	[Address(RVA = "0x16544F8", Offset = "0x16544F8", Length = "0x154")]
	[Token(Token = "0x6000AC5")]
	internal static Exception TryToUInt64(string s, out ulong result) { }

	[Address(RVA = "0x1655DBC", Offset = "0x1655DBC", Length = "0x20C")]
	[Token(Token = "0x6000AD8")]
	internal static Exception TryToUri(string s, out Uri result) { }

	[Address(RVA = "0x1651BD0", Offset = "0x1651BD0", Length = "0x138")]
	[Token(Token = "0x6000A93")]
	internal static Exception TryVerifyName(string name) { }

	[Address(RVA = "0x16520AC", Offset = "0x16520AC", Length = "0xA0")]
	[Token(Token = "0x6000A97")]
	internal static Exception TryVerifyNCName(string name) { }

	[Address(RVA = "0x16523B4", Offset = "0x16523B4", Length = "0x118")]
	[Token(Token = "0x6000A9A")]
	internal static Exception TryVerifyNMTOKEN(string name) { }

	[Address(RVA = "0x16524CC", Offset = "0x16524CC", Length = "0xC8")]
	[Token(Token = "0x6000A9B")]
	internal static Exception TryVerifyNormalizedString(string str) { }

	[Address(RVA = "0x1652280", Offset = "0x1652280", Length = "0x134")]
	[Token(Token = "0x6000A99")]
	internal static Exception TryVerifyTOKEN(string token) { }

	[Address(RVA = "0x16561E8", Offset = "0x16561E8", Length = "0x1F0")]
	[Token(Token = "0x6000AE0")]
	internal static void VerifyCharData(string data, ExceptionType invCharExceptionType, ExceptionType invSurrogateExceptionType) { }

	[Address(RVA = "0x16519BC", Offset = "0x16519BC", Length = "0x14C")]
	[Token(Token = "0x6000A92")]
	public static string VerifyName(string name) { }

	[Address(RVA = "0x1651F5C", Offset = "0x1651F5C", Length = "0x150")]
	[Token(Token = "0x6000A96")]
	internal static string VerifyNCName(string name, ExceptionType exceptionType) { }

	[Address(RVA = "0x1651F04", Offset = "0x1651F04", Length = "0x58")]
	[Token(Token = "0x6000A95")]
	public static string VerifyNCName(string name) { }

	[Address(RVA = "0x1651D08", Offset = "0x1651D08", Length = "0x12C")]
	[Token(Token = "0x6000A94")]
	internal static string VerifyQName(string name, ExceptionType exceptionType) { }

	[Address(RVA = "0x165214C", Offset = "0x165214C", Length = "0x134")]
	[Token(Token = "0x6000A98")]
	public static string VerifyTOKEN(string token) { }

}

