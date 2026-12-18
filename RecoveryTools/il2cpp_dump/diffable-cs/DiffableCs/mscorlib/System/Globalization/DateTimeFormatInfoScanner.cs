namespace System.Globalization;

[Token(Token = "0x200051A")]
internal class DateTimeFormatInfoScanner
{
	[Token(Token = "0x200051B")]
	private enum FoundDatePattern
	{
		None = 0,
		FoundYearPatternFlag = 1,
		FoundMonthPatternFlag = 2,
		FoundDayPatternFlag = 4,
		FoundYMDPatternFlag = 7,
	}

	[Token(Token = "0x40014EE")]
	private static Dictionary<String, String> s_knownWords; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40014ED")]
	internal List<String> m_dateWords; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40014EF")]
	private FoundDatePattern _ymdFlags; //Field offset: 0x18

	[Token(Token = "0x1700056A")]
	private static Dictionary<String, String> KnownWords
	{
		[Address(RVA = "0x1202ED4", Offset = "0x1202ED4", Length = "0x3DC")]
		[Token(Token = "0x60025C7")]
		private get { } //Length: 988
	}

	[Address(RVA = "0x1201EEC", Offset = "0x1201EEC", Length = "0x7C")]
	[Token(Token = "0x60025D6")]
	public DateTimeFormatInfoScanner() { }

	[Address(RVA = "0x120338C", Offset = "0x120338C", Length = "0x23C")]
	[Token(Token = "0x60025C9")]
	internal void AddDateWordOrPostfix(string formatPostfix, string str) { }

	[Address(RVA = "0x12036D8", Offset = "0x12036D8", Length = "0x1D8")]
	[Token(Token = "0x60025CA")]
	internal int AddDateWords(string pattern, int index, string formatPostfix) { }

	[Address(RVA = "0x12035C8", Offset = "0x12035C8", Length = "0x110")]
	[Token(Token = "0x60025CC")]
	internal void AddIgnorableSymbols(string text) { }

	[Address(RVA = "0x1203C14", Offset = "0x1203C14", Length = "0x250")]
	[Token(Token = "0x60025D5")]
	private static bool ArrayElementsBeginWithDigit(String[] array) { }

	[Address(RVA = "0x1203E64", Offset = "0x1203E64", Length = "0x354")]
	[Token(Token = "0x60025D4")]
	private static bool ArrayElementsHaveSpace(String[] array) { }

	[Address(RVA = "0x1203B64", Offset = "0x1203B64", Length = "0xB0")]
	[Token(Token = "0x60025D3")]
	private static bool EqualStringArrays(String[] array1, String[] array2) { }

	[Address(RVA = "0x1202ED4", Offset = "0x1202ED4", Length = "0x3DC")]
	[Token(Token = "0x60025C7")]
	private static Dictionary<String, String> get_KnownWords() { }

	[Address(RVA = "0x1201F68", Offset = "0x1201F68", Length = "0x2A0")]
	[Token(Token = "0x60025CE")]
	internal String[] GetDateWordsOfDTFI(DateTimeFormatInfo dtfi) { }

	[Address(RVA = "0x12003BC", Offset = "0x12003BC", Length = "0x40")]
	[Token(Token = "0x60025CF")]
	internal static FORMATFLAGS GetFormatFlagGenitiveMonth(String[] monthNames, String[] genitveMonthNames, String[] abbrevMonthNames, String[] genetiveAbbrevMonthNames) { }

	[Address(RVA = "0x12004D4", Offset = "0x12004D4", Length = "0x10")]
	[Token(Token = "0x60025D2")]
	internal static FORMATFLAGS GetFormatFlagUseHebrewCalendar(int calID) { }

	[Address(RVA = "0x12004A4", Offset = "0x12004A4", Length = "0x30")]
	[Token(Token = "0x60025D1")]
	internal static FORMATFLAGS GetFormatFlagUseSpaceInDayNames(String[] dayNames, String[] abbrevDayNames) { }

	[Address(RVA = "0x12003FC", Offset = "0x12003FC", Length = "0xA8")]
	[Token(Token = "0x60025D0")]
	internal static FORMATFLAGS GetFormatFlagUseSpaceInMonthNames(String[] monthNames, String[] genitveMonthNames, String[] abbrevMonthNames, String[] genetiveAbbrevMonthNames) { }

	[Address(RVA = "0x1203934", Offset = "0x1203934", Length = "0x230")]
	[Token(Token = "0x60025CD")]
	internal void ScanDateWord(string pattern) { }

	[Address(RVA = "0x12038B0", Offset = "0x12038B0", Length = "0x84")]
	[Token(Token = "0x60025CB")]
	internal static int ScanRepeatChar(string pattern, char ch, int index, out int count) { }

	[Address(RVA = "0x12032B0", Offset = "0x12032B0", Length = "0xDC")]
	[Token(Token = "0x60025C8")]
	internal static int SkipWhiteSpacesAndNonLetter(string pattern, int currentIndex) { }

}

