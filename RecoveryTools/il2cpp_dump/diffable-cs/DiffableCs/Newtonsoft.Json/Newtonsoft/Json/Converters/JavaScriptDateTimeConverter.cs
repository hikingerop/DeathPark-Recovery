namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000103")]
public class JavaScriptDateTimeConverter : DateTimeConverterBase
{

	[Address(RVA = "0x138E3B4", Offset = "0x138E3B4", Length = "0x8")]
	[Token(Token = "0x6000820")]
	public JavaScriptDateTimeConverter() { }

	[Address(RVA = "0x138E090", Offset = "0x138E090", Length = "0x324")]
	[Token(Token = "0x600081F")]
	public virtual object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	[Address(RVA = "0x138DEAC", Offset = "0x138DEAC", Length = "0x1E4")]
	[Token(Token = "0x600081E")]
	public virtual void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}

