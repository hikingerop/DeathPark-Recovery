namespace System.Xml.Schema;

[Token(Token = "0x200026A")]
internal struct XsdDateTime
{
	[Token(Token = "0x200026B")]
	private enum DateTimeTypeCode
	{
		DateTime = 0,
		Time = 1,
		Date = 2,
		GYearMonth = 3,
		GYear = 4,
		GMonthDay = 5,
		GDay = 6,
		GMonth = 7,
		XdrDateTime = 8,
	}

	[Token(Token = "0x200026D")]
	private struct Parser
	{
		[Token(Token = "0x4000D99")]
		private static Int32[] Power10; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000D8C")]
		public DateTimeTypeCode typeCode; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000D8D")]
		public int year; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000D8E")]
		public int month; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000D8F")]
		public int day; //Field offset: 0xC
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000D90")]
		public int hour; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000D91")]
		public int minute; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000D92")]
		public int second; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000D93")]
		public int fraction; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000D94")]
		public XsdDateTimeKind kind; //Field offset: 0x20
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000D95")]
		public int zoneHour; //Field offset: 0x24
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000D96")]
		public int zoneMinute; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000D97")]
		private string text; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000D98")]
		private int length; //Field offset: 0x38

		[Address(RVA = "0x15FA174", Offset = "0x15FA174", Length = "0x94")]
		[Token(Token = "0x6001934")]
		private static Parser() { }

		[Address(RVA = "0x15F6BA0", Offset = "0x15F6BA0", Length = "0xB20")]
		[Token(Token = "0x600192A")]
		public bool Parse(string text, XsdDateTimeFlags kinds) { }

		[Address(RVA = "0x15F9D70", Offset = "0x15F9D70", Length = "0xA8")]
		[Token(Token = "0x6001931")]
		private bool Parse2Dig(int start, ref int num) { }

		[Address(RVA = "0x15F9C44", Offset = "0x15F9C44", Length = "0x12C")]
		[Token(Token = "0x6001930")]
		private bool Parse4Dig(int start, ref int num) { }

		[Address(RVA = "0x15F9884", Offset = "0x15F9884", Length = "0x44")]
		[Token(Token = "0x6001932")]
		private bool ParseChar(int start, char ch) { }

		[Address(RVA = "0x15F9680", Offset = "0x15F9680", Length = "0x204")]
		[Token(Token = "0x600192B")]
		private bool ParseDate(int start) { }

		[Address(RVA = "0x15F9E18", Offset = "0x15F9E18", Length = "0x35C")]
		[Token(Token = "0x600192E")]
		private bool ParseTime(ref int start) { }

		[Address(RVA = "0x15F9BB8", Offset = "0x15F9BB8", Length = "0x8C")]
		[Token(Token = "0x600192D")]
		private bool ParseTimeAndWhitespace(int start) { }

		[Address(RVA = "0x15F98C8", Offset = "0x15F98C8", Length = "0x9C")]
		[Token(Token = "0x600192C")]
		private bool ParseTimeAndZoneAndWhitespace(int start) { }

		[Address(RVA = "0x15F9964", Offset = "0x15F9964", Length = "0x254")]
		[Token(Token = "0x600192F")]
		private bool ParseZoneAndWhitespace(int start) { }

		[Address(RVA = "0x15F9674", Offset = "0x15F9674", Length = "0xC")]
		[Token(Token = "0x6001933")]
		private static bool Test(XsdDateTimeFlags left, XsdDateTimeFlags right) { }

	}

	[Token(Token = "0x200026C")]
	private enum XsdDateTimeKind
	{
		Unspecified = 0,
		Zulu = 1,
		LocalWestOfZulu = 2,
		LocalEastOfZulu = 3,
	}

	[Token(Token = "0x4000D66")]
	private static readonly int Lzyyyy; //Field offset: 0x0
	[Token(Token = "0x4000D67")]
	private static readonly int Lzyyyy_; //Field offset: 0x4
	[Token(Token = "0x4000D68")]
	private static readonly int Lzyyyy_MM; //Field offset: 0x8
	[Token(Token = "0x4000D69")]
	private static readonly int Lzyyyy_MM_; //Field offset: 0xC
	[Token(Token = "0x4000D6A")]
	private static readonly int Lzyyyy_MM_dd; //Field offset: 0x10
	[Token(Token = "0x4000D6B")]
	private static readonly int Lzyyyy_MM_ddT; //Field offset: 0x14
	[Token(Token = "0x4000D6C")]
	private static readonly int LzHH; //Field offset: 0x18
	[Token(Token = "0x4000D6D")]
	private static readonly int LzHH_; //Field offset: 0x1C
	[Token(Token = "0x4000D6E")]
	private static readonly int LzHH_mm; //Field offset: 0x20
	[Token(Token = "0x4000D6F")]
	private static readonly int LzHH_mm_; //Field offset: 0x24
	[Token(Token = "0x4000D70")]
	private static readonly int LzHH_mm_ss; //Field offset: 0x28
	[Token(Token = "0x4000D71")]
	private static readonly int Lz_; //Field offset: 0x2C
	[Token(Token = "0x4000D72")]
	private static readonly int Lz_zz; //Field offset: 0x30
	[Token(Token = "0x4000D73")]
	private static readonly int Lz_zz_; //Field offset: 0x34
	[Token(Token = "0x4000D74")]
	private static readonly int Lz_zz_zz; //Field offset: 0x38
	[Token(Token = "0x4000D75")]
	private static readonly int Lz__; //Field offset: 0x3C
	[Token(Token = "0x4000D76")]
	private static readonly int Lz__mm; //Field offset: 0x40
	[Token(Token = "0x4000D77")]
	private static readonly int Lz__mm_; //Field offset: 0x44
	[Token(Token = "0x4000D78")]
	private static readonly int Lz__mm__; //Field offset: 0x48
	[Token(Token = "0x4000D79")]
	private static readonly int Lz__mm_dd; //Field offset: 0x4C
	[Token(Token = "0x4000D7A")]
	private static readonly int Lz___; //Field offset: 0x50
	[Token(Token = "0x4000D7B")]
	private static readonly int Lz___dd; //Field offset: 0x54
	[Token(Token = "0x4000D7C")]
	private static readonly XmlTypeCode[] typeCodes; //Field offset: 0x58
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000D64")]
	private DateTime dt; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000D65")]
	private uint extra; //Field offset: 0x8

	[Token(Token = "0x17000680")]
	public int Day
	{
		[Address(RVA = "0x15F7D58", Offset = "0x15F7D58", Length = "0x58")]
		[Token(Token = "0x600191A")]
		 get { } //Length: 88
	}

	[Token(Token = "0x17000684")]
	public int Fraction
	{
		[Address(RVA = "0x15F7EB8", Offset = "0x15F7EB8", Length = "0x118")]
		[Token(Token = "0x600191E")]
		 get { } //Length: 280
	}

	[Token(Token = "0x17000681")]
	public int Hour
	{
		[Address(RVA = "0x15F7DB0", Offset = "0x15F7DB0", Length = "0x58")]
		[Token(Token = "0x600191B")]
		 get { } //Length: 88
	}

	[Token(Token = "0x1700067D")]
	private XsdDateTimeKind InternalKind
	{
		[Address(RVA = "0x15F7CA0", Offset = "0x15F7CA0", Length = "0x8")]
		[Token(Token = "0x6001917")]
		private get { } //Length: 8
	}

	[Token(Token = "0x1700067C")]
	private DateTimeTypeCode InternalTypeCode
	{
		[Address(RVA = "0x15F7C98", Offset = "0x15F7C98", Length = "0x8")]
		[Token(Token = "0x6001916")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000682")]
	public int Minute
	{
		[Address(RVA = "0x15F7E08", Offset = "0x15F7E08", Length = "0x58")]
		[Token(Token = "0x600191C")]
		 get { } //Length: 88
	}

	[Token(Token = "0x1700067F")]
	public int Month
	{
		[Address(RVA = "0x15F7D00", Offset = "0x15F7D00", Length = "0x58")]
		[Token(Token = "0x6001919")]
		 get { } //Length: 88
	}

	[Token(Token = "0x17000683")]
	public int Second
	{
		[Address(RVA = "0x15F7E60", Offset = "0x15F7E60", Length = "0x58")]
		[Token(Token = "0x600191D")]
		 get { } //Length: 88
	}

	[Token(Token = "0x1700067E")]
	public int Year
	{
		[Address(RVA = "0x15F7CA8", Offset = "0x15F7CA8", Length = "0x58")]
		[Token(Token = "0x6001918")]
		 get { } //Length: 88
	}

	[Token(Token = "0x17000685")]
	public int ZoneHour
	{
		[Address(RVA = "0x15F7FD0", Offset = "0x15F7FD0", Length = "0x8")]
		[Token(Token = "0x600191F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000686")]
	public int ZoneMinute
	{
		[Address(RVA = "0x15F7FD8", Offset = "0x15F7FD8", Length = "0x8")]
		[Token(Token = "0x6001920")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x15F92C4", Offset = "0x15F92C4", Length = "0x3B0")]
	[Token(Token = "0x6001929")]
	private static XsdDateTime() { }

	[Address(RVA = "0x15F7B04", Offset = "0x15F7B04", Length = "0x194")]
	[Token(Token = "0x6001915")]
	public XsdDateTime(DateTimeOffset dateTimeOffset, XsdDateTimeFlags kinds) { }

	[Address(RVA = "0x15F7A94", Offset = "0x15F7A94", Length = "0x70")]
	[Token(Token = "0x6001914")]
	public XsdDateTime(DateTimeOffset dateTimeOffset) { }

	[Address(RVA = "0x15F78C0", Offset = "0x15F78C0", Length = "0x1D4")]
	[Token(Token = "0x6001913")]
	public XsdDateTime(DateTime dateTime, XsdDateTimeFlags kinds) { }

	[Address(RVA = "0x15F6A10", Offset = "0x15F6A10", Length = "0x190")]
	[Token(Token = "0x600190F")]
	public XsdDateTime(string text, XsdDateTimeFlags kinds) { }

	[Address(RVA = "0x15F777C", Offset = "0x15F777C", Length = "0x84")]
	[Token(Token = "0x6001910")]
	private XsdDateTime(Parser parser) { }

	[Address(RVA = "0x15F7D58", Offset = "0x15F7D58", Length = "0x58")]
	[Token(Token = "0x600191A")]
	public int get_Day() { }

	[Address(RVA = "0x15F7EB8", Offset = "0x15F7EB8", Length = "0x118")]
	[Token(Token = "0x600191E")]
	public int get_Fraction() { }

	[Address(RVA = "0x15F7DB0", Offset = "0x15F7DB0", Length = "0x58")]
	[Token(Token = "0x600191B")]
	public int get_Hour() { }

	[Address(RVA = "0x15F7CA0", Offset = "0x15F7CA0", Length = "0x8")]
	[Token(Token = "0x6001917")]
	private XsdDateTimeKind get_InternalKind() { }

	[Address(RVA = "0x15F7C98", Offset = "0x15F7C98", Length = "0x8")]
	[Token(Token = "0x6001916")]
	private DateTimeTypeCode get_InternalTypeCode() { }

	[Address(RVA = "0x15F7E08", Offset = "0x15F7E08", Length = "0x58")]
	[Token(Token = "0x600191C")]
	public int get_Minute() { }

	[Address(RVA = "0x15F7D00", Offset = "0x15F7D00", Length = "0x58")]
	[Token(Token = "0x6001919")]
	public int get_Month() { }

	[Address(RVA = "0x15F7E60", Offset = "0x15F7E60", Length = "0x58")]
	[Token(Token = "0x600191D")]
	public int get_Second() { }

	[Address(RVA = "0x15F7CA8", Offset = "0x15F7CA8", Length = "0x58")]
	[Token(Token = "0x6001918")]
	public int get_Year() { }

	[Address(RVA = "0x15F7FD0", Offset = "0x15F7FD0", Length = "0x8")]
	[Token(Token = "0x600191F")]
	public int get_ZoneHour() { }

	[Address(RVA = "0x15F7FD8", Offset = "0x15F7FD8", Length = "0x8")]
	[Token(Token = "0x6001920")]
	public int get_ZoneMinute() { }

	[Address(RVA = "0x15F76C0", Offset = "0x15F76C0", Length = "0xBC")]
	[Token(Token = "0x6001911")]
	private void InitiateXsdDateTime(Parser parser) { }

	[Address(RVA = "0x15F9050", Offset = "0x15F9050", Length = "0x68")]
	[Token(Token = "0x6001927")]
	private void IntToCharArray(Char[] text, int start, int value, int digits) { }

	[Address(RVA = "0x15F7FE0", Offset = "0x15F7FE0", Length = "0x51C")]
	[Token(Token = "0x6001921")]
	public static DateTime op_Implicit(XsdDateTime xdt) { }

	[Address(RVA = "0x15F84FC", Offset = "0x15F84FC", Length = "0x350")]
	[Token(Token = "0x6001922")]
	public static DateTimeOffset op_Implicit(XsdDateTime xdt) { }

	[Address(RVA = "0x15F8CBC", Offset = "0x15F8CBC", Length = "0x144")]
	[Token(Token = "0x6001924")]
	private void PrintDate(StringBuilder sb) { }

	[Address(RVA = "0x15F8E00", Offset = "0x15F8E00", Length = "0x250")]
	[Token(Token = "0x6001925")]
	private void PrintTime(StringBuilder sb) { }

	[Address(RVA = "0x15F9120", Offset = "0x15F9120", Length = "0x1A4")]
	[Token(Token = "0x6001926")]
	private void PrintZone(StringBuilder sb) { }

	[Address(RVA = "0x15F90B8", Offset = "0x15F90B8", Length = "0x68")]
	[Token(Token = "0x6001928")]
	private void ShortToCharArray(Char[] text, int start, int value) { }

	[Address(RVA = "0x15F884C", Offset = "0x15F884C", Length = "0x470")]
	[Token(Token = "0x6001923")]
	public virtual string ToString() { }

	[Address(RVA = "0x15F7800", Offset = "0x15F7800", Length = "0xC0")]
	[Token(Token = "0x6001912")]
	internal static bool TryParse(string text, XsdDateTimeFlags kinds, out XsdDateTime result) { }

}

