namespace System.Globalization;

[Token(Token = "0x2000510")]
public class CompareInfo : IDeserializationCallback
{
	[Token(Token = "0x4001447")]
	private const CompareOptions ValidIndexMaskOffFlags = -32; //Field offset: 0x0
	[Token(Token = "0x4001448")]
	private const CompareOptions ValidCompareMaskOffFlags = -536870944; //Field offset: 0x0
	[Token(Token = "0x4001449")]
	private const CompareOptions ValidHashCodeOfStringMaskOffFlags = -32; //Field offset: 0x0
	[Token(Token = "0x400144A")]
	private const CompareOptions ValidSortkeyCtorMaskOffFlags = -536870944; //Field offset: 0x0
	[Token(Token = "0x400144B")]
	internal static readonly CompareInfo Invariant; //Field offset: 0x0
	[Token(Token = "0x4001451")]
	private static Dictionary<String, ISimpleCollator> collators; //Field offset: 0x8
	[Token(Token = "0x4001452")]
	private static bool managedCollation; //Field offset: 0x10
	[Token(Token = "0x4001453")]
	private static bool managedCollationChecked; //Field offset: 0x11
	[FieldOffset(Offset = "0x10")]
	[OptionalField(VersionAdded = 2)]
	[Token(Token = "0x400144C")]
	private string m_name; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400144D")]
	private string _sortName; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[OptionalField(VersionAdded = 3)]
	[Token(Token = "0x400144E")]
	private SortVersion m_SortVersion; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400144F")]
	private int culture; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4001450")]
	private ISimpleCollator collator; //Field offset: 0x30

	[Token(Token = "0x17000530")]
	public override string Name
	{
		[Address(RVA = "0x11F958C", Offset = "0x11F958C", Length = "0x8C")]
		[Token(Token = "0x600252C")]
		 get { } //Length: 140
	}

	[Token(Token = "0x17000531")]
	private static bool UseManagedCollation
	{
		[Address(RVA = "0x11FC50C", Offset = "0x11FC50C", Length = "0x14C")]
		[Token(Token = "0x6002543")]
		private get { } //Length: 332
	}

	[Address(RVA = "0x11FCFBC", Offset = "0x11FCFBC", Length = "0x88")]
	[Token(Token = "0x600255B")]
	private static CompareInfo() { }

	[Address(RVA = "0x11FD044", Offset = "0x11FD044", Length = "0x38")]
	[Token(Token = "0x600255C")]
	internal CompareInfo() { }

	[Address(RVA = "0x11F9348", Offset = "0x11F9348", Length = "0x34")]
	[Token(Token = "0x6002525")]
	internal CompareInfo(CultureInfo culture) { }

	[Address(RVA = "0x11F9628", Offset = "0x11F9628", Length = "0x2A0")]
	[Token(Token = "0x600252E")]
	public override int Compare(string string1, string string2, CompareOptions options) { }

	[Address(RVA = "0x11F9618", Offset = "0x11F9618", Length = "0x10")]
	[Token(Token = "0x600252D")]
	public override int Compare(string string1, string string2) { }

	[Address(RVA = "0x11FA1B4", Offset = "0x11FA1B4", Length = "0x528")]
	[Token(Token = "0x6002531")]
	public override int Compare(string string1, int offset1, int length1, string string2, int offset2, int length2, CompareOptions options) { }

	[Address(RVA = "0x11F9BB8", Offset = "0x11F9BB8", Length = "0x36C")]
	[Token(Token = "0x600252F")]
	internal int Compare(ReadOnlySpan<Char> string1, string string2, CompareOptions options) { }

	[Address(RVA = "0x11F9F88", Offset = "0x11F9F88", Length = "0x13C")]
	[Token(Token = "0x6002530")]
	internal int CompareOptionIgnoreCase(ReadOnlySpan<Char> string1, ReadOnlySpan<Char> string2) { }

	[Address(RVA = "0x11F98C8", Offset = "0x11F98C8", Length = "0x1F4")]
	[Token(Token = "0x6002533")]
	internal static int CompareOrdinalIgnoreCase(ReadOnlySpan<Char> strA, ReadOnlySpan<Char> strB) { }

	[Address(RVA = "0x11FA6DC", Offset = "0x11FA6DC", Length = "0x174")]
	[Token(Token = "0x6002532")]
	internal static int CompareOrdinalIgnoreCase(string strA, int indexA, int lengthA, string strB, int indexB, int lengthB) { }

	[Address(RVA = "0x11FA0C4", Offset = "0x11FA0C4", Length = "0xF0")]
	[Token(Token = "0x6002555")]
	private int CompareString(ReadOnlySpan<Char> string1, ReadOnlySpan<Char> string2, CompareOptions options) { }

	[Address(RVA = "0x11F9F24", Offset = "0x11F9F24", Length = "0x64")]
	[Token(Token = "0x6002554")]
	private int CompareString(ReadOnlySpan<Char> string1, string string2, CompareOptions options) { }

	[Address(RVA = "0x11FA850", Offset = "0x11FA850", Length = "0x180")]
	[Token(Token = "0x600254F")]
	private static int CompareStringOrdinalIgnoreCase(Char* pString1, int length1, Char* pString2, int length2) { }

	[Address(RVA = "0x11FBB64", Offset = "0x11FBB64", Length = "0xB8")]
	[Token(Token = "0x6002556")]
	private SortKey CreateSortKey(string source, CompareOptions options) { }

	[Address(RVA = "0x11FC978", Offset = "0x11FC978", Length = "0x138")]
	[Token(Token = "0x6002545")]
	private SortKey CreateSortKeyCore(string source, CompareOptions options) { }

	[Address(RVA = "0x11FAF8C", Offset = "0x11FAF8C", Length = "0x170")]
	[Token(Token = "0x6002558")]
	private bool EndsWith(string source, string suffix, CompareOptions options) { }

	[Address(RVA = "0x11FB100", Offset = "0x11FB100", Length = "0x60")]
	[Token(Token = "0x6002559")]
	private bool EndsWith(ReadOnlySpan<Char> source, ReadOnlySpan<Char> suffix, CompareOptions options) { }

	[Address(RVA = "0x11FBC1C", Offset = "0x11FBC1C", Length = "0xB4")]
	[Token(Token = "0x600253D")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x11F958C", Offset = "0x11F958C", Length = "0x8C")]
	[Token(Token = "0x600252C")]
	public override string get_Name() { }

	[Address(RVA = "0x11FC50C", Offset = "0x11FC50C", Length = "0x14C")]
	[Token(Token = "0x6002543")]
	private static bool get_UseManagedCollation() { }

	[Address(RVA = "0x11FC658", Offset = "0x11FC658", Length = "0x320")]
	[Token(Token = "0x6002544")]
	private ISimpleCollator GetCollator() { }

	[Address(RVA = "0x11F9394", Offset = "0x11F9394", Length = "0xB8")]
	[Token(Token = "0x6002526")]
	public static CompareInfo GetCompareInfo(string name) { }

	[Address(RVA = "0x11FC3AC", Offset = "0x11FC3AC", Length = "0x100")]
	[Token(Token = "0x6002541")]
	public override int GetHashCode(string source, CompareOptions options) { }

	[Address(RVA = "0x11FBCD0", Offset = "0x11FBCD0", Length = "0x28")]
	[Token(Token = "0x600253E")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x11FC1E0", Offset = "0x11FC1E0", Length = "0x1A0")]
	[Token(Token = "0x6002540")]
	internal int GetHashCodeOfString(string source, CompareOptions options) { }

	[Address(RVA = "0x11FC380", Offset = "0x11FC380", Length = "0x2C")]
	[Token(Token = "0x600255A")]
	internal int GetHashCodeOfStringCore(string source, CompareOptions options) { }

	[Address(RVA = "0x11FBCF8", Offset = "0x11FBCF8", Length = "0x4E8")]
	[Token(Token = "0x600253F")]
	internal static int GetIgnoreCaseHash(string source) { }

	[Address(RVA = "0x11FBA9C", Offset = "0x11FBA9C", Length = "0xC8")]
	[Token(Token = "0x600253C")]
	public override SortKey GetSortKey(string source, CompareOptions options) { }

	[Address(RVA = "0x11FB1C8", Offset = "0x11FB1C8", Length = "0x2C0")]
	[Token(Token = "0x6002538")]
	public override int IndexOf(string source, string value, int startIndex, int count, CompareOptions options) { }

	[Address(RVA = "0x11FB160", Offset = "0x11FB160", Length = "0x68")]
	[Token(Token = "0x6002537")]
	public override int IndexOf(string source, string value, CompareOptions options) { }

	[Address(RVA = "0x11FB5A0", Offset = "0x11FB5A0", Length = "0x30")]
	[Token(Token = "0x6002553")]
	private int IndexOfCore(string source, string target, int startIndex, int count, CompareOptions options, Int32* matchLengthPtr) { }

	[Address(RVA = "0x11FB488", Offset = "0x11FB488", Length = "0x118")]
	[Token(Token = "0x6002539")]
	internal int IndexOfOrdinal(string source, string value, int startIndex, int count, bool ignoreCase) { }

	[Address(RVA = "0x11FB5D0", Offset = "0x11FB5D0", Length = "0x2C")]
	[Token(Token = "0x6002550")]
	internal static int IndexOfOrdinalCore(string source, string value, int startIndex, int count, bool ignoreCase) { }

	[Address(RVA = "0x11F937C", Offset = "0x11F937C", Length = "0x18")]
	[Token(Token = "0x600254E")]
	private void InitSort(CultureInfo culture) { }

	[Address(RVA = "0x11FCE00", Offset = "0x11FCE00", Length = "0xB4")]
	[Token(Token = "0x600254B")]
	private static int internal_compare(string str1, int offset1, int length1, string str2, int offset2, int length2, CompareOptions options) { }

	[Address(RVA = "0x11FCFB4", Offset = "0x11FCFB4", Length = "0x4")]
	[Token(Token = "0x600254A")]
	private static int internal_compare_icall(Char* str1, int length1, Char* str2, int length2, CompareOptions options) { }

	[Address(RVA = "0x11FCEB4", Offset = "0x11FCEB4", Length = "0x100")]
	[Token(Token = "0x6002548")]
	private int internal_compare_managed(string str1, int offset1, int length1, string str2, int offset2, int length2, CompareOptions options) { }

	[Address(RVA = "0x11F9ABC", Offset = "0x11F9ABC", Length = "0xFC")]
	[Token(Token = "0x6002547")]
	private int internal_compare_switch(string str1, int offset1, int length1, string str2, int offset2, int length2, CompareOptions options) { }

	[Address(RVA = "0x11FCC04", Offset = "0x11FCC04", Length = "0xB4")]
	[Token(Token = "0x600254D")]
	private static int internal_index(string source, int sindex, int count, string value, bool first) { }

	[Address(RVA = "0x11FCFB8", Offset = "0x11FCFB8", Length = "0x4")]
	[Token(Token = "0x600254C")]
	private static int internal_index_icall(Char* source, int sindex, int count, Char* value, int value_length, bool first) { }

	[Address(RVA = "0x11FCCB8", Offset = "0x11FCCB8", Length = "0x148")]
	[Token(Token = "0x6002549")]
	private int internal_index_managed(string s1, int sindex, int count, string s2, CompareOptions opt, bool first) { }

	[Address(RVA = "0x11FCAB0", Offset = "0x11FCAB0", Length = "0x154")]
	[Token(Token = "0x6002546")]
	private int internal_index_switch(string s1, int sindex, int count, string s2, CompareOptions opt, bool first) { }

	[Address(RVA = "0x11F90AC", Offset = "0x11F90AC", Length = "0x29C")]
	[Token(Token = "0x6002524")]
	private SortKey InvariantCreateSortKey(string source, CompareOptions options) { }

	[Address(RVA = "0x11F8BC0", Offset = "0x11F8BC0", Length = "0x400")]
	[Token(Token = "0x6002522")]
	private static int InvariantFindString(Char* source, int sourceCount, Char* value, int valueCount, bool ignoreCase, bool start) { }

	[Address(RVA = "0x11F8AF4", Offset = "0x11F8AF4", Length = "0xCC")]
	[Token(Token = "0x6002520")]
	internal static int InvariantIndexOf(string source, string value, int startIndex, int count, bool ignoreCase) { }

	[Address(RVA = "0x11F8FC0", Offset = "0x11F8FC0", Length = "0xD4")]
	[Token(Token = "0x6002521")]
	internal static int InvariantLastIndexOf(string source, string value, int startIndex, int count, bool ignoreCase) { }

	[Address(RVA = "0x11F9094", Offset = "0x11F9094", Length = "0x18")]
	[Token(Token = "0x6002523")]
	private static char InvariantToUpper(char c) { }

	[Address(RVA = "0x11FA9D0", Offset = "0x11FA9D0", Length = "0x224")]
	[Token(Token = "0x6002534")]
	public override bool IsPrefix(string source, string prefix, CompareOptions options) { }

	[Address(RVA = "0x11FB0FC", Offset = "0x11FB0FC", Length = "0x4")]
	[Token(Token = "0x6002536")]
	internal bool IsSuffix(ReadOnlySpan<Char> source, ReadOnlySpan<Char> suffix, CompareOptions options) { }

	[Address(RVA = "0x11FAD68", Offset = "0x11FAD68", Length = "0x224")]
	[Token(Token = "0x6002535")]
	public override bool IsSuffix(string source, string suffix, CompareOptions options) { }

	[Address(RVA = "0x11FB5FC", Offset = "0x11FB5FC", Length = "0x344")]
	[Token(Token = "0x600253A")]
	public override int LastIndexOf(string source, string value, int startIndex, int count, CompareOptions options) { }

	[Address(RVA = "0x11FBA58", Offset = "0x11FBA58", Length = "0x18")]
	[Token(Token = "0x6002552")]
	private int LastIndexOfCore(string source, string target, int startIndex, int count, CompareOptions options) { }

	[Address(RVA = "0x11FB940", Offset = "0x11FB940", Length = "0x118")]
	[Token(Token = "0x600253B")]
	internal int LastIndexOfOrdinal(string source, string value, int startIndex, int count, bool ignoreCase) { }

	[Address(RVA = "0x11FBA70", Offset = "0x11FBA70", Length = "0x2C")]
	[Token(Token = "0x6002551")]
	internal static int LastIndexOfOrdinalCore(string source, string value, int startIndex, int count, bool ignoreCase) { }

	[Address(RVA = "0x11F94FC", Offset = "0x11F94FC", Length = "0x4")]
	[OnDeserialized]
	[Token(Token = "0x6002529")]
	private void OnDeserialized(StreamingContext ctx) { }

	[Address(RVA = "0x11F9458", Offset = "0x11F9458", Length = "0xA4")]
	[Token(Token = "0x600252A")]
	private void OnDeserialized() { }

	[Address(RVA = "0x11F944C", Offset = "0x11F944C", Length = "0x8")]
	[OnDeserializing]
	[Token(Token = "0x6002527")]
	private void OnDeserializing(StreamingContext ctx) { }

	[Address(RVA = "0x11F9500", Offset = "0x11F9500", Length = "0x8C")]
	[OnSerializing]
	[Token(Token = "0x600252B")]
	private void OnSerializing(StreamingContext ctx) { }

	[Address(RVA = "0x11FABF4", Offset = "0x11FABF4", Length = "0x174")]
	[Token(Token = "0x6002557")]
	private bool StartsWith(string source, string prefix, CompareOptions options) { }

	[Address(RVA = "0x11F9454", Offset = "0x11F9454", Length = "0x4")]
	[Token(Token = "0x6002528")]
	private override void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	[Address(RVA = "0x11FC4AC", Offset = "0x11FC4AC", Length = "0x60")]
	[Token(Token = "0x6002542")]
	public virtual string ToString() { }

}

