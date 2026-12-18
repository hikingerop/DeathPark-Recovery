namespace System;

[DefaultMember("Chars")]
[Token(Token = "0x2000065")]
public sealed class string : IComparable, IEnumerable, IEnumerable<Char>, IComparable<String>, IEquatable<String>, IConvertible, ICloneable
{
	[Token(Token = "0x2000067")]
	private struct ProbabilisticMap
	{

	}

	[Token(Token = "0x2000066")]
	private enum TrimType
	{
		Head = 0,
		Tail = 1,
		Both = 2,
	}

	[Token(Token = "0x4000198")]
	private const int StackallocIntBufferSizeLimit = 128; //Field offset: 0x0
	[Token(Token = "0x4000199")]
	private const int PROBABILISTICMAP_BLOCK_INDEX_MASK = 7; //Field offset: 0x0
	[Token(Token = "0x400019A")]
	private const int PROBABILISTICMAP_BLOCK_INDEX_SHIFT = 3; //Field offset: 0x0
	[Token(Token = "0x400019B")]
	private const int PROBABILISTICMAP_SIZE = 8; //Field offset: 0x0
	[Token(Token = "0x400019E")]
	public static readonly string Empty; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400019C")]
	private int _stringLength; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400019D")]
	private char _firstChar; //Field offset: 0x14

	[Token(Token = "0x17000037")]
	public char Chars
	{
		[Address(RVA = "0x113EBCC", Offset = "0x113EBCC", Length = "0x3C")]
		[Intrinsic]
		[Token(Token = "0x60002CD")]
		 get { } //Length: 60
	}

	[Token(Token = "0x17000036")]
	public int Length
	{
		[Address(RVA = "0x114A008", Offset = "0x114A008", Length = "0x8")]
		[Token(Token = "0x60002B4")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1143760", Offset = "0x1143760", Length = "0x4")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000230")]
	public String(SByte* value, int startIndex, int length, Encoding enc) { }

	[Address(RVA = "0x1143250", Offset = "0x1143250", Length = "0x4")]
	[Token(Token = "0x6000227")]
	public String(Char[] value) { }

	[Address(RVA = "0x11435C0", Offset = "0x11435C0", Length = "0x4")]
	[CLSCompliant(False)]
	[Token(Token = "0x600022D")]
	public String(SByte* value, int startIndex, int length) { }

	[Address(RVA = "0x1143998", Offset = "0x1143998", Length = "0x4")]
	[Token(Token = "0x6000232")]
	public String(char c, int count) { }

	[Address(RVA = "0x1143A8C", Offset = "0x1143A8C", Length = "0x4")]
	[Token(Token = "0x6000234")]
	public String(ReadOnlySpan<Char> value) { }

	[Address(RVA = "0x1143468", Offset = "0x1143468", Length = "0x4")]
	[CLSCompliant(False)]
	[Token(Token = "0x600022B")]
	public String(Char* value, int startIndex, int length) { }

	[Address(RVA = "0x11432D4", Offset = "0x11432D4", Length = "0x4")]
	[Token(Token = "0x6000229")]
	public String(Char[] value, int startIndex, int length) { }

	[Address(RVA = "0x11494C4", Offset = "0x11494C4", Length = "0x64")]
	[Token(Token = "0x60002A2")]
	private static bool ArrayContains(char searchChar, Char[] anyOf) { }

	[Address(RVA = "0x114A688", Offset = "0x114A688", Length = "0xC")]
	[Token(Token = "0x60002BD")]
	internal static void bzero(Byte* dest, int len) { }

	[Address(RVA = "0x114A694", Offset = "0x114A694", Length = "0x8")]
	[Token(Token = "0x60002BE")]
	internal static void bzero_aligned_1(Byte* dest, int len) { }

	[Address(RVA = "0x114A69C", Offset = "0x114A69C", Length = "0x8")]
	[Token(Token = "0x60002BF")]
	internal static void bzero_aligned_2(Byte* dest, int len) { }

	[Address(RVA = "0x114A6A4", Offset = "0x114A6A4", Length = "0x8")]
	[Token(Token = "0x60002C0")]
	internal static void bzero_aligned_4(Byte* dest, int len) { }

	[Address(RVA = "0x114A6AC", Offset = "0x114A6AC", Length = "0x8")]
	[Token(Token = "0x60002C1")]
	internal static void bzero_aligned_8(Byte* dest, int len) { }

	[Address(RVA = "0x1141D0C", Offset = "0x1141D0C", Length = "0x1C")]
	[Token(Token = "0x6000226")]
	internal static void CheckStringComparison(StringComparison comparisonType) { }

	[Address(RVA = "0x1143B88", Offset = "0x1143B88", Length = "0x4")]
	[Token(Token = "0x6000238")]
	public override object Clone() { }

	[Address(RVA = "0x1141A44", Offset = "0x1141A44", Length = "0x8")]
	[Token(Token = "0x600020E")]
	public static int Compare(string strA, string strB, bool ignoreCase) { }

	[Address(RVA = "0x1141A4C", Offset = "0x1141A4C", Length = "0x2C0")]
	[Token(Token = "0x600020F")]
	public static int Compare(string strA, string strB, StringComparison comparisonType) { }

	[Address(RVA = "0x1141DC0", Offset = "0x1141DC0", Length = "0x10")]
	[Token(Token = "0x6000211")]
	public static int Compare(string strA, string strB, bool ignoreCase, CultureInfo culture) { }

	[Address(RVA = "0x1141DD0", Offset = "0x1141DD0", Length = "0x42C")]
	[Token(Token = "0x6000212")]
	public static int Compare(string strA, int indexA, string strB, int indexB, int length, StringComparison comparisonType) { }

	[Address(RVA = "0x1141D28", Offset = "0x1141D28", Length = "0x98")]
	[Token(Token = "0x6000210")]
	public static int Compare(string strA, string strB, CultureInfo culture, CompareOptions options) { }

	[Address(RVA = "0x1142240", Offset = "0x1142240", Length = "0xA0")]
	[Token(Token = "0x6000214")]
	internal static int CompareOrdinal(ReadOnlySpan<Char> strA, ReadOnlySpan<Char> strB) { }

	[Address(RVA = "0x11421FC", Offset = "0x11421FC", Length = "0x44")]
	[Token(Token = "0x6000213")]
	public static int CompareOrdinal(string strA, string strB) { }

	[Address(RVA = "0x11422E0", Offset = "0x11422E0", Length = "0x1F0")]
	[Token(Token = "0x6000215")]
	public static int CompareOrdinal(string strA, int indexA, string strB, int indexB, int length) { }

	[Address(RVA = "0x1141894", Offset = "0x1141894", Length = "0x1B0")]
	[Token(Token = "0x600020D")]
	private static int CompareOrdinalHelper(string strA, string strB) { }

	[Address(RVA = "0x114185C", Offset = "0x114185C", Length = "0x38")]
	[Token(Token = "0x600020C")]
	private static int CompareOrdinalHelper(string strA, int indexA, int countA, string strB, int indexB, int countB) { }

	[Address(RVA = "0x1142548", Offset = "0x1142548", Length = "0x8")]
	[Token(Token = "0x6000217")]
	public override int CompareTo(string strB) { }

	[Address(RVA = "0x11424D0", Offset = "0x11424D0", Length = "0x78")]
	[Token(Token = "0x6000216")]
	public override int CompareTo(object value) { }

	[Address(RVA = "0x1144A60", Offset = "0x1144A60", Length = "0x4A4")]
	[Token(Token = "0x600025A")]
	public static string Concat(IEnumerable<String> values) { }

	[Address(RVA = "0x113A614", Offset = "0x113A614", Length = "0x98")]
	[Token(Token = "0x600025B")]
	public static string Concat(string str0, string str1) { }

	[Address(RVA = "0x11449A0", Offset = "0x11449A0", Length = "0xC0")]
	[Token(Token = "0x600025C")]
	public static string Concat(string str0, string str1, string str2) { }

	[Address(RVA = "0x11448DC", Offset = "0x11448DC", Length = "0xC4")]
	[Token(Token = "0x6000259")]
	public static string Concat(object arg0, object arg1, object arg2) { }

	[Address(RVA = "0x114500C", Offset = "0x114500C", Length = "0x1FC")]
	[Token(Token = "0x600025E")]
	public static string Concat(String[] values) { }

	[Address(RVA = "0x1144F04", Offset = "0x1144F04", Length = "0x108")]
	[Token(Token = "0x600025D")]
	public static string Concat(string str0, string str1, string str2, string str3) { }

	[Address(RVA = "0x1148FB0", Offset = "0x1148FB0", Length = "0x24")]
	[Token(Token = "0x6000297")]
	public bool Contains(char value) { }

	[Address(RVA = "0x1148F7C", Offset = "0x1148F7C", Length = "0x24")]
	[Token(Token = "0x6000296")]
	public bool Contains(string value) { }

	[Address(RVA = "0x1143B8C", Offset = "0x1143B8C", Length = "0x94")]
	[Token(Token = "0x6000239")]
	public static string Copy(string str) { }

	[Address(RVA = "0x1143C20", Offset = "0x1143C20", Length = "0x18C")]
	[Token(Token = "0x600023A")]
	public void CopyTo(int sourceIndex, Char[] destination, int destinationIndex, int count) { }

	[Address(RVA = "0xF52AC8", Offset = "0xF52AC8", Length = "0x1F4")]
	[Token(Token = "0x6000236")]
	public static string Create(int length, TState state, SpanAction<Char, TState> action) { }

	[Address(RVA = "0x1143FEC", Offset = "0x1143FEC", Length = "0x24")]
	[Token(Token = "0x6000240")]
	internal static string CreateFromChar(char c) { }

	[Address(RVA = "0x114A6E4", Offset = "0x114A6E4", Length = "0x10")]
	[Token(Token = "0x60002C7")]
	private string CreateString(Char* value, int startIndex, int length) { }

	[Address(RVA = "0x114A6F4", Offset = "0x114A6F4", Length = "0x10")]
	[Token(Token = "0x60002C8")]
	private string CreateString(Char[] val, int startIndex, int length) { }

	[Address(RVA = "0x1143988", Offset = "0x1143988", Length = "0x10")]
	[Token(Token = "0x60002C6")]
	private string CreateString(SByte* value, int startIndex, int length) { }

	[Address(RVA = "0x1141820", Offset = "0x1141820", Length = "0x8")]
	[Token(Token = "0x60002C9")]
	private string CreateString(Char[] val) { }

	[Address(RVA = "0x114A704", Offset = "0x114A704", Length = "0xC")]
	[Token(Token = "0x60002CA")]
	private string CreateString(char c, int count) { }

	[Address(RVA = "0x114A710", Offset = "0x114A710", Length = "0x14")]
	[Token(Token = "0x60002CB")]
	private string CreateString(SByte* value, int startIndex, int length, Encoding enc) { }

	[Address(RVA = "0x114A724", Offset = "0x114A724", Length = "0x41C")]
	[Token(Token = "0x60002CC")]
	private string CreateString(ReadOnlySpan<Char> value) { }

	[Address(RVA = "0x1143704", Offset = "0x1143704", Length = "0x5C")]
	[Token(Token = "0x600022F")]
	private static string CreateStringForSByteConstructor(Byte* pb, int numBytes) { }

	[Address(RVA = "0x1143F44", Offset = "0x1143F44", Length = "0xA8")]
	[Token(Token = "0x600023F")]
	internal static string CreateStringFromEncoding(Byte* bytes, int byteLength, Encoding encoding) { }

	[Address(RVA = "0x1148F48", Offset = "0x1148F48", Length = "0x34")]
	[Token(Token = "0x6000295")]
	private string CreateTrimmedString(int start, int end) { }

	[Address(RVA = "0x1143254", Offset = "0x1143254", Length = "0x70")]
	[Token(Token = "0x6000228")]
	private static string Ctor(Char[] value) { }

	[Address(RVA = "0x1143A90", Offset = "0x1143A90", Length = "0xA8")]
	[Token(Token = "0x6000235")]
	private static string Ctor(ReadOnlySpan<Char> value) { }

	[Address(RVA = "0x114399C", Offset = "0x114399C", Length = "0xF0")]
	[Token(Token = "0x6000233")]
	private static string Ctor(char c, int count) { }

	[Address(RVA = "0x1143764", Offset = "0x1143764", Length = "0x224")]
	[Token(Token = "0x6000231")]
	private static string Ctor(SByte* value, int startIndex, int length, Encoding enc) { }

	[Address(RVA = "0x11435C4", Offset = "0x11435C4", Length = "0x140")]
	[Token(Token = "0x600022E")]
	private static string Ctor(SByte* value, int startIndex, int length) { }

	[Address(RVA = "0x114346C", Offset = "0x114346C", Length = "0x154")]
	[Token(Token = "0x600022C")]
	private static string Ctor(Char* ptr, int startIndex, int length) { }

	[Address(RVA = "0x11432D8", Offset = "0x11432D8", Length = "0x190")]
	[Token(Token = "0x600022A")]
	private static string Ctor(Char[] value, int startIndex, int length) { }

	[Address(RVA = "0x1142820", Offset = "0x1142820", Length = "0x50")]
	[Token(Token = "0x600021A")]
	public bool EndsWith(char value) { }

	[Address(RVA = "0x1142558", Offset = "0x1142558", Length = "0x2C8")]
	[Token(Token = "0x6000219")]
	public bool EndsWith(string value, StringComparison comparisonType) { }

	[Address(RVA = "0x1142550", Offset = "0x1142550", Length = "0x8")]
	[Token(Token = "0x6000218")]
	public bool EndsWith(string value) { }

	[Address(RVA = "0x1142908", Offset = "0x1142908", Length = "0x2A8")]
	[Token(Token = "0x600021D")]
	public bool Equals(string value, StringComparison comparisonType) { }

	[Address(RVA = "0x11428C8", Offset = "0x11428C8", Length = "0x40")]
	[Token(Token = "0x600021C")]
	public override bool Equals(string value) { }

	[Address(RVA = "0x1142BFC", Offset = "0x1142BFC", Length = "0x2A8")]
	[Token(Token = "0x600021F")]
	public static bool Equals(string a, string b, StringComparison comparisonType) { }

	[Address(RVA = "0x1142870", Offset = "0x1142870", Length = "0x58")]
	[Token(Token = "0x600021B")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1142BB0", Offset = "0x1142BB0", Length = "0x4C")]
	[Token(Token = "0x600021E")]
	public static bool Equals(string a, string b) { }

	[Address(RVA = "0x1141828", Offset = "0x1141828", Length = "0x2C")]
	[Token(Token = "0x600020B")]
	private static bool EqualsHelper(string strA, string strB) { }

	[Address(RVA = "0x11432C4", Offset = "0x11432C4", Length = "0x4")]
	[Token(Token = "0x60002BA")]
	internal static string FastAllocateString(int length) { }

	[Address(RVA = "0x1144864", Offset = "0x1144864", Length = "0x78")]
	[Token(Token = "0x6000258")]
	private static void FillStringChecked(string dest, int destPos, string src) { }

	[Address(RVA = "0x114538C", Offset = "0x114538C", Length = "0xA8")]
	[Token(Token = "0x6000262")]
	public static string Format(string format, Object[] args) { }

	[Address(RVA = "0x1145348", Offset = "0x1145348", Length = "0x44")]
	[Token(Token = "0x6000261")]
	public static string Format(string format, object arg0, object arg1, object arg2) { }

	[Address(RVA = "0x1145304", Offset = "0x1145304", Length = "0x44")]
	[Token(Token = "0x6000260")]
	public static string Format(string format, object arg0, object arg1) { }

	[Address(RVA = "0x113B1E0", Offset = "0x113B1E0", Length = "0x44")]
	[Token(Token = "0x600025F")]
	public static string Format(string format, object arg0) { }

	[Address(RVA = "0x1145488", Offset = "0x1145488", Length = "0x58")]
	[Token(Token = "0x6000264")]
	public static string Format(IFormatProvider provider, string format, object arg0, object arg1) { }

	[Address(RVA = "0x11454E0", Offset = "0x11454E0", Length = "0x5C")]
	[Token(Token = "0x6000265")]
	public static string Format(IFormatProvider provider, string format, object arg0, object arg1, object arg2) { }

	[Address(RVA = "0x114553C", Offset = "0x114553C", Length = "0xB0")]
	[Token(Token = "0x6000266")]
	public static string Format(IFormatProvider provider, string format, Object[] args) { }

	[Address(RVA = "0x1145434", Offset = "0x1145434", Length = "0x54")]
	[Token(Token = "0x6000263")]
	public static string Format(IFormatProvider provider, string format, object arg0) { }

	[Address(RVA = "0x1145208", Offset = "0x1145208", Length = "0xFC")]
	[Token(Token = "0x6000267")]
	private static string FormatHelper(IFormatProvider provider, string format, ParamsArray args) { }

	[Address(RVA = "0x113EBCC", Offset = "0x113EBCC", Length = "0x3C")]
	[Intrinsic]
	[Token(Token = "0x60002CD")]
	public char get_Chars(int index) { }

	[Address(RVA = "0x114A008", Offset = "0x114A008", Length = "0x8")]
	[Token(Token = "0x60002B4")]
	public int get_Length() { }

	[Address(RVA = "0x1142EC0", Offset = "0x1142EC0", Length = "0x4")]
	[Token(Token = "0x6000222")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1142EC4", Offset = "0x1142EC4", Length = "0x54")]
	[Token(Token = "0x6000223")]
	internal int GetLegacyNonRandomizedHashCode() { }

	[Address(RVA = "0x1141854", Offset = "0x1141854", Length = "0x8")]
	[Token(Token = "0x600023E")]
	internal char GetRawStringData() { }

	[Address(RVA = "0x11441D4", Offset = "0x11441D4", Length = "0x8")]
	[Token(Token = "0x6000247")]
	public override TypeCode GetTypeCode() { }

	[Address(RVA = "0x1148FE4", Offset = "0x1148FE4", Length = "0xC")]
	[Token(Token = "0x6000299")]
	public int IndexOf(char value, int startIndex) { }

	[Address(RVA = "0x1148FD4", Offset = "0x1148FD4", Length = "0x10")]
	[Token(Token = "0x6000298")]
	public int IndexOf(char value) { }

	[Address(RVA = "0x1148FF0", Offset = "0x1148FF0", Length = "0xD8")]
	[Token(Token = "0x600029A")]
	public int IndexOf(char value, int startIndex, int count) { }

	[Address(RVA = "0x1149558", Offset = "0x1149558", Length = "0x10")]
	[Token(Token = "0x60002A6")]
	public int IndexOf(string value, int startIndex) { }

	[Address(RVA = "0x1148FA0", Offset = "0x1148FA0", Length = "0x10")]
	[Token(Token = "0x60002A7")]
	public int IndexOf(string value, StringComparison comparisonType) { }

	[Address(RVA = "0x1149568", Offset = "0x1149568", Length = "0x10")]
	[Token(Token = "0x60002A8")]
	public int IndexOf(string value, int startIndex, StringComparison comparisonType) { }

	[Address(RVA = "0x1149578", Offset = "0x1149578", Length = "0x354")]
	[Token(Token = "0x60002A9")]
	public int IndexOf(string value, int startIndex, int count, StringComparison comparisonType) { }

	[Address(RVA = "0x1149548", Offset = "0x1149548", Length = "0x10")]
	[Token(Token = "0x60002A5")]
	public int IndexOf(string value) { }

	[Address(RVA = "0x11490C8", Offset = "0x11490C8", Length = "0xC")]
	[Token(Token = "0x600029B")]
	public int IndexOfAny(Char[] anyOf) { }

	[Address(RVA = "0x1149338", Offset = "0x1149338", Length = "0x64")]
	[Token(Token = "0x600029F")]
	private int IndexOfAny(char value1, char value2, char value3, int startIndex, int count) { }

	[Address(RVA = "0x11492AC", Offset = "0x11492AC", Length = "0x8C")]
	[Token(Token = "0x600029E")]
	private int IndexOfAny(char value1, char value2, int startIndex, int count) { }

	[Address(RVA = "0x11492A0", Offset = "0x11492A0", Length = "0xC")]
	[Token(Token = "0x600029C")]
	public int IndexOfAny(Char[] anyOf, int startIndex) { }

	[Address(RVA = "0x11490D4", Offset = "0x11490D4", Length = "0x1CC")]
	[Token(Token = "0x600029D")]
	public int IndexOfAny(Char[] anyOf, int startIndex, int count) { }

	[Address(RVA = "0x114939C", Offset = "0x114939C", Length = "0x128")]
	[Token(Token = "0x60002A0")]
	private int IndexOfCharArray(Char[] anyOf, int startIndex, int count) { }

	[Address(RVA = "0x114A010", Offset = "0x114A010", Length = "0x110")]
	[Token(Token = "0x60002B5")]
	internal int IndexOfUnchecked(string value, int startIndex, int count) { }

	[Address(RVA = "0x114A120", Offset = "0x114A120", Length = "0x1D4")]
	[Token(Token = "0x60002B6")]
	internal int IndexOfUncheckedIgnoreCase(string value, int startIndex, int count) { }

	[Address(RVA = "0x11487B8", Offset = "0x11487B8", Length = "0xD8")]
	[Token(Token = "0x60002A1")]
	private static void InitializeProbabilisticMap(UInt32* charMap, ReadOnlySpan<Char> anyOf) { }

	[Address(RVA = "0x11455EC", Offset = "0x11455EC", Length = "0x13C")]
	[Token(Token = "0x6000268")]
	public string Insert(int startIndex, string value) { }

	[Address(RVA = "0x11488A8", Offset = "0x11488A8", Length = "0x58")]
	[Token(Token = "0x6000285")]
	private string InternalSubString(int startIndex, int length) { }

	[Address(RVA = "0x1148890", Offset = "0x1148890", Length = "0x18")]
	[Token(Token = "0x60002A3")]
	private static bool IsCharBitSet(UInt32* charMap, byte value) { }

	[Address(RVA = "0x1143EA0", Offset = "0x1143EA0", Length = "0x1C")]
	[NonVersionable]
	[Token(Token = "0x600023C")]
	public static bool IsNullOrEmpty(string value) { }

	[Address(RVA = "0x1143EBC", Offset = "0x1143EBC", Length = "0x88")]
	[Token(Token = "0x600023D")]
	public static bool IsNullOrWhiteSpace(string value) { }

	[Address(RVA = "0x1145784", Offset = "0x1145784", Length = "0x3C")]
	[Token(Token = "0x600026C")]
	public static string Join(string separator, String[] value, int startIndex, int count) { }

	[Address(RVA = "0x1145728", Offset = "0x1145728", Length = "0x5C")]
	[Token(Token = "0x6000269")]
	public static string Join(string separator, String[] value) { }

	[Address(RVA = "0x11457C0", Offset = "0x11457C0", Length = "0x4BC")]
	[Token(Token = "0x600026B")]
	public static string Join(string separator, IEnumerable<String> values) { }

	[Address(RVA = "0xF52CBC", Offset = "0xF52CBC", Length = "0x6C")]
	[Token(Token = "0x600026A")]
	public static string Join(string separator, IEnumerable<T> values) { }

	[Address(RVA = "0x1145C7C", Offset = "0x1145C7C", Length = "0x390")]
	[Token(Token = "0x600026E")]
	private static string JoinCore(Char* separator, int separatorLength, String[] value, int startIndex, int count) { }

	[Address(RVA = "0xF52D28", Offset = "0xF52D28", Length = "0x79C")]
	[Token(Token = "0x600026D")]
	private static string JoinCore(Char* separator, int separatorLength, IEnumerable<T> values) { }

	[Address(RVA = "0x1149C4C", Offset = "0x1149C4C", Length = "0x3AC")]
	[Token(Token = "0x60002B3")]
	public int LastIndexOf(string value, int startIndex, int count, StringComparison comparisonType) { }

	[Address(RVA = "0x1149FF8", Offset = "0x1149FF8", Length = "0x10")]
	[Token(Token = "0x60002B2")]
	public int LastIndexOf(string value, StringComparison comparisonType) { }

	[Address(RVA = "0x1149C3C", Offset = "0x1149C3C", Length = "0x10")]
	[Token(Token = "0x60002B1")]
	public int LastIndexOf(string value) { }

	[Address(RVA = "0x11498E4", Offset = "0x11498E4", Length = "0xE4")]
	[Token(Token = "0x60002AC")]
	public int LastIndexOf(char value, int startIndex, int count) { }

	[Address(RVA = "0x11498DC", Offset = "0x11498DC", Length = "0x8")]
	[Token(Token = "0x60002AB")]
	public int LastIndexOf(char value, int startIndex) { }

	[Address(RVA = "0x11498CC", Offset = "0x11498CC", Length = "0x10")]
	[Token(Token = "0x60002AA")]
	public int LastIndexOf(char value) { }

	[Address(RVA = "0x11499D4", Offset = "0x11499D4", Length = "0x138")]
	[Token(Token = "0x60002AF")]
	public int LastIndexOfAny(Char[] anyOf, int startIndex, int count) { }

	[Address(RVA = "0x1149B0C", Offset = "0x1149B0C", Length = "0x8")]
	[Token(Token = "0x60002AE")]
	public int LastIndexOfAny(Char[] anyOf, int startIndex) { }

	[Address(RVA = "0x11499C8", Offset = "0x11499C8", Length = "0xC")]
	[Token(Token = "0x60002AD")]
	public int LastIndexOfAny(Char[] anyOf) { }

	[Address(RVA = "0x1149B14", Offset = "0x1149B14", Length = "0x128")]
	[Token(Token = "0x60002B0")]
	private int LastIndexOfCharArray(Char[] anyOf, int startIndex, int count) { }

	[Address(RVA = "0x114A2F4", Offset = "0x114A2F4", Length = "0xDC")]
	[Token(Token = "0x60002B7")]
	internal int LastIndexOfUnchecked(string value, int startIndex, int count) { }

	[Address(RVA = "0x114A3D0", Offset = "0x114A3D0", Length = "0x1A0")]
	[Token(Token = "0x60002B8")]
	internal int LastIndexOfUncheckedIgnoreCase(string value, int startIndex, int count) { }

	[Address(RVA = "0x114749C", Offset = "0x114749C", Length = "0x2E8")]
	[Token(Token = "0x6000280")]
	private void MakeSeparatorList(ReadOnlySpan<Char> separators, ref ValueListBuilder<Int32>& sepListBuilder) { }

	[Address(RVA = "0x1148608", Offset = "0x1148608", Length = "0x1A4")]
	[Token(Token = "0x6000281")]
	private void MakeSeparatorList(string separator, ref ValueListBuilder<Int32>& sepListBuilder) { }

	[Address(RVA = "0x11483F0", Offset = "0x11483F0", Length = "0x218")]
	[Token(Token = "0x6000282")]
	private void MakeSeparatorList(String[] separators, ref ValueListBuilder<Int32>& sepListBuilder, ref ValueListBuilder<Int32>& lengthListBuilder) { }

	[Address(RVA = "0x114A680", Offset = "0x114A680", Length = "0x8")]
	[Token(Token = "0x60002BC")]
	private static void memcpy(Byte* dest, Byte* src, int size) { }

	[Address(RVA = "0x114A6B4", Offset = "0x114A6B4", Length = "0xC")]
	[Token(Token = "0x60002C2")]
	internal static void memcpy_aligned_1(Byte* dest, Byte* src, int size) { }

	[Address(RVA = "0x114A6C0", Offset = "0x114A6C0", Length = "0xC")]
	[Token(Token = "0x60002C3")]
	internal static void memcpy_aligned_2(Byte* dest, Byte* src, int size) { }

	[Address(RVA = "0x114A6CC", Offset = "0x114A6CC", Length = "0xC")]
	[Token(Token = "0x60002C4")]
	internal static void memcpy_aligned_4(Byte* dest, Byte* src, int size) { }

	[Address(RVA = "0x114A6D8", Offset = "0x114A6D8", Length = "0xC")]
	[Token(Token = "0x60002C5")]
	internal static void memcpy_aligned_8(Byte* dest, Byte* src, int size) { }

	[Address(RVA = "0x114A5C0", Offset = "0x114A5C0", Length = "0xC0")]
	[Token(Token = "0x60002BB")]
	private static void memset(Byte* dest, int val, int len) { }

	[Address(RVA = "0x11447FC", Offset = "0x11447FC", Length = "0x68")]
	[Token(Token = "0x6000257")]
	public string Normalize(NormalizationForm normalizationForm) { }

	[Address(RVA = "0x1142EA4", Offset = "0x1142EA4", Length = "0x4")]
	[Token(Token = "0x6000220")]
	public static bool op_Equality(string a, string b) { }

	[Address(RVA = "0x1143B38", Offset = "0x1143B38", Length = "0x50")]
	[Token(Token = "0x6000237")]
	public static ReadOnlySpan<Char> op_Implicit(string value) { }

	[Address(RVA = "0x1142EA8", Offset = "0x1142EA8", Length = "0x18")]
	[Token(Token = "0x6000221")]
	public static bool op_Inequality(string a, string b) { }

	[Address(RVA = "0x114600C", Offset = "0x114600C", Length = "0x1F0")]
	[Token(Token = "0x600026F")]
	public string PadLeft(int totalWidth, char paddingChar) { }

	[Address(RVA = "0x11461FC", Offset = "0x11461FC", Length = "0x22C")]
	[Token(Token = "0x6000270")]
	public string PadRight(int totalWidth, char paddingChar) { }

	[Address(RVA = "0x11465AC", Offset = "0x11465AC", Length = "0xB8")]
	[Token(Token = "0x6000272")]
	public string Remove(int startIndex) { }

	[Address(RVA = "0x1146428", Offset = "0x1146428", Length = "0x184")]
	[Token(Token = "0x6000271")]
	public string Remove(int startIndex, int count) { }

	[Address(RVA = "0x114688C", Offset = "0x114688C", Length = "0x318")]
	[Token(Token = "0x6000274")]
	public string Replace(string oldValue, string newValue) { }

	[Address(RVA = "0x11467B4", Offset = "0x11467B4", Length = "0xD8")]
	[Token(Token = "0x6000273")]
	public string Replace(char oldChar, char newChar) { }

	[Address(RVA = "0x1146BA4", Offset = "0x1146BA4", Length = "0x3D4")]
	[Token(Token = "0x6000275")]
	private string ReplaceHelper(int oldValueLength, string newValue, ReadOnlySpan<Int32> indices) { }

	[Address(RVA = "0x1149528", Offset = "0x1149528", Length = "0x20")]
	[Token(Token = "0x60002A4")]
	private static void SetCharBit(UInt32* charMap, byte value) { }

	[Address(RVA = "0x1148174", Offset = "0x1148174", Length = "0x14")]
	[Token(Token = "0x600027B")]
	public String[] Split(String[] separator, StringSplitOptions options) { }

	[Address(RVA = "0x1146F78", Offset = "0x1146F78", Length = "0x60")]
	[Token(Token = "0x6000276")]
	public String[] Split(char separator, StringSplitOptions options = 0) { }

	[Address(RVA = "0x11473B0", Offset = "0x11473B0", Length = "0x74")]
	[Token(Token = "0x6000277")]
	public String[] Split(Char[] separator) { }

	[Address(RVA = "0x1147424", Offset = "0x1147424", Length = "0x78")]
	[Token(Token = "0x6000278")]
	public String[] Split(Char[] separator, StringSplitOptions options) { }

	[Address(RVA = "0x1147BD8", Offset = "0x1147BD8", Length = "0x34")]
	[Token(Token = "0x600027A")]
	public String[] Split(string separator, StringSplitOptions options = 0) { }

	[Address(RVA = "0x1146FD8", Offset = "0x1146FD8", Length = "0x3D8")]
	[Token(Token = "0x6000279")]
	private String[] SplitInternal(ReadOnlySpan<Char> separators, int count, StringSplitOptions options) { }

	[Address(RVA = "0x1147C0C", Offset = "0x1147C0C", Length = "0x568")]
	[Token(Token = "0x600027C")]
	private String[] SplitInternal(string separator, String[] separators, int count, StringSplitOptions options) { }

	[Address(RVA = "0x1148188", Offset = "0x1148188", Length = "0x268")]
	[Token(Token = "0x600027D")]
	private String[] SplitInternal(string separator, int count, StringSplitOptions options) { }

	[Address(RVA = "0x1147784", Offset = "0x1147784", Length = "0x1C8")]
	[Token(Token = "0x600027E")]
	private String[] SplitKeepEmptyEntries(ReadOnlySpan<Int32> sepList, ReadOnlySpan<Int32> lengthList, int defaultLength, int count) { }

	[Address(RVA = "0x114794C", Offset = "0x114794C", Length = "0x28C")]
	[Token(Token = "0x600027F")]
	private String[] SplitOmitEmptyEntries(ReadOnlySpan<Int32> sepList, ReadOnlySpan<Int32> lengthList, int defaultLength, int count) { }

	[Address(RVA = "0x1142F70", Offset = "0x1142F70", Length = "0x2E0")]
	[Token(Token = "0x6000225")]
	public bool StartsWith(string value, StringComparison comparisonType) { }

	[Address(RVA = "0x1142F18", Offset = "0x1142F18", Length = "0x58")]
	[Token(Token = "0x6000224")]
	public bool StartsWith(string value) { }

	[Address(RVA = "0x114A570", Offset = "0x114A570", Length = "0x50")]
	[Token(Token = "0x60002B9")]
	internal bool StartsWithOrdinalUnchecked(string value) { }

	[Address(RVA = "0x1146664", Offset = "0x1146664", Length = "0x150")]
	[Token(Token = "0x6000284")]
	public string Substring(int startIndex, int length) { }

	[Address(RVA = "0x11487AC", Offset = "0x11487AC", Length = "0xC")]
	[Token(Token = "0x6000283")]
	public string Substring(int startIndex) { }

	[Address(RVA = "0x1144018", Offset = "0x1144018", Length = "0x5C")]
	[Token(Token = "0x6000244")]
	private override IEnumerator<Char> System.Collections.Generic.IEnumerable<System.Char>.GetEnumerator() { }

	[Address(RVA = "0x1144074", Offset = "0x1144074", Length = "0x5C")]
	[Token(Token = "0x6000245")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0x11441DC", Offset = "0x11441DC", Length = "0x68")]
	[Token(Token = "0x6000248")]
	private override bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	[Address(RVA = "0x1144314", Offset = "0x1144314", Length = "0x68")]
	[Token(Token = "0x600024B")]
	private override byte System.IConvertible.ToByte(IFormatProvider provider) { }

	[Address(RVA = "0x1144244", Offset = "0x1144244", Length = "0x68")]
	[Token(Token = "0x6000249")]
	private override char System.IConvertible.ToChar(IFormatProvider provider) { }

	[Address(RVA = "0x1144724", Offset = "0x1144724", Length = "0x68")]
	[Token(Token = "0x6000255")]
	private override DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	[Address(RVA = "0x11446BC", Offset = "0x11446BC", Length = "0x68")]
	[Token(Token = "0x6000254")]
	private override decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	[Address(RVA = "0x1144654", Offset = "0x1144654", Length = "0x68")]
	[Token(Token = "0x6000253")]
	private override double System.IConvertible.ToDouble(IFormatProvider provider) { }

	[Address(RVA = "0x114437C", Offset = "0x114437C", Length = "0x68")]
	[Token(Token = "0x600024C")]
	private override short System.IConvertible.ToInt16(IFormatProvider provider) { }

	[Address(RVA = "0x114444C", Offset = "0x114444C", Length = "0x68")]
	[Token(Token = "0x600024E")]
	private override int System.IConvertible.ToInt32(IFormatProvider provider) { }

	[Address(RVA = "0x114451C", Offset = "0x114451C", Length = "0x68")]
	[Token(Token = "0x6000250")]
	private override long System.IConvertible.ToInt64(IFormatProvider provider) { }

	[Address(RVA = "0x11442AC", Offset = "0x11442AC", Length = "0x68")]
	[Token(Token = "0x600024A")]
	private override sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	[Address(RVA = "0x11445EC", Offset = "0x11445EC", Length = "0x68")]
	[Token(Token = "0x6000252")]
	private override float System.IConvertible.ToSingle(IFormatProvider provider) { }

	[Address(RVA = "0x114478C", Offset = "0x114478C", Length = "0x70")]
	[Token(Token = "0x6000256")]
	private override object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	[Address(RVA = "0x11443E4", Offset = "0x11443E4", Length = "0x68")]
	[Token(Token = "0x600024D")]
	private override ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	[Address(RVA = "0x11444B4", Offset = "0x11444B4", Length = "0x68")]
	[Token(Token = "0x600024F")]
	private override uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	[Address(RVA = "0x1144584", Offset = "0x1144584", Length = "0x68")]
	[Token(Token = "0x6000251")]
	private override ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	[Address(RVA = "0x1143DAC", Offset = "0x1143DAC", Length = "0xF4")]
	[Token(Token = "0x600023B")]
	public Char[] ToCharArray() { }

	[Address(RVA = "0x1148900", Offset = "0x1148900", Length = "0x7C")]
	[Token(Token = "0x6000286")]
	public string ToLower() { }

	[Address(RVA = "0x114897C", Offset = "0x114897C", Length = "0x84")]
	[Token(Token = "0x6000287")]
	public string ToLower(CultureInfo culture) { }

	[Address(RVA = "0x1148A00", Offset = "0x1148A00", Length = "0x7C")]
	[Token(Token = "0x6000288")]
	public string ToLowerInvariant() { }

	[Address(RVA = "0x1144014", Offset = "0x1144014", Length = "0x4")]
	[Token(Token = "0x6000243")]
	public override string ToString(IFormatProvider provider) { }

	[Address(RVA = "0x1144010", Offset = "0x1144010", Length = "0x4")]
	[Token(Token = "0x6000242")]
	public virtual string ToString() { }

	[Address(RVA = "0x1148A7C", Offset = "0x1148A7C", Length = "0x7C")]
	[Token(Token = "0x6000289")]
	public string ToUpper() { }

	[Address(RVA = "0x1148AF8", Offset = "0x1148AF8", Length = "0x84")]
	[Token(Token = "0x600028A")]
	public string ToUpper(CultureInfo culture) { }

	[Address(RVA = "0x1148B7C", Offset = "0x1148B7C", Length = "0x7C")]
	[Token(Token = "0x600028B")]
	public string ToUpperInvariant() { }

	[Address(RVA = "0x1148D18", Offset = "0x1148D18", Length = "0x20")]
	[Token(Token = "0x600028D")]
	public string Trim(char trimChar) { }

	[Address(RVA = "0x1148E9C", Offset = "0x1148E9C", Length = "0x2C")]
	[Token(Token = "0x600028E")]
	public string Trim(Char[] trimChars) { }

	[Address(RVA = "0x1148BF8", Offset = "0x1148BF8", Length = "0x8")]
	[Token(Token = "0x600028C")]
	public string Trim() { }

	[Address(RVA = "0x1148EF4", Offset = "0x1148EF4", Length = "0x8")]
	[Token(Token = "0x6000290")]
	public string TrimEnd() { }

	[Address(RVA = "0x1148EFC", Offset = "0x1148EFC", Length = "0x20")]
	[Token(Token = "0x6000291")]
	public string TrimEnd(char trimChar) { }

	[Address(RVA = "0x1148F1C", Offset = "0x1148F1C", Length = "0x2C")]
	[Token(Token = "0x6000292")]
	public string TrimEnd(Char[] trimChars) { }

	[Address(RVA = "0x1148D38", Offset = "0x1148D38", Length = "0x164")]
	[Token(Token = "0x6000294")]
	private string TrimHelper(Char* trimChars, int trimCharsLength, TrimType trimType) { }

	[Address(RVA = "0x1148EC8", Offset = "0x1148EC8", Length = "0x2C")]
	[Token(Token = "0x600028F")]
	public string TrimStart(Char[] trimChars) { }

	[Address(RVA = "0x1148C00", Offset = "0x1148C00", Length = "0x118")]
	[Token(Token = "0x6000293")]
	private string TrimWhiteSpaceHelper(TrimType trimType) { }

	[Address(RVA = "0x11440D0", Offset = "0x11440D0", Length = "0x104")]
	[Token(Token = "0x6000246")]
	internal static int wcslen(Char* ptr) { }

	[Address(RVA = "0x11432C8", Offset = "0x11432C8", Length = "0xC")]
	[Token(Token = "0x6000241")]
	internal static void wstrcpy(Char* dmem, Char* smem, int charCount) { }

}

