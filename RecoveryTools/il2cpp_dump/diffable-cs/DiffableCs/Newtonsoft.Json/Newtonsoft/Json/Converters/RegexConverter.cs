namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000105")]
public class RegexConverter : JsonConverter
{
	[Token(Token = "0x40003A0")]
	private const string PatternName = "Pattern"; //Field offset: 0x0
	[Token(Token = "0x40003A1")]
	private const string OptionsName = "Options"; //Field offset: 0x0

	[Address(RVA = "0x138F9B8", Offset = "0x138F9B8", Length = "0x8")]
	[Token(Token = "0x6000830")]
	public RegexConverter() { }

	[Address(RVA = "0x138F8C8", Offset = "0x138F8C8", Length = "0x7C")]
	[Token(Token = "0x600082E")]
	public virtual bool CanConvert(Type objectType) { }

	[Address(RVA = "0x138F318", Offset = "0x138F318", Length = "0xC")]
	[Token(Token = "0x6000828")]
	private bool HasFlag(RegexOptions options, RegexOptions flag) { }

	[Address(RVA = "0x138F944", Offset = "0x138F944", Length = "0x74")]
	[Token(Token = "0x600082F")]
	private bool IsRegex(Type objectType) { }

	[Address(RVA = "0x138F3D4", Offset = "0x138F3D4", Length = "0xAC")]
	[Token(Token = "0x600082B")]
	public virtual object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	[Address(RVA = "0x138F480", Offset = "0x138F480", Length = "0x2F0")]
	[Token(Token = "0x600082D")]
	private Regex ReadRegexObject(JsonReader reader, JsonSerializer serializer) { }

	[Address(RVA = "0x138F770", Offset = "0x138F770", Length = "0x158")]
	[Token(Token = "0x600082C")]
	private object ReadRegexString(JsonReader reader) { }

	[Address(RVA = "0x138F028", Offset = "0x138F028", Length = "0x134")]
	[Token(Token = "0x6000829")]
	private void WriteBson(BsonWriter writer, Regex regex) { }

	[Address(RVA = "0x138EF10", Offset = "0x138EF10", Length = "0x118")]
	[Token(Token = "0x6000827")]
	public virtual void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

	[Address(RVA = "0x138F15C", Offset = "0x138F15C", Length = "0x1BC")]
	[Token(Token = "0x600082A")]
	private void WriteJson(JsonWriter writer, Regex regex, JsonSerializer serializer) { }

}

