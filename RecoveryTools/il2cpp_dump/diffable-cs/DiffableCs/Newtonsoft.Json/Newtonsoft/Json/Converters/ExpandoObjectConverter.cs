namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000101")]
public class ExpandoObjectConverter : JsonConverter
{

	[Token(Token = "0x17000152")]
	public virtual bool CanWrite
	{
		[Address(RVA = "0x138D638", Offset = "0x138D638", Length = "0x8")]
		[Token(Token = "0x6000813")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x138D640", Offset = "0x138D640", Length = "0x8")]
	[Token(Token = "0x6000814")]
	public ExpandoObjectConverter() { }

	[Address(RVA = "0x138D5C4", Offset = "0x138D5C4", Length = "0x74")]
	[Token(Token = "0x6000812")]
	public virtual bool CanConvert(Type objectType) { }

	[Address(RVA = "0x138D638", Offset = "0x138D638", Length = "0x8")]
	[Token(Token = "0x6000813")]
	public virtual bool get_CanWrite() { }

	[Address(RVA = "0x138D120", Offset = "0x138D120", Length = "0x4")]
	[Token(Token = "0x600080E")]
	public virtual object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	[Address(RVA = "0x138D43C", Offset = "0x138D43C", Length = "0x188")]
	[Token(Token = "0x6000810")]
	private object ReadList(JsonReader reader) { }

	[Address(RVA = "0x138D280", Offset = "0x138D280", Length = "0x1BC")]
	[Token(Token = "0x6000811")]
	private object ReadObject(JsonReader reader) { }

	[Address(RVA = "0x138D124", Offset = "0x138D124", Length = "0x15C")]
	[Token(Token = "0x600080F")]
	private object ReadValue(JsonReader reader) { }

	[Address(RVA = "0x138D11C", Offset = "0x138D11C", Length = "0x4")]
	[Token(Token = "0x600080D")]
	public virtual void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}

