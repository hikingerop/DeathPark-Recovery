namespace Newtonsoft.Json;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200002F")]
public abstract class JsonWriter : IDisposable
{
	[NullableContext(0)]
	[Token(Token = "0x2000030")]
	public enum State
	{
		Start = 0,
		Property = 1,
		ObjectStart = 2,
		Object = 3,
		ArrayStart = 4,
		Array = 5,
		ConstructorStart = 6,
		Constructor = 7,
		Closed = 8,
		Error = 9,
	}

	[Token(Token = "0x40000F4")]
	private static readonly State[][] StateArray; //Field offset: 0x0
	[Token(Token = "0x40000F5")]
	internal static readonly State[][] StateArrayTemplate; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Nullable(2)]
	[Token(Token = "0x40000F6")]
	private List<JsonPosition> _stack; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000F7")]
	private JsonPosition _currentPosition; //Field offset: 0x18
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000F8")]
	private State _currentState; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40000F9")]
	private Formatting _formatting; //Field offset: 0x34
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000FA")]
	private bool <CloseOutput>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[FieldOffset(Offset = "0x39")]
	[Token(Token = "0x40000FB")]
	private bool <AutoCompleteOnClose>k__BackingField; //Field offset: 0x39
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40000FC")]
	private DateFormatHandling _dateFormatHandling; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000FD")]
	private DateTimeZoneHandling _dateTimeZoneHandling; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x40000FE")]
	private StringEscapeHandling _stringEscapeHandling; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000FF")]
	private FloatFormatHandling _floatFormatHandling; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Nullable(2)]
	[Token(Token = "0x4000100")]
	private string _dateFormatString; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Nullable(2)]
	[Token(Token = "0x4000101")]
	private CultureInfo _culture; //Field offset: 0x58

	[Token(Token = "0x1700004E")]
	public bool AutoCompleteOnClose
	{
		[Address(RVA = "0x132EFFC", Offset = "0x132EFFC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000161")]
		 get { } //Length: 8
		[Address(RVA = "0x132F004", Offset = "0x132F004", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000162")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700004D")]
	public bool CloseOutput
	{
		[Address(RVA = "0x132EFEC", Offset = "0x132EFEC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600015F")]
		 get { } //Length: 8
		[Address(RVA = "0x132EFF4", Offset = "0x132EFF4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000160")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000051")]
	internal string ContainerPath
	{
		[Address(RVA = "0x132F0B8", Offset = "0x132F0B8", Length = "0x94")]
		[Token(Token = "0x6000165")]
		internal get { } //Length: 148
	}

	[Token(Token = "0x17000059")]
	public CultureInfo Culture
	{
		[Address(RVA = "0x1325D48", Offset = "0x1325D48", Length = "0x68")]
		[Token(Token = "0x6000174")]
		 get { } //Length: 104
		[Address(RVA = "0x132F290", Offset = "0x132F290", Length = "0x8")]
		[Token(Token = "0x6000175")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000054")]
	public DateFormatHandling DateFormatHandling
	{
		[Address(RVA = "0x132F25C", Offset = "0x132F25C", Length = "0x8")]
		[Token(Token = "0x6000169")]
		 get { } //Length: 8
		[Address(RVA = "0x1325BCC", Offset = "0x1325BCC", Length = "0x5C")]
		[Token(Token = "0x600016A")]
		 set { } //Length: 92
	}

	[Nullable(2)]
	[Token(Token = "0x17000058")]
	public string DateFormatString
	{
		[Address(RVA = "0x132F280", Offset = "0x132F280", Length = "0x8")]
		[NullableContext(2)]
		[Token(Token = "0x6000172")]
		 get { } //Length: 8
		[Address(RVA = "0x132F288", Offset = "0x132F288", Length = "0x8")]
		[NullableContext(2)]
		[Token(Token = "0x6000173")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000055")]
	public DateTimeZoneHandling DateTimeZoneHandling
	{
		[Address(RVA = "0x132F264", Offset = "0x132F264", Length = "0x8")]
		[Token(Token = "0x600016B")]
		 get { } //Length: 8
		[Address(RVA = "0x1325C28", Offset = "0x1325C28", Length = "0x5C")]
		[Token(Token = "0x600016C")]
		 set { } //Length: 92
	}

	[Token(Token = "0x17000057")]
	public FloatFormatHandling FloatFormatHandling
	{
		[Address(RVA = "0x132F278", Offset = "0x132F278", Length = "0x8")]
		[Token(Token = "0x6000170")]
		 get { } //Length: 8
		[Address(RVA = "0x1325C84", Offset = "0x1325C84", Length = "0x5C")]
		[Token(Token = "0x6000171")]
		 set { } //Length: 92
	}

	[Token(Token = "0x17000053")]
	public Formatting Formatting
	{
		[Address(RVA = "0x132F254", Offset = "0x132F254", Length = "0x8")]
		[Token(Token = "0x6000167")]
		 get { } //Length: 8
		[Address(RVA = "0x1325B70", Offset = "0x1325B70", Length = "0x5C")]
		[Token(Token = "0x6000168")]
		 set { } //Length: 92
	}

	[Token(Token = "0x17000052")]
	public string Path
	{
		[Address(RVA = "0x132F14C", Offset = "0x132F14C", Length = "0x108")]
		[Token(Token = "0x6000166")]
		 get { } //Length: 264
	}

	[Token(Token = "0x17000056")]
	public StringEscapeHandling StringEscapeHandling
	{
		[Address(RVA = "0x132F26C", Offset = "0x132F26C", Length = "0x8")]
		[Token(Token = "0x600016D")]
		 get { } //Length: 8
		[Address(RVA = "0x1325CE0", Offset = "0x1325CE0", Length = "0x68")]
		[Token(Token = "0x600016E")]
		 set { } //Length: 104
	}

	[Token(Token = "0x1700004F")]
	protected private int Top
	{
		[Address(RVA = "0x132CF24", Offset = "0x132CF24", Length = "0x50")]
		[Token(Token = "0x6000163")]
		private get { } //Length: 80
	}

	[Token(Token = "0x17000050")]
	public WriteState WriteState
	{
		[Address(RVA = "0x132F014", Offset = "0x132F014", Length = "0xA4")]
		[Token(Token = "0x6000164")]
		 get { } //Length: 164
	}

	[Address(RVA = "0x132ED5C", Offset = "0x132ED5C", Length = "0x290")]
	[Token(Token = "0x600015E")]
	private static JsonWriter() { }

	[Address(RVA = "0x132C89C", Offset = "0x132C89C", Length = "0x2C")]
	[Token(Token = "0x6000176")]
	protected JsonWriter() { }

	[Address(RVA = "0x1330440", Offset = "0x1330440", Length = "0x210")]
	[Token(Token = "0x6000197")]
	internal void AutoComplete(JsonToken tokenBeingWritten) { }

	[Address(RVA = "0x132F494", Offset = "0x132F494", Length = "0x40")]
	[Token(Token = "0x600018E")]
	private void AutoCompleteAll() { }

	[Address(RVA = "0x13301CC", Offset = "0x13301CC", Length = "0xBC")]
	[Token(Token = "0x6000190")]
	private void AutoCompleteClose(JsonContainerType type) { }

	[Address(RVA = "0x132EB70", Offset = "0x132EB70", Length = "0x1EC")]
	[Token(Token = "0x600015D")]
	internal static State[][] BuildStateArray() { }

	[Address(RVA = "0x1330288", Offset = "0x1330288", Length = "0xF8")]
	[Token(Token = "0x6000191")]
	private int CalculateLevelsToComplete(JsonContainerType type) { }

	[Address(RVA = "0x13300D0", Offset = "0x13300D0", Length = "0x60")]
	[Token(Token = "0x600018B")]
	private int CalculateWriteTokenFinalDepth(JsonReader reader) { }

	[Address(RVA = "0x132FF34", Offset = "0x132FF34", Length = "0x64")]
	[Token(Token = "0x600018A")]
	private int CalculateWriteTokenInitialDepth(JsonReader reader) { }

	[Address(RVA = "0x132C958", Offset = "0x132C958", Length = "0x10")]
	[Token(Token = "0x600017B")]
	public override void Close() { }

	[Address(RVA = "0x1331EC8", Offset = "0x1331EC8", Length = "0xB8")]
	[Token(Token = "0x60001C7")]
	private static JsonWriterException CreateUnsupportedTypeException(JsonWriter writer, object value) { }

	[Address(RVA = "0x13330F4", Offset = "0x13330F4", Length = "0x20")]
	[Token(Token = "0x60001C4")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x132EFFC", Offset = "0x132EFFC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000161")]
	public bool get_AutoCompleteOnClose() { }

	[Address(RVA = "0x132EFEC", Offset = "0x132EFEC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600015F")]
	public bool get_CloseOutput() { }

	[Address(RVA = "0x132F0B8", Offset = "0x132F0B8", Length = "0x94")]
	[Token(Token = "0x6000165")]
	internal string get_ContainerPath() { }

	[Address(RVA = "0x1325D48", Offset = "0x1325D48", Length = "0x68")]
	[Token(Token = "0x6000174")]
	public CultureInfo get_Culture() { }

	[Address(RVA = "0x132F25C", Offset = "0x132F25C", Length = "0x8")]
	[Token(Token = "0x6000169")]
	public DateFormatHandling get_DateFormatHandling() { }

	[Address(RVA = "0x132F280", Offset = "0x132F280", Length = "0x8")]
	[NullableContext(2)]
	[Token(Token = "0x6000172")]
	public string get_DateFormatString() { }

	[Address(RVA = "0x132F264", Offset = "0x132F264", Length = "0x8")]
	[Token(Token = "0x600016B")]
	public DateTimeZoneHandling get_DateTimeZoneHandling() { }

	[Address(RVA = "0x132F278", Offset = "0x132F278", Length = "0x8")]
	[Token(Token = "0x6000170")]
	public FloatFormatHandling get_FloatFormatHandling() { }

	[Address(RVA = "0x132F254", Offset = "0x132F254", Length = "0x8")]
	[Token(Token = "0x6000167")]
	public Formatting get_Formatting() { }

	[Address(RVA = "0x132F14C", Offset = "0x132F14C", Length = "0x108")]
	[Token(Token = "0x6000166")]
	public string get_Path() { }

	[Address(RVA = "0x132F26C", Offset = "0x132F26C", Length = "0x8")]
	[Token(Token = "0x600016D")]
	public StringEscapeHandling get_StringEscapeHandling() { }

	[Address(RVA = "0x132CF24", Offset = "0x132CF24", Length = "0x50")]
	[Token(Token = "0x6000163")]
	protected private int get_Top() { }

	[Address(RVA = "0x132F014", Offset = "0x132F014", Length = "0xA4")]
	[Token(Token = "0x6000164")]
	public WriteState get_WriteState() { }

	[Address(RVA = "0x1330130", Offset = "0x1330130", Length = "0x9C")]
	[Token(Token = "0x600018F")]
	private JsonToken GetCloseTokenForType(JsonContainerType type) { }

	[Address(RVA = "0x132E960", Offset = "0x132E960", Length = "0x8")]
	[Token(Token = "0x60001CE")]
	internal void InternalWriteComment() { }

	[Address(RVA = "0x132F4E8", Offset = "0x132F4E8", Length = "0x4")]
	[Token(Token = "0x60001C9")]
	internal void InternalWriteEnd(JsonContainerType container) { }

	[Address(RVA = "0x132CC50", Offset = "0x132CC50", Length = "0x10")]
	[Token(Token = "0x60001CA")]
	internal void InternalWritePropertyName(string name) { }

	[Address(RVA = "0x132D478", Offset = "0x132D478", Length = "0x4")]
	[Token(Token = "0x60001CB")]
	internal void InternalWriteRaw() { }

	[Address(RVA = "0x132C9E8", Offset = "0x132C9E8", Length = "0x40")]
	[Token(Token = "0x60001CC")]
	internal void InternalWriteStart(JsonToken token, JsonContainerType container) { }

	[Address(RVA = "0x132D1E4", Offset = "0x132D1E4", Length = "0x18")]
	[Token(Token = "0x60001CD")]
	internal void InternalWriteValue(JsonToken token) { }

	[Address(RVA = "0x1330064", Offset = "0x1330064", Length = "0x6C")]
	[Token(Token = "0x6000189")]
	private bool IsWriteTokenIncomplete(JsonReader reader, bool writeChildren, int initialDepth) { }

	[Address(RVA = "0x132F274", Offset = "0x132F274", Length = "0x4")]
	[Token(Token = "0x600016F")]
	internal override void OnStringEscapeHandlingChanged() { }

	[Address(RVA = "0x132F00C", Offset = "0x132F00C", Length = "0x8")]
	[Token(Token = "0x600017A")]
	private JsonContainerType Peek() { }

	[Address(RVA = "0x132F3C8", Offset = "0x132F3C8", Length = "0xCC")]
	[Token(Token = "0x6000179")]
	private JsonContainerType Pop() { }

	[Address(RVA = "0x132F2B0", Offset = "0x132F2B0", Length = "0x118")]
	[Token(Token = "0x6000178")]
	private void Push(JsonContainerType value) { }

	[Address(RVA = "0x1333114", Offset = "0x1333114", Length = "0x178")]
	[Token(Token = "0x60001C6")]
	private static void ResolveConvertibleValue(IConvertible convertible, out PrimitiveTypeCode typeCode, out object value) { }

	[Address(RVA = "0x132F004", Offset = "0x132F004", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000162")]
	public void set_AutoCompleteOnClose(bool value) { }

	[Address(RVA = "0x132EFF4", Offset = "0x132EFF4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000160")]
	public void set_CloseOutput(bool value) { }

	[Address(RVA = "0x132F290", Offset = "0x132F290", Length = "0x8")]
	[Token(Token = "0x6000175")]
	public void set_Culture(CultureInfo value) { }

	[Address(RVA = "0x1325BCC", Offset = "0x1325BCC", Length = "0x5C")]
	[Token(Token = "0x600016A")]
	public void set_DateFormatHandling(DateFormatHandling value) { }

	[Address(RVA = "0x132F288", Offset = "0x132F288", Length = "0x8")]
	[NullableContext(2)]
	[Token(Token = "0x6000173")]
	public void set_DateFormatString(string value) { }

	[Address(RVA = "0x1325C28", Offset = "0x1325C28", Length = "0x5C")]
	[Token(Token = "0x600016C")]
	public void set_DateTimeZoneHandling(DateTimeZoneHandling value) { }

	[Address(RVA = "0x1325C84", Offset = "0x1325C84", Length = "0x5C")]
	[Token(Token = "0x6000171")]
	public void set_FloatFormatHandling(FloatFormatHandling value) { }

	[Address(RVA = "0x1325B70", Offset = "0x1325B70", Length = "0x5C")]
	[Token(Token = "0x6000168")]
	public void set_Formatting(Formatting value) { }

	[Address(RVA = "0x1325CE0", Offset = "0x1325CE0", Length = "0x68")]
	[Token(Token = "0x600016E")]
	public void set_StringEscapeHandling(StringEscapeHandling value) { }

	[Address(RVA = "0x133328C", Offset = "0x133328C", Length = "0x1A4")]
	[Token(Token = "0x60001C8")]
	protected void SetWriteState(JsonToken token, object value) { }

	[Address(RVA = "0x1333084", Offset = "0x1333084", Length = "0x70")]
	[Token(Token = "0x60001C3")]
	private override void System.IDisposable.Dispose() { }

	[Address(RVA = "0x1330380", Offset = "0x1330380", Length = "0xB0")]
	[Token(Token = "0x6000192")]
	private void UpdateCurrentState() { }

	[Address(RVA = "0x132F298", Offset = "0x132F298", Length = "0x18")]
	[Token(Token = "0x6000177")]
	internal void UpdateScopeWithFinishedValue() { }

	[Address(RVA = "0x133307C", Offset = "0x133307C", Length = "0x8")]
	[NullableContext(2)]
	[Token(Token = "0x60001C2")]
	public override void WriteComment(string text) { }

	[Address(RVA = "0x132FF98", Offset = "0x132FF98", Length = "0xCC")]
	[Token(Token = "0x600018C")]
	private void WriteConstructorDate(JsonReader reader) { }

	[Address(RVA = "0x132F534", Offset = "0x132F534", Length = "0x8")]
	[Token(Token = "0x6000184")]
	public override void WriteEnd() { }

	[Address(RVA = "0x132F53C", Offset = "0x132F53C", Length = "0xD8")]
	[Token(Token = "0x600018D")]
	private void WriteEnd(JsonContainerType type) { }

	[Address(RVA = "0x1330430", Offset = "0x1330430", Length = "0x4")]
	[Token(Token = "0x6000193")]
	protected override void WriteEnd(JsonToken token) { }

	[Address(RVA = "0x132F4F8", Offset = "0x132F4F8", Length = "0x8")]
	[Token(Token = "0x600017F")]
	public override void WriteEndArray() { }

	[Address(RVA = "0x132F50C", Offset = "0x132F50C", Length = "0x8")]
	[Token(Token = "0x6000181")]
	public override void WriteEndConstructor() { }

	[Address(RVA = "0x132F4E0", Offset = "0x132F4E0", Length = "0x8")]
	[Token(Token = "0x600017D")]
	public override void WriteEndObject() { }

	[Address(RVA = "0x1330434", Offset = "0x1330434", Length = "0x4")]
	[Token(Token = "0x6000194")]
	protected override void WriteIndent() { }

	[Address(RVA = "0x133043C", Offset = "0x133043C", Length = "0x4")]
	[Token(Token = "0x6000196")]
	protected override void WriteIndentSpace() { }

	[Address(RVA = "0x1330650", Offset = "0x1330650", Length = "0x1C")]
	[Token(Token = "0x6000198")]
	public override void WriteNull() { }

	[Address(RVA = "0x132F514", Offset = "0x132F514", Length = "0x10")]
	[Token(Token = "0x6000182")]
	public override void WritePropertyName(string name) { }

	[Address(RVA = "0x132F524", Offset = "0x132F524", Length = "0x10")]
	[Token(Token = "0x6000183")]
	public override void WritePropertyName(string name, bool escape) { }

	[Address(RVA = "0x1330688", Offset = "0x1330688", Length = "0x4")]
	[NullableContext(2)]
	[Token(Token = "0x600019A")]
	public override void WriteRaw(string json) { }

	[Address(RVA = "0x133068C", Offset = "0x133068C", Length = "0x50")]
	[NullableContext(2)]
	[Token(Token = "0x600019B")]
	public override void WriteRawValue(string json) { }

	[Address(RVA = "0x132F4EC", Offset = "0x132F4EC", Length = "0xC")]
	[Token(Token = "0x600017E")]
	public override void WriteStartArray() { }

	[Address(RVA = "0x132F500", Offset = "0x132F500", Length = "0xC")]
	[Token(Token = "0x6000180")]
	public override void WriteStartConstructor(string name) { }

	[Address(RVA = "0x132F4D4", Offset = "0x132F4D4", Length = "0xC")]
	[Token(Token = "0x600017C")]
	public override void WriteStartObject() { }

	[Address(RVA = "0x132F61C", Offset = "0x132F61C", Length = "0x80")]
	[Token(Token = "0x6000186")]
	public void WriteToken(JsonReader reader, bool writeChildren) { }

	[Address(RVA = "0x132F69C", Offset = "0x132F69C", Length = "0x6B4")]
	[NullableContext(2)]
	[Token(Token = "0x6000187")]
	public void WriteToken(JsonToken token, object value) { }

	[Address(RVA = "0x132FD50", Offset = "0x132FD50", Length = "0x1E4")]
	[Token(Token = "0x6000188")]
	internal override void WriteToken(JsonReader reader, bool writeChildren, bool writeDateConstructorAsDate, bool writeComments) { }

	[Address(RVA = "0x132F614", Offset = "0x132F614", Length = "0x8")]
	[Token(Token = "0x6000185")]
	public void WriteToken(JsonReader reader) { }

	[Address(RVA = "0x133066C", Offset = "0x133066C", Length = "0x1C")]
	[Token(Token = "0x6000199")]
	public override void WriteUndefined() { }

	[Address(RVA = "0x13313CC", Offset = "0x13313CC", Length = "0x138")]
	[Token(Token = "0x60001B7")]
	public override void WriteValue(Nullable<Char> value) { }

	[Address(RVA = "0x1331504", Offset = "0x1331504", Length = "0x138")]
	[Token(Token = "0x60001B8")]
	public override void WriteValue(Nullable<Byte> value) { }

	[Address(RVA = "0x133163C", Offset = "0x133163C", Length = "0x138")]
	[CLSCompliant(False)]
	[Token(Token = "0x60001B9")]
	public override void WriteValue(Nullable<SByte> value) { }

	[Address(RVA = "0x1331774", Offset = "0x1331774", Length = "0x178")]
	[Token(Token = "0x60001BA")]
	public override void WriteValue(Nullable<Decimal> value) { }

	[Address(RVA = "0x13318EC", Offset = "0x13318EC", Length = "0x138")]
	[Token(Token = "0x60001BB")]
	public override void WriteValue(Nullable<DateTime> value) { }

	[Address(RVA = "0x1331A24", Offset = "0x1331A24", Length = "0x148")]
	[Token(Token = "0x60001BC")]
	public override void WriteValue(Nullable<DateTimeOffset> value) { }

	[Address(RVA = "0x1331CB4", Offset = "0x1331CB4", Length = "0x138")]
	[Token(Token = "0x60001BE")]
	public override void WriteValue(Nullable<TimeSpan> value) { }

	[Address(RVA = "0x1331DEC", Offset = "0x1331DEC", Length = "0x30")]
	[NullableContext(2)]
	[Token(Token = "0x60001BF")]
	public override void WriteValue(Byte[] value) { }

	[Address(RVA = "0x1331E1C", Offset = "0x1331E1C", Length = "0xAC")]
	[NullableContext(2)]
	[Token(Token = "0x60001C0")]
	public override void WriteValue(Uri value) { }

	[Address(RVA = "0x132D1FC", Offset = "0x132D1FC", Length = "0x134")]
	[NullableContext(2)]
	[Token(Token = "0x60001C1")]
	public override void WriteValue(object value) { }

	[Address(RVA = "0x1331294", Offset = "0x1331294", Length = "0x138")]
	[CLSCompliant(False)]
	[Token(Token = "0x60001B6")]
	public override void WriteValue(Nullable<UInt16> value) { }

	[Address(RVA = "0x1331F80", Offset = "0x1331F80", Length = "0x10FC")]
	[Token(Token = "0x60001C5")]
	internal static void WriteValue(JsonWriter writer, PrimitiveTypeCode typeCode, object value) { }

	[Address(RVA = "0x1331B6C", Offset = "0x1331B6C", Length = "0x148")]
	[Token(Token = "0x60001BD")]
	public override void WriteValue(Nullable<Guid> value) { }

	[Address(RVA = "0x133115C", Offset = "0x133115C", Length = "0x138")]
	[Token(Token = "0x60001B5")]
	public override void WriteValue(Nullable<Int16> value) { }

	[Address(RVA = "0x13307A0", Offset = "0x13307A0", Length = "0x1C")]
	[Token(Token = "0x60001A3")]
	public override void WriteValue(bool value) { }

	[Address(RVA = "0x1330EEC", Offset = "0x1330EEC", Length = "0x138")]
	[Token(Token = "0x60001B3")]
	public override void WriteValue(Nullable<Double> value) { }

	[Address(RVA = "0x13306DC", Offset = "0x13306DC", Length = "0x1C")]
	[NullableContext(2)]
	[Token(Token = "0x600019C")]
	public override void WriteValue(string value) { }

	[Address(RVA = "0x13306F8", Offset = "0x13306F8", Length = "0x1C")]
	[Token(Token = "0x600019D")]
	public override void WriteValue(int value) { }

	[Address(RVA = "0x1330714", Offset = "0x1330714", Length = "0x1C")]
	[CLSCompliant(False)]
	[Token(Token = "0x600019E")]
	public override void WriteValue(uint value) { }

	[Address(RVA = "0x1330730", Offset = "0x1330730", Length = "0x1C")]
	[Token(Token = "0x600019F")]
	public override void WriteValue(long value) { }

	[Address(RVA = "0x133074C", Offset = "0x133074C", Length = "0x1C")]
	[CLSCompliant(False)]
	[Token(Token = "0x60001A0")]
	public override void WriteValue(ulong value) { }

	[Address(RVA = "0x1330768", Offset = "0x1330768", Length = "0x1C")]
	[Token(Token = "0x60001A1")]
	public override void WriteValue(float value) { }

	[Address(RVA = "0x1330784", Offset = "0x1330784", Length = "0x1C")]
	[Token(Token = "0x60001A2")]
	public override void WriteValue(double value) { }

	[Address(RVA = "0x13307BC", Offset = "0x13307BC", Length = "0x1C")]
	[Token(Token = "0x60001A4")]
	public override void WriteValue(short value) { }

	[Address(RVA = "0x13307D8", Offset = "0x13307D8", Length = "0x1C")]
	[CLSCompliant(False)]
	[Token(Token = "0x60001A5")]
	public override void WriteValue(ushort value) { }

	[Address(RVA = "0x13307F4", Offset = "0x13307F4", Length = "0x1C")]
	[Token(Token = "0x60001A6")]
	public override void WriteValue(char value) { }

	[Address(RVA = "0x1331024", Offset = "0x1331024", Length = "0x138")]
	[Token(Token = "0x60001B4")]
	public override void WriteValue(Nullable<Boolean> value) { }

	[Address(RVA = "0x1330810", Offset = "0x1330810", Length = "0x1C")]
	[Token(Token = "0x60001A7")]
	public override void WriteValue(byte value) { }

	[Address(RVA = "0x1330848", Offset = "0x1330848", Length = "0x1C")]
	[Token(Token = "0x60001A9")]
	public override void WriteValue(decimal value) { }

	[Address(RVA = "0x1330864", Offset = "0x1330864", Length = "0x1C")]
	[Token(Token = "0x60001AA")]
	public override void WriteValue(DateTime value) { }

	[Address(RVA = "0x1330880", Offset = "0x1330880", Length = "0x1C")]
	[Token(Token = "0x60001AB")]
	public override void WriteValue(DateTimeOffset value) { }

	[Address(RVA = "0x133089C", Offset = "0x133089C", Length = "0x1C")]
	[Token(Token = "0x60001AC")]
	public override void WriteValue(Guid value) { }

	[Address(RVA = "0x13308B8", Offset = "0x13308B8", Length = "0x1C")]
	[Token(Token = "0x60001AD")]
	public override void WriteValue(TimeSpan value) { }

	[Address(RVA = "0x13308D4", Offset = "0x13308D4", Length = "0x138")]
	[Token(Token = "0x60001AE")]
	public override void WriteValue(Nullable<Int32> value) { }

	[Address(RVA = "0x1330A0C", Offset = "0x1330A0C", Length = "0x138")]
	[CLSCompliant(False)]
	[Token(Token = "0x60001AF")]
	public override void WriteValue(Nullable<UInt32> value) { }

	[Address(RVA = "0x1330B44", Offset = "0x1330B44", Length = "0x138")]
	[Token(Token = "0x60001B0")]
	public override void WriteValue(Nullable<Int64> value) { }

	[Address(RVA = "0x1330C7C", Offset = "0x1330C7C", Length = "0x138")]
	[CLSCompliant(False)]
	[Token(Token = "0x60001B1")]
	public override void WriteValue(Nullable<UInt64> value) { }

	[Address(RVA = "0x1330DB4", Offset = "0x1330DB4", Length = "0x138")]
	[Token(Token = "0x60001B2")]
	public override void WriteValue(Nullable<Single> value) { }

	[Address(RVA = "0x133082C", Offset = "0x133082C", Length = "0x1C")]
	[CLSCompliant(False)]
	[Token(Token = "0x60001A8")]
	public override void WriteValue(sbyte value) { }

	[Address(RVA = "0x1330438", Offset = "0x1330438", Length = "0x4")]
	[Token(Token = "0x6000195")]
	protected override void WriteValueDelimiter() { }

}

