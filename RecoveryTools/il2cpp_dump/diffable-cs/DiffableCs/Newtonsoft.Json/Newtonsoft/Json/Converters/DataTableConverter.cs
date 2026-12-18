namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000F9")]
public class DataTableConverter : JsonConverter
{

	[Address(RVA = "0x13899F0", Offset = "0x13899F0", Length = "0x8")]
	[Token(Token = "0x60007F7")]
	public DataTableConverter() { }

	[Address(RVA = "0x138ADE0", Offset = "0x138ADE0", Length = "0x80")]
	[Token(Token = "0x60007F6")]
	public virtual bool CanConvert(Type valueType) { }

	[Address(RVA = "0x138A764", Offset = "0x138A764", Length = "0x4BC")]
	[Token(Token = "0x60007F4")]
	private static void CreateRow(JsonReader reader, DataTable dt, JsonSerializer serializer) { }

	[Address(RVA = "0x138AC20", Offset = "0x138AC20", Length = "0x1C0")]
	[Token(Token = "0x60007F5")]
	private static Type GetColumnDataType(JsonReader reader) { }

	[Address(RVA = "0x138A498", Offset = "0x138A498", Length = "0x2CC")]
	[Token(Token = "0x60007F3")]
	public virtual object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	[Address(RVA = "0x1389D40", Offset = "0x1389D40", Length = "0x758")]
	[Token(Token = "0x60007F2")]
	public virtual void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}

