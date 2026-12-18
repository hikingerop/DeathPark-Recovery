namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000104")]
public class KeyValuePairConverter : JsonConverter
{
	[Token(Token = "0x400039D")]
	private const string KeyName = "Key"; //Field offset: 0x0
	[Token(Token = "0x400039E")]
	private const string ValueName = "Value"; //Field offset: 0x0
	[Token(Token = "0x400039F")]
	private static readonly ThreadSafeStore<Type, ReflectionObject> ReflectionObjectPerType; //Field offset: 0x0

	[Address(RVA = "0x138EE34", Offset = "0x138EE34", Length = "0xDC")]
	[Token(Token = "0x6000826")]
	private static KeyValuePairConverter() { }

	[Address(RVA = "0x138EE2C", Offset = "0x138EE2C", Length = "0x8")]
	[Token(Token = "0x6000825")]
	public KeyValuePairConverter() { }

	[Address(RVA = "0x138ED20", Offset = "0x138ED20", Length = "0x10C")]
	[Token(Token = "0x6000824")]
	public virtual bool CanConvert(Type objectType) { }

	[Address(RVA = "0x138E3BC", Offset = "0x138E3BC", Length = "0x248")]
	[Token(Token = "0x6000821")]
	private static ReflectionObject InitializeReflectionObject(Type t) { }

	[Address(RVA = "0x138E880", Offset = "0x138E880", Length = "0x4A0")]
	[Token(Token = "0x6000823")]
	public virtual object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	[Address(RVA = "0x138E604", Offset = "0x138E604", Length = "0x27C")]
	[Token(Token = "0x6000822")]
	public virtual void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}

