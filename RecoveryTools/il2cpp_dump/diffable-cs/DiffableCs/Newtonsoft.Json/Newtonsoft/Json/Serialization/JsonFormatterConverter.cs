namespace Newtonsoft.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000BE")]
internal class JsonFormatterConverter : IFormatterConverter
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002C9")]
	private readonly JsonSerializerInternalReader _reader; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002CA")]
	private readonly JsonISerializableContract _contract; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Nullable(2)]
	[Token(Token = "0x40002CB")]
	private readonly JsonProperty _member; //Field offset: 0x20

	[Address(RVA = "0x135856C", Offset = "0x135856C", Length = "0xA4")]
	[Token(Token = "0x60004C3")]
	public JsonFormatterConverter(JsonSerializerInternalReader reader, JsonISerializableContract contract, JsonProperty member) { }

	[Address(RVA = "0x1358610", Offset = "0x1358610", Length = "0x118")]
	[Token(Token = "0x60004C5")]
	public override object Convert(object value, Type type) { }

	[Address(RVA = "0xF2BC40", Offset = "0xF2BC40", Length = "0x214")]
	[Token(Token = "0x60004C4")]
	private T GetTokenValue(object value) { }

	[Address(RVA = "0x135884C", Offset = "0x135884C", Length = "0x64")]
	[Token(Token = "0x60004C6")]
	public override bool ToBoolean(object value) { }

	[Address(RVA = "0x13588B0", Offset = "0x13588B0", Length = "0x64")]
	[Token(Token = "0x60004C7")]
	public override int ToInt32(object value) { }

	[Address(RVA = "0x1358914", Offset = "0x1358914", Length = "0x64")]
	[Token(Token = "0x60004C8")]
	public override long ToInt64(object value) { }

	[Address(RVA = "0x1358978", Offset = "0x1358978", Length = "0x64")]
	[Token(Token = "0x60004C9")]
	public override float ToSingle(object value) { }

	[Address(RVA = "0x13589DC", Offset = "0x13589DC", Length = "0x64")]
	[Token(Token = "0x60004CA")]
	public override string ToString(object value) { }

}

