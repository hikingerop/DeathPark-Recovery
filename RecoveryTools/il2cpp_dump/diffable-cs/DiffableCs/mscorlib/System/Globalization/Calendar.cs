namespace System.Globalization;

[ComVisible(True)]
[Token(Token = "0x2000535")]
public abstract class Calendar : ICloneable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40015A5")]
	internal int m_currentEraValue; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[OptionalField(VersionAdded = 2)]
	[Token(Token = "0x40015A6")]
	private bool m_isReadOnly; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40015A7")]
	internal int twoDigitYearMax; //Field offset: 0x18

	[Token(Token = "0x1700057B")]
	internal override int BaseCalendarID
	{
		[Address(RVA = "0x120BC08", Offset = "0x120BC08", Length = "0xC")]
		[Token(Token = "0x6002629")]
		internal get { } //Length: 12
	}

	[Token(Token = "0x1700057C")]
	internal override int CurrentEraValue
	{
		[Address(RVA = "0x120BD08", Offset = "0x120BD08", Length = "0x8C")]
		[Token(Token = "0x600262D")]
		internal get { } //Length: 140
	}

	[Token(Token = "0x1700057D")]
	public abstract Int32[] Eras
	{
		[Token(Token = "0x6002633")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700057A")]
	internal override int ID
	{
		[Address(RVA = "0x120BC00", Offset = "0x120BC00", Length = "0x8")]
		[Token(Token = "0x6002628")]
		internal get { } //Length: 8
	}

	[ComVisible(False)]
	[Token(Token = "0x17000579")]
	public override DateTime MaxSupportedDateTime
	{
		[Address(RVA = "0x120BB94", Offset = "0x120BB94", Length = "0x58")]
		[Token(Token = "0x6002626")]
		 get { } //Length: 88
	}

	[ComVisible(False)]
	[Token(Token = "0x17000578")]
	public override DateTime MinSupportedDateTime
	{
		[Address(RVA = "0x120BB3C", Offset = "0x120BB3C", Length = "0x58")]
		[Token(Token = "0x6002625")]
		 get { } //Length: 88
	}

	[Token(Token = "0x1700057E")]
	public override int TwoDigitYearMax
	{
		[Address(RVA = "0x120C154", Offset = "0x120C154", Length = "0x8")]
		[Token(Token = "0x600263F")]
		 get { } //Length: 8
		[Address(RVA = "0x120C15C", Offset = "0x120C15C", Length = "0x24")]
		[Token(Token = "0x6002640")]
		 set { } //Length: 36
	}

	[Address(RVA = "0x120BBEC", Offset = "0x120BBEC", Length = "0x14")]
	[Token(Token = "0x6002627")]
	protected Calendar() { }

	[Address(RVA = "0x120BC14", Offset = "0x120BC14", Length = "0x88")]
	[ComVisible(False)]
	[Token(Token = "0x600262A")]
	public override object Clone() { }

	[Address(RVA = "0x120BC08", Offset = "0x120BC08", Length = "0xC")]
	[Token(Token = "0x6002629")]
	internal override int get_BaseCalendarID() { }

	[Address(RVA = "0x120BD08", Offset = "0x120BD08", Length = "0x8C")]
	[Token(Token = "0x600262D")]
	internal override int get_CurrentEraValue() { }

	[Token(Token = "0x6002633")]
	public abstract Int32[] get_Eras() { }

	[Address(RVA = "0x120BC00", Offset = "0x120BC00", Length = "0x8")]
	[Token(Token = "0x6002628")]
	internal override int get_ID() { }

	[Address(RVA = "0x120BB94", Offset = "0x120BB94", Length = "0x58")]
	[Token(Token = "0x6002626")]
	public override DateTime get_MaxSupportedDateTime() { }

	[Address(RVA = "0x120BB3C", Offset = "0x120BB3C", Length = "0x58")]
	[Token(Token = "0x6002625")]
	public override DateTime get_MinSupportedDateTime() { }

	[Address(RVA = "0x120C154", Offset = "0x120C154", Length = "0x8")]
	[Token(Token = "0x600263F")]
	public override int get_TwoDigitYearMax() { }

	[Token(Token = "0x600262E")]
	public abstract int GetDayOfMonth(DateTime time) { }

	[Token(Token = "0x600262F")]
	public abstract DayOfWeek GetDayOfWeek(DateTime time) { }

	[Token(Token = "0x6002630")]
	public abstract int GetDaysInMonth(int year, int month, int era) { }

	[Token(Token = "0x6002631")]
	public abstract int GetDaysInYear(int year, int era) { }

	[Token(Token = "0x6002632")]
	public abstract int GetEra(DateTime time) { }

	[Token(Token = "0x6002634")]
	public abstract int GetMonth(DateTime time) { }

	[Token(Token = "0x6002635")]
	public abstract int GetMonthsInYear(int year, int era) { }

	[Address(RVA = "0x120C424", Offset = "0x120C424", Length = "0x54")]
	[Token(Token = "0x6002643")]
	internal static int GetSystemTwoDigitYearSetting(int CalID, int defaultYearValue) { }

	[Token(Token = "0x6002636")]
	public abstract int GetYear(DateTime time) { }

	[Address(RVA = "0x120BE3C", Offset = "0x120BE3C", Length = "0x14")]
	[Token(Token = "0x6002637")]
	public override bool IsLeapYear(int year) { }

	[Token(Token = "0x6002638")]
	public abstract bool IsLeapYear(int year, int era) { }

	[Address(RVA = "0x120C0D4", Offset = "0x120C0D4", Length = "0x80")]
	[Token(Token = "0x600263E")]
	internal override bool IsValidDay(int year, int month, int day, int era) { }

	[Address(RVA = "0x120C05C", Offset = "0x120C05C", Length = "0x78")]
	[Token(Token = "0x600263D")]
	internal override bool IsValidMonth(int year, int month, int era) { }

	[Address(RVA = "0x120BFD8", Offset = "0x120BFD8", Length = "0x84")]
	[Token(Token = "0x600263C")]
	internal override bool IsValidYear(int year, int era) { }

	[Address(RVA = "0x120C15C", Offset = "0x120C15C", Length = "0x24")]
	[Token(Token = "0x6002640")]
	public override void set_TwoDigitYearMax(int value) { }

	[Address(RVA = "0x120BD00", Offset = "0x120BD00", Length = "0x8")]
	[Token(Token = "0x600262C")]
	internal void SetReadOnlyState(bool readOnly) { }

	[Address(RVA = "0x120C278", Offset = "0x120C278", Length = "0x1AC")]
	[Token(Token = "0x6002642")]
	internal static long TimeToTicks(int hour, int minute, int second, int millisecond) { }

	[Address(RVA = "0x120BE50", Offset = "0x120BE50", Length = "0x28")]
	[Token(Token = "0x6002639")]
	public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond) { }

	[Token(Token = "0x600263A")]
	public abstract DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era) { }

	[Address(RVA = "0x120C180", Offset = "0x120C180", Length = "0xF8")]
	[Token(Token = "0x6002641")]
	public override int ToFourDigitYear(int year) { }

	[Address(RVA = "0x120BE78", Offset = "0x120BE78", Length = "0x160")]
	[Token(Token = "0x600263B")]
	internal override bool TryToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era, out DateTime result) { }

	[Address(RVA = "0x120BC9C", Offset = "0x120BC9C", Length = "0x64")]
	[Token(Token = "0x600262B")]
	internal void VerifyWritable() { }

}

