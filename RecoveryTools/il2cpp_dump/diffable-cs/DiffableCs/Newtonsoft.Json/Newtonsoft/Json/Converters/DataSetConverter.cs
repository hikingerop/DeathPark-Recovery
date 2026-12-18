namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000F8")]
public class DataSetConverter : JsonConverter
{

	[Address(RVA = "0x1389D38", Offset = "0x1389D38", Length = "0x8")]
	[Token(Token = "0x60007F1")]
	public DataSetConverter() { }

	[Address(RVA = "0x1389CB8", Offset = "0x1389CB8", Length = "0x80")]
	[Token(Token = "0x60007F0")]
	public virtual bool CanConvert(Type valueType) { }

	[Address(RVA = "0x13899F8", Offset = "0x13899F8", Length = "0x2C0")]
	[Token(Token = "0x60007EF")]
	public virtual object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	[Address(RVA = "0x1389590", Offset = "0x1389590", Length = "0x460")]
	[Token(Token = "0x60007EE")]
	public virtual void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}

