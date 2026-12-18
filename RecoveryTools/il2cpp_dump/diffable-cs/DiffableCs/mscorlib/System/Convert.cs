namespace System;

[Extension]
[Token(Token = "0x200009D")]
public static class Convert
{
	[Token(Token = "0x400020A")]
	private static readonly SByte[] s_decodingMap; //Field offset: 0x0
	[Token(Token = "0x400020B")]
	internal static readonly Type[] ConvertTypes; //Field offset: 0x8
	[Token(Token = "0x400020C")]
	private static readonly Type EnumType; //Field offset: 0x10
	[Token(Token = "0x400020D")]
	internal static readonly Char[] base64Table; //Field offset: 0x18
	[Token(Token = "0x400020E")]
	public static readonly object DBNull; //Field offset: 0x20

	[Address(RVA = "0x1233570", Offset = "0x1233570", Length = "0x660")]
	[Token(Token = "0x6000573")]
	private static Convert() { }

	[Address(RVA = "0x122CA20", Offset = "0x122CA20", Length = "0x94C")]
	[Token(Token = "0x600048F")]
	public static object ChangeType(object value, Type conversionType, IFormatProvider provider) { }

	[Address(RVA = "0x122C984", Offset = "0x122C984", Length = "0x9C")]
	[Token(Token = "0x600048E")]
	public static object ChangeType(object value, Type conversionType) { }

	[Address(RVA = "0x122C0E4", Offset = "0x122C0E4", Length = "0x8A0")]
	[Token(Token = "0x600048C")]
	public static object ChangeType(object value, TypeCode typeCode, IFormatProvider provider) { }

	[Address(RVA = "0x1232294", Offset = "0x1232294", Length = "0x238")]
	[Token(Token = "0x600056A")]
	private static int ConvertToBase64Array(Char* outChars, Byte* inData, int offset, int length, bool insertLineBreaks) { }

	[Address(RVA = "0x1233178", Offset = "0x1233178", Length = "0x120")]
	[Token(Token = "0x600056E")]
	private static void CopyToTempBufferWithoutWhiteSpace(ReadOnlySpan<Char> chars, Span<Char> tempBuffer, out int consumed, out int charsWritten) { }

	[Address(RVA = "0x122BFB8", Offset = "0x122BFB8", Length = "0x50")]
	[Token(Token = "0x6000489")]
	private static int Decode(ref char encodedChars, ref sbyte decodingMap) { }

	[Address(RVA = "0x12285E8", Offset = "0x12285E8", Length = "0xAB0")]
	[Token(Token = "0x600048D")]
	internal static object DefaultToType(IConvertible value, Type targetType, IFormatProvider provider) { }

	[Address(RVA = "0x12334B4", Offset = "0x12334B4", Length = "0xBC")]
	[Token(Token = "0x6000572")]
	private static int FromBase64_ComputeResultLength(Char* inputPtr, int inputLength) { }

	[Address(RVA = "0x12332B8", Offset = "0x12332B8", Length = "0x1FC")]
	[Token(Token = "0x6000570")]
	public static Byte[] FromBase64CharArray(Char[] inArray, int offset, int length) { }

	[Address(RVA = "0x123290C", Offset = "0x123290C", Length = "0x214")]
	[Token(Token = "0x6000571")]
	private static Byte[] FromBase64CharPtr(Char* inputPtr, int inputLength) { }

	[Address(RVA = "0x1232858", Offset = "0x1232858", Length = "0xB4")]
	[Token(Token = "0x600056C")]
	public static Byte[] FromBase64String(string s) { }

	[Address(RVA = "0x122C020", Offset = "0x122C020", Length = "0xC4")]
	[Token(Token = "0x600048B")]
	public static TypeCode GetTypeCode(object value) { }

	[Address(RVA = "0x1233298", Offset = "0x1233298", Length = "0x20")]
	[Extension]
	[Token(Token = "0x600056F")]
	private static bool IsSpace(char c) { }

	[Address(RVA = "0x122D3B8", Offset = "0x122D3B8", Length = "0x4C")]
	[Token(Token = "0x6000491")]
	private static void ThrowByteOverflowException() { }

	[Address(RVA = "0x122D36C", Offset = "0x122D36C", Length = "0x4C")]
	[Token(Token = "0x6000490")]
	private static void ThrowCharOverflowException() { }

	[Address(RVA = "0x122D450", Offset = "0x122D450", Length = "0x4C")]
	[Token(Token = "0x6000493")]
	private static void ThrowInt16OverflowException() { }

	[Address(RVA = "0x122D4E8", Offset = "0x122D4E8", Length = "0x4C")]
	[Token(Token = "0x6000495")]
	private static void ThrowInt32OverflowException() { }

	[Address(RVA = "0x122D580", Offset = "0x122D580", Length = "0x4C")]
	[Token(Token = "0x6000497")]
	private static void ThrowInt64OverflowException() { }

	[Address(RVA = "0x122D404", Offset = "0x122D404", Length = "0x4C")]
	[Token(Token = "0x6000492")]
	private static void ThrowSByteOverflowException() { }

	[Address(RVA = "0x122D49C", Offset = "0x122D49C", Length = "0x4C")]
	[Token(Token = "0x6000494")]
	private static void ThrowUInt16OverflowException() { }

	[Address(RVA = "0x122D534", Offset = "0x122D534", Length = "0x4C")]
	[Token(Token = "0x6000496")]
	private static void ThrowUInt32OverflowException() { }

	[Address(RVA = "0x122D5CC", Offset = "0x122D5CC", Length = "0x4C")]
	[Token(Token = "0x6000498")]
	private static void ThrowUInt64OverflowException() { }

	[Address(RVA = "0x12321E4", Offset = "0x12321E4", Length = "0xB0")]
	[Token(Token = "0x600056B")]
	private static int ToBase64_CalculateAndValidateOutputLength(int inputLength, bool insertLineBreaks) { }

	[Address(RVA = "0x12324CC", Offset = "0x12324CC", Length = "0x88")]
	[Token(Token = "0x6000568")]
	public static int ToBase64CharArray(Byte[] inArray, int offsetIn, int length, Char[] outArray, int offsetOut) { }

	[Address(RVA = "0x1232554", Offset = "0x1232554", Length = "0x304")]
	[Token(Token = "0x6000569")]
	public static int ToBase64CharArray(Byte[] inArray, int offsetIn, int length, Char[] outArray, int offsetOut, Base64FormattingOptions options) { }

	[Address(RVA = "0x1232010", Offset = "0x1232010", Length = "0x1D4")]
	[Token(Token = "0x6000566")]
	public static string ToBase64String(Byte[] inArray, int offset, int length, Base64FormattingOptions options) { }

	[Address(RVA = "0x1231DFC", Offset = "0x1231DFC", Length = "0x1A4")]
	[Token(Token = "0x6000567")]
	public static string ToBase64String(ReadOnlySpan<Byte> bytes, Base64FormattingOptions options = 0) { }

	[Address(RVA = "0x1231D48", Offset = "0x1231D48", Length = "0xB4")]
	[Token(Token = "0x6000564")]
	public static string ToBase64String(Byte[] inArray) { }

	[Address(RVA = "0x1231FA0", Offset = "0x1231FA0", Length = "0x70")]
	[Token(Token = "0x6000565")]
	public static string ToBase64String(Byte[] inArray, int offset, int length) { }

	[Address(RVA = "0x122D8E4", Offset = "0x122D8E4", Length = "0x74")]
	[Token(Token = "0x60004A7")]
	public static bool ToBoolean(decimal value) { }

	[Address(RVA = "0x122D898", Offset = "0x122D898", Length = "0x34")]
	[Token(Token = "0x60004A4")]
	public static bool ToBoolean(string value, IFormatProvider provider) { }

	[Address(RVA = "0x122D864", Offset = "0x122D864", Length = "0x34")]
	[Token(Token = "0x60004A3")]
	public static bool ToBoolean(string value) { }

	[Address(RVA = "0x122D618", Offset = "0x122D618", Length = "0xF4")]
	[Token(Token = "0x6000499")]
	public static bool ToBoolean(object value) { }

	[Address(RVA = "0x122D70C", Offset = "0x122D70C", Length = "0x104")]
	[Token(Token = "0x600049A")]
	public static bool ToBoolean(object value, IFormatProvider provider) { }

	[Address(RVA = "0x122D810", Offset = "0x122D810", Length = "0xC")]
	[CLSCompliant(False)]
	[Token(Token = "0x600049B")]
	public static bool ToBoolean(sbyte value) { }

	[Address(RVA = "0x1229A4C", Offset = "0x1229A4C", Length = "0xC")]
	[Token(Token = "0x600049C")]
	public static bool ToBoolean(byte value) { }

	[Address(RVA = "0x122D81C", Offset = "0x122D81C", Length = "0xC")]
	[Token(Token = "0x600049D")]
	public static bool ToBoolean(short value) { }

	[Address(RVA = "0x122D828", Offset = "0x122D828", Length = "0xC")]
	[CLSCompliant(False)]
	[Token(Token = "0x600049E")]
	public static bool ToBoolean(ushort value) { }

	[Address(RVA = "0x122D834", Offset = "0x122D834", Length = "0xC")]
	[Token(Token = "0x600049F")]
	public static bool ToBoolean(int value) { }

	[Address(RVA = "0x122D840", Offset = "0x122D840", Length = "0xC")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004A0")]
	public static bool ToBoolean(uint value) { }

	[Address(RVA = "0x122D8CC", Offset = "0x122D8CC", Length = "0xC")]
	[Token(Token = "0x60004A5")]
	public static bool ToBoolean(float value) { }

	[Address(RVA = "0x122D84C", Offset = "0x122D84C", Length = "0xC")]
	[Token(Token = "0x60004A1")]
	public static bool ToBoolean(long value) { }

	[Address(RVA = "0x122D8D8", Offset = "0x122D8D8", Length = "0xC")]
	[Token(Token = "0x60004A6")]
	public static bool ToBoolean(double value) { }

	[Address(RVA = "0x122D858", Offset = "0x122D858", Length = "0xC")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004A2")]
	public static bool ToBoolean(ulong value) { }

	[Address(RVA = "0x122E418", Offset = "0x122E418", Length = "0x64")]
	[Token(Token = "0x60004C4")]
	public static byte ToByte(short value) { }

	[Address(RVA = "0x122E804", Offset = "0x122E804", Length = "0x14")]
	[Token(Token = "0x60004CE")]
	public static byte ToByte(string value, IFormatProvider provider) { }

	[Address(RVA = "0x122E47C", Offset = "0x122E47C", Length = "0x64")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004C5")]
	public static byte ToByte(ushort value) { }

	[Address(RVA = "0x122E4E0", Offset = "0x122E4E0", Length = "0x60")]
	[Token(Token = "0x60004C6")]
	public static byte ToByte(int value) { }

	[Address(RVA = "0x122E540", Offset = "0x122E540", Length = "0x60")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004C7")]
	public static byte ToByte(uint value) { }

	[Address(RVA = "0x122E5A0", Offset = "0x122E5A0", Length = "0x60")]
	[Token(Token = "0x60004C8")]
	public static byte ToByte(long value) { }

	[Address(RVA = "0x122E600", Offset = "0x122E600", Length = "0x60")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004C9")]
	public static byte ToByte(ulong value) { }

	[Address(RVA = "0x122E660", Offset = "0x122E660", Length = "0x5C")]
	[Token(Token = "0x60004CA")]
	public static byte ToByte(float value) { }

	[Address(RVA = "0x122E6BC", Offset = "0x122E6BC", Length = "0x60")]
	[Token(Token = "0x60004CB")]
	public static byte ToByte(double value) { }

	[Address(RVA = "0x122E71C", Offset = "0x122E71C", Length = "0x74")]
	[Token(Token = "0x60004CC")]
	public static byte ToByte(decimal value) { }

	[Address(RVA = "0x122E790", Offset = "0x122E790", Length = "0x74")]
	[Token(Token = "0x60004CD")]
	public static byte ToByte(string value) { }

	[Address(RVA = "0x122E3BC", Offset = "0x122E3BC", Length = "0x5C")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004C3")]
	public static byte ToByte(sbyte value) { }

	[Address(RVA = "0x122AB3C", Offset = "0x122AB3C", Length = "0x64")]
	[Token(Token = "0x60004C2")]
	public static byte ToByte(char value) { }

	[Address(RVA = "0x1231414", Offset = "0x1231414", Length = "0x110")]
	[Token(Token = "0x6000559")]
	public static byte ToByte(string value, int fromBase) { }

	[Address(RVA = "0x122E2B8", Offset = "0x122E2B8", Length = "0x104")]
	[Token(Token = "0x60004C0")]
	public static byte ToByte(object value, IFormatProvider provider) { }

	[Address(RVA = "0x12280BC", Offset = "0x12280BC", Length = "0x8")]
	[Token(Token = "0x60004C1")]
	public static byte ToByte(bool value) { }

	[Address(RVA = "0x122DC98", Offset = "0x122DC98", Length = "0x9C")]
	[Token(Token = "0x60004B1")]
	public static char ToChar(string value, IFormatProvider provider) { }

	[Address(RVA = "0x122DC38", Offset = "0x122DC38", Length = "0x60")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004B0")]
	public static char ToChar(ulong value) { }

	[Address(RVA = "0x122DBD8", Offset = "0x122DBD8", Length = "0x60")]
	[Token(Token = "0x60004AF")]
	public static char ToChar(long value) { }

	[Address(RVA = "0x122DB78", Offset = "0x122DB78", Length = "0x60")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004AE")]
	public static char ToChar(uint value) { }

	[Address(RVA = "0x122DB18", Offset = "0x122DB18", Length = "0x60")]
	[Token(Token = "0x60004AD")]
	public static char ToChar(int value) { }

	[Address(RVA = "0x122DAB8", Offset = "0x122DAB8", Length = "0x5C")]
	[Token(Token = "0x60004AB")]
	public static char ToChar(short value) { }

	[Address(RVA = "0x1229AB0", Offset = "0x1229AB0", Length = "0x8")]
	[Token(Token = "0x60004AA")]
	public static char ToChar(byte value) { }

	[Address(RVA = "0x122DA5C", Offset = "0x122DA5C", Length = "0x5C")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004A9")]
	public static char ToChar(sbyte value) { }

	[Address(RVA = "0x122D958", Offset = "0x122D958", Length = "0x104")]
	[Token(Token = "0x60004A8")]
	public static char ToChar(object value, IFormatProvider provider) { }

	[Address(RVA = "0x122DB14", Offset = "0x122DB14", Length = "0x4")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004AC")]
	public static char ToChar(ushort value) { }

	[Address(RVA = "0x1231008", Offset = "0x1231008", Length = "0x130")]
	[Token(Token = "0x6000553")]
	public static DateTime ToDateTime(object value, IFormatProvider provider) { }

	[Address(RVA = "0x1231138", Offset = "0x1231138", Length = "0x90")]
	[Token(Token = "0x6000554")]
	public static DateTime ToDateTime(string value, IFormatProvider provider) { }

	[Address(RVA = "0x1230EB8", Offset = "0x1230EB8", Length = "0x60")]
	[Token(Token = "0x600054E")]
	public static decimal ToDecimal(float value) { }

	[Address(RVA = "0x1230A0C", Offset = "0x1230A0C", Length = "0x11C")]
	[Token(Token = "0x6000544")]
	public static decimal ToDecimal(object value) { }

	[Address(RVA = "0x1230B28", Offset = "0x1230B28", Length = "0x128")]
	[Token(Token = "0x6000545")]
	public static decimal ToDecimal(object value, IFormatProvider provider) { }

	[Address(RVA = "0x1230C50", Offset = "0x1230C50", Length = "0x58")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000546")]
	public static decimal ToDecimal(sbyte value) { }

	[Address(RVA = "0x1229ED4", Offset = "0x1229ED4", Length = "0x58")]
	[Token(Token = "0x6000547")]
	public static decimal ToDecimal(byte value) { }

	[Address(RVA = "0x1230CA8", Offset = "0x1230CA8", Length = "0x58")]
	[Token(Token = "0x6000548")]
	public static decimal ToDecimal(short value) { }

	[Address(RVA = "0x1230D00", Offset = "0x1230D00", Length = "0x58")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000549")]
	public static decimal ToDecimal(ushort value) { }

	[Address(RVA = "0x1230D58", Offset = "0x1230D58", Length = "0x58")]
	[Token(Token = "0x600054A")]
	public static decimal ToDecimal(int value) { }

	[Address(RVA = "0x1230DB0", Offset = "0x1230DB0", Length = "0x58")]
	[CLSCompliant(False)]
	[Token(Token = "0x600054B")]
	public static decimal ToDecimal(uint value) { }

	[Address(RVA = "0x1230E08", Offset = "0x1230E08", Length = "0x58")]
	[Token(Token = "0x600054C")]
	public static decimal ToDecimal(long value) { }

	[Address(RVA = "0x1230E60", Offset = "0x1230E60", Length = "0x58")]
	[CLSCompliant(False)]
	[Token(Token = "0x600054D")]
	public static decimal ToDecimal(ulong value) { }

	[Address(RVA = "0x1230F18", Offset = "0x1230F18", Length = "0x60")]
	[Token(Token = "0x600054F")]
	public static decimal ToDecimal(double value) { }

	[Address(RVA = "0x1228468", Offset = "0x1228468", Length = "0x58")]
	[Token(Token = "0x6000552")]
	public static decimal ToDecimal(bool value) { }

	[Address(RVA = "0x1230F78", Offset = "0x1230F78", Length = "0x8C")]
	[Token(Token = "0x6000550")]
	public static decimal ToDecimal(string value, IFormatProvider provider) { }

	[Address(RVA = "0x1231004", Offset = "0x1231004", Length = "0x4")]
	[Token(Token = "0x6000551")]
	public static decimal ToDecimal(decimal value) { }

	[Address(RVA = "0x1230948", Offset = "0x1230948", Length = "0xC")]
	[Token(Token = "0x600053A")]
	public static double ToDouble(short value) { }

	[Address(RVA = "0x12283F8", Offset = "0x12283F8", Length = "0x14")]
	[Token(Token = "0x6000543")]
	public static double ToDouble(bool value) { }

	[Address(RVA = "0x12309F0", Offset = "0x12309F0", Length = "0x1C")]
	[Token(Token = "0x6000542")]
	public static double ToDouble(string value, IFormatProvider provider) { }

	[Address(RVA = "0x1230988", Offset = "0x1230988", Length = "0x68")]
	[Token(Token = "0x6000541")]
	public static double ToDouble(decimal value) { }

	[Address(RVA = "0x1230980", Offset = "0x1230980", Length = "0x8")]
	[Token(Token = "0x6000540")]
	public static double ToDouble(float value) { }

	[Address(RVA = "0x1230978", Offset = "0x1230978", Length = "0x8")]
	[CLSCompliant(False)]
	[Token(Token = "0x600053F")]
	public static double ToDouble(ulong value) { }

	[Address(RVA = "0x1230970", Offset = "0x1230970", Length = "0x8")]
	[Token(Token = "0x600053E")]
	public static double ToDouble(long value) { }

	[Address(RVA = "0x1230968", Offset = "0x1230968", Length = "0x8")]
	[CLSCompliant(False)]
	[Token(Token = "0x600053D")]
	public static double ToDouble(uint value) { }

	[Address(RVA = "0x1230960", Offset = "0x1230960", Length = "0x8")]
	[Token(Token = "0x600053C")]
	public static double ToDouble(int value) { }

	[Address(RVA = "0x1230954", Offset = "0x1230954", Length = "0xC")]
	[CLSCompliant(False)]
	[Token(Token = "0x600053B")]
	public static double ToDouble(ushort value) { }

	[Address(RVA = "0x1229E70", Offset = "0x1229E70", Length = "0xC")]
	[Token(Token = "0x6000539")]
	public static double ToDouble(byte value) { }

	[Address(RVA = "0x123093C", Offset = "0x123093C", Length = "0xC")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000538")]
	public static double ToDouble(sbyte value) { }

	[Address(RVA = "0x1230838", Offset = "0x1230838", Length = "0x104")]
	[Token(Token = "0x6000537")]
	public static double ToDouble(object value, IFormatProvider provider) { }

	[Address(RVA = "0x1230744", Offset = "0x1230744", Length = "0xF4")]
	[Token(Token = "0x6000536")]
	public static double ToDouble(object value) { }

	[Address(RVA = "0x122EA40", Offset = "0x122EA40", Length = "0x60")]
	[Token(Token = "0x60004D7")]
	public static short ToInt16(long value) { }

	[Address(RVA = "0x122EAA0", Offset = "0x122EAA0", Length = "0x60")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004D8")]
	public static short ToInt16(ulong value) { }

	[Address(RVA = "0x1228120", Offset = "0x1228120", Length = "0x8")]
	[Token(Token = "0x60004D0")]
	public static short ToInt16(bool value) { }

	[Address(RVA = "0x122EC30", Offset = "0x122EC30", Length = "0x78")]
	[Token(Token = "0x60004DC")]
	public static short ToInt16(string value) { }

	[Address(RVA = "0x122EBBC", Offset = "0x122EBBC", Length = "0x74")]
	[Token(Token = "0x60004DB")]
	public static short ToInt16(decimal value) { }

	[Address(RVA = "0x122E9E0", Offset = "0x122E9E0", Length = "0x60")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004D6")]
	public static short ToInt16(uint value) { }

	[Address(RVA = "0x122ECA8", Offset = "0x122ECA8", Length = "0x18")]
	[Token(Token = "0x60004DD")]
	public static short ToInt16(string value, IFormatProvider provider) { }

	[Address(RVA = "0x122E980", Offset = "0x122E980", Length = "0x60")]
	[Token(Token = "0x60004D5")]
	public static short ToInt16(int value) { }

	[Address(RVA = "0x122EB00", Offset = "0x122EB00", Length = "0x5C")]
	[Token(Token = "0x60004D9")]
	public static short ToInt16(float value) { }

	[Address(RVA = "0x1229BCC", Offset = "0x1229BCC", Length = "0x8")]
	[Token(Token = "0x60004D3")]
	public static short ToInt16(byte value) { }

	[Address(RVA = "0x122E91C", Offset = "0x122E91C", Length = "0x8")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004D2")]
	public static short ToInt16(sbyte value) { }

	[Address(RVA = "0x122ABF8", Offset = "0x122ABF8", Length = "0x5C")]
	[Token(Token = "0x60004D1")]
	public static short ToInt16(char value) { }

	[Address(RVA = "0x122E818", Offset = "0x122E818", Length = "0x104")]
	[Token(Token = "0x60004CF")]
	public static short ToInt16(object value, IFormatProvider provider) { }

	[Address(RVA = "0x122EB5C", Offset = "0x122EB5C", Length = "0x60")]
	[Token(Token = "0x60004DA")]
	public static short ToInt16(double value) { }

	[Address(RVA = "0x1231644", Offset = "0x1231644", Length = "0x120")]
	[Token(Token = "0x600055B")]
	public static short ToInt16(string value, int fromBase) { }

	[Address(RVA = "0x122E924", Offset = "0x122E924", Length = "0x5C")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004D4")]
	public static short ToInt16(ushort value) { }

	[Address(RVA = "0x1231874", Offset = "0x1231874", Length = "0xD4")]
	[Token(Token = "0x600055D")]
	public static int ToInt32(string value, int fromBase) { }

	[Address(RVA = "0x122F144", Offset = "0x122F144", Length = "0xF4")]
	[Token(Token = "0x60004EC")]
	public static int ToInt32(object value) { }

	[Address(RVA = "0x122F538", Offset = "0x122F538", Length = "0x78")]
	[Token(Token = "0x60004F9")]
	public static int ToInt32(string value) { }

	[Address(RVA = "0x1229C8C", Offset = "0x1229C8C", Length = "0x8")]
	[Token(Token = "0x60004F0")]
	public static int ToInt32(byte value) { }

	[Address(RVA = "0x122F4C4", Offset = "0x122F4C4", Length = "0x74")]
	[Token(Token = "0x60004F8")]
	public static int ToInt32(decimal value) { }

	[Address(RVA = "0x122E140", Offset = "0x122E140", Length = "0xF4")]
	[Token(Token = "0x60004F7")]
	public static int ToInt32(double value) { }

	[Address(RVA = "0x122F468", Offset = "0x122F468", Length = "0x5C")]
	[Token(Token = "0x60004F6")]
	public static int ToInt32(float value) { }

	[Address(RVA = "0x122F408", Offset = "0x122F408", Length = "0x60")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004F5")]
	public static int ToInt32(ulong value) { }

	[Address(RVA = "0x122F3A8", Offset = "0x122F3A8", Length = "0x60")]
	[Token(Token = "0x60004F4")]
	public static int ToInt32(long value) { }

	[Address(RVA = "0x122F34C", Offset = "0x122F34C", Length = "0x5C")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004F3")]
	public static int ToInt32(uint value) { }

	[Address(RVA = "0x122F344", Offset = "0x122F344", Length = "0x8")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004F2")]
	public static int ToInt32(ushort value) { }

	[Address(RVA = "0x122F33C", Offset = "0x122F33C", Length = "0x8")]
	[Token(Token = "0x60004F1")]
	public static int ToInt32(short value) { }

	[Address(RVA = "0x122F5B0", Offset = "0x122F5B0", Length = "0x18")]
	[Token(Token = "0x60004FA")]
	public static int ToInt32(string value, IFormatProvider provider) { }

	[Address(RVA = "0x122AD08", Offset = "0x122AD08", Length = "0x8")]
	[Token(Token = "0x60004EF")]
	public static int ToInt32(char value) { }

	[Address(RVA = "0x12281E8", Offset = "0x12281E8", Length = "0x8")]
	[Token(Token = "0x60004EE")]
	public static int ToInt32(bool value) { }

	[Address(RVA = "0x122F238", Offset = "0x122F238", Length = "0x104")]
	[Token(Token = "0x60004ED")]
	public static int ToInt32(object value, IFormatProvider provider) { }

	[Address(RVA = "0x122FDFC", Offset = "0x122FDFC", Length = "0x110")]
	[Token(Token = "0x6000516")]
	public static long ToInt64(double value) { }

	[Address(RVA = "0x122FF0C", Offset = "0x122FF0C", Length = "0x74")]
	[Token(Token = "0x6000517")]
	public static long ToInt64(decimal value) { }

	[Address(RVA = "0x122FDA0", Offset = "0x122FDA0", Length = "0x5C")]
	[Token(Token = "0x6000515")]
	public static long ToInt64(float value) { }

	[Address(RVA = "0x1231A1C", Offset = "0x1231A1C", Length = "0xD4")]
	[Token(Token = "0x600055F")]
	public static long ToInt64(string value, int fromBase) { }

	[Address(RVA = "0x122FFF8", Offset = "0x122FFF8", Length = "0x18")]
	[Token(Token = "0x6000519")]
	public static long ToInt64(string value, IFormatProvider provider) { }

	[Address(RVA = "0x122FD44", Offset = "0x122FD44", Length = "0x5C")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000514")]
	public static long ToInt64(ulong value) { }

	[Address(RVA = "0x122FF80", Offset = "0x122FF80", Length = "0x78")]
	[Token(Token = "0x6000518")]
	public static long ToInt64(string value) { }

	[Address(RVA = "0x122FD34", Offset = "0x122FD34", Length = "0x8")]
	[Token(Token = "0x6000512")]
	public static long ToInt64(int value) { }

	[Address(RVA = "0x122FD2C", Offset = "0x122FD2C", Length = "0x8")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000511")]
	public static long ToInt64(ushort value) { }

	[Address(RVA = "0x122FD24", Offset = "0x122FD24", Length = "0x8")]
	[Token(Token = "0x6000510")]
	public static long ToInt64(short value) { }

	[Address(RVA = "0x1229D4C", Offset = "0x1229D4C", Length = "0x8")]
	[Token(Token = "0x600050F")]
	public static long ToInt64(byte value) { }

	[Address(RVA = "0x122FD1C", Offset = "0x122FD1C", Length = "0x8")]
	[CLSCompliant(False)]
	[Token(Token = "0x600050E")]
	public static long ToInt64(sbyte value) { }

	[Address(RVA = "0x122ADC8", Offset = "0x122ADC8", Length = "0x8")]
	[Token(Token = "0x600050D")]
	public static long ToInt64(char value) { }

	[Address(RVA = "0x12282B0", Offset = "0x12282B0", Length = "0x8")]
	[Token(Token = "0x600050C")]
	public static long ToInt64(bool value) { }

	[Address(RVA = "0x122FC18", Offset = "0x122FC18", Length = "0x104")]
	[Token(Token = "0x600050B")]
	public static long ToInt64(object value, IFormatProvider provider) { }

	[Address(RVA = "0x122FD3C", Offset = "0x122FD3C", Length = "0x8")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000513")]
	public static long ToInt64(uint value) { }

	[Address(RVA = "0x122FB24", Offset = "0x122FB24", Length = "0xF4")]
	[Token(Token = "0x600050A")]
	public static long ToInt64(object value) { }

	[Address(RVA = "0x122E0E0", Offset = "0x122E0E0", Length = "0x60")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004BD")]
	public static sbyte ToSByte(double value) { }

	[Address(RVA = "0x122E084", Offset = "0x122E084", Length = "0x5C")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004BC")]
	public static sbyte ToSByte(float value) { }

	[Address(RVA = "0x122E024", Offset = "0x122E024", Length = "0x60")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004BB")]
	public static sbyte ToSByte(ulong value) { }

	[Address(RVA = "0x122DFC4", Offset = "0x122DFC4", Length = "0x60")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004BA")]
	public static sbyte ToSByte(long value) { }

	[Address(RVA = "0x122E234", Offset = "0x122E234", Length = "0x74")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004BE")]
	public static sbyte ToSByte(decimal value) { }

	[Address(RVA = "0x122E2A8", Offset = "0x122E2A8", Length = "0x10")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004BF")]
	public static sbyte ToSByte(string value, IFormatProvider provider) { }

	[Address(RVA = "0x122DE38", Offset = "0x122DE38", Length = "0x68")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004B6")]
	public static sbyte ToSByte(short value) { }

	[Address(RVA = "0x122DF04", Offset = "0x122DF04", Length = "0x60")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004B8")]
	public static sbyte ToSByte(int value) { }

	[Address(RVA = "0x122DEA0", Offset = "0x122DEA0", Length = "0x64")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004B7")]
	public static sbyte ToSByte(ushort value) { }

	[Address(RVA = "0x1231524", Offset = "0x1231524", Length = "0x120")]
	[CLSCompliant(False)]
	[Token(Token = "0x600055A")]
	public static sbyte ToSByte(string value, int fromBase) { }

	[Address(RVA = "0x1229B10", Offset = "0x1229B10", Length = "0x5C")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004B5")]
	public static sbyte ToSByte(byte value) { }

	[Address(RVA = "0x122AA80", Offset = "0x122AA80", Length = "0x64")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004B4")]
	public static sbyte ToSByte(char value) { }

	[Address(RVA = "0x1228058", Offset = "0x1228058", Length = "0x8")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004B3")]
	public static sbyte ToSByte(bool value) { }

	[Address(RVA = "0x122DD34", Offset = "0x122DD34", Length = "0x104")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004B2")]
	public static sbyte ToSByte(object value, IFormatProvider provider) { }

	[Address(RVA = "0x122DF64", Offset = "0x122DF64", Length = "0x60")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004B9")]
	public static sbyte ToSByte(uint value) { }

	[Address(RVA = "0x1228380", Offset = "0x1228380", Length = "0x14")]
	[Token(Token = "0x6000535")]
	public static float ToSingle(bool value) { }

	[Address(RVA = "0x1230728", Offset = "0x1230728", Length = "0x1C")]
	[Token(Token = "0x6000534")]
	public static float ToSingle(string value, IFormatProvider provider) { }

	[Address(RVA = "0x12306B8", Offset = "0x12306B8", Length = "0x8")]
	[Token(Token = "0x6000532")]
	public static float ToSingle(double value) { }

	[Address(RVA = "0x12306C0", Offset = "0x12306C0", Length = "0x68")]
	[Token(Token = "0x6000533")]
	public static float ToSingle(decimal value) { }

	[Address(RVA = "0x12306A4", Offset = "0x12306A4", Length = "0x8")]
	[Token(Token = "0x6000530")]
	public static float ToSingle(long value) { }

	[Address(RVA = "0x12306AC", Offset = "0x12306AC", Length = "0xC")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000531")]
	public static float ToSingle(ulong value) { }

	[Address(RVA = "0x1230670", Offset = "0x1230670", Length = "0xC")]
	[CLSCompliant(False)]
	[Token(Token = "0x600052A")]
	public static float ToSingle(sbyte value) { }

	[Address(RVA = "0x123056C", Offset = "0x123056C", Length = "0x104")]
	[Token(Token = "0x6000529")]
	public static float ToSingle(object value, IFormatProvider provider) { }

	[Address(RVA = "0x1229E0C", Offset = "0x1229E0C", Length = "0xC")]
	[Token(Token = "0x600052B")]
	public static float ToSingle(byte value) { }

	[Address(RVA = "0x123067C", Offset = "0x123067C", Length = "0xC")]
	[Token(Token = "0x600052C")]
	public static float ToSingle(short value) { }

	[Address(RVA = "0x1230688", Offset = "0x1230688", Length = "0xC")]
	[CLSCompliant(False)]
	[Token(Token = "0x600052D")]
	public static float ToSingle(ushort value) { }

	[Address(RVA = "0x1230694", Offset = "0x1230694", Length = "0x8")]
	[Token(Token = "0x600052E")]
	public static float ToSingle(int value) { }

	[Address(RVA = "0x123069C", Offset = "0x123069C", Length = "0x8")]
	[CLSCompliant(False)]
	[Token(Token = "0x600052F")]
	public static float ToSingle(uint value) { }

	[Address(RVA = "0x1231BC4", Offset = "0x1231BC4", Length = "0x84")]
	[Token(Token = "0x6000561")]
	public static string ToString(byte value, int toBase) { }

	[Address(RVA = "0x1231C48", Offset = "0x1231C48", Length = "0x80")]
	[Token(Token = "0x6000562")]
	public static string ToString(int value, int toBase) { }

	[Address(RVA = "0x12313F8", Offset = "0x12313F8", Length = "0x1C")]
	[Token(Token = "0x6000558")]
	public static string ToString(int value, IFormatProvider provider) { }

	[Address(RVA = "0x1231390", Offset = "0x1231390", Length = "0x68")]
	[Token(Token = "0x6000557")]
	public static string ToString(int value) { }

	[Address(RVA = "0x123135C", Offset = "0x123135C", Length = "0x34")]
	[Token(Token = "0x6000556")]
	public static string ToString(char value, IFormatProvider provider) { }

	[Address(RVA = "0x12311C8", Offset = "0x12311C8", Length = "0x194")]
	[Token(Token = "0x6000555")]
	public static string ToString(object value, IFormatProvider provider) { }

	[Address(RVA = "0x1231CC8", Offset = "0x1231CC8", Length = "0x80")]
	[Token(Token = "0x6000563")]
	public static string ToString(long value, int toBase) { }

	[Address(RVA = "0x1228184", Offset = "0x1228184", Length = "0x8")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004DF")]
	public static ushort ToUInt16(bool value) { }

	[Address(RVA = "0x1231764", Offset = "0x1231764", Length = "0x110")]
	[CLSCompliant(False)]
	[Token(Token = "0x600055C")]
	public static ushort ToUInt16(string value, int fromBase) { }

	[Address(RVA = "0x122EE20", Offset = "0x122EE20", Length = "0x5C")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004E3")]
	public static ushort ToUInt16(short value) { }

	[Address(RVA = "0x1229C2C", Offset = "0x1229C2C", Length = "0x8")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004E2")]
	public static ushort ToUInt16(byte value) { }

	[Address(RVA = "0x122EE7C", Offset = "0x122EE7C", Length = "0x60")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004E4")]
	public static ushort ToUInt16(int value) { }

	[Address(RVA = "0x122EEDC", Offset = "0x122EEDC", Length = "0x60")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004E5")]
	public static ushort ToUInt16(uint value) { }

	[Address(RVA = "0x122EF3C", Offset = "0x122EF3C", Length = "0x60")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004E6")]
	public static ushort ToUInt16(long value) { }

	[Address(RVA = "0x122EF9C", Offset = "0x122EF9C", Length = "0x60")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004E7")]
	public static ushort ToUInt16(ulong value) { }

	[Address(RVA = "0x122EFFC", Offset = "0x122EFFC", Length = "0x5C")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004E8")]
	public static ushort ToUInt16(float value) { }

	[Address(RVA = "0x122F058", Offset = "0x122F058", Length = "0x60")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004E9")]
	public static ushort ToUInt16(double value) { }

	[Address(RVA = "0x122F0B8", Offset = "0x122F0B8", Length = "0x74")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004EA")]
	public static ushort ToUInt16(decimal value) { }

	[Address(RVA = "0x122F12C", Offset = "0x122F12C", Length = "0x18")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004EB")]
	public static ushort ToUInt16(string value, IFormatProvider provider) { }

	[Address(RVA = "0x122ECC0", Offset = "0x122ECC0", Length = "0x104")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004DE")]
	public static ushort ToUInt16(object value, IFormatProvider provider) { }

	[Address(RVA = "0x122EDC4", Offset = "0x122EDC4", Length = "0x5C")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004E1")]
	public static ushort ToUInt16(sbyte value) { }

	[Address(RVA = "0x122ACAC", Offset = "0x122ACAC", Length = "0x4")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004E0")]
	public static ushort ToUInt16(char value) { }

	[Address(RVA = "0x1231948", Offset = "0x1231948", Length = "0xD4")]
	[CLSCompliant(False)]
	[Token(Token = "0x600055E")]
	public static uint ToUInt32(string value, int fromBase) { }

	[Address(RVA = "0x122824C", Offset = "0x122824C", Length = "0x8")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004FD")]
	public static uint ToUInt32(bool value) { }

	[Address(RVA = "0x122FA98", Offset = "0x122FA98", Length = "0x74")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000508")]
	public static uint ToUInt32(decimal value) { }

	[Address(RVA = "0x122F5C8", Offset = "0x122F5C8", Length = "0xF4")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004FB")]
	public static uint ToUInt32(object value) { }

	[Address(RVA = "0x122F6BC", Offset = "0x122F6BC", Length = "0x104")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004FC")]
	public static uint ToUInt32(object value, IFormatProvider provider) { }

	[Address(RVA = "0x122AD68", Offset = "0x122AD68", Length = "0x8")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004FE")]
	public static uint ToUInt32(char value) { }

	[Address(RVA = "0x122F7C0", Offset = "0x122F7C0", Length = "0x5C")]
	[CLSCompliant(False)]
	[Token(Token = "0x60004FF")]
	public static uint ToUInt32(sbyte value) { }

	[Address(RVA = "0x1229CEC", Offset = "0x1229CEC", Length = "0x8")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000500")]
	public static uint ToUInt32(byte value) { }

	[Address(RVA = "0x122F81C", Offset = "0x122F81C", Length = "0x5C")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000501")]
	public static uint ToUInt32(short value) { }

	[Address(RVA = "0x122F878", Offset = "0x122F878", Length = "0x8")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000502")]
	public static uint ToUInt32(ushort value) { }

	[Address(RVA = "0x122F880", Offset = "0x122F880", Length = "0x5C")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000503")]
	public static uint ToUInt32(int value) { }

	[Address(RVA = "0x122F8DC", Offset = "0x122F8DC", Length = "0x60")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000504")]
	public static uint ToUInt32(long value) { }

	[Address(RVA = "0x122F93C", Offset = "0x122F93C", Length = "0x60")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000505")]
	public static uint ToUInt32(ulong value) { }

	[Address(RVA = "0x122F99C", Offset = "0x122F99C", Length = "0x5C")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000506")]
	public static uint ToUInt32(float value) { }

	[Address(RVA = "0x122F9F8", Offset = "0x122F9F8", Length = "0xA0")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000507")]
	public static uint ToUInt32(double value) { }

	[Address(RVA = "0x122FB0C", Offset = "0x122FB0C", Length = "0x18")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000509")]
	public static uint ToUInt32(string value, IFormatProvider provider) { }

	[Address(RVA = "0x1230554", Offset = "0x1230554", Length = "0x18")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000528")]
	public static ulong ToUInt64(string value, IFormatProvider provider) { }

	[Address(RVA = "0x12304E0", Offset = "0x12304E0", Length = "0x74")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000527")]
	public static ulong ToUInt64(decimal value) { }

	[Address(RVA = "0x1231AF0", Offset = "0x1231AF0", Length = "0xD4")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000560")]
	public static ulong ToUInt64(string value, int fromBase) { }

	[Address(RVA = "0x12303E4", Offset = "0x12303E4", Length = "0xFC")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000526")]
	public static ulong ToUInt64(double value) { }

	[Address(RVA = "0x1230388", Offset = "0x1230388", Length = "0x5C")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000525")]
	public static ulong ToUInt64(float value) { }

	[Address(RVA = "0x123032C", Offset = "0x123032C", Length = "0x5C")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000524")]
	public static ulong ToUInt64(long value) { }

	[Address(RVA = "0x1230324", Offset = "0x1230324", Length = "0x8")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000523")]
	public static ulong ToUInt64(uint value) { }

	[Address(RVA = "0x1230010", Offset = "0x1230010", Length = "0xF4")]
	[CLSCompliant(False)]
	[Token(Token = "0x600051A")]
	public static ulong ToUInt64(object value) { }

	[Address(RVA = "0x12302C0", Offset = "0x12302C0", Length = "0x8")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000521")]
	public static ulong ToUInt64(ushort value) { }

	[Address(RVA = "0x12302C8", Offset = "0x12302C8", Length = "0x5C")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000522")]
	public static ulong ToUInt64(int value) { }

	[Address(RVA = "0x1229DAC", Offset = "0x1229DAC", Length = "0x8")]
	[CLSCompliant(False)]
	[Token(Token = "0x600051F")]
	public static ulong ToUInt64(byte value) { }

	[Address(RVA = "0x1230208", Offset = "0x1230208", Length = "0x5C")]
	[CLSCompliant(False)]
	[Token(Token = "0x600051E")]
	public static ulong ToUInt64(sbyte value) { }

	[Address(RVA = "0x122AE28", Offset = "0x122AE28", Length = "0x8")]
	[CLSCompliant(False)]
	[Token(Token = "0x600051D")]
	public static ulong ToUInt64(char value) { }

	[Address(RVA = "0x1228314", Offset = "0x1228314", Length = "0x8")]
	[CLSCompliant(False)]
	[Token(Token = "0x600051C")]
	public static ulong ToUInt64(bool value) { }

	[Address(RVA = "0x1230104", Offset = "0x1230104", Length = "0x104")]
	[CLSCompliant(False)]
	[Token(Token = "0x600051B")]
	public static ulong ToUInt64(object value, IFormatProvider provider) { }

	[Address(RVA = "0x1230264", Offset = "0x1230264", Length = "0x5C")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000520")]
	public static ulong ToUInt64(short value) { }

	[Address(RVA = "0x122BC30", Offset = "0x122BC30", Length = "0x388")]
	[Token(Token = "0x6000488")]
	private static bool TryDecodeFromUtf16(ReadOnlySpan<Char> utf16, Span<Byte> bytes, out int consumed, out int written) { }

	[Address(RVA = "0x1232B20", Offset = "0x1232B20", Length = "0x658")]
	[Token(Token = "0x600056D")]
	public static bool TryFromBase64Chars(ReadOnlySpan<Char> chars, Span<Byte> bytes, out int bytesWritten) { }

	[Address(RVA = "0x122C008", Offset = "0x122C008", Length = "0x18")]
	[Token(Token = "0x600048A")]
	private static void WriteThreeLowOrderBytes(ref byte destination, int value) { }

}

