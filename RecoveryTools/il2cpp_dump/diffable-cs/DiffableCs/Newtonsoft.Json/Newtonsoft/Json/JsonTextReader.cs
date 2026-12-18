namespace Newtonsoft.Json;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200002B")]
public class JsonTextReader : JsonReader, IJsonLineInfo
{
	[FieldOffset(Offset = "0x72")]
	[Token(Token = "0x40000BF")]
	private readonly bool _safeAsync; //Field offset: 0x72
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40000C0")]
	private readonly TextReader _reader; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Nullable(2)]
	[Token(Token = "0x40000C1")]
	private Char[] _chars; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40000C2")]
	private int _charsUsed; //Field offset: 0x88
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x40000C3")]
	private int _charPos; //Field offset: 0x8C
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40000C4")]
	private int _lineStartPos; //Field offset: 0x90
	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x40000C5")]
	private int _lineNumber; //Field offset: 0x94
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40000C6")]
	private bool _isEndOfFile; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40000C7")]
	private StringBuffer _stringBuffer; //Field offset: 0xA0
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x40000C8")]
	private StringReference _stringReference; //Field offset: 0xB0
	[FieldOffset(Offset = "0xC0")]
	[Nullable(2)]
	[Token(Token = "0x40000C9")]
	private IArrayPool<Char> _arrayPool; //Field offset: 0xC0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xC8")]
	[Nullable(2)]
	[Token(Token = "0x40000CA")]
	private JsonNameTable <PropertyNameTable>k__BackingField; //Field offset: 0xC8

	[Token(Token = "0x17000049")]
	public override int LineNumber
	{
		[Address(RVA = "0x132C678", Offset = "0x132C678", Length = "0x48")]
		[Token(Token = "0x6000124")]
		 get { } //Length: 72
	}

	[Token(Token = "0x1700004A")]
	public override int LinePosition
	{
		[Address(RVA = "0x132C6C0", Offset = "0x132C6C0", Length = "0xC")]
		[Token(Token = "0x6000125")]
		 get { } //Length: 12
	}

	[Nullable(2)]
	[Token(Token = "0x17000048")]
	public JsonNameTable PropertyNameTable
	{
		[Address(RVA = "0x1326150", Offset = "0x1326150", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x60000DA")]
		 get { } //Length: 8
		[Address(RVA = "0x1326158", Offset = "0x1326158", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x60000DB")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1326058", Offset = "0x1326058", Length = "0xF8")]
	[Token(Token = "0x60000D9")]
	public JsonTextReader(TextReader reader) { }

	[Address(RVA = "0x132BE10", Offset = "0x132BE10", Length = "0x88")]
	[Token(Token = "0x6000111")]
	private static object BigIntegerParse(string number, CultureInfo culture) { }

	[Address(RVA = "0x1326AFC", Offset = "0x1326AFC", Length = "0x14")]
	[Token(Token = "0x60000E1")]
	private static void BlockCopyChars(Char[] src, int srcOffset, Char[] dst, int dstOffset, int count) { }

	[Address(RVA = "0x132A2F8", Offset = "0x132A2F8", Length = "0xC")]
	[Token(Token = "0x6000102")]
	private void ClearRecentString() { }

	[Address(RVA = "0x132C610", Offset = "0x132C610", Length = "0x60")]
	[Token(Token = "0x6000122")]
	public virtual void Close() { }

	[Address(RVA = "0x1329FBC", Offset = "0x1329FBC", Length = "0x154")]
	[Token(Token = "0x60000FE")]
	private char ConvertUnicode(bool enoughChars) { }

	[Address(RVA = "0x1328CD4", Offset = "0x1328CD4", Length = "0xBC")]
	[Token(Token = "0x60000EF")]
	private JsonReaderException CreateUnexpectedCharacterException(char c) { }

	[Address(RVA = "0x13278A4", Offset = "0x13278A4", Length = "0xF4")]
	[Token(Token = "0x600010C")]
	private void EatWhitespace() { }

	[Address(RVA = "0x132BE98", Offset = "0x132BE98", Length = "0x34")]
	[Token(Token = "0x6000113")]
	private void EndComment(bool setToken, int initialPosition, int endPosition) { }

	[Address(RVA = "0x1326FE0", Offset = "0x1326FE0", Length = "0x44")]
	[Token(Token = "0x60000FA")]
	private void EnsureBuffer() { }

	[Address(RVA = "0x1326160", Offset = "0x1326160", Length = "0x48")]
	[Token(Token = "0x60000DC")]
	private void EnsureBufferNotEmpty() { }

	[Address(RVA = "0x1326D40", Offset = "0x1326D40", Length = "0x20")]
	[Token(Token = "0x60000E6")]
	private bool EnsureChars(int relativePosition, bool append) { }

	[Address(RVA = "0x13299AC", Offset = "0x13299AC", Length = "0x190")]
	[NullableContext(2)]
	[Token(Token = "0x60000F3")]
	private object FinishReadQuotedNumber(ReadType readType) { }

	[Address(RVA = "0x1328F24", Offset = "0x1328F24", Length = "0x240")]
	[NullableContext(2)]
	[Token(Token = "0x60000EE")]
	private object FinishReadQuotedStringValue(ReadType readType) { }

	[Address(RVA = "0x1329F24", Offset = "0x1329F24", Length = "0x98")]
	[Token(Token = "0x60000FC")]
	private void FinishReadStringIntoBuffer(int charPos, int initialPosition, int lastWritePosition) { }

	[Address(RVA = "0x132C678", Offset = "0x132C678", Length = "0x48")]
	[Token(Token = "0x6000124")]
	public override int get_LineNumber() { }

	[Address(RVA = "0x132C6C0", Offset = "0x132C6C0", Length = "0xC")]
	[Token(Token = "0x6000125")]
	public override int get_LinePosition() { }

	[Address(RVA = "0x1326150", Offset = "0x1326150", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(2)]
	[Token(Token = "0x60000DA")]
	public JsonNameTable get_PropertyNameTable() { }

	[Address(RVA = "0x1328BA0", Offset = "0x1328BA0", Length = "0xD0")]
	[Token(Token = "0x60000F7")]
	private void HandleNull() { }

	[Address(RVA = "0x132C670", Offset = "0x132C670", Length = "0x8")]
	[Token(Token = "0x6000123")]
	public override bool HasLineInfo() { }

	[Address(RVA = "0x132C000", Offset = "0x132C000", Length = "0x148")]
	[Token(Token = "0x6000117")]
	private bool IsSeparator(char c) { }

	[Address(RVA = "0x132BECC", Offset = "0x132BECC", Length = "0x5C")]
	[Token(Token = "0x6000114")]
	private bool MatchValue(string value) { }

	[Address(RVA = "0x132BF28", Offset = "0x132BF28", Length = "0xD8")]
	[Token(Token = "0x6000115")]
	private bool MatchValue(bool enoughChars, string value) { }

	[Address(RVA = "0x132924C", Offset = "0x132924C", Length = "0xA4")]
	[Token(Token = "0x6000116")]
	private bool MatchValueWithTrailingSeparator(string value) { }

	[Address(RVA = "0x1326208", Offset = "0x1326208", Length = "0x10")]
	[Token(Token = "0x60000DE")]
	private void OnNewLine(int pos) { }

	[Address(RVA = "0x1327998", Offset = "0x1327998", Length = "0x2BC")]
	[Token(Token = "0x6000112")]
	private void ParseComment(bool setToken) { }

	[Address(RVA = "0x132A9A0", Offset = "0x132A9A0", Length = "0x308")]
	[Token(Token = "0x600010D")]
	private void ParseConstructor() { }

	[Address(RVA = "0x132A894", Offset = "0x132A894", Length = "0x10C")]
	[Token(Token = "0x600011B")]
	private void ParseFalse() { }

	[Address(RVA = "0x1329DB8", Offset = "0x1329DB8", Length = "0xDC")]
	[Token(Token = "0x6000119")]
	private void ParseNull() { }

	[Address(RVA = "0x13291E4", Offset = "0x13291E4", Length = "0x68")]
	[Token(Token = "0x600010E")]
	private void ParseNumber(ReadType readType) { }

	[Address(RVA = "0x1329370", Offset = "0x1329370", Length = "0x80")]
	[Token(Token = "0x6000120")]
	private object ParseNumberNaN(ReadType readType) { }

	[Address(RVA = "0x132C478", Offset = "0x132C478", Length = "0x198")]
	[Token(Token = "0x6000121")]
	private object ParseNumberNaN(ReadType readType, bool matched) { }

	[Address(RVA = "0x132C148", Offset = "0x132C148", Length = "0x198")]
	[Token(Token = "0x600011D")]
	private object ParseNumberNegativeInfinity(ReadType readType, bool matched) { }

	[Address(RVA = "0x1329164", Offset = "0x1329164", Length = "0x80")]
	[Token(Token = "0x600011C")]
	private object ParseNumberNegativeInfinity(ReadType readType) { }

	[Address(RVA = "0x13292F0", Offset = "0x13292F0", Length = "0x80")]
	[Token(Token = "0x600011E")]
	private object ParseNumberPositiveInfinity(ReadType readType) { }

	[Address(RVA = "0x132C2E0", Offset = "0x132C2E0", Length = "0x198")]
	[Token(Token = "0x600011F")]
	private object ParseNumberPositiveInfinity(ReadType readType, bool matched) { }

	[Address(RVA = "0x13274C0", Offset = "0x13274C0", Length = "0x164")]
	[Token(Token = "0x6000104")]
	private bool ParseObject() { }

	[Address(RVA = "0x1327624", Offset = "0x1327624", Length = "0x280")]
	[Token(Token = "0x6000103")]
	private bool ParsePostValue(bool ignoreComments) { }

	[Address(RVA = "0x132A304", Offset = "0x132A304", Length = "0x228")]
	[Token(Token = "0x6000105")]
	private bool ParseProperty() { }

	[Address(RVA = "0x132AD80", Offset = "0x132AD80", Length = "0x1064")]
	[Token(Token = "0x600010F")]
	private void ParseReadNumber(ReadType readType, char firstChar, int initialPosition) { }

	[Address(RVA = "0x1326788", Offset = "0x1326788", Length = "0x374")]
	[Token(Token = "0x60000E0")]
	private void ParseReadString(char quote, ReadType readType) { }

	[Address(RVA = "0x1326218", Offset = "0x1326218", Length = "0x48")]
	[Token(Token = "0x60000DF")]
	private void ParseString(char quote, ReadType readType) { }

	[Address(RVA = "0x132A788", Offset = "0x132A788", Length = "0x10C")]
	[Token(Token = "0x6000118")]
	private void ParseTrue() { }

	[Address(RVA = "0x132ACA8", Offset = "0x132ACA8", Length = "0xD8")]
	[Token(Token = "0x600011A")]
	private void ParseUndefined() { }

	[Address(RVA = "0x1329E94", Offset = "0x1329E94", Length = "0x40")]
	[Token(Token = "0x60000FF")]
	private char ParseUnicode() { }

	[Address(RVA = "0x132A580", Offset = "0x132A580", Length = "0xE4")]
	[Token(Token = "0x6000107")]
	private void ParseUnquotedProperty() { }

	[Address(RVA = "0x1327024", Offset = "0x1327024", Length = "0x49C")]
	[Token(Token = "0x6000109")]
	private bool ParseValue() { }

	[Address(RVA = "0x1326BA8", Offset = "0x1326BA8", Length = "0x198")]
	[Token(Token = "0x60000E4")]
	private void PrepareBufferForReadData(bool append, int charsRequired) { }

	[Address(RVA = "0x1328D90", Offset = "0x1328D90", Length = "0x48")]
	[Token(Token = "0x600010B")]
	private void ProcessCarriageReturn(bool append) { }

	[Address(RVA = "0x1328DD8", Offset = "0x1328DD8", Length = "0x1C")]
	[Token(Token = "0x600010A")]
	private void ProcessLineFeed() { }

	[Address(RVA = "0x1328C70", Offset = "0x1328C70", Length = "0x64")]
	[Token(Token = "0x60000F1")]
	private void ProcessValueComma() { }

	[Address(RVA = "0x1326DD0", Offset = "0x1326DD0", Length = "0x210")]
	[Token(Token = "0x60000E8")]
	public virtual bool Read() { }

	[Address(RVA = "0x13293F0", Offset = "0x13293F0", Length = "0x5BC")]
	[Token(Token = "0x60000F0")]
	public virtual Nullable<Boolean> ReadAsBoolean() { }

	[Address(RVA = "0x13286F8", Offset = "0x13286F8", Length = "0x458")]
	[NullableContext(2)]
	[Token(Token = "0x60000EC")]
	public virtual Byte[] ReadAsBytes() { }

	[Address(RVA = "0x13280E8", Offset = "0x13280E8", Length = "0xC4")]
	[Token(Token = "0x60000EA")]
	public virtual Nullable<DateTime> ReadAsDateTime() { }

	[Address(RVA = "0x1329B3C", Offset = "0x1329B3C", Length = "0xDC")]
	[Token(Token = "0x60000F4")]
	public virtual Nullable<DateTimeOffset> ReadAsDateTimeOffset() { }

	[Address(RVA = "0x1329C18", Offset = "0x1329C18", Length = "0xDC")]
	[Token(Token = "0x60000F5")]
	public virtual Nullable<Decimal> ReadAsDecimal() { }

	[Address(RVA = "0x1329CF4", Offset = "0x1329CF4", Length = "0xC4")]
	[Token(Token = "0x60000F6")]
	public virtual Nullable<Double> ReadAsDouble() { }

	[Address(RVA = "0x1327C54", Offset = "0x1327C54", Length = "0xC4")]
	[Token(Token = "0x60000E9")]
	public virtual Nullable<Int32> ReadAsInt32() { }

	[Address(RVA = "0x13286C4", Offset = "0x13286C4", Length = "0x34")]
	[NullableContext(2)]
	[Token(Token = "0x60000EB")]
	public virtual string ReadAsString() { }

	[Address(RVA = "0x1326D60", Offset = "0x1326D60", Length = "0x70")]
	[Token(Token = "0x60000E7")]
	private bool ReadChars(int relativePosition, bool append) { }

	[Address(RVA = "0x1326B10", Offset = "0x1326B10", Length = "0x8")]
	[Token(Token = "0x60000E3")]
	private int ReadData(bool append) { }

	[Address(RVA = "0x1326B18", Offset = "0x1326B18", Length = "0x90")]
	[Token(Token = "0x60000E5")]
	private int ReadData(bool append, int charsRequired) { }

	[Address(RVA = "0x1328DF4", Offset = "0x1328DF4", Length = "0x130")]
	[Token(Token = "0x60000F8")]
	private void ReadFinished() { }

	[Address(RVA = "0x1328B50", Offset = "0x1328B50", Length = "0x50")]
	[Token(Token = "0x60000F9")]
	private bool ReadNullChar() { }

	[Address(RVA = "0x132A194", Offset = "0x132A194", Length = "0x164")]
	[Token(Token = "0x6000101")]
	private bool ReadNumberCharIntoBuffer(char currentChar, int charPos) { }

	[Address(RVA = "0x132A110", Offset = "0x132A110", Length = "0x84")]
	[Token(Token = "0x6000100")]
	private void ReadNumberIntoBuffer() { }

	[Address(RVA = "0x1327D18", Offset = "0x1327D18", Length = "0x3D0")]
	[NullableContext(2)]
	[Token(Token = "0x60000F2")]
	private object ReadNumberValue(ReadType readType) { }

	[Address(RVA = "0x1326320", Offset = "0x1326320", Length = "0x468")]
	[Token(Token = "0x60000FB")]
	private void ReadStringIntoBuffer(char quote) { }

	[Address(RVA = "0x13281AC", Offset = "0x13281AC", Length = "0x518")]
	[NullableContext(2)]
	[Token(Token = "0x60000ED")]
	private object ReadStringValue(ReadType readType) { }

	[Address(RVA = "0x132A664", Offset = "0x132A664", Length = "0x124")]
	[Token(Token = "0x6000108")]
	private bool ReadUnquotedPropertyReportIfDone(char currentChar, int initialPosition) { }

	[Address(RVA = "0x1326158", Offset = "0x1326158", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(2)]
	[Token(Token = "0x60000DB")]
	public void set_PropertyNameTable(JsonNameTable value) { }

	[Address(RVA = "0x13261A8", Offset = "0x13261A8", Length = "0x60")]
	[Token(Token = "0x60000DD")]
	private void SetNewLine(bool hasNextChar) { }

	[Address(RVA = "0x1326260", Offset = "0x1326260", Length = "0xC0")]
	[Token(Token = "0x60000E2")]
	private void ShiftBufferIfNeeded() { }

	[Address(RVA = "0x132BDE4", Offset = "0x132BDE4", Length = "0x2C")]
	[Token(Token = "0x6000110")]
	private JsonReaderException ThrowReaderError(string message, Exception ex = null) { }

	[Address(RVA = "0x132A52C", Offset = "0x132A52C", Length = "0x54")]
	[Token(Token = "0x6000106")]
	private bool ValidIdentifierChar(char value) { }

	[Address(RVA = "0x1329ED4", Offset = "0x1329ED4", Length = "0x50")]
	[Token(Token = "0x60000FD")]
	private void WriteCharToBuffer(char writeChar, int lastWritePosition, int writeToPosition) { }

}

