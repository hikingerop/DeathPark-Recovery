namespace System.Globalization;

[Token(Token = "0x2000526")]
internal static class TimeSpanFormat
{
	[Token(Token = "0x2000528")]
	public struct FormatLiterals
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001548")]
		internal string AppCompatLiteral; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001549")]
		internal int dd; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400154A")]
		internal int hh; //Field offset: 0xC
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400154B")]
		internal int mm; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400154C")]
		internal int ss; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400154D")]
		internal int ff; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400154E")]
		private String[] _literals; //Field offset: 0x20

		[Token(Token = "0x1700056C")]
		internal string DayHourSep
		{
			[Address(RVA = "0x1205FA8", Offset = "0x1205FA8", Length = "0x2C")]
			[Token(Token = "0x60025E6")]
			internal get { } //Length: 44
		}

		[Token(Token = "0x17000570")]
		internal string End
		{
			[Address(RVA = "0x1206058", Offset = "0x1206058", Length = "0x2C")]
			[Token(Token = "0x60025EA")]
			internal get { } //Length: 44
		}

		[Token(Token = "0x1700056D")]
		internal string HourMinuteSep
		{
			[Address(RVA = "0x1205FD4", Offset = "0x1205FD4", Length = "0x2C")]
			[Token(Token = "0x60025E7")]
			internal get { } //Length: 44
		}

		[Token(Token = "0x1700056E")]
		internal string MinuteSecondSep
		{
			[Address(RVA = "0x1206000", Offset = "0x1206000", Length = "0x2C")]
			[Token(Token = "0x60025E8")]
			internal get { } //Length: 44
		}

		[Token(Token = "0x1700056F")]
		internal string SecondFractionSep
		{
			[Address(RVA = "0x120602C", Offset = "0x120602C", Length = "0x2C")]
			[Token(Token = "0x60025E9")]
			internal get { } //Length: 44
		}

		[Token(Token = "0x1700056B")]
		internal string Start
		{
			[Address(RVA = "0x1205F80", Offset = "0x1205F80", Length = "0x28")]
			[Token(Token = "0x60025E5")]
			internal get { } //Length: 40
		}

		[Address(RVA = "0x1205FA8", Offset = "0x1205FA8", Length = "0x2C")]
		[Token(Token = "0x60025E6")]
		internal string get_DayHourSep() { }

		[Address(RVA = "0x1206058", Offset = "0x1206058", Length = "0x2C")]
		[Token(Token = "0x60025EA")]
		internal string get_End() { }

		[Address(RVA = "0x1205FD4", Offset = "0x1205FD4", Length = "0x2C")]
		[Token(Token = "0x60025E7")]
		internal string get_HourMinuteSep() { }

		[Address(RVA = "0x1206000", Offset = "0x1206000", Length = "0x2C")]
		[Token(Token = "0x60025E8")]
		internal string get_MinuteSecondSep() { }

		[Address(RVA = "0x120602C", Offset = "0x120602C", Length = "0x2C")]
		[Token(Token = "0x60025E9")]
		internal string get_SecondFractionSep() { }

		[Address(RVA = "0x1205F80", Offset = "0x1205F80", Length = "0x28")]
		[Token(Token = "0x60025E5")]
		internal string get_Start() { }

		[Address(RVA = "0x1205B94", Offset = "0x1205B94", Length = "0x35C")]
		[Token(Token = "0x60025EC")]
		internal void Init(ReadOnlySpan<Char> format, bool useInvariantFieldLengths) { }

		[Address(RVA = "0x1206118", Offset = "0x1206118", Length = "0x150")]
		[Token(Token = "0x60025EB")]
		internal static FormatLiterals InitInvariant(bool isNegative) { }

	}

	[Token(Token = "0x2000527")]
	public enum Pattern
	{
		None = 0,
		Minimum = 1,
		Full = 2,
	}

	[Token(Token = "0x4001542")]
	internal static readonly FormatLiterals PositiveInvariantFormatLiterals; //Field offset: 0x0
	[Token(Token = "0x4001543")]
	internal static readonly FormatLiterals NegativeInvariantFormatLiterals; //Field offset: 0x28

	[Address(RVA = "0x1206084", Offset = "0x1206084", Length = "0x94")]
	[Token(Token = "0x60025E4")]
	private static TimeSpanFormat() { }

	[Address(RVA = "0x120499C", Offset = "0x120499C", Length = "0x104")]
	[Token(Token = "0x60025DE")]
	private static void AppendNonNegativeInt32(StringBuilder sb, int n, int digits) { }

	[Address(RVA = "0x1204AA0", Offset = "0x1204AA0", Length = "0xB8")]
	[Token(Token = "0x60025DF")]
	internal static string Format(TimeSpan value, string format, IFormatProvider formatProvider) { }

	[Address(RVA = "0x1205448", Offset = "0x1205448", Length = "0x74C")]
	[Token(Token = "0x60025E3")]
	private static StringBuilder FormatCustomized(TimeSpan value, ReadOnlySpan<Char> format, DateTimeFormatInfo dtfi, StringBuilder result) { }

	[Address(RVA = "0x1204F6C", Offset = "0x1204F6C", Length = "0x4DC")]
	[Token(Token = "0x60025E2")]
	private static StringBuilder FormatStandard(TimeSpan value, bool isInvariant, ReadOnlySpan<Char> format, Pattern pattern) { }

	[Address(RVA = "0x1204B58", Offset = "0x1204B58", Length = "0x2F4")]
	[Token(Token = "0x60025E1")]
	private static StringBuilder FormatToBuilder(TimeSpan value, ReadOnlySpan<Char> format, IFormatProvider formatProvider) { }

	[Address(RVA = "0x1204E4C", Offset = "0x1204E4C", Length = "0x120")]
	[Token(Token = "0x60025E0")]
	internal static bool TryFormat(TimeSpan value, Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format, IFormatProvider formatProvider) { }

}

