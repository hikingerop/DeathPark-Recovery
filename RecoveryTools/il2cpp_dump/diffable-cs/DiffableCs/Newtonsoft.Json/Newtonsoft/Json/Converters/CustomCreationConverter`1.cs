namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000F7")]
public abstract class CustomCreationConverter : JsonConverter
{

	[Token(Token = "0x17000151")]
	public virtual bool CanWrite
	{
		[Address(RVA = "0xFB7BC4", Offset = "0xFB7BC4", Length = "0x8")]
		[Token(Token = "0x60007EC")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xFB7BCC", Offset = "0xFB7BCC", Length = "0x8")]
	[Token(Token = "0x60007ED")]
	protected CustomCreationConverter`1() { }

	[Address(RVA = "0xFB7B64", Offset = "0xFB7B64", Length = "0x60")]
	[Token(Token = "0x60007EB")]
	public virtual bool CanConvert(Type objectType) { }

	[Token(Token = "0x60007EA")]
	public abstract T Create(Type objectType) { }

	[Address(RVA = "0xFB7BC4", Offset = "0xFB7BC4", Length = "0x8")]
	[Token(Token = "0x60007EC")]
	public virtual bool get_CanWrite() { }

	[Address(RVA = "0xFB7968", Offset = "0xFB7968", Length = "0x1FC")]
	[Token(Token = "0x60007E9")]
	public virtual object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	[Address(RVA = "0xFB7920", Offset = "0xFB7920", Length = "0x48")]
	[Token(Token = "0x60007E8")]
	public virtual void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}

