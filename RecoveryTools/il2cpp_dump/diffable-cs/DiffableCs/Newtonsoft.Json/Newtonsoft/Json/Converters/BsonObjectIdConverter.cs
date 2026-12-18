namespace Newtonsoft.Json.Converters;

[Obsolete("BSON reading and writing has been moved to its own package. See https://www.nuget.org/packages/Newtonsoft.Json.Bson for more details.")]
[Token(Token = "0x20000F6")]
public class BsonObjectIdConverter : JsonConverter
{

	[Address(RVA = "0x1389588", Offset = "0x1389588", Length = "0x8")]
	[Token(Token = "0x60007E7")]
	public BsonObjectIdConverter() { }

	[Address(RVA = "0x1389514", Offset = "0x1389514", Length = "0x74")]
	[Token(Token = "0x60007E6")]
	public virtual bool CanConvert(Type objectType) { }

	[Address(RVA = "0x1389390", Offset = "0x1389390", Length = "0x184")]
	[Token(Token = "0x60007E5")]
	public virtual object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	[Address(RVA = "0x138929C", Offset = "0x138929C", Length = "0xF4")]
	[Token(Token = "0x60007E4")]
	public virtual void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}

