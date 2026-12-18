namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000108")]
public class VersionConverter : JsonConverter
{

	[Address(RVA = "0x1390FDC", Offset = "0x1390FDC", Length = "0x8")]
	[Token(Token = "0x600084A")]
	public VersionConverter() { }

	[Address(RVA = "0x1390F68", Offset = "0x1390F68", Length = "0x74")]
	[Token(Token = "0x6000849")]
	public virtual bool CanConvert(Type objectType) { }

	[Address(RVA = "0x1390CF0", Offset = "0x1390CF0", Length = "0x278")]
	[Token(Token = "0x6000848")]
	public virtual object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	[Address(RVA = "0x1390C08", Offset = "0x1390C08", Length = "0xE8")]
	[Token(Token = "0x6000847")]
	public virtual void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}

