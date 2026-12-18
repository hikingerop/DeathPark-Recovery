namespace Newtonsoft.Json;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000018")]
public abstract class JsonConverter
{

	[Token(Token = "0x17000009")]
	public override bool CanRead
	{
		[Address(RVA = "0x131C6F8", Offset = "0x131C6F8", Length = "0x8")]
		[Token(Token = "0x600002B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000A")]
	public override bool CanWrite
	{
		[Address(RVA = "0x131C700", Offset = "0x131C700", Length = "0x8")]
		[Token(Token = "0x600002C")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x131C708", Offset = "0x131C708", Length = "0x8")]
	[Token(Token = "0x600002D")]
	protected JsonConverter() { }

	[Token(Token = "0x600002A")]
	public abstract bool CanConvert(Type objectType) { }

	[Address(RVA = "0x131C6F8", Offset = "0x131C6F8", Length = "0x8")]
	[Token(Token = "0x600002B")]
	public override bool get_CanRead() { }

	[Address(RVA = "0x131C700", Offset = "0x131C700", Length = "0x8")]
	[Token(Token = "0x600002C")]
	public override bool get_CanWrite() { }

	[Token(Token = "0x6000029")]
	public abstract object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	[Token(Token = "0x6000028")]
	public abstract void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}

