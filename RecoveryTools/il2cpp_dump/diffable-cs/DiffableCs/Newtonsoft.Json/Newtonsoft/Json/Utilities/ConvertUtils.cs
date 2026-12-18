namespace Newtonsoft.Json.Utilities;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000048")]
internal static class ConvertUtils
{
	[CompilerGenerated]
	[Token(Token = "0x200004A")]
	private sealed class <>c__DisplayClass8_0
	{
		[FieldOffset(Offset = "0x10")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2, 2})]
		[Token(Token = "0x40001A4")]
		public MethodCall<Object, Object> call; //Field offset: 0x10

		[Address(RVA = "0x1335CE4", Offset = "0x1335CE4", Length = "0x8")]
		[Token(Token = "0x6000225")]
		public <>c__DisplayClass8_0() { }

		[Address(RVA = "0x1339824", Offset = "0x1339824", Length = "0xC0")]
		[NullableContext(2)]
		[Token(Token = "0x6000226")]
		internal object <CreateCastConverter>b__0(object o) { }

	}

	[NullableContext(0)]
	[Token(Token = "0x2000049")]
	public enum ConvertResult
	{
		Success = 0,
		CannotConvertNull = 1,
		NotInstantiableType = 2,
		NoValidConversion = 3,
	}

	[Token(Token = "0x400019C")]
	private static readonly Dictionary<Type, PrimitiveTypeCode> TypeCodeMap; //Field offset: 0x0
	[Token(Token = "0x400019D")]
	private static readonly TypeInformation[] PrimitiveTypeCodes; //Field offset: 0x8
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1, 2, 2, 2})]
	[Token(Token = "0x400019E")]
	private static readonly ThreadSafeStore<StructMultiKey`2<Type, Type>, Func`2<Object, Object>> CastConverters; //Field offset: 0x10

	[Address(RVA = "0x133870C", Offset = "0x133870C", Length = "0x1118")]
	[Token(Token = "0x6000224")]
	private static ConvertUtils() { }

	[Address(RVA = "0x1336508", Offset = "0x1336508", Length = "0x25C")]
	[Token(Token = "0x6000218")]
	public static object Convert(object initialValue, CultureInfo culture, Type targetType) { }

	[Address(RVA = "0x133767C", Offset = "0x133767C", Length = "0x160")]
	[Token(Token = "0x600021B")]
	public static object ConvertOrCast(object initialValue, CultureInfo culture, Type targetType) { }

	[Address(RVA = "0x1335AAC", Offset = "0x1335AAC", Length = "0x238")]
	[NullableContext(2)]
	[Token(Token = "0x6000215")]
	private static Func<Object, Object> CreateCastConverter(StructMultiKey<Type, Type> t) { }

	[Address(RVA = "0x1337ADC", Offset = "0x1337ADC", Length = "0xB04")]
	[Token(Token = "0x6000221")]
	public static ParseResult DecimalTryParse(Char[] chars, int start, int length, out decimal value) { }

	[Address(RVA = "0x1337420", Offset = "0x1337420", Length = "0x218")]
	[Token(Token = "0x600021C")]
	private static object EnsureTypeAssignable(object value, Type initialType, Type targetType) { }

	[Address(RVA = "0x1336080", Offset = "0x1336080", Length = "0x488")]
	[Token(Token = "0x6000217")]
	public static object FromBigInteger(BigInteger i, Type targetType) { }

	[Address(RVA = "0x13354E8", Offset = "0x13354E8", Length = "0x68")]
	[Token(Token = "0x6000210")]
	public static PrimitiveTypeCode GetTypeCode(Type t) { }

	[Address(RVA = "0x1335550", Offset = "0x1335550", Length = "0x264")]
	[Token(Token = "0x6000211")]
	public static PrimitiveTypeCode GetTypeCode(Type t, out bool isEnum) { }

	[Address(RVA = "0x13358B0", Offset = "0x13358B0", Length = "0xEC")]
	[Token(Token = "0x6000212")]
	public static TypeInformation GetTypeInformation(IConvertible convertable) { }

	[Address(RVA = "0x13377EC", Offset = "0x13377EC", Length = "0x188")]
	[Token(Token = "0x600021F")]
	public static ParseResult Int32TryParse(Char[] chars, int start, int length, out int value) { }

	[Address(RVA = "0x1337974", Offset = "0x1337974", Length = "0x168")]
	[Token(Token = "0x6000220")]
	public static ParseResult Int64TryParse(Char[] chars, int start, int length, out long value) { }

	[Address(RVA = "0x133599C", Offset = "0x133599C", Length = "0x80")]
	[Token(Token = "0x6000213")]
	public static bool IsConvertible(Type t) { }

	[Address(RVA = "0x13372F0", Offset = "0x13372F0", Length = "0x8C")]
	[Token(Token = "0x600021E")]
	public static bool IsInteger(object value) { }

	[Address(RVA = "0x1335A1C", Offset = "0x1335A1C", Length = "0x90")]
	[Token(Token = "0x6000214")]
	public static TimeSpan ParseTimeSpan(string input) { }

	[Address(RVA = "0x1335CEC", Offset = "0x1335CEC", Length = "0x2EC")]
	[Token(Token = "0x6000216")]
	internal static BigInteger ToBigInteger(object value) { }

	[Address(RVA = "0x13371E8", Offset = "0x13371E8", Length = "0x108")]
	[Token(Token = "0x6000219")]
	private static bool TryConvert(object initialValue, CultureInfo culture, Type targetType, out object value) { }

	[Address(RVA = "0x13385E0", Offset = "0x13385E0", Length = "0x5C")]
	[Token(Token = "0x6000222")]
	public static bool TryConvertGuid(string s, out Guid g) { }

	[Address(RVA = "0x1336764", Offset = "0x1336764", Length = "0x9A8")]
	[Token(Token = "0x600021A")]
	private static ConvertResult TryConvertInternal(object initialValue, CultureInfo culture, Type targetType, out object value) { }

	[Address(RVA = "0x133863C", Offset = "0x133863C", Length = "0xD0")]
	[Token(Token = "0x6000223")]
	public static bool TryHexTextToInt(Char[] text, int start, int end, out int value) { }

	[Address(RVA = "0x133737C", Offset = "0x133737C", Length = "0x8")]
	[Token(Token = "0x600021D")]
	public static bool VersionTryParse(string input, out Version result) { }

}

