namespace System.Globalization;

[Token(Token = "0x2000529")]
internal static class TimeSpanParse
{
	[Token(Token = "0x200052A")]
	private enum ParseFailureKind
	{
		None = 0,
		ArgumentNull = 1,
		Format = 2,
		FormatWithParameter = 3,
		Overflow = 4,
	}

	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
	[Token(Token = "0x2000531")]
	private struct StringParser
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400157E")]
		private ReadOnlySpan<Char> _str; //Field offset: 0x0
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400157F")]
		private char _ch; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001580")]
		private int _pos; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001581")]
		private int _len; //Field offset: 0x18

		[Address(RVA = "0x120B6F8", Offset = "0x120B6F8", Length = "0x48")]
		[Token(Token = "0x600261C")]
		internal void NextChar() { }

		[Address(RVA = "0x120B740", Offset = "0x120B740", Length = "0x60")]
		[Token(Token = "0x600261D")]
		internal char NextNonDigit() { }

		[Address(RVA = "0x120B988", Offset = "0x120B988", Length = "0x10C")]
		[Token(Token = "0x600261F")]
		internal bool ParseInt(int max, out int i, ref TimeSpanResult result) { }

		[Address(RVA = "0x120B7D0", Offset = "0x120B7D0", Length = "0x1B8")]
		[Token(Token = "0x6002620")]
		internal bool ParseTime(out long time, ref TimeSpanResult result) { }

		[Address(RVA = "0x120B7A0", Offset = "0x120B7A0", Length = "0x30")]
		[Token(Token = "0x6002621")]
		internal void SkipBlanks() { }

		[Address(RVA = "0x120B224", Offset = "0x120B224", Length = "0x1E0")]
		[Token(Token = "0x600261E")]
		internal bool TryParse(ReadOnlySpan<Char> input, ref TimeSpanResult result) { }

	}

	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
	[Token(Token = "0x200052F")]
	private struct TimeSpanRawInfo
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001567")]
		internal TTT _lastSeenTTT; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4001568")]
		internal int _tokenCount; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001569")]
		internal int _sepCount; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400156A")]
		internal int _numCount; //Field offset: 0xC
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400156B")]
		private FormatLiterals _posLoc; //Field offset: 0x10
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400156C")]
		private FormatLiterals _negLoc; //Field offset: 0x38
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400156D")]
		private bool _posLocInit; //Field offset: 0x60
		[FieldOffset(Offset = "0x61")]
		[Token(Token = "0x400156E")]
		private bool _negLocInit; //Field offset: 0x61
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x400156F")]
		private string _fullPosPattern; //Field offset: 0x68
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4001570")]
		private string _fullNegPattern; //Field offset: 0x70
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4001571")]
		internal TimeSpanToken _numbers0; //Field offset: 0x78
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x4001572")]
		internal TimeSpanToken _numbers1; //Field offset: 0x98
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x4001573")]
		internal TimeSpanToken _numbers2; //Field offset: 0xB8
		[FieldOffset(Offset = "0xD8")]
		[Token(Token = "0x4001574")]
		internal TimeSpanToken _numbers3; //Field offset: 0xD8
		[FieldOffset(Offset = "0xF8")]
		[Token(Token = "0x4001575")]
		internal TimeSpanToken _numbers4; //Field offset: 0xF8
		[FieldOffset(Offset = "0x118")]
		[Token(Token = "0x4001576")]
		internal ReadOnlySpan<Char> _literals0; //Field offset: 0x118
		[FieldOffset(Offset = "0x128")]
		[Token(Token = "0x4001577")]
		internal ReadOnlySpan<Char> _literals1; //Field offset: 0x128
		[FieldOffset(Offset = "0x138")]
		[Token(Token = "0x4001578")]
		internal ReadOnlySpan<Char> _literals2; //Field offset: 0x138
		[FieldOffset(Offset = "0x148")]
		[Token(Token = "0x4001579")]
		internal ReadOnlySpan<Char> _literals3; //Field offset: 0x148
		[FieldOffset(Offset = "0x158")]
		[Token(Token = "0x400157A")]
		internal ReadOnlySpan<Char> _literals4; //Field offset: 0x158
		[FieldOffset(Offset = "0x168")]
		[Token(Token = "0x400157B")]
		internal ReadOnlySpan<Char> _literals5; //Field offset: 0x168

		[Token(Token = "0x17000574")]
		internal FormatLiterals NegativeInvariant
		{
			[Address(RVA = "0x120B48C", Offset = "0x120B48C", Length = "0x6C")]
			[Token(Token = "0x600260A")]
			internal get { } //Length: 108
		}

		[Token(Token = "0x17000576")]
		internal FormatLiterals NegativeLocalized
		{
			[Address(RVA = "0x120915C", Offset = "0x120915C", Length = "0xB4")]
			[Token(Token = "0x600260C")]
			internal get { } //Length: 180
		}

		[Token(Token = "0x17000573")]
		internal FormatLiterals PositiveInvariant
		{
			[Address(RVA = "0x120B424", Offset = "0x120B424", Length = "0x68")]
			[Token(Token = "0x6002609")]
			internal get { } //Length: 104
		}

		[Token(Token = "0x17000575")]
		internal FormatLiterals PositiveLocalized
		{
			[Address(RVA = "0x12090AC", Offset = "0x12090AC", Length = "0xB0")]
			[Token(Token = "0x600260B")]
			internal get { } //Length: 176
		}

		[Address(RVA = "0x120B60C", Offset = "0x120B60C", Length = "0xEC")]
		[Token(Token = "0x6002619")]
		private bool AddNum(TimeSpanToken num, ref TimeSpanResult result) { }

		[Address(RVA = "0x120B4F8", Offset = "0x120B4F8", Length = "0x114")]
		[Token(Token = "0x6002618")]
		private bool AddSep(ReadOnlySpan<Char> sep, ref TimeSpanResult result) { }

		[Address(RVA = "0x120987C", Offset = "0x120987C", Length = "0x324")]
		[Token(Token = "0x600260D")]
		internal bool FullAppCompatMatch(FormatLiterals pattern) { }

		[Address(RVA = "0x1209EA4", Offset = "0x1209EA4", Length = "0x304")]
		[Token(Token = "0x6002612")]
		internal bool FullDHMMatch(FormatLiterals pattern) { }

		[Address(RVA = "0x1209550", Offset = "0x1209550", Length = "0x32C")]
		[Token(Token = "0x6002614")]
		internal bool FullDHMSMatch(FormatLiterals pattern) { }

		[Address(RVA = "0x120A704", Offset = "0x120A704", Length = "0x1BC")]
		[Token(Token = "0x6002610")]
		internal bool FullDMatch(FormatLiterals pattern) { }

		[Address(RVA = "0x120A4A4", Offset = "0x120A4A4", Length = "0x260")]
		[Token(Token = "0x6002611")]
		internal bool FullHMMatch(FormatLiterals pattern) { }

		[Address(RVA = "0x1209224", Offset = "0x1209224", Length = "0x32C")]
		[Token(Token = "0x6002615")]
		internal bool FullHMSFMatch(FormatLiterals pattern) { }

		[Address(RVA = "0x1209BA0", Offset = "0x1209BA0", Length = "0x304")]
		[Token(Token = "0x6002613")]
		internal bool FullHMSMatch(FormatLiterals pattern) { }

		[Address(RVA = "0x1208D50", Offset = "0x1208D50", Length = "0x35C")]
		[Token(Token = "0x600260F")]
		internal bool FullMatch(FormatLiterals pattern) { }

		[Address(RVA = "0x120B48C", Offset = "0x120B48C", Length = "0x6C")]
		[Token(Token = "0x600260A")]
		internal FormatLiterals get_NegativeInvariant() { }

		[Address(RVA = "0x120915C", Offset = "0x120915C", Length = "0xB4")]
		[Token(Token = "0x600260C")]
		internal FormatLiterals get_NegativeLocalized() { }

		[Address(RVA = "0x120B424", Offset = "0x120B424", Length = "0x68")]
		[Token(Token = "0x6002609")]
		internal FormatLiterals get_PositiveInvariant() { }

		[Address(RVA = "0x12090AC", Offset = "0x12090AC", Length = "0xB0")]
		[Token(Token = "0x600260B")]
		internal FormatLiterals get_PositiveLocalized() { }

		[Address(RVA = "0x12068CC", Offset = "0x12068CC", Length = "0x54")]
		[Token(Token = "0x6002616")]
		internal void Init(DateTimeFormatInfo dtfi) { }

		[Address(RVA = "0x120A1A8", Offset = "0x120A1A8", Length = "0x2FC")]
		[Token(Token = "0x600260E")]
		internal bool PartialAppCompatMatch(FormatLiterals pattern) { }

		[Address(RVA = "0x1206BC8", Offset = "0x1206BC8", Length = "0x114")]
		[Token(Token = "0x6002617")]
		internal bool ProcessToken(ref TimeSpanToken tok, ref TimeSpanResult result) { }

	}

	[Token(Token = "0x2000530")]
	private struct TimeSpanResult
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400157C")]
		internal TimeSpan parsedTimeSpan; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400157D")]
		private readonly bool _throwOnFailure; //Field offset: 0x8

		[Address(RVA = "0x1206448", Offset = "0x1206448", Length = "0xC")]
		[Token(Token = "0x600261A")]
		internal TimeSpanResult(bool throwOnFailure) { }

		[Address(RVA = "0x1206798", Offset = "0x1206798", Length = "0x128")]
		[Token(Token = "0x600261B")]
		internal bool SetFailure(ParseFailureKind kind, string resourceKey, object messageArgument = null, string argumentName = null) { }

	}

	[Flags]
	[Token(Token = "0x200052B")]
	private enum TimeSpanStandardStyles
	{
		None = 0,
		Invariant = 1,
		Localized = 2,
		RequireFull = 4,
		Any = 3,
	}

	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
	[Token(Token = "0x200052D")]
	private struct TimeSpanToken
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001561")]
		internal TTT _ttt; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4001562")]
		internal int _num; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001563")]
		internal int _zeroes; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001564")]
		internal ReadOnlySpan<Char> _sep; //Field offset: 0x10

		[Address(RVA = "0x120B404", Offset = "0x120B404", Length = "0x10")]
		[Token(Token = "0x60025FE")]
		public TimeSpanToken(TTT type) { }

		[Address(RVA = "0x1209210", Offset = "0x1209210", Length = "0x14")]
		[Token(Token = "0x60025FF")]
		public TimeSpanToken(int number) { }

		[Address(RVA = "0x120B1FC", Offset = "0x120B1FC", Length = "0x14")]
		[Token(Token = "0x6002600")]
		public TimeSpanToken(int number, int leadingZeroes) { }

		[Address(RVA = "0x120B414", Offset = "0x120B414", Length = "0x10")]
		[Token(Token = "0x6002601")]
		public TimeSpanToken(TTT type, int number, int leadingZeroes, ReadOnlySpan<Char> separator) { }

		[Address(RVA = "0x12063B8", Offset = "0x12063B8", Length = "0x5C")]
		[Token(Token = "0x6002602")]
		public bool IsInvalidFraction() { }

	}

	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
	[Token(Token = "0x200052E")]
	private struct TimeSpanTokenizer
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001565")]
		private ReadOnlySpan<Char> _value; //Field offset: 0x0
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001566")]
		private int _pos; //Field offset: 0x10

		[Token(Token = "0x17000571")]
		internal bool EOL
		{
			[Address(RVA = "0x120B1B0", Offset = "0x120B1B0", Length = "0x4C")]
			[Token(Token = "0x6002606")]
			internal get { } //Length: 76
		}

		[Token(Token = "0x17000572")]
		internal char NextChar
		{
			[Address(RVA = "0x120B150", Offset = "0x120B150", Length = "0x60")]
			[Token(Token = "0x6002608")]
			internal get { } //Length: 96
		}

		[Address(RVA = "0x12068C0", Offset = "0x12068C0", Length = "0xC")]
		[Token(Token = "0x6002603")]
		internal TimeSpanTokenizer(ReadOnlySpan<Char> input) { }

		[Address(RVA = "0x120AFC4", Offset = "0x120AFC4", Length = "0xC")]
		[Token(Token = "0x6002604")]
		internal TimeSpanTokenizer(ReadOnlySpan<Char> input, int startPosition) { }

		[Address(RVA = "0x120B210", Offset = "0x120B210", Length = "0x14")]
		[Token(Token = "0x6002607")]
		internal void BackOne() { }

		[Address(RVA = "0x120B1B0", Offset = "0x120B1B0", Length = "0x4C")]
		[Token(Token = "0x6002606")]
		internal bool get_EOL() { }

		[Address(RVA = "0x120B150", Offset = "0x120B150", Length = "0x60")]
		[Token(Token = "0x6002608")]
		internal char get_NextChar() { }

		[Address(RVA = "0x1206920", Offset = "0x1206920", Length = "0x2A8")]
		[Token(Token = "0x6002605")]
		internal TimeSpanToken GetNextToken() { }

	}

	[Token(Token = "0x200052C")]
	private enum TTT
	{
		None = 0,
		End = 1,
		Num = 2,
		Sep = 3,
		NumOverflow = 4,
	}


	[Address(RVA = "0x1206414", Offset = "0x1206414", Length = "0x34")]
	[Token(Token = "0x60025EF")]
	internal static TimeSpan Parse(ReadOnlySpan<Char> input, IFormatProvider formatProvider) { }

	[Address(RVA = "0x120B000", Offset = "0x120B000", Length = "0xC4")]
	[Token(Token = "0x60025FB")]
	private static bool ParseExactDigits(ref TimeSpanTokenizer tokenizer, int minDigitLength, int maxDigitLength, out int zeroes, out int result) { }

	[Address(RVA = "0x120AFD0", Offset = "0x120AFD0", Length = "0x30")]
	[Token(Token = "0x60025FA")]
	private static bool ParseExactDigits(ref TimeSpanTokenizer tokenizer, int minDigitLength, out int result) { }

	[Address(RVA = "0x120B0C4", Offset = "0x120B0C4", Length = "0x8C")]
	[Token(Token = "0x60025FC")]
	private static bool ParseExactLiteral(ref TimeSpanTokenizer tokenizer, StringBuilder enquotedString) { }

	[Address(RVA = "0x1205EF0", Offset = "0x1205EF0", Length = "0x90")]
	[Token(Token = "0x60025ED")]
	internal static long Pow10(int pow) { }

	[Address(RVA = "0x1206E58", Offset = "0x1206E58", Length = "0x2C8")]
	[Token(Token = "0x60025F7")]
	private static bool ProcessTerminal_D(ref TimeSpanRawInfo raw, TimeSpanStandardStyles style, ref TimeSpanResult result) { }

	[Address(RVA = "0x1208AF4", Offset = "0x1208AF4", Length = "0x25C")]
	[Token(Token = "0x60025F3")]
	private static bool ProcessTerminal_DHMSF(ref TimeSpanRawInfo raw, TimeSpanStandardStyles style, ref TimeSpanResult result) { }

	[Address(RVA = "0x1207120", Offset = "0x1207120", Length = "0x2C0")]
	[Token(Token = "0x60025F6")]
	private static bool ProcessTerminal_HM(ref TimeSpanRawInfo raw, TimeSpanStandardStyles style, ref TimeSpanResult result) { }

	[Address(RVA = "0x12073E0", Offset = "0x12073E0", Length = "0xBCC")]
	[Token(Token = "0x60025F5")]
	private static bool ProcessTerminal_HM_S_D(ref TimeSpanRawInfo raw, TimeSpanStandardStyles style, ref TimeSpanResult result) { }

	[Address(RVA = "0x1207FAC", Offset = "0x1207FAC", Length = "0xB48")]
	[Token(Token = "0x60025F4")]
	private static bool ProcessTerminal_HMS_F_D(ref TimeSpanRawInfo raw, TimeSpanStandardStyles style, ref TimeSpanResult result) { }

	[Address(RVA = "0x1206CDC", Offset = "0x1206CDC", Length = "0x17C")]
	[Token(Token = "0x60025F2")]
	private static bool ProcessTerminalState(ref TimeSpanRawInfo raw, TimeSpanStandardStyles style, ref TimeSpanResult result) { }

	[Address(RVA = "0x120A8F4", Offset = "0x120A8F4", Length = "0x6D0")]
	[Token(Token = "0x60025F9")]
	private static bool TryParseByFormat(ReadOnlySpan<Char> input, ReadOnlySpan<Char> format, TimeSpanStyles styles, ref TimeSpanResult result) { }

	[Address(RVA = "0x12065E0", Offset = "0x12065E0", Length = "0x3C")]
	[Token(Token = "0x60025F0")]
	internal static bool TryParseExact(ReadOnlySpan<Char> input, ReadOnlySpan<Char> format, IFormatProvider formatProvider, TimeSpanStyles styles, out TimeSpan result) { }

	[Address(RVA = "0x120661C", Offset = "0x120661C", Length = "0x17C")]
	[Token(Token = "0x60025F8")]
	private static bool TryParseExactTimeSpan(ReadOnlySpan<Char> input, ReadOnlySpan<Char> format, IFormatProvider formatProvider, TimeSpanStyles styles, ref TimeSpanResult result) { }

	[Address(RVA = "0x1206454", Offset = "0x1206454", Length = "0x18C")]
	[Token(Token = "0x60025F1")]
	private static bool TryParseTimeSpan(ReadOnlySpan<Char> input, TimeSpanStandardStyles style, IFormatProvider formatProvider, ref TimeSpanResult result) { }

	[Address(RVA = "0x120A8C0", Offset = "0x120A8C0", Length = "0x34")]
	[Token(Token = "0x60025FD")]
	private static bool TryParseTimeSpanConstant(ReadOnlySpan<Char> input, ref TimeSpanResult result) { }

	[Address(RVA = "0x1206268", Offset = "0x1206268", Length = "0x150")]
	[Token(Token = "0x60025EE")]
	private static bool TryTimeToTicks(bool positive, TimeSpanToken days, TimeSpanToken hours, TimeSpanToken minutes, TimeSpanToken seconds, TimeSpanToken fraction, out long result) { }

}

