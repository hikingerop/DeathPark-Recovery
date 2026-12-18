namespace System;

[ComVisible(True)]
[Token(Token = "0x200015C")]
public abstract class Enum : IComparable, IFormattable, IConvertible
{
	[Token(Token = "0x200015E")]
	private struct EnumResult
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004F8")]
		internal object parsedEnum; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004F9")]
		internal bool canThrow; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40004FA")]
		internal ParseFailureKind m_failure; //Field offset: 0xC
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40004FB")]
		internal string m_failureMessageID; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40004FC")]
		internal string m_failureParameter; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40004FD")]
		internal object m_failureMessageFormatArgument; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40004FE")]
		internal Exception m_innerException; //Field offset: 0x28

		[Address(RVA = "0x12CAF08", Offset = "0x12CAF08", Length = "0x170")]
		[Token(Token = "0x6000D9A")]
		internal Exception GetEnumParseException() { }

		[Address(RVA = "0x12CA89C", Offset = "0x12CA89C", Length = "0x3C")]
		[Token(Token = "0x6000D96")]
		internal void Init(bool canMethodThrow) { }

		[Address(RVA = "0x12CB620", Offset = "0x12CB620", Length = "0x10")]
		[Token(Token = "0x6000D97")]
		internal void SetFailure(Exception unhandledException) { }

		[Address(RVA = "0x12CB078", Offset = "0x12CB078", Length = "0x38")]
		[Token(Token = "0x6000D98")]
		internal void SetFailure(ParseFailureKind failure, string failureParameter) { }

		[Address(RVA = "0x12CB0B0", Offset = "0x12CB0B0", Length = "0x3C")]
		[Token(Token = "0x6000D99")]
		internal void SetFailure(ParseFailureKind failure, string failureMessageID, object failureMessageFormatArgument) { }

	}

	[Token(Token = "0x200015D")]
	private enum ParseFailureKind
	{
		None = 0,
		Argument = 1,
		ArgumentNull = 2,
		ArgumentWithParameter = 3,
		UnhandledException = 4,
	}

	[Token(Token = "0x200015F")]
	private class ValuesAndNames
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40004FF")]
		public UInt64[] Values; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000500")]
		public String[] Names; //Field offset: 0x18

		[Address(RVA = "0x12C9DD0", Offset = "0x12C9DD0", Length = "0x2C")]
		[Token(Token = "0x6000D9B")]
		public ValuesAndNames(UInt64[] values, String[] names) { }

	}

	[Token(Token = "0x40004F0")]
	private static readonly Char[] enumSeperatorCharArray; //Field offset: 0x0
	[Token(Token = "0x40004F1")]
	private const string enumSeperator = ", "; //Field offset: 0x0

	[Address(RVA = "0x12CE244", Offset = "0x12CE244", Length = "0x78")]
	[Token(Token = "0x6000D95")]
	private static Enum() { }

	[Address(RVA = "0x12CE23C", Offset = "0x12CE23C", Length = "0x8")]
	[Token(Token = "0x6000D94")]
	protected Enum() { }

	[Address(RVA = "0x12CD1B8", Offset = "0x12CD1B8", Length = "0x1CC")]
	[Token(Token = "0x6000D74")]
	public override int CompareTo(object target) { }

	[Address(RVA = "0x12CCEA4", Offset = "0x12CCEA4", Length = "0x8")]
	[Token(Token = "0x6000D70")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x12CC910", Offset = "0x12CC910", Length = "0x584")]
	[ComVisible(True)]
	[Token(Token = "0x6000D6B")]
	public static string Format(Type enumType, object value, string format) { }

	[Address(RVA = "0x12CCEA0", Offset = "0x12CCEA0", Length = "0x4")]
	[Token(Token = "0x6000D6F")]
	private int get_hashcode() { }

	[Address(RVA = "0x12CCE98", Offset = "0x12CCE98", Length = "0x4")]
	[Token(Token = "0x6000D6C")]
	private object get_value() { }

	[Address(RVA = "0x12C9C8C", Offset = "0x12C9C8C", Length = "0x140")]
	[Token(Token = "0x6000D55")]
	private static ValuesAndNames GetCachedValuesAndNames(RuntimeType enumType, bool getNames) { }

	[Address(RVA = "0x12C9DCC", Offset = "0x12C9DCC", Length = "0x4")]
	[Token(Token = "0x6000D5C")]
	private static bool GetEnumValuesAndNames(RuntimeType enumType, out UInt64[] values, out String[] names) { }

	[Address(RVA = "0x12CCEAC", Offset = "0x12CCEAC", Length = "0x4")]
	[Token(Token = "0x6000D71")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x12CA384", Offset = "0x12CA384", Length = "0xB0")]
	[ComVisible(True)]
	[Token(Token = "0x6000D66")]
	public static string GetName(Type enumType, object value) { }

	[Address(RVA = "0x12CB8B8", Offset = "0x12CB8B8", Length = "0xA0")]
	[ComVisible(True)]
	[Token(Token = "0x6000D67")]
	public static String[] GetNames(Type enumType) { }

	[Address(RVA = "0x12CD510", Offset = "0x12CD510", Length = "0x2F0")]
	[Token(Token = "0x6000D78")]
	public override TypeCode GetTypeCode() { }

	[Address(RVA = "0x12CB0EC", Offset = "0x12CB0EC", Length = "0xA0")]
	[ComVisible(True)]
	[Token(Token = "0x6000D63")]
	public static Type GetUnderlyingType(Type enumType) { }

	[Address(RVA = "0x12CCE94", Offset = "0x12CCE94", Length = "0x4")]
	[Token(Token = "0x6000D6D")]
	internal object GetValue() { }

	[Address(RVA = "0x12CB7D4", Offset = "0x12CB7D4", Length = "0xA0")]
	[ComVisible(True)]
	[Token(Token = "0x6000D64")]
	public static Array GetValues(Type enumType) { }

	[Address(RVA = "0x12CD390", Offset = "0x12CD390", Length = "0x180")]
	[Token(Token = "0x6000D77")]
	public bool HasFlag(Enum flag) { }

	[Address(RVA = "0x12CA7A0", Offset = "0x12CA7A0", Length = "0x4")]
	[Token(Token = "0x6000D5D")]
	private static object InternalBoxEnum(RuntimeType enumType, long value) { }

	[Address(RVA = "0x12CA798", Offset = "0x12CA798", Length = "0x4")]
	[Token(Token = "0x6000D5A")]
	private static int InternalCompareTo(object o1, object o2) { }

	[Address(RVA = "0x12CA434", Offset = "0x12CA434", Length = "0x1F8")]
	[Token(Token = "0x6000D58")]
	private static string InternalFlagsFormat(RuntimeType eT, object value) { }

	[Address(RVA = "0x12CA288", Offset = "0x12CA288", Length = "0xFC")]
	[Token(Token = "0x6000D57")]
	private static string InternalFormat(RuntimeType eT, object value) { }

	[Address(RVA = "0x12C9DFC", Offset = "0x12C9DFC", Length = "0x48C")]
	[Token(Token = "0x6000D56")]
	private static string InternalFormattedHexString(object value) { }

	[Address(RVA = "0x12CB958", Offset = "0x12CB958", Length = "0x44")]
	[Token(Token = "0x6000D68")]
	internal static String[] InternalGetNames(RuntimeType enumType) { }

	[Address(RVA = "0x12CA79C", Offset = "0x12CA79C", Length = "0x4")]
	[Token(Token = "0x6000D5B")]
	internal static RuntimeType InternalGetUnderlyingType(RuntimeType enumType) { }

	[Address(RVA = "0x12CB874", Offset = "0x12CB874", Length = "0x44")]
	[Token(Token = "0x6000D65")]
	internal static UInt64[] InternalGetValues(RuntimeType enumType) { }

	[Address(RVA = "0x12CCE9C", Offset = "0x12CCE9C", Length = "0x4")]
	[Token(Token = "0x6000D6E")]
	private bool InternalHasFlag(Enum flags) { }

	[Address(RVA = "0x12CC860", Offset = "0x12CC860", Length = "0xB0")]
	[ComVisible(True)]
	[Token(Token = "0x6000D6A")]
	public static bool IsDefined(Type enumType, object value) { }

	[Address(RVA = "0x12CA7A4", Offset = "0x12CA7A4", Length = "0x44")]
	[ComVisible(True)]
	[Token(Token = "0x6000D60")]
	public static object Parse(Type enumType, string value) { }

	[Address(RVA = "0x12CA7E8", Offset = "0x12CA7E8", Length = "0xB4")]
	[ComVisible(True)]
	[Token(Token = "0x6000D61")]
	public static object Parse(Type enumType, string value, bool ignoreCase) { }

	[Address(RVA = "0x12CD800", Offset = "0x12CD800", Length = "0xA0")]
	[Token(Token = "0x6000D79")]
	private override bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	[Address(RVA = "0x12CD9E0", Offset = "0x12CD9E0", Length = "0xA0")]
	[Token(Token = "0x6000D7C")]
	private override byte System.IConvertible.ToByte(IFormatProvider provider) { }

	[Address(RVA = "0x12CD8A0", Offset = "0x12CD8A0", Length = "0xA0")]
	[Token(Token = "0x6000D7A")]
	private override char System.IConvertible.ToChar(IFormatProvider provider) { }

	[Address(RVA = "0x12CE020", Offset = "0x12CE020", Length = "0xE0")]
	[Token(Token = "0x6000D86")]
	private override DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	[Address(RVA = "0x12CDF80", Offset = "0x12CDF80", Length = "0xA0")]
	[Token(Token = "0x6000D85")]
	private override decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	[Address(RVA = "0x12CDEE0", Offset = "0x12CDEE0", Length = "0xA0")]
	[Token(Token = "0x6000D84")]
	private override double System.IConvertible.ToDouble(IFormatProvider provider) { }

	[Address(RVA = "0x12CDA80", Offset = "0x12CDA80", Length = "0xA0")]
	[Token(Token = "0x6000D7D")]
	private override short System.IConvertible.ToInt16(IFormatProvider provider) { }

	[Address(RVA = "0x12CDBC0", Offset = "0x12CDBC0", Length = "0xA0")]
	[Token(Token = "0x6000D7F")]
	private override int System.IConvertible.ToInt32(IFormatProvider provider) { }

	[Address(RVA = "0x12CDD00", Offset = "0x12CDD00", Length = "0xA0")]
	[Token(Token = "0x6000D81")]
	private override long System.IConvertible.ToInt64(IFormatProvider provider) { }

	[Address(RVA = "0x12CD940", Offset = "0x12CD940", Length = "0xA0")]
	[Token(Token = "0x6000D7B")]
	private override sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	[Address(RVA = "0x12CDE40", Offset = "0x12CDE40", Length = "0xA0")]
	[Token(Token = "0x6000D83")]
	private override float System.IConvertible.ToSingle(IFormatProvider provider) { }

	[Address(RVA = "0x12CE100", Offset = "0x12CE100", Length = "0x70")]
	[Token(Token = "0x6000D87")]
	private override object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	[Address(RVA = "0x12CDB20", Offset = "0x12CDB20", Length = "0xA0")]
	[Token(Token = "0x6000D7E")]
	private override ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	[Address(RVA = "0x12CDC60", Offset = "0x12CDC60", Length = "0xA0")]
	[Token(Token = "0x6000D80")]
	private override uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	[Address(RVA = "0x12CDDA0", Offset = "0x12CDDA0", Length = "0xA0")]
	[Token(Token = "0x6000D82")]
	private override ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	[Address(RVA = "0x12CBCE4", Offset = "0x12CBCE4", Length = "0x1A4")]
	[ComVisible(True)]
	[Token(Token = "0x6000D89")]
	public static object ToObject(Type enumType, short value) { }

	[Address(RVA = "0x12CBB40", Offset = "0x12CBB40", Length = "0x1A4")]
	[CLSCompliant(False)]
	[ComVisible(True)]
	[Token(Token = "0x6000D88")]
	public static object ToObject(Type enumType, sbyte value) { }

	[Address(RVA = "0x12CC6BC", Offset = "0x12CC6BC", Length = "0x1A4")]
	[Token(Token = "0x6000D91")]
	private static object ToObject(Type enumType, bool value) { }

	[Address(RVA = "0x12CB18C", Offset = "0x12CB18C", Length = "0x494")]
	[ComVisible(True)]
	[Token(Token = "0x6000D69")]
	public static object ToObject(Type enumType, object value) { }

	[Address(RVA = "0x12CBE88", Offset = "0x12CBE88", Length = "0x1A4")]
	[ComVisible(True)]
	[Token(Token = "0x6000D8E")]
	public static object ToObject(Type enumType, long value) { }

	[Address(RVA = "0x12CC02C", Offset = "0x12CC02C", Length = "0x1A4")]
	[CLSCompliant(False)]
	[ComVisible(True)]
	[Token(Token = "0x6000D8D")]
	public static object ToObject(Type enumType, uint value) { }

	[Address(RVA = "0x12CB99C", Offset = "0x12CB99C", Length = "0x1A4")]
	[ComVisible(True)]
	[Token(Token = "0x6000D8A")]
	public static object ToObject(Type enumType, int value) { }

	[Address(RVA = "0x12CC518", Offset = "0x12CC518", Length = "0x1A4")]
	[Token(Token = "0x6000D90")]
	private static object ToObject(Type enumType, char value) { }

	[Address(RVA = "0x12CB630", Offset = "0x12CB630", Length = "0x1A4")]
	[CLSCompliant(False)]
	[ComVisible(True)]
	[Token(Token = "0x6000D8F")]
	public static object ToObject(Type enumType, ulong value) { }

	[Address(RVA = "0x12CC374", Offset = "0x12CC374", Length = "0x1A4")]
	[CLSCompliant(False)]
	[ComVisible(True)]
	[Token(Token = "0x6000D8C")]
	public static object ToObject(Type enumType, ushort value) { }

	[Address(RVA = "0x12CC1D0", Offset = "0x12CC1D0", Length = "0x1A4")]
	[ComVisible(True)]
	[Token(Token = "0x6000D8B")]
	public static object ToObject(Type enumType, byte value) { }

	[Address(RVA = "0x12CCF70", Offset = "0x12CCF70", Length = "0x4")]
	[Obsolete("The provider argument is not used. Please use ToString(String).")]
	[Token(Token = "0x6000D73")]
	public override string ToString(string format, IFormatProvider provider) { }

	[Address(RVA = "0x12CD384", Offset = "0x12CD384", Length = "0xC")]
	[Obsolete("The provider argument is not used. Please use ToString().")]
	[Token(Token = "0x6000D76")]
	public override string ToString(IFormatProvider provider) { }

	[Address(RVA = "0x12CCEB0", Offset = "0x12CCEB0", Length = "0xC0")]
	[Token(Token = "0x6000D72")]
	public virtual string ToString() { }

	[Address(RVA = "0x12CCF74", Offset = "0x12CCF74", Length = "0x244")]
	[Token(Token = "0x6000D75")]
	public string ToString(string format) { }

	[Address(RVA = "0x12CA62C", Offset = "0x12CA62C", Length = "0x16C")]
	[Token(Token = "0x6000D59")]
	internal static ulong ToUInt64(object value) { }

	[Address(RVA = "0xF13CC8", Offset = "0xF13CC8", Length = "0x5C")]
	[Token(Token = "0x6000D5E")]
	public static bool TryParse(string value, out TEnum result) { }

	[Address(RVA = "0xF13D24", Offset = "0xF13D24", Length = "0x1B0")]
	[Token(Token = "0x6000D5F")]
	public static bool TryParse(string value, bool ignoreCase, out TEnum result) { }

	[Address(RVA = "0x12CE170", Offset = "0x12CE170", Length = "0x80")]
	[Token(Token = "0x6000D92")]
	public static bool TryParse(Type enumType, string value, bool ignoreCase, out object result) { }

	[Address(RVA = "0x12CE1F0", Offset = "0x12CE1F0", Length = "0x4C")]
	[Token(Token = "0x6000D93")]
	public static bool TryParse(Type enumType, string value, out object result) { }

	[Address(RVA = "0x12CA8D8", Offset = "0x12CA8D8", Length = "0x630")]
	[Token(Token = "0x6000D62")]
	private static bool TryParseEnum(Type enumType, string value, bool ignoreCase, ref EnumResult parseResult) { }

}

