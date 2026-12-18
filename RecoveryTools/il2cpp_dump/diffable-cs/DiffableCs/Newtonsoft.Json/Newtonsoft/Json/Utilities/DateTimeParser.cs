namespace Newtonsoft.Json.Utilities;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200004C")]
internal struct DateTimeParser
{
	[Token(Token = "0x40001B6")]
	private static readonly Int32[] Power10; //Field offset: 0x0
	[Token(Token = "0x40001B7")]
	private static readonly int Lzyyyy; //Field offset: 0x8
	[Token(Token = "0x40001B8")]
	private static readonly int Lzyyyy_; //Field offset: 0xC
	[Token(Token = "0x40001B9")]
	private static readonly int Lzyyyy_MM; //Field offset: 0x10
	[Token(Token = "0x40001BA")]
	private static readonly int Lzyyyy_MM_; //Field offset: 0x14
	[Token(Token = "0x40001BB")]
	private static readonly int Lzyyyy_MM_dd; //Field offset: 0x18
	[Token(Token = "0x40001BC")]
	private static readonly int Lzyyyy_MM_ddT; //Field offset: 0x1C
	[Token(Token = "0x40001BD")]
	private static readonly int LzHH; //Field offset: 0x20
	[Token(Token = "0x40001BE")]
	private static readonly int LzHH_; //Field offset: 0x24
	[Token(Token = "0x40001BF")]
	private static readonly int LzHH_mm; //Field offset: 0x28
	[Token(Token = "0x40001C0")]
	private static readonly int LzHH_mm_; //Field offset: 0x2C
	[Token(Token = "0x40001C1")]
	private static readonly int LzHH_mm_ss; //Field offset: 0x30
	[Token(Token = "0x40001C2")]
	private static readonly int Lz_; //Field offset: 0x34
	[Token(Token = "0x40001C3")]
	private static readonly int Lz_zz; //Field offset: 0x38
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40001AA")]
	public int Year; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40001AB")]
	public int Month; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40001AC")]
	public int Day; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40001AD")]
	public int Hour; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001AE")]
	public int Minute; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40001AF")]
	public int Second; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001B0")]
	public int Fraction; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40001B1")]
	public int ZoneHour; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001B2")]
	public int ZoneMinute; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40001B3")]
	public ParserTimeZone Zone; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001B4")]
	private Char[] _text; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40001B5")]
	private int _end; //Field offset: 0x30

	[Address(RVA = "0x13398E4", Offset = "0x13398E4", Length = "0x274")]
	[Token(Token = "0x6000227")]
	private static DateTimeParser() { }

	[Address(RVA = "0x1339B58", Offset = "0x1339B58", Length = "0xF0")]
	[Token(Token = "0x6000228")]
	public bool Parse(Char[] text, int startIndex, int length) { }

	[Address(RVA = "0x1339FB4", Offset = "0x1339FB4", Length = "0x98")]
	[Token(Token = "0x600022E")]
	private bool Parse2Digit(int start, out int num) { }

	[Address(RVA = "0x1339ED0", Offset = "0x1339ED0", Length = "0xE4")]
	[Token(Token = "0x600022D")]
	private bool Parse4Digit(int start, out int num) { }

	[Address(RVA = "0x1339DE8", Offset = "0x1339DE8", Length = "0x4C")]
	[Token(Token = "0x600022F")]
	private bool ParseChar(int start, char ch) { }

	[Address(RVA = "0x1339C48", Offset = "0x1339C48", Length = "0x1A0")]
	[Token(Token = "0x6000229")]
	private bool ParseDate(int start) { }

	[Address(RVA = "0x133A04C", Offset = "0x133A04C", Length = "0x2C8")]
	[Token(Token = "0x600022B")]
	private bool ParseTime(ref int start) { }

	[Address(RVA = "0x1339E34", Offset = "0x1339E34", Length = "0x9C")]
	[Token(Token = "0x600022A")]
	private bool ParseTimeAndZoneAndWhitespace(int start) { }

	[Address(RVA = "0x133A314", Offset = "0x133A314", Length = "0x200")]
	[Token(Token = "0x600022C")]
	private bool ParseZone(int start) { }

}

