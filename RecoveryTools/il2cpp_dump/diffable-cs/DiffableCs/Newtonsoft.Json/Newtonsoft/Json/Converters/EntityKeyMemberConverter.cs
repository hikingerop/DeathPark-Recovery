namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000100")]
public class EntityKeyMemberConverter : JsonConverter
{
	[Token(Token = "0x4000394")]
	private const string EntityKeyMemberFullTypeName = "System.Data.EntityKeyMember"; //Field offset: 0x0
	[Token(Token = "0x4000395")]
	private const string KeyPropertyName = "Key"; //Field offset: 0x0
	[Token(Token = "0x4000396")]
	private const string TypePropertyName = "Type"; //Field offset: 0x0
	[Token(Token = "0x4000397")]
	private const string ValuePropertyName = "Value"; //Field offset: 0x0
	[Nullable(2)]
	[Token(Token = "0x4000398")]
	private static ReflectionObject _reflectionObject; //Field offset: 0x0

	[Address(RVA = "0x138D114", Offset = "0x138D114", Length = "0x8")]
	[Token(Token = "0x600080C")]
	public EntityKeyMemberConverter() { }

	[Address(RVA = "0x138D0C4", Offset = "0x138D0C4", Length = "0x50")]
	[Token(Token = "0x600080B")]
	public virtual bool CanConvert(Type objectType) { }

	[Address(RVA = "0x138CC44", Offset = "0x138CC44", Length = "0xE0")]
	[Token(Token = "0x600080A")]
	private static void EnsureReflectionObject(Type objectType) { }

	[Address(RVA = "0x138CD24", Offset = "0x138CD24", Length = "0xEC")]
	[Token(Token = "0x6000808")]
	private static void ReadAndAssertProperty(JsonReader reader, string propertyName) { }

	[Address(RVA = "0x138CE10", Offset = "0x138CE10", Length = "0x2B4")]
	[Token(Token = "0x6000809")]
	public virtual object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	[Address(RVA = "0x138C8EC", Offset = "0x138C8EC", Length = "0x358")]
	[Token(Token = "0x6000807")]
	public virtual void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}

