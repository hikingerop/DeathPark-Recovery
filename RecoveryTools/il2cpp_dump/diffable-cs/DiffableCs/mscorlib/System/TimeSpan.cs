namespace System;

[IsReadOnly]
[Token(Token = "0x2000113")]
public struct TimeSpan : IComparable, IComparable<TimeSpan>, IEquatable<TimeSpan>, IFormattable, ISpanFormattable
{
	[Token(Token = "0x40003AE")]
	public static readonly TimeSpan Zero; //Field offset: 0x0
	[Token(Token = "0x40003AF")]
	public static readonly TimeSpan MaxValue; //Field offset: 0x8
	[Token(Token = "0x40003B0")]
	public static readonly TimeSpan MinValue; //Field offset: 0x10
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003B1")]
	internal readonly long _ticks; //Field offset: 0x0

	[Token(Token = "0x170000A5")]
	public int Days
	{
		[Address(RVA = "0x12AE918", Offset = "0x12AE918", Length = "0x2C")]
		[Token(Token = "0x60009D8")]
		 get { } //Length: 44
	}

	[Token(Token = "0x170000A6")]
	public int Hours
	{
		[Address(RVA = "0x12AE944", Offset = "0x12AE944", Length = "0x44")]
		[Token(Token = "0x60009D9")]
		 get { } //Length: 68
	}

	[Token(Token = "0x170000A7")]
	public int Minutes
	{
		[Address(RVA = "0x12AE988", Offset = "0x12AE988", Length = "0x48")]
		[Token(Token = "0x60009DA")]
		 get { } //Length: 72
	}

	[Token(Token = "0x170000A8")]
	public int Seconds
	{
		[Address(RVA = "0x12AE9D0", Offset = "0x12AE9D0", Length = "0x4C")]
		[Token(Token = "0x60009DB")]
		 get { } //Length: 76
	}

	[Token(Token = "0x170000A4")]
	public long Ticks
	{
		[Address(RVA = "0x12AE910", Offset = "0x12AE910", Length = "0x8")]
		[Token(Token = "0x60009D7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000A9")]
	public double TotalDays
	{
		[Address(RVA = "0x12AEA1C", Offset = "0x12AEA1C", Length = "0x18")]
		[Token(Token = "0x60009DC")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170000AA")]
	public double TotalHours
	{
		[Address(RVA = "0x12AEA34", Offset = "0x12AEA34", Length = "0x18")]
		[Token(Token = "0x60009DD")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170000AB")]
	public double TotalMilliseconds
	{
		[Address(RVA = "0x12AEA4C", Offset = "0x12AEA4C", Length = "0x38")]
		[Token(Token = "0x60009DE")]
		 get { } //Length: 56
	}

	[Token(Token = "0x170000AC")]
	public double TotalMinutes
	{
		[Address(RVA = "0x12AEA84", Offset = "0x12AEA84", Length = "0x18")]
		[Token(Token = "0x60009DF")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170000AD")]
	public double TotalSeconds
	{
		[Address(RVA = "0x12AEA9C", Offset = "0x12AEA9C", Length = "0x18")]
		[Token(Token = "0x60009E0")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x12AF5CC", Offset = "0x12AF5CC", Length = "0x58")]
	[Token(Token = "0x6000A02")]
	private static TimeSpan() { }

	[Address(RVA = "0x12AE858", Offset = "0x12AE858", Length = "0xB8")]
	[Token(Token = "0x60009D6")]
	public TimeSpan(int days, int hours, int minutes, int seconds, int milliseconds) { }

	[Address(RVA = "0x12AE6B0", Offset = "0x12AE6B0", Length = "0x8")]
	[Token(Token = "0x60009D3")]
	public TimeSpan(long ticks) { }

	[Address(RVA = "0x12AE6B8", Offset = "0x12AE6B8", Length = "0x80")]
	[Token(Token = "0x60009D4")]
	public TimeSpan(int hours, int minutes, int seconds) { }

	[Address(RVA = "0x12AE7D0", Offset = "0x12AE7D0", Length = "0x88")]
	[Token(Token = "0x60009D5")]
	public TimeSpan(int days, int hours, int minutes, int seconds) { }

	[Address(RVA = "0x12AEAB4", Offset = "0x12AEAB4", Length = "0x64")]
	[Token(Token = "0x60009E1")]
	public TimeSpan Add(TimeSpan ts) { }

	[Address(RVA = "0x12AEB18", Offset = "0x12AEB18", Length = "0x10")]
	[Token(Token = "0x60009E2")]
	public static int Compare(TimeSpan t1, TimeSpan t2) { }

	[Address(RVA = "0x12AEBF0", Offset = "0x12AEBF0", Length = "0x14")]
	[Token(Token = "0x60009E4")]
	public override int CompareTo(TimeSpan value) { }

	[Address(RVA = "0x12AEB28", Offset = "0x12AEB28", Length = "0xC8")]
	[Token(Token = "0x60009E3")]
	public override int CompareTo(object value) { }

	[Address(RVA = "0x12AEDD4", Offset = "0x12AEDD4", Length = "0x10")]
	[Token(Token = "0x60009E7")]
	public override bool Equals(TimeSpan obj) { }

	[Address(RVA = "0x12AED5C", Offset = "0x12AED5C", Length = "0x78")]
	[Token(Token = "0x60009E6")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x12AEC04", Offset = "0x12AEC04", Length = "0x64")]
	[Token(Token = "0x60009E5")]
	public static TimeSpan FromDays(double value) { }

	[Address(RVA = "0x12AEDF0", Offset = "0x12AEDF0", Length = "0x64")]
	[Token(Token = "0x60009E9")]
	public static TimeSpan FromHours(double value) { }

	[Address(RVA = "0x12AEE54", Offset = "0x12AEE54", Length = "0x60")]
	[Token(Token = "0x60009EB")]
	public static TimeSpan FromMilliseconds(double value) { }

	[Address(RVA = "0x12AEEB4", Offset = "0x12AEEB4", Length = "0x60")]
	[Token(Token = "0x60009EC")]
	public static TimeSpan FromMinutes(double value) { }

	[Address(RVA = "0x12AEFC4", Offset = "0x12AEFC4", Length = "0x60")]
	[Token(Token = "0x60009EE")]
	public static TimeSpan FromSeconds(double value) { }

	[Address(RVA = "0x12AF088", Offset = "0x12AF088", Length = "0x4")]
	[Token(Token = "0x60009F0")]
	public static TimeSpan FromTicks(long value) { }

	[Address(RVA = "0x12AE918", Offset = "0x12AE918", Length = "0x2C")]
	[Token(Token = "0x60009D8")]
	public int get_Days() { }

	[Address(RVA = "0x12AE944", Offset = "0x12AE944", Length = "0x44")]
	[Token(Token = "0x60009D9")]
	public int get_Hours() { }

	[Address(RVA = "0x12AE988", Offset = "0x12AE988", Length = "0x48")]
	[Token(Token = "0x60009DA")]
	public int get_Minutes() { }

	[Address(RVA = "0x12AE9D0", Offset = "0x12AE9D0", Length = "0x4C")]
	[Token(Token = "0x60009DB")]
	public int get_Seconds() { }

	[Address(RVA = "0x12AE910", Offset = "0x12AE910", Length = "0x8")]
	[Token(Token = "0x60009D7")]
	public long get_Ticks() { }

	[Address(RVA = "0x12AEA1C", Offset = "0x12AEA1C", Length = "0x18")]
	[Token(Token = "0x60009DC")]
	public double get_TotalDays() { }

	[Address(RVA = "0x12AEA34", Offset = "0x12AEA34", Length = "0x18")]
	[Token(Token = "0x60009DD")]
	public double get_TotalHours() { }

	[Address(RVA = "0x12AEA4C", Offset = "0x12AEA4C", Length = "0x38")]
	[Token(Token = "0x60009DE")]
	public double get_TotalMilliseconds() { }

	[Address(RVA = "0x12AEA84", Offset = "0x12AEA84", Length = "0x18")]
	[Token(Token = "0x60009DF")]
	public double get_TotalMinutes() { }

	[Address(RVA = "0x12AEA9C", Offset = "0x12AEA9C", Length = "0x18")]
	[Token(Token = "0x60009E0")]
	public double get_TotalSeconds() { }

	[Address(RVA = "0x12AEDE4", Offset = "0x12AEDE4", Length = "0xC")]
	[Token(Token = "0x60009E8")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x12AEC68", Offset = "0x12AEC68", Length = "0xF4")]
	[Token(Token = "0x60009EA")]
	private static TimeSpan Interval(double value, int scale) { }

	[Address(RVA = "0x12AEF14", Offset = "0x12AEF14", Length = "0xB0")]
	[Token(Token = "0x60009ED")]
	public TimeSpan Negate() { }

	[Address(RVA = "0x12AF51C", Offset = "0x12AF51C", Length = "0x68")]
	[Token(Token = "0x60009FB")]
	public static TimeSpan op_Addition(TimeSpan t1, TimeSpan t2) { }

	[Address(RVA = "0x12AF584", Offset = "0x12AF584", Length = "0xC")]
	[Token(Token = "0x60009FC")]
	public static bool op_Equality(TimeSpan t1, TimeSpan t2) { }

	[Address(RVA = "0x12AF5B4", Offset = "0x12AF5B4", Length = "0xC")]
	[Token(Token = "0x6000A00")]
	public static bool op_GreaterThan(TimeSpan t1, TimeSpan t2) { }

	[Address(RVA = "0x12AF5C0", Offset = "0x12AF5C0", Length = "0xC")]
	[Token(Token = "0x6000A01")]
	public static bool op_GreaterThanOrEqual(TimeSpan t1, TimeSpan t2) { }

	[Address(RVA = "0x12AF590", Offset = "0x12AF590", Length = "0xC")]
	[Token(Token = "0x60009FD")]
	public static bool op_Inequality(TimeSpan t1, TimeSpan t2) { }

	[Address(RVA = "0x12AF59C", Offset = "0x12AF59C", Length = "0xC")]
	[Token(Token = "0x60009FE")]
	public static bool op_LessThan(TimeSpan t1, TimeSpan t2) { }

	[Address(RVA = "0x12AF5A8", Offset = "0x12AF5A8", Length = "0xC")]
	[Token(Token = "0x60009FF")]
	public static bool op_LessThanOrEqual(TimeSpan t1, TimeSpan t2) { }

	[Address(RVA = "0x12AF4B4", Offset = "0x12AF4B4", Length = "0x68")]
	[Token(Token = "0x60009FA")]
	public static TimeSpan op_Subtraction(TimeSpan t1, TimeSpan t2) { }

	[Address(RVA = "0x12AF408", Offset = "0x12AF408", Length = "0xAC")]
	[Token(Token = "0x60009F9")]
	public static TimeSpan op_UnaryNegation(TimeSpan t) { }

	[Address(RVA = "0x12AF0E8", Offset = "0x12AF0E8", Length = "0x60")]
	[Token(Token = "0x60009F3")]
	public static TimeSpan Parse(string input, IFormatProvider formatProvider) { }

	[Address(RVA = "0x12AF08C", Offset = "0x12AF08C", Length = "0x5C")]
	[Token(Token = "0x60009F2")]
	public static TimeSpan Parse(string s) { }

	[Address(RVA = "0x12AF024", Offset = "0x12AF024", Length = "0x64")]
	[Token(Token = "0x60009EF")]
	public TimeSpan Subtract(TimeSpan ts) { }

	[Address(RVA = "0x12AE738", Offset = "0x12AE738", Length = "0x98")]
	[Token(Token = "0x60009F1")]
	internal static long TimeToTicks(int hour, int minute, int second) { }

	[Address(RVA = "0x12AF2F0", Offset = "0x12AF2F0", Length = "0x74")]
	[Token(Token = "0x60009F7")]
	public override string ToString(string format, IFormatProvider formatProvider) { }

	[Address(RVA = "0x12AF280", Offset = "0x12AF280", Length = "0x70")]
	[Token(Token = "0x60009F6")]
	public string ToString(string format) { }

	[Address(RVA = "0x12AF21C", Offset = "0x12AF21C", Length = "0x64")]
	[Token(Token = "0x60009F5")]
	public virtual string ToString() { }

	[Address(RVA = "0x12AF364", Offset = "0x12AF364", Length = "0xA4")]
	[Token(Token = "0x60009F8")]
	public override bool TryFormat(Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format = null, IFormatProvider formatProvider = null) { }

	[Address(RVA = "0x12AF148", Offset = "0x12AF148", Length = "0xD4")]
	[Token(Token = "0x60009F4")]
	public static bool TryParseExact(string input, string format, IFormatProvider formatProvider, out TimeSpan result) { }

}

