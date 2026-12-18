namespace Newtonsoft.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000DA")]
internal class TraceJsonWriter : JsonWriter
{
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400032A")]
	private readonly JsonWriter _innerWriter; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400032B")]
	private readonly JsonTextWriter _textWriter; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400032C")]
	private readonly StringWriter _sw; //Field offset: 0x70

	[Address(RVA = "0x1370870", Offset = "0x1370870", Length = "0x1C8")]
	[Token(Token = "0x6000601")]
	public TraceJsonWriter(JsonWriter innerWriter) { }

	[Address(RVA = "0x1373074", Offset = "0x1373074", Length = "0x44")]
	[Token(Token = "0x6000636")]
	public virtual void Close() { }

	[Address(RVA = "0x1370A38", Offset = "0x1370A38", Length = "0x1C")]
	[Token(Token = "0x6000602")]
	public string GetSerializedJsonMessage() { }

	[Address(RVA = "0x1372CDC", Offset = "0x1372CDC", Length = "0x60")]
	[NullableContext(2)]
	[Token(Token = "0x600062B")]
	public virtual void WriteComment(string text) { }

	[Address(RVA = "0x1372D80", Offset = "0x1372D80", Length = "0x44")]
	[Token(Token = "0x600062D")]
	public virtual void WriteEndArray() { }

	[Address(RVA = "0x1372E1C", Offset = "0x1372E1C", Length = "0x44")]
	[Token(Token = "0x600062F")]
	public virtual void WriteEndConstructor() { }

	[Address(RVA = "0x1372F70", Offset = "0x1372F70", Length = "0x44")]
	[Token(Token = "0x6000633")]
	public virtual void WriteEndObject() { }

	[Address(RVA = "0x1371840", Offset = "0x1371840", Length = "0x4C")]
	[Token(Token = "0x6000613")]
	public virtual void WriteNull() { }

	[Address(RVA = "0x1372EC0", Offset = "0x1372EC0", Length = "0x6C")]
	[Token(Token = "0x6000631")]
	public virtual void WritePropertyName(string name, bool escape) { }

	[Address(RVA = "0x1372E60", Offset = "0x1372E60", Length = "0x60")]
	[Token(Token = "0x6000630")]
	public virtual void WritePropertyName(string name) { }

	[Address(RVA = "0x1373014", Offset = "0x1373014", Length = "0x60")]
	[NullableContext(2)]
	[Token(Token = "0x6000635")]
	public virtual void WriteRaw(string json) { }

	[Address(RVA = "0x1372FB4", Offset = "0x1372FB4", Length = "0x60")]
	[NullableContext(2)]
	[Token(Token = "0x6000634")]
	public virtual void WriteRawValue(string json) { }

	[Address(RVA = "0x1372D3C", Offset = "0x1372D3C", Length = "0x44")]
	[Token(Token = "0x600062C")]
	public virtual void WriteStartArray() { }

	[Address(RVA = "0x1372DC4", Offset = "0x1372DC4", Length = "0x58")]
	[Token(Token = "0x600062E")]
	public virtual void WriteStartConstructor(string name) { }

	[Address(RVA = "0x1372F2C", Offset = "0x1372F2C", Length = "0x44")]
	[Token(Token = "0x6000632")]
	public virtual void WriteStartObject() { }

	[Address(RVA = "0x13717F4", Offset = "0x13717F4", Length = "0x4C")]
	[Token(Token = "0x6000612")]
	public virtual void WriteUndefined() { }

	[Address(RVA = "0x1370A54", Offset = "0x1370A54", Length = "0x6C")]
	[Token(Token = "0x6000603")]
	public virtual void WriteValue(decimal value) { }

	[Address(RVA = "0x1372308", Offset = "0x1372308", Length = "0x168")]
	[Token(Token = "0x6000620")]
	public virtual void WriteValue(Nullable<Int16> value) { }

	[Address(RVA = "0x13724D0", Offset = "0x13724D0", Length = "0x60")]
	[Token(Token = "0x6000622")]
	public virtual void WriteValue(TimeSpan value) { }

	[Address(RVA = "0x1372470", Offset = "0x1372470", Length = "0x60")]
	[NullableContext(2)]
	[Token(Token = "0x6000621")]
	public virtual void WriteValue(string value) { }

	[Address(RVA = "0x1372530", Offset = "0x1372530", Length = "0x17C")]
	[Token(Token = "0x6000623")]
	public virtual void WriteValue(Nullable<TimeSpan> value) { }

	[Address(RVA = "0x1372A50", Offset = "0x1372A50", Length = "0xC4")]
	[NullableContext(2)]
	[Token(Token = "0x6000628")]
	public virtual void WriteValue(Uri value) { }

	[Address(RVA = "0x137270C", Offset = "0x137270C", Length = "0x168")]
	[Token(Token = "0x6000625")]
	public virtual void WriteValue(Nullable<UInt32> value) { }

	[Address(RVA = "0x1372874", Offset = "0x1372874", Length = "0x60")]
	[Token(Token = "0x6000626")]
	public virtual void WriteValue(ulong value) { }

	[Address(RVA = "0x13728D4", Offset = "0x13728D4", Length = "0x17C")]
	[Token(Token = "0x6000627")]
	public virtual void WriteValue(Nullable<UInt64> value) { }

	[Address(RVA = "0x1372B14", Offset = "0x1372B14", Length = "0x60")]
	[Token(Token = "0x6000629")]
	public virtual void WriteValue(ushort value) { }

	[Address(RVA = "0x1372B74", Offset = "0x1372B74", Length = "0x168")]
	[Token(Token = "0x600062A")]
	public virtual void WriteValue(Nullable<UInt16> value) { }

	[Address(RVA = "0x13726AC", Offset = "0x13726AC", Length = "0x60")]
	[Token(Token = "0x6000624")]
	public virtual void WriteValue(uint value) { }

	[Address(RVA = "0x13722A8", Offset = "0x13722A8", Length = "0x60")]
	[Token(Token = "0x600061F")]
	public virtual void WriteValue(short value) { }

	[Address(RVA = "0x1371FE8", Offset = "0x1371FE8", Length = "0xF8")]
	[NullableContext(2)]
	[Token(Token = "0x600061C")]
	public virtual void WriteValue(object value) { }

	[Address(RVA = "0x13720E0", Offset = "0x13720E0", Length = "0x60")]
	[Token(Token = "0x600061D")]
	public virtual void WriteValue(sbyte value) { }

	[Address(RVA = "0x1370AC0", Offset = "0x1370AC0", Length = "0x1BC")]
	[Token(Token = "0x6000604")]
	public virtual void WriteValue(Nullable<Decimal> value) { }

	[Address(RVA = "0x1370C7C", Offset = "0x1370C7C", Length = "0x64")]
	[Token(Token = "0x6000605")]
	public virtual void WriteValue(bool value) { }

	[Address(RVA = "0x1370CE0", Offset = "0x1370CE0", Length = "0x168")]
	[Token(Token = "0x6000606")]
	public virtual void WriteValue(Nullable<Boolean> value) { }

	[Address(RVA = "0x1370E48", Offset = "0x1370E48", Length = "0x60")]
	[Token(Token = "0x6000607")]
	public virtual void WriteValue(byte value) { }

	[Address(RVA = "0x1370EA8", Offset = "0x1370EA8", Length = "0x168")]
	[Token(Token = "0x6000608")]
	public virtual void WriteValue(Nullable<Byte> value) { }

	[Address(RVA = "0x1371010", Offset = "0x1371010", Length = "0x60")]
	[Token(Token = "0x6000609")]
	public virtual void WriteValue(char value) { }

	[Address(RVA = "0x1371070", Offset = "0x1371070", Length = "0x168")]
	[Token(Token = "0x600060A")]
	public virtual void WriteValue(Nullable<Char> value) { }

	[Address(RVA = "0x13711D8", Offset = "0x13711D8", Length = "0x74")]
	[NullableContext(2)]
	[Token(Token = "0x600060B")]
	public virtual void WriteValue(Byte[] value) { }

	[Address(RVA = "0x137124C", Offset = "0x137124C", Length = "0x60")]
	[Token(Token = "0x600060C")]
	public virtual void WriteValue(DateTime value) { }

	[Address(RVA = "0x13712AC", Offset = "0x13712AC", Length = "0x17C")]
	[Token(Token = "0x600060D")]
	public virtual void WriteValue(Nullable<DateTime> value) { }

	[Address(RVA = "0x1371428", Offset = "0x1371428", Length = "0x6C")]
	[Token(Token = "0x600060E")]
	public virtual void WriteValue(DateTimeOffset value) { }

	[Address(RVA = "0x1371494", Offset = "0x1371494", Length = "0x184")]
	[Token(Token = "0x600060F")]
	public virtual void WriteValue(Nullable<DateTimeOffset> value) { }

	[Address(RVA = "0x1371618", Offset = "0x1371618", Length = "0x60")]
	[Token(Token = "0x6000610")]
	public virtual void WriteValue(double value) { }

	[Address(RVA = "0x1371678", Offset = "0x1371678", Length = "0x17C")]
	[Token(Token = "0x6000611")]
	public virtual void WriteValue(Nullable<Double> value) { }

	[Address(RVA = "0x137188C", Offset = "0x137188C", Length = "0x60")]
	[Token(Token = "0x6000614")]
	public virtual void WriteValue(float value) { }

	[Address(RVA = "0x13718EC", Offset = "0x13718EC", Length = "0x168")]
	[Token(Token = "0x6000615")]
	public virtual void WriteValue(Nullable<Single> value) { }

	[Address(RVA = "0x1371A54", Offset = "0x1371A54", Length = "0x6C")]
	[Token(Token = "0x6000616")]
	public virtual void WriteValue(Guid value) { }

	[Address(RVA = "0x1371AC0", Offset = "0x1371AC0", Length = "0x184")]
	[Token(Token = "0x6000617")]
	public virtual void WriteValue(Nullable<Guid> value) { }

	[Address(RVA = "0x1371C44", Offset = "0x1371C44", Length = "0x60")]
	[Token(Token = "0x6000618")]
	public virtual void WriteValue(int value) { }

	[Address(RVA = "0x1371CA4", Offset = "0x1371CA4", Length = "0x168")]
	[Token(Token = "0x6000619")]
	public virtual void WriteValue(Nullable<Int32> value) { }

	[Address(RVA = "0x1371E0C", Offset = "0x1371E0C", Length = "0x60")]
	[Token(Token = "0x600061A")]
	public virtual void WriteValue(long value) { }

	[Address(RVA = "0x1372140", Offset = "0x1372140", Length = "0x168")]
	[Token(Token = "0x600061E")]
	public virtual void WriteValue(Nullable<SByte> value) { }

	[Address(RVA = "0x1371E6C", Offset = "0x1371E6C", Length = "0x17C")]
	[Token(Token = "0x600061B")]
	public virtual void WriteValue(Nullable<Int64> value) { }

}

