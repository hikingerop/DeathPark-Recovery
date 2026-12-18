namespace Newtonsoft.Json;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200002D")]
public class JsonTextWriter : JsonWriter
{
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40000D6")]
	private readonly bool _safeAsync; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40000D7")]
	private readonly TextWriter _writer; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Nullable(2)]
	[Token(Token = "0x40000D8")]
	private Base64Encoder _base64Encoder; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40000D9")]
	private char _indentChar; //Field offset: 0x78
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x40000DA")]
	private int _indentation; //Field offset: 0x7C
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40000DB")]
	private char _quoteChar; //Field offset: 0x80
	[FieldOffset(Offset = "0x82")]
	[Token(Token = "0x40000DC")]
	private bool _quoteName; //Field offset: 0x82
	[FieldOffset(Offset = "0x88")]
	[Nullable(2)]
	[Token(Token = "0x40000DD")]
	private Boolean[] _charEscapeFlags; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Nullable(2)]
	[Token(Token = "0x40000DE")]
	private Char[] _writeBuffer; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Nullable(2)]
	[Token(Token = "0x40000DF")]
	private IArrayPool<Char> _arrayPool; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Nullable(2)]
	[Token(Token = "0x40000E0")]
	private Char[] _indentChars; //Field offset: 0xA0

	[Token(Token = "0x1700004B")]
	private Base64Encoder Base64Encoder
	{
		[Address(RVA = "0x132C6CC", Offset = "0x132C6CC", Length = "0x6C")]
		[Token(Token = "0x6000126")]
		private get { } //Length: 108
	}

	[Token(Token = "0x1700004C")]
	public char QuoteChar
	{
		[Address(RVA = "0x132C738", Offset = "0x132C738", Length = "0x8")]
		[Token(Token = "0x6000127")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x132C740", Offset = "0x132C740", Length = "0x15C")]
	[Token(Token = "0x6000128")]
	public JsonTextWriter(TextWriter textWriter) { }

	[Address(RVA = "0x132C934", Offset = "0x132C934", Length = "0x24")]
	[Token(Token = "0x6000129")]
	public virtual void Close() { }

	[Address(RVA = "0x132C968", Offset = "0x132C968", Length = "0x48")]
	[Token(Token = "0x600012A")]
	private void CloseBufferAndWriter() { }

	[Address(RVA = "0x132D530", Offset = "0x132D530", Length = "0x30")]
	[Token(Token = "0x6000156")]
	private void EnsureWriteBuffer() { }

	[Address(RVA = "0x132C6CC", Offset = "0x132C6CC", Length = "0x6C")]
	[Token(Token = "0x6000126")]
	private Base64Encoder get_Base64Encoder() { }

	[Address(RVA = "0x132C738", Offset = "0x132C738", Length = "0x8")]
	[Token(Token = "0x6000127")]
	public char get_QuoteChar() { }

	[Address(RVA = "0x132CDFC", Offset = "0x132CDFC", Length = "0x4")]
	[Token(Token = "0x6000131")]
	internal virtual void OnStringEscapeHandlingChanged() { }

	[Address(RVA = "0x132CF74", Offset = "0x132CF74", Length = "0xE4")]
	[Token(Token = "0x6000134")]
	private int SetIndentChars() { }

	[Address(RVA = "0x132C8C8", Offset = "0x132C8C8", Length = "0x6C")]
	[Token(Token = "0x6000132")]
	private void UpdateCharEscapeFlags() { }

	[Address(RVA = "0x132E8A8", Offset = "0x132E8A8", Length = "0xB8")]
	[NullableContext(2)]
	[Token(Token = "0x6000155")]
	public virtual void WriteComment(string text) { }

	[Address(RVA = "0x132CB08", Offset = "0x132CB08", Length = "0xF4")]
	[Token(Token = "0x600012E")]
	protected virtual void WriteEnd(JsonToken token) { }

	[Address(RVA = "0x132CC60", Offset = "0x132CC60", Length = "0xD4")]
	[Token(Token = "0x600013D")]
	private void WriteEscapedString(string value, bool quote) { }

	[Address(RVA = "0x132CE00", Offset = "0x132CE00", Length = "0x124")]
	[Token(Token = "0x6000133")]
	protected virtual void WriteIndent() { }

	[Address(RVA = "0x132D07C", Offset = "0x132D07C", Length = "0x24")]
	[Token(Token = "0x6000136")]
	protected virtual void WriteIndentSpace() { }

	[Address(RVA = "0x132EB00", Offset = "0x132EB00", Length = "0x70")]
	[Token(Token = "0x600015B")]
	private void WriteIntegerValue(uint value, bool negative) { }

	[Address(RVA = "0x132D630", Offset = "0x132D630", Length = "0x48")]
	[Token(Token = "0x6000157")]
	private void WriteIntegerValue(long value) { }

	[Address(RVA = "0x132D5A4", Offset = "0x132D5A4", Length = "0x48")]
	[Token(Token = "0x600015A")]
	private void WriteIntegerValue(int value) { }

	[Address(RVA = "0x132D704", Offset = "0x132D704", Length = "0x70")]
	[Token(Token = "0x6000158")]
	private void WriteIntegerValue(ulong value, bool negative) { }

	[Address(RVA = "0x132D330", Offset = "0x132D330", Length = "0x94")]
	[Token(Token = "0x6000139")]
	public virtual void WriteNull() { }

	[Address(RVA = "0x132E968", Offset = "0x132E968", Length = "0xDC")]
	[Token(Token = "0x6000159")]
	private int WriteNumberToBuffer(ulong value, bool negative) { }

	[Address(RVA = "0x132EA44", Offset = "0x132EA44", Length = "0xBC")]
	[Token(Token = "0x600015C")]
	private int WriteNumberToBuffer(uint value, bool negative) { }

	[Address(RVA = "0x132CBFC", Offset = "0x132CBFC", Length = "0x54")]
	[Token(Token = "0x600012F")]
	public virtual void WritePropertyName(string name) { }

	[Address(RVA = "0x132CD34", Offset = "0x132CD34", Length = "0xC8")]
	[Token(Token = "0x6000130")]
	public virtual void WritePropertyName(string name, bool escape) { }

	[Address(RVA = "0x132D458", Offset = "0x132D458", Length = "0x20")]
	[NullableContext(2)]
	[Token(Token = "0x600013B")]
	public virtual void WriteRaw(string json) { }

	[Address(RVA = "0x132CA28", Offset = "0x132CA28", Length = "0x38")]
	[Token(Token = "0x600012C")]
	public virtual void WriteStartArray() { }

	[Address(RVA = "0x132CA60", Offset = "0x132CA60", Length = "0xA8")]
	[Token(Token = "0x600012D")]
	public virtual void WriteStartConstructor(string name) { }

	[Address(RVA = "0x132C9B0", Offset = "0x132C9B0", Length = "0x38")]
	[Token(Token = "0x600012B")]
	public virtual void WriteStartObject() { }

	[Address(RVA = "0x132D3C4", Offset = "0x132D3C4", Length = "0x94")]
	[Token(Token = "0x600013A")]
	public virtual void WriteUndefined() { }

	[Address(RVA = "0x132E7D8", Offset = "0x132E7D8", Length = "0xD0")]
	[NullableContext(2)]
	[Token(Token = "0x6000154")]
	public virtual void WriteValue(Uri value) { }

	[Address(RVA = "0x132E6B4", Offset = "0x132E6B4", Length = "0x124")]
	[Token(Token = "0x6000153")]
	public virtual void WriteValue(TimeSpan value) { }

	[Address(RVA = "0x132E5A8", Offset = "0x132E5A8", Length = "0x10C")]
	[Token(Token = "0x6000152")]
	public virtual void WriteValue(Guid value) { }

	[Address(RVA = "0x132E2BC", Offset = "0x132E2BC", Length = "0x168")]
	[Token(Token = "0x6000150")]
	public virtual void WriteValue(DateTimeOffset value) { }

	[Address(RVA = "0x132E1F4", Offset = "0x132E1F4", Length = "0xC8")]
	[NullableContext(2)]
	[Token(Token = "0x600014F")]
	public virtual void WriteValue(Byte[] value) { }

	[Address(RVA = "0x132DF38", Offset = "0x132DF38", Length = "0x194")]
	[Token(Token = "0x600014D")]
	public virtual void WriteValue(DateTime value) { }

	[Address(RVA = "0x132DE8C", Offset = "0x132DE8C", Length = "0xAC")]
	[Token(Token = "0x600014C")]
	public virtual void WriteValue(decimal value) { }

	[Address(RVA = "0x132DE04", Offset = "0x132DE04", Length = "0x44")]
	[Token(Token = "0x600014A")]
	public virtual void WriteValue(byte value) { }

	[Address(RVA = "0x132DE48", Offset = "0x132DE48", Length = "0x44")]
	[CLSCompliant(False)]
	[Token(Token = "0x600014B")]
	public virtual void WriteValue(sbyte value) { }

	[Address(RVA = "0x132DD24", Offset = "0x132DD24", Length = "0x44")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000148")]
	public virtual void WriteValue(ushort value) { }

	[Address(RVA = "0x132D47C", Offset = "0x132D47C", Length = "0xB4")]
	[NullableContext(2)]
	[Token(Token = "0x600013C")]
	public virtual void WriteValue(string value) { }

	[Address(RVA = "0x132D0C0", Offset = "0x132D0C0", Length = "0x124")]
	[NullableContext(2)]
	[Token(Token = "0x6000138")]
	public virtual void WriteValue(object value) { }

	[Address(RVA = "0x132D560", Offset = "0x132D560", Length = "0x44")]
	[Token(Token = "0x600013E")]
	public virtual void WriteValue(int value) { }

	[Address(RVA = "0x132D5EC", Offset = "0x132D5EC", Length = "0x44")]
	[CLSCompliant(False)]
	[Token(Token = "0x600013F")]
	public virtual void WriteValue(uint value) { }

	[Address(RVA = "0x132D678", Offset = "0x132D678", Length = "0x44")]
	[Token(Token = "0x6000140")]
	public virtual void WriteValue(long value) { }

	[Address(RVA = "0x132DD68", Offset = "0x132DD68", Length = "0x9C")]
	[Token(Token = "0x6000149")]
	public virtual void WriteValue(char value) { }

	[Address(RVA = "0x132D774", Offset = "0x132D774", Length = "0xB8")]
	[Token(Token = "0x6000142")]
	public virtual void WriteValue(float value) { }

	[Address(RVA = "0x132D9DC", Offset = "0x132D9DC", Length = "0xB8")]
	[Token(Token = "0x6000144")]
	public virtual void WriteValue(double value) { }

	[Address(RVA = "0x132DA94", Offset = "0x132DA94", Length = "0x1B0")]
	[Token(Token = "0x6000145")]
	public virtual void WriteValue(Nullable<Double> value) { }

	[Address(RVA = "0x132DC44", Offset = "0x132DC44", Length = "0x9C")]
	[Token(Token = "0x6000146")]
	public virtual void WriteValue(bool value) { }

	[Address(RVA = "0x132DCE0", Offset = "0x132DCE0", Length = "0x44")]
	[Token(Token = "0x6000147")]
	public virtual void WriteValue(short value) { }

	[Address(RVA = "0x132D82C", Offset = "0x132D82C", Length = "0x1B0")]
	[Token(Token = "0x6000143")]
	public virtual void WriteValue(Nullable<Single> value) { }

	[Address(RVA = "0x132D6BC", Offset = "0x132D6BC", Length = "0x48")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000141")]
	public virtual void WriteValue(ulong value) { }

	[Address(RVA = "0x132D058", Offset = "0x132D058", Length = "0x24")]
	[Token(Token = "0x6000135")]
	protected virtual void WriteValueDelimiter() { }

	[Address(RVA = "0x132D0A0", Offset = "0x132D0A0", Length = "0x20")]
	[Token(Token = "0x6000137")]
	private void WriteValueInternal(string value, JsonToken token) { }

	[Address(RVA = "0x132E424", Offset = "0x132E424", Length = "0x184")]
	[Token(Token = "0x6000151")]
	private int WriteValueToBuffer(DateTimeOffset value) { }

	[Address(RVA = "0x132E0CC", Offset = "0x132E0CC", Length = "0x128")]
	[Token(Token = "0x600014E")]
	private int WriteValueToBuffer(DateTime value) { }

}

