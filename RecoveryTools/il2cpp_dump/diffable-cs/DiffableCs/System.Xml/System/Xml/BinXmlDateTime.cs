namespace System.Xml;

[Token(Token = "0x2000010")]
internal abstract class BinXmlDateTime
{
	[Token(Token = "0x400006A")]
	internal static Int32[] KatmaiTimeScaleMultiplicator; //Field offset: 0x0
	[Token(Token = "0x400006B")]
	private static readonly double SQLTicksPerMillisecond; //Field offset: 0x8
	[Token(Token = "0x400006C")]
	public static readonly int SQLTicksPerSecond; //Field offset: 0x10
	[Token(Token = "0x400006D")]
	public static readonly int SQLTicksPerMinute; //Field offset: 0x14
	[Token(Token = "0x400006E")]
	public static readonly int SQLTicksPerHour; //Field offset: 0x18
	[Token(Token = "0x400006F")]
	private static readonly int SQLTicksPerDay; //Field offset: 0x1C

	[Address(RVA = "0x1537240", Offset = "0x1537240", Length = "0xB4")]
	[Token(Token = "0x6000047")]
	private static BinXmlDateTime() { }

	[Address(RVA = "0x1535960", Offset = "0x1535960", Length = "0x15C")]
	[Token(Token = "0x600002D")]
	private static void BreakDownXsdDate(long val, out int yr, out int mnth, out int day, out bool negTimeZone, out int hr, out int min) { }

	[Address(RVA = "0x1535798", Offset = "0x1535798", Length = "0x1C8")]
	[Token(Token = "0x600002C")]
	private static void BreakDownXsdDateTime(long val, out int yr, out int mnth, out int day, out int hr, out int min, out int sec, out int ms) { }

	[Address(RVA = "0x1535ABC", Offset = "0x1535ABC", Length = "0x100")]
	[Token(Token = "0x600002E")]
	private static void BreakDownXsdTime(long val, out int hr, out int min, out int sec, out int ms) { }

	[Address(RVA = "0x1536A90", Offset = "0x1536A90", Length = "0x118")]
	[Token(Token = "0x6000045")]
	private static int GetFractions(DateTime dt) { }

	[Address(RVA = "0x1536FB4", Offset = "0x1536FB4", Length = "0x13C")]
	[Token(Token = "0x6000046")]
	private static int GetFractions(DateTimeOffset dt) { }

	[Address(RVA = "0x153629C", Offset = "0x153629C", Length = "0x74")]
	[Token(Token = "0x6000042")]
	private static long GetKatmaiDateTicks(Byte[] data, ref int pos) { }

	[Address(RVA = "0x15363A4", Offset = "0x15363A4", Length = "0x228")]
	[Token(Token = "0x6000043")]
	private static long GetKatmaiTimeTicks(Byte[] data, ref int pos) { }

	[Address(RVA = "0x153673C", Offset = "0x153673C", Length = "0x54")]
	[Token(Token = "0x6000044")]
	private static long GetKatmaiTimeZoneTicks(Byte[] data, int pos) { }

	[Address(RVA = "0x1535FC0", Offset = "0x1535FC0", Length = "0xF4")]
	[Token(Token = "0x6000033")]
	public static DateTime SqlDateTimeToDateTime(int dateticks, uint timeticks) { }

	[Address(RVA = "0x1535E80", Offset = "0x1535E80", Length = "0x140")]
	[Token(Token = "0x6000032")]
	public static string SqlDateTimeToString(int dateticks, uint timeticks) { }

	[Address(RVA = "0x15361A8", Offset = "0x15361A8", Length = "0x74")]
	[Token(Token = "0x6000035")]
	public static DateTime SqlSmallDateTimeToDateTime(short dateticks, ushort timeticks) { }

	[Address(RVA = "0x15360B4", Offset = "0x15360B4", Length = "0xF4")]
	[Token(Token = "0x6000034")]
	public static string SqlSmallDateTimeToString(short dateticks, ushort timeticks) { }

	[Address(RVA = "0x1535084", Offset = "0x1535084", Length = "0x5C")]
	[Token(Token = "0x6000024")]
	private static void Write2Dig(StringBuilder sb, int val) { }

	[Address(RVA = "0x1535184", Offset = "0x1535184", Length = "0xAC")]
	[Token(Token = "0x6000026")]
	private static void Write3Dec(StringBuilder sb, int val) { }

	[Address(RVA = "0x15350E0", Offset = "0x15350E0", Length = "0xA4")]
	[Token(Token = "0x6000025")]
	private static void Write4DigNeg(StringBuilder sb, int val) { }

	[Address(RVA = "0x1535230", Offset = "0x1535230", Length = "0xB4")]
	[Token(Token = "0x6000027")]
	private static void WriteDate(StringBuilder sb, int yr, int mnth, int day) { }

	[Address(RVA = "0x15352E4", Offset = "0x15352E4", Length = "0xEC")]
	[Token(Token = "0x6000028")]
	private static void WriteTime(StringBuilder sb, int hr, int min, int sec, int ms) { }

	[Address(RVA = "0x15353D0", Offset = "0x15353D0", Length = "0x1F4")]
	[Token(Token = "0x6000029")]
	private static void WriteTimeFullPrecision(StringBuilder sb, int hr, int min, int sec, int fraction) { }

	[Address(RVA = "0x15356C4", Offset = "0x15356C4", Length = "0xD4")]
	[Token(Token = "0x600002B")]
	private static void WriteTimeZone(StringBuilder sb, bool negTimeZone, int hr, int min) { }

	[Address(RVA = "0x15355C4", Offset = "0x15355C4", Length = "0x100")]
	[Token(Token = "0x600002A")]
	private static void WriteTimeZone(StringBuilder sb, TimeSpan zone) { }

	[Address(RVA = "0x1535BBC", Offset = "0x1535BBC", Length = "0x108")]
	[Token(Token = "0x600002F")]
	public static string XsdDateTimeToString(long val) { }

	[Address(RVA = "0x1535CC4", Offset = "0x1535CC4", Length = "0xE4")]
	[Token(Token = "0x6000030")]
	public static string XsdDateToString(long val) { }

	[Address(RVA = "0x1536630", Offset = "0x1536630", Length = "0x64")]
	[Token(Token = "0x6000039")]
	public static DateTimeOffset XsdKatmaiDateOffsetToDateTimeOffset(Byte[] data, int offset) { }

	[Address(RVA = "0x1536CD8", Offset = "0x1536CD8", Length = "0x13C")]
	[Token(Token = "0x600003F")]
	public static string XsdKatmaiDateOffsetToString(Byte[] data, int offset) { }

	[Address(RVA = "0x1536694", Offset = "0x1536694", Length = "0xA8")]
	[Token(Token = "0x600003A")]
	public static DateTimeOffset XsdKatmaiDateTimeOffsetToDateTimeOffset(Byte[] data, int offset) { }

	[Address(RVA = "0x1536E14", Offset = "0x1536E14", Length = "0x1A0")]
	[Token(Token = "0x6000040")]
	public static string XsdKatmaiDateTimeOffsetToString(Byte[] data, int offset) { }

	[Address(RVA = "0x1536310", Offset = "0x1536310", Length = "0x94")]
	[Token(Token = "0x6000037")]
	public static DateTime XsdKatmaiDateTimeToDateTime(Byte[] data, int offset) { }

	[Address(RVA = "0x1536910", Offset = "0x1536910", Length = "0x180")]
	[Token(Token = "0x600003D")]
	public static string XsdKatmaiDateTimeToString(Byte[] data, int offset) { }

	[Address(RVA = "0x153621C", Offset = "0x153621C", Length = "0x80")]
	[Token(Token = "0x6000036")]
	public static DateTime XsdKatmaiDateToDateTime(Byte[] data, int offset) { }

	[Address(RVA = "0x15367F4", Offset = "0x15367F4", Length = "0x11C")]
	[Token(Token = "0x600003C")]
	public static string XsdKatmaiDateToString(Byte[] data, int offset) { }

	[Address(RVA = "0x1536790", Offset = "0x1536790", Length = "0x64")]
	[Token(Token = "0x600003B")]
	public static DateTimeOffset XsdKatmaiTimeOffsetToDateTimeOffset(Byte[] data, int offset) { }

	[Address(RVA = "0x15370F0", Offset = "0x15370F0", Length = "0x150")]
	[Token(Token = "0x6000041")]
	public static string XsdKatmaiTimeOffsetToString(Byte[] data, int offset) { }

	[Address(RVA = "0x15365CC", Offset = "0x15365CC", Length = "0x64")]
	[Token(Token = "0x6000038")]
	public static DateTime XsdKatmaiTimeToDateTime(Byte[] data, int offset) { }

	[Address(RVA = "0x1536BA8", Offset = "0x1536BA8", Length = "0x130")]
	[Token(Token = "0x600003E")]
	public static string XsdKatmaiTimeToString(Byte[] data, int offset) { }

	[Address(RVA = "0x1535DA8", Offset = "0x1535DA8", Length = "0xD8")]
	[Token(Token = "0x6000031")]
	public static string XsdTimeToString(long val) { }

}

