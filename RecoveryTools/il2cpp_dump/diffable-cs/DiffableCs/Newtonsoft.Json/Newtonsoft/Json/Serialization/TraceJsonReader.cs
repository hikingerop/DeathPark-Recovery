namespace Newtonsoft.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000D9")]
internal class TraceJsonReader : JsonReader, IJsonLineInfo
{
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000327")]
	private readonly JsonReader _innerReader; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000328")]
	private readonly JsonTextWriter _textWriter; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000329")]
	private readonly StringWriter _sw; //Field offset: 0x88

	[Token(Token = "0x1700010A")]
	public virtual int Depth
	{
		[Address(RVA = "0x13705A0", Offset = "0x13705A0", Length = "0x1C")]
		[Token(Token = "0x60005F8")]
		 get { } //Length: 28
	}

	[Token(Token = "0x1700010F")]
	private override int Newtonsoft.Json.IJsonLineInfo.LineNumber
	{
		[Address(RVA = "0x1370700", Offset = "0x1370700", Length = "0xB8")]
		[Token(Token = "0x60005FF")]
		private get { } //Length: 184
	}

	[Token(Token = "0x17000110")]
	private override int Newtonsoft.Json.IJsonLineInfo.LinePosition
	{
		[Address(RVA = "0x13707B8", Offset = "0x13707B8", Length = "0xB8")]
		[Token(Token = "0x6000600")]
		private get { } //Length: 184
	}

	[Token(Token = "0x1700010B")]
	public virtual string Path
	{
		[Address(RVA = "0x13705BC", Offset = "0x13705BC", Length = "0x1C")]
		[Token(Token = "0x60005F9")]
		 get { } //Length: 28
	}

	[Token(Token = "0x1700010C")]
	public virtual JsonToken TokenType
	{
		[Address(RVA = "0x13705D8", Offset = "0x13705D8", Length = "0x1C")]
		[Token(Token = "0x60005FA")]
		 get { } //Length: 28
	}

	[Nullable(2)]
	[Token(Token = "0x1700010D")]
	public virtual object Value
	{
		[Address(RVA = "0x13705F4", Offset = "0x13705F4", Length = "0x1C")]
		[NullableContext(2)]
		[Token(Token = "0x60005FB")]
		 get { } //Length: 28
	}

	[Nullable(2)]
	[Token(Token = "0x1700010E")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x1370610", Offset = "0x1370610", Length = "0x1C")]
		[NullableContext(2)]
		[Token(Token = "0x60005FC")]
		 get { } //Length: 28
	}

	[Address(RVA = "0x1370148", Offset = "0x1370148", Length = "0x140")]
	[Token(Token = "0x60005EC")]
	public TraceJsonReader(JsonReader innerReader) { }

	[Address(RVA = "0x137062C", Offset = "0x137062C", Length = "0x20")]
	[Token(Token = "0x60005FD")]
	public virtual void Close() { }

	[Address(RVA = "0x13705A0", Offset = "0x13705A0", Length = "0x1C")]
	[Token(Token = "0x60005F8")]
	public virtual int get_Depth() { }

	[Address(RVA = "0x13705BC", Offset = "0x13705BC", Length = "0x1C")]
	[Token(Token = "0x60005F9")]
	public virtual string get_Path() { }

	[Address(RVA = "0x13705D8", Offset = "0x13705D8", Length = "0x1C")]
	[Token(Token = "0x60005FA")]
	public virtual JsonToken get_TokenType() { }

	[Address(RVA = "0x13705F4", Offset = "0x13705F4", Length = "0x1C")]
	[NullableContext(2)]
	[Token(Token = "0x60005FB")]
	public virtual object get_Value() { }

	[Address(RVA = "0x1370610", Offset = "0x1370610", Length = "0x1C")]
	[NullableContext(2)]
	[Token(Token = "0x60005FC")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x1370288", Offset = "0x1370288", Length = "0x1C")]
	[Token(Token = "0x60005ED")]
	public string GetDeserializedJsonMessage() { }

	[Address(RVA = "0x1370700", Offset = "0x1370700", Length = "0xB8")]
	[Token(Token = "0x60005FF")]
	private override int Newtonsoft.Json.IJsonLineInfo.get_LineNumber() { }

	[Address(RVA = "0x13707B8", Offset = "0x13707B8", Length = "0xB8")]
	[Token(Token = "0x6000600")]
	private override int Newtonsoft.Json.IJsonLineInfo.get_LinePosition() { }

	[Address(RVA = "0x137064C", Offset = "0x137064C", Length = "0xB4")]
	[Token(Token = "0x60005FE")]
	private override bool Newtonsoft.Json.IJsonLineInfo.HasLineInfo() { }

	[Address(RVA = "0x13702A4", Offset = "0x13702A4", Length = "0x40")]
	[Token(Token = "0x60005EE")]
	public virtual bool Read() { }

	[Address(RVA = "0x13704B4", Offset = "0x13704B4", Length = "0x44")]
	[Token(Token = "0x60005F4")]
	public virtual Nullable<Boolean> ReadAsBoolean() { }

	[Address(RVA = "0x1370398", Offset = "0x1370398", Length = "0x44")]
	[NullableContext(2)]
	[Token(Token = "0x60005F1")]
	public virtual Byte[] ReadAsBytes() { }

	[Address(RVA = "0x13704F8", Offset = "0x13704F8", Length = "0x4C")]
	[Token(Token = "0x60005F5")]
	public virtual Nullable<DateTime> ReadAsDateTime() { }

	[Address(RVA = "0x1370544", Offset = "0x1370544", Length = "0x5C")]
	[Token(Token = "0x60005F6")]
	public virtual Nullable<DateTimeOffset> ReadAsDateTimeOffset() { }

	[Address(RVA = "0x13703DC", Offset = "0x13703DC", Length = "0x8C")]
	[Token(Token = "0x60005F2")]
	public virtual Nullable<Decimal> ReadAsDecimal() { }

	[Address(RVA = "0x1370468", Offset = "0x1370468", Length = "0x4C")]
	[Token(Token = "0x60005F3")]
	public virtual Nullable<Double> ReadAsDouble() { }

	[Address(RVA = "0x1370318", Offset = "0x1370318", Length = "0x40")]
	[Token(Token = "0x60005EF")]
	public virtual Nullable<Int32> ReadAsInt32() { }

	[Address(RVA = "0x1370358", Offset = "0x1370358", Length = "0x40")]
	[NullableContext(2)]
	[Token(Token = "0x60005F0")]
	public virtual string ReadAsString() { }

	[Address(RVA = "0x13702E4", Offset = "0x13702E4", Length = "0x34")]
	[Token(Token = "0x60005F7")]
	public void WriteCurrentToken() { }

}

