namespace Newtonsoft.Json;

[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x2000024")]
public abstract class JsonReader : IDisposable
{
	[NullableContext(0)]
	[Token(Token = "0x2000025")]
	private enum State
	{
		Start = 0,
		Complete = 1,
		Property = 2,
		ObjectStart = 3,
		Object = 4,
		ArrayStart = 5,
		Array = 6,
		Closed = 7,
		PostValue = 8,
		ConstructorStart = 9,
		Constructor = 10,
		Error = 11,
		Finished = 12,
	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400005C")]
	private JsonToken _tokenType; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400005D")]
	private object _value; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400005E")]
	internal char _quoteChar; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400005F")]
	internal State _currentState; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000060")]
	private JsonPosition _currentPosition; //Field offset: 0x28
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000061")]
	private CultureInfo _culture; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000062")]
	private DateTimeZoneHandling _dateTimeZoneHandling; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000063")]
	private Nullable<Int32> _maxDepth; //Field offset: 0x4C
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000064")]
	private bool _hasExceededMaxDepth; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000065")]
	internal DateParseHandling _dateParseHandling; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000066")]
	internal FloatParseHandling _floatParseHandling; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000067")]
	private string _dateFormatString; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000068")]
	private List<JsonPosition> _stack; //Field offset: 0x68
	[CompilerGenerated]
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000069")]
	private bool <CloseInput>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[FieldOffset(Offset = "0x71")]
	[Token(Token = "0x400006A")]
	private bool <SupportMultipleContent>k__BackingField; //Field offset: 0x71

	[Token(Token = "0x17000016")]
	public bool CloseInput
	{
		[Address(RVA = "0x131D4E8", Offset = "0x131D4E8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000048")]
		 get { } //Length: 8
		[Address(RVA = "0x131D4F0", Offset = "0x131D4F0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000049")]
		 set { } //Length: 8
	}

	[Nullable(1)]
	[Token(Token = "0x17000022")]
	public CultureInfo Culture
	{
		[Address(RVA = "0x131D970", Offset = "0x131D970", Length = "0x68")]
		[NullableContext(1)]
		[Token(Token = "0x600005B")]
		 get { } //Length: 104
		[Address(RVA = "0x131D9D8", Offset = "0x131D9D8", Length = "0x8")]
		[NullableContext(1)]
		[Token(Token = "0x600005C")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000015")]
	protected State CurrentState
	{
		[Address(RVA = "0x131D4E0", Offset = "0x131D4E0", Length = "0x8")]
		[Token(Token = "0x6000047")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700001B")]
	public string DateFormatString
	{
		[Address(RVA = "0x131D634", Offset = "0x131D634", Length = "0x8")]
		[Token(Token = "0x6000052")]
		 get { } //Length: 8
		[Address(RVA = "0x131D63C", Offset = "0x131D63C", Length = "0x8")]
		[Token(Token = "0x6000053")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000019")]
	public DateParseHandling DateParseHandling
	{
		[Address(RVA = "0x131D56C", Offset = "0x131D56C", Length = "0x8")]
		[Token(Token = "0x600004E")]
		 get { } //Length: 8
		[Address(RVA = "0x131D574", Offset = "0x131D574", Length = "0x5C")]
		[Token(Token = "0x600004F")]
		 set { } //Length: 92
	}

	[Token(Token = "0x17000018")]
	public DateTimeZoneHandling DateTimeZoneHandling
	{
		[Address(RVA = "0x131D508", Offset = "0x131D508", Length = "0x8")]
		[Token(Token = "0x600004C")]
		 get { } //Length: 8
		[Address(RVA = "0x131D510", Offset = "0x131D510", Length = "0x5C")]
		[Token(Token = "0x600004D")]
		 set { } //Length: 92
	}

	[Token(Token = "0x17000020")]
	public override int Depth
	{
		[Address(RVA = "0x131D7F0", Offset = "0x131D7F0", Length = "0x78")]
		[Token(Token = "0x6000059")]
		 get { } //Length: 120
	}

	[Token(Token = "0x1700001A")]
	public FloatParseHandling FloatParseHandling
	{
		[Address(RVA = "0x131D5D0", Offset = "0x131D5D0", Length = "0x8")]
		[Token(Token = "0x6000050")]
		 get { } //Length: 8
		[Address(RVA = "0x131D5D8", Offset = "0x131D5D8", Length = "0x5C")]
		[Token(Token = "0x6000051")]
		 set { } //Length: 92
	}

	[Token(Token = "0x1700001C")]
	public Nullable<Int32> MaxDepth
	{
		[Address(RVA = "0x131D644", Offset = "0x131D644", Length = "0x8")]
		[Token(Token = "0x6000054")]
		 get { } //Length: 8
		[Address(RVA = "0x131D64C", Offset = "0x131D64C", Length = "0x180")]
		[Token(Token = "0x6000055")]
		 set { } //Length: 384
	}

	[Nullable(1)]
	[Token(Token = "0x17000021")]
	public override string Path
	{
		[Address(RVA = "0x131D868", Offset = "0x131D868", Length = "0x108")]
		[NullableContext(1)]
		[Token(Token = "0x600005A")]
		 get { } //Length: 264
	}

	[Token(Token = "0x17000017")]
	public bool SupportMultipleContent
	{
		[Address(RVA = "0x131D4F8", Offset = "0x131D4F8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600004A")]
		 get { } //Length: 8
		[Address(RVA = "0x131D500", Offset = "0x131D500", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600004B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700001D")]
	public override JsonToken TokenType
	{
		[Address(RVA = "0x131D7CC", Offset = "0x131D7CC", Length = "0x8")]
		[Token(Token = "0x6000056")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700001E")]
	public override object Value
	{
		[Address(RVA = "0x131D7D4", Offset = "0x131D7D4", Length = "0x8")]
		[Token(Token = "0x6000057")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700001F")]
	public override Type ValueType
	{
		[Address(RVA = "0x131D7DC", Offset = "0x131D7DC", Length = "0x14")]
		[Token(Token = "0x6000058")]
		 get { } //Length: 20
	}

	[Address(RVA = "0x131DA84", Offset = "0x131DA84", Length = "0x98")]
	[Token(Token = "0x600005E")]
	protected JsonReader() { }

	[Address(RVA = "0x132121C", Offset = "0x132121C", Length = "0x14")]
	[Token(Token = "0x6000082")]
	public override void Close() { }

	[Address(RVA = "0x1320DA4", Offset = "0x1320DA4", Length = "0x4C")]
	[NullableContext(1)]
	[Token(Token = "0x6000074")]
	internal JsonReaderException CreateUnexpectedEndException() { }

	[Address(RVA = "0x13211F8", Offset = "0x13211F8", Length = "0x24")]
	[Token(Token = "0x6000081")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x131D4E8", Offset = "0x131D4E8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000048")]
	public bool get_CloseInput() { }

	[Address(RVA = "0x131D970", Offset = "0x131D970", Length = "0x68")]
	[NullableContext(1)]
	[Token(Token = "0x600005B")]
	public CultureInfo get_Culture() { }

	[Address(RVA = "0x131D4E0", Offset = "0x131D4E0", Length = "0x8")]
	[Token(Token = "0x6000047")]
	protected State get_CurrentState() { }

	[Address(RVA = "0x131D634", Offset = "0x131D634", Length = "0x8")]
	[Token(Token = "0x6000052")]
	public string get_DateFormatString() { }

	[Address(RVA = "0x131D56C", Offset = "0x131D56C", Length = "0x8")]
	[Token(Token = "0x600004E")]
	public DateParseHandling get_DateParseHandling() { }

	[Address(RVA = "0x131D508", Offset = "0x131D508", Length = "0x8")]
	[Token(Token = "0x600004C")]
	public DateTimeZoneHandling get_DateTimeZoneHandling() { }

	[Address(RVA = "0x131D7F0", Offset = "0x131D7F0", Length = "0x78")]
	[Token(Token = "0x6000059")]
	public override int get_Depth() { }

	[Address(RVA = "0x131D5D0", Offset = "0x131D5D0", Length = "0x8")]
	[Token(Token = "0x6000050")]
	public FloatParseHandling get_FloatParseHandling() { }

	[Address(RVA = "0x131D644", Offset = "0x131D644", Length = "0x8")]
	[Token(Token = "0x6000054")]
	public Nullable<Int32> get_MaxDepth() { }

	[Address(RVA = "0x131D868", Offset = "0x131D868", Length = "0x108")]
	[NullableContext(1)]
	[Token(Token = "0x600005A")]
	public override string get_Path() { }

	[Address(RVA = "0x131D4F8", Offset = "0x131D4F8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600004A")]
	public bool get_SupportMultipleContent() { }

	[Address(RVA = "0x131D7CC", Offset = "0x131D7CC", Length = "0x8")]
	[Token(Token = "0x6000056")]
	public override JsonToken get_TokenType() { }

	[Address(RVA = "0x131D7D4", Offset = "0x131D7D4", Length = "0x8")]
	[Token(Token = "0x6000057")]
	public override object get_Value() { }

	[Address(RVA = "0x131D7DC", Offset = "0x131D7DC", Length = "0x14")]
	[Token(Token = "0x6000058")]
	public override Type get_ValueType() { }

	[Address(RVA = "0x131E414", Offset = "0x131E414", Length = "0x4C")]
	[Token(Token = "0x6000088")]
	private JsonToken GetContentToken() { }

	[Address(RVA = "0x131D9E0", Offset = "0x131D9E0", Length = "0xA4")]
	[Token(Token = "0x600005D")]
	internal JsonPosition GetPosition(int depth) { }

	[Address(RVA = "0x1320FEC", Offset = "0x1320FEC", Length = "0xA8")]
	[Token(Token = "0x600007F")]
	private JsonContainerType GetTypeForCloseToken(JsonToken token) { }

	[Address(RVA = "0x132160C", Offset = "0x132160C", Length = "0x4C")]
	[Token(Token = "0x6000087")]
	internal bool MoveToContent() { }

	[Address(RVA = "0x131E058", Offset = "0x131E058", Length = "0x8")]
	[Token(Token = "0x6000061")]
	private JsonContainerType Peek() { }

	[Address(RVA = "0x131DE50", Offset = "0x131DE50", Length = "0x208")]
	[Token(Token = "0x6000060")]
	private JsonContainerType Pop() { }

	[Address(RVA = "0x131DB1C", Offset = "0x131DB1C", Length = "0x314")]
	[Token(Token = "0x600005F")]
	private void Push(JsonContainerType value) { }

	[Token(Token = "0x6000062")]
	public abstract bool Read() { }

	[Address(RVA = "0x1321230", Offset = "0x1321230", Length = "0x54")]
	[Token(Token = "0x6000083")]
	internal void ReadAndAssert() { }

	[Address(RVA = "0x13215DC", Offset = "0x13215DC", Length = "0x30")]
	[Token(Token = "0x6000086")]
	internal bool ReadAndMoveToContent() { }

	[Address(RVA = "0x131F140", Offset = "0x131F140", Length = "0x1C0")]
	[NullableContext(1)]
	[Token(Token = "0x6000068")]
	private bool ReadArrayElementIntoByteArrayReportDone(List<Byte> buffer) { }

	[Address(RVA = "0x131F044", Offset = "0x131F044", Length = "0xF0")]
	[NullableContext(1)]
	[Token(Token = "0x6000067")]
	internal Byte[] ReadArrayIntoByteArray() { }

	[Address(RVA = "0x131F79C", Offset = "0x131F79C", Length = "0x340")]
	[Token(Token = "0x600006B")]
	public override Nullable<Boolean> ReadAsBoolean() { }

	[Address(RVA = "0x131EA4C", Offset = "0x131EA4C", Length = "0x3E8")]
	[Token(Token = "0x6000066")]
	public override Byte[] ReadAsBytes() { }

	[Address(RVA = "0x132039C", Offset = "0x132039C", Length = "0x2A8")]
	[Token(Token = "0x600006F")]
	public override Nullable<DateTime> ReadAsDateTime() { }

	[Address(RVA = "0x13208BC", Offset = "0x13208BC", Length = "0x2A0")]
	[Token(Token = "0x6000071")]
	public override Nullable<DateTimeOffset> ReadAsDateTimeOffset() { }

	[Address(RVA = "0x131FC8C", Offset = "0x131FC8C", Length = "0x478")]
	[Token(Token = "0x600006D")]
	public override Nullable<Decimal> ReadAsDecimal() { }

	[Address(RVA = "0x131F300", Offset = "0x131F300", Length = "0x2F4")]
	[Token(Token = "0x6000069")]
	public override Nullable<Double> ReadAsDouble() { }

	[Address(RVA = "0x131E060", Offset = "0x131E060", Length = "0x3B4")]
	[Token(Token = "0x6000063")]
	public override Nullable<Int32> ReadAsInt32() { }

	[Address(RVA = "0x131E7B4", Offset = "0x131E7B4", Length = "0x298")]
	[Token(Token = "0x6000065")]
	public override string ReadAsString() { }

	[Address(RVA = "0x131FADC", Offset = "0x131FADC", Length = "0x1B0")]
	[Token(Token = "0x600006C")]
	internal Nullable<Boolean> ReadBooleanString(string s) { }

	[Address(RVA = "0x1320B5C", Offset = "0x1320B5C", Length = "0x248")]
	[Token(Token = "0x6000072")]
	internal Nullable<DateTimeOffset> ReadDateTimeOffsetString(string s) { }

	[Address(RVA = "0x1320644", Offset = "0x1320644", Length = "0x278")]
	[Token(Token = "0x6000070")]
	internal Nullable<DateTime> ReadDateTimeString(string s) { }

	[Address(RVA = "0x1320104", Offset = "0x1320104", Length = "0x298")]
	[Token(Token = "0x600006E")]
	internal Nullable<Decimal> ReadDecimalString(string s) { }

	[Address(RVA = "0x131F5F4", Offset = "0x131F5F4", Length = "0x1A8")]
	[Token(Token = "0x600006A")]
	internal Nullable<Double> ReadDoubleString(string s) { }

	[Address(RVA = "0x131F000", Offset = "0x131F000", Length = "0x44")]
	[Token(Token = "0x6000073")]
	internal void ReaderReadAndAssert() { }

	[Address(RVA = "0x13212D8", Offset = "0x13212D8", Length = "0x304")]
	[Token(Token = "0x6000085")]
	internal bool ReadForType(JsonContract contract, bool hasConverter) { }

	[Address(RVA = "0x132128C", Offset = "0x132128C", Length = "0x4C")]
	[Token(Token = "0x6000084")]
	internal void ReadForTypeAndAssert(JsonContract contract, bool hasConverter) { }

	[Address(RVA = "0x131E604", Offset = "0x131E604", Length = "0x1B0")]
	[Token(Token = "0x6000064")]
	internal Nullable<Int32> ReadInt32String(string s) { }

	[Address(RVA = "0x131EE34", Offset = "0x131EE34", Length = "0x1CC")]
	[Token(Token = "0x6000075")]
	internal void ReadIntoWrappedTypeObject() { }

	[Address(RVA = "0x131D4F0", Offset = "0x131D4F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000049")]
	public void set_CloseInput(bool value) { }

	[Address(RVA = "0x131D9D8", Offset = "0x131D9D8", Length = "0x8")]
	[NullableContext(1)]
	[Token(Token = "0x600005C")]
	public void set_Culture(CultureInfo value) { }

	[Address(RVA = "0x131D63C", Offset = "0x131D63C", Length = "0x8")]
	[Token(Token = "0x6000053")]
	public void set_DateFormatString(string value) { }

	[Address(RVA = "0x131D574", Offset = "0x131D574", Length = "0x5C")]
	[Token(Token = "0x600004F")]
	public void set_DateParseHandling(DateParseHandling value) { }

	[Address(RVA = "0x131D510", Offset = "0x131D510", Length = "0x5C")]
	[Token(Token = "0x600004D")]
	public void set_DateTimeZoneHandling(DateTimeZoneHandling value) { }

	[Address(RVA = "0x131D5D8", Offset = "0x131D5D8", Length = "0x5C")]
	[Token(Token = "0x6000051")]
	public void set_FloatParseHandling(FloatParseHandling value) { }

	[Address(RVA = "0x131D64C", Offset = "0x131D64C", Length = "0x180")]
	[Token(Token = "0x6000055")]
	public void set_MaxDepth(Nullable<Int32> value) { }

	[Address(RVA = "0x131D500", Offset = "0x131D500", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600004B")]
	public void set_SupportMultipleContent(bool value) { }

	[Address(RVA = "0x1320FC8", Offset = "0x1320FC8", Length = "0x24")]
	[Token(Token = "0x600007E")]
	private void SetFinished() { }

	[Address(RVA = "0x1320F8C", Offset = "0x1320F8C", Length = "0x3C")]
	[Token(Token = "0x600007A")]
	internal void SetPostValueState(bool updateIndex) { }

	[Address(RVA = "0x1321094", Offset = "0x1321094", Length = "0xF4")]
	[Token(Token = "0x600007D")]
	protected void SetStateBasedOnCurrent() { }

	[Address(RVA = "0x131F134", Offset = "0x131F134", Length = "0xC")]
	[Token(Token = "0x6000077")]
	protected void SetToken(JsonToken newToken) { }

	[Address(RVA = "0x131E4E4", Offset = "0x131E4E4", Length = "0x120")]
	[Token(Token = "0x6000079")]
	protected void SetToken(JsonToken newToken, object value, bool updateIndex) { }

	[Address(RVA = "0x1320E88", Offset = "0x1320E88", Length = "0x8")]
	[Token(Token = "0x6000078")]
	protected void SetToken(JsonToken newToken, object value) { }

	[Address(RVA = "0x1320DF0", Offset = "0x1320DF0", Length = "0x98")]
	[Token(Token = "0x6000076")]
	public void Skip() { }

	[Address(RVA = "0x1321188", Offset = "0x1321188", Length = "0x70")]
	[Token(Token = "0x6000080")]
	private override void System.IDisposable.Dispose() { }

	[Address(RVA = "0x131DE30", Offset = "0x131DE30", Length = "0x18")]
	[Token(Token = "0x600007B")]
	private void UpdateScopeWithFinishedValue() { }

	[Address(RVA = "0x1320E90", Offset = "0x1320E90", Length = "0xFC")]
	[Token(Token = "0x600007C")]
	private void ValidateEnd(JsonToken endToken) { }

}

