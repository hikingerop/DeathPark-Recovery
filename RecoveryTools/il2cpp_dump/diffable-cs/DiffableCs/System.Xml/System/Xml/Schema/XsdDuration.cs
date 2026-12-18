namespace System.Xml.Schema;

[Token(Token = "0x200026E")]
internal struct XsdDuration
{
	[Token(Token = "0x2000270")]
	internal enum DurationType
	{
		Duration = 0,
		YearMonthDuration = 1,
		DayTimeDuration = 2,
	}

	[Token(Token = "0x200026F")]
	private enum Parts
	{
		HasNone = 0,
		HasYears = 1,
		HasMonths = 2,
		HasDays = 4,
		HasHours = 8,
		HasMinutes = 16,
		HasSeconds = 32,
	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000D9A")]
	private int years; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000D9B")]
	private int months; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000D9C")]
	private int days; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000D9D")]
	private int hours; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000D9E")]
	private int minutes; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000D9F")]
	private int seconds; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000DA0")]
	private uint nanoseconds; //Field offset: 0x18

	[Token(Token = "0x1700068A")]
	public int Days
	{
		[Address(RVA = "0x15FAD28", Offset = "0x15FAD28", Length = "0x8")]
		[Token(Token = "0x600193D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700068B")]
	public int Hours
	{
		[Address(RVA = "0x15FAD30", Offset = "0x15FAD30", Length = "0x8")]
		[Token(Token = "0x600193E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000687")]
	public bool IsNegative
	{
		[Address(RVA = "0x15FAD0C", Offset = "0x15FAD0C", Length = "0xC")]
		[Token(Token = "0x600193A")]
		 get { } //Length: 12
	}

	[Token(Token = "0x1700068C")]
	public int Minutes
	{
		[Address(RVA = "0x15FAD38", Offset = "0x15FAD38", Length = "0x8")]
		[Token(Token = "0x600193F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000689")]
	public int Months
	{
		[Address(RVA = "0x15FAD20", Offset = "0x15FAD20", Length = "0x8")]
		[Token(Token = "0x600193C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700068E")]
	public int Nanoseconds
	{
		[Address(RVA = "0x15FAD00", Offset = "0x15FAD00", Length = "0xC")]
		[Token(Token = "0x6001941")]
		 get { } //Length: 12
	}

	[Token(Token = "0x1700068D")]
	public int Seconds
	{
		[Address(RVA = "0x15FAD40", Offset = "0x15FAD40", Length = "0x8")]
		[Token(Token = "0x6001940")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000688")]
	public int Years
	{
		[Address(RVA = "0x15FAD18", Offset = "0x15FAD18", Length = "0x8")]
		[Token(Token = "0x600193B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x15FA208", Offset = "0x15FA208", Length = "0x15C")]
	[Token(Token = "0x6001935")]
	public XsdDuration(bool isNegative, int years, int months, int days, int hours, int minutes, int seconds, int nanoseconds) { }

	[Address(RVA = "0x15FA364", Offset = "0x15FA364", Length = "0x8")]
	[Token(Token = "0x6001936")]
	public XsdDuration(TimeSpan timeSpan) { }

	[Address(RVA = "0x15FA36C", Offset = "0x15FA36C", Length = "0x1CC")]
	[Token(Token = "0x6001937")]
	public XsdDuration(TimeSpan timeSpan, DurationType durationType) { }

	[Address(RVA = "0x15FA538", Offset = "0x15FA538", Length = "0x8")]
	[Token(Token = "0x6001938")]
	public XsdDuration(string s) { }

	[Address(RVA = "0x15FA540", Offset = "0x15FA540", Length = "0x74")]
	[Token(Token = "0x6001939")]
	public XsdDuration(string s, DurationType durationType) { }

	[Address(RVA = "0x15FAD28", Offset = "0x15FAD28", Length = "0x8")]
	[Token(Token = "0x600193D")]
	public int get_Days() { }

	[Address(RVA = "0x15FAD30", Offset = "0x15FAD30", Length = "0x8")]
	[Token(Token = "0x600193E")]
	public int get_Hours() { }

	[Address(RVA = "0x15FAD0C", Offset = "0x15FAD0C", Length = "0xC")]
	[Token(Token = "0x600193A")]
	public bool get_IsNegative() { }

	[Address(RVA = "0x15FAD38", Offset = "0x15FAD38", Length = "0x8")]
	[Token(Token = "0x600193F")]
	public int get_Minutes() { }

	[Address(RVA = "0x15FAD20", Offset = "0x15FAD20", Length = "0x8")]
	[Token(Token = "0x600193C")]
	public int get_Months() { }

	[Address(RVA = "0x15FAD00", Offset = "0x15FAD00", Length = "0xC")]
	[Token(Token = "0x6001941")]
	public int get_Nanoseconds() { }

	[Address(RVA = "0x15FAD40", Offset = "0x15FAD40", Length = "0x8")]
	[Token(Token = "0x6001940")]
	public int get_Seconds() { }

	[Address(RVA = "0x15FAD18", Offset = "0x15FAD18", Length = "0x8")]
	[Token(Token = "0x600193B")]
	public int get_Years() { }

	[Address(RVA = "0x15FB24C", Offset = "0x15FB24C", Length = "0x8")]
	[Token(Token = "0x6001946")]
	public virtual string ToString() { }

	[Address(RVA = "0x15FB254", Offset = "0x15FB254", Length = "0x420")]
	[Token(Token = "0x6001947")]
	internal string ToString(DurationType durationType) { }

	[Address(RVA = "0x15FAD48", Offset = "0x15FAD48", Length = "0x8")]
	[Token(Token = "0x6001942")]
	public TimeSpan ToTimeSpan() { }

	[Address(RVA = "0x15FAD50", Offset = "0x15FAD50", Length = "0x48")]
	[Token(Token = "0x6001943")]
	public TimeSpan ToTimeSpan(DurationType durationType) { }

	[Address(RVA = "0x15FA5B4", Offset = "0x15FA5B4", Length = "0x74C")]
	[Token(Token = "0x6001949")]
	internal static Exception TryParse(string s, DurationType durationType, out XsdDuration result) { }

	[Address(RVA = "0x15FB674", Offset = "0x15FB674", Length = "0xC")]
	[Token(Token = "0x6001948")]
	internal static Exception TryParse(string s, out XsdDuration result) { }

	[Address(RVA = "0x15FB680", Offset = "0x15FB680", Length = "0x1B8")]
	[Token(Token = "0x600194A")]
	private static string TryParseDigits(string s, ref int offset, bool eatDigits, out int result, out int numDigits) { }

	[Address(RVA = "0x15FB240", Offset = "0x15FB240", Length = "0xC")]
	[Token(Token = "0x6001944")]
	internal Exception TryToTimeSpan(out TimeSpan result) { }

	[Address(RVA = "0x15FAD98", Offset = "0x15FAD98", Length = "0x4A8")]
	[Token(Token = "0x6001945")]
	internal Exception TryToTimeSpan(DurationType durationType, out TimeSpan result) { }

}

