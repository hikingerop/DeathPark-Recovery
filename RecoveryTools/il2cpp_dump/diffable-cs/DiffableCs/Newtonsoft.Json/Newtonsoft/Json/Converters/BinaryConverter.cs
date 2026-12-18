namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000F5")]
public class BinaryConverter : JsonConverter
{
	[Token(Token = "0x4000383")]
	private const string BinaryTypeName = "System.Data.Linq.Binary"; //Field offset: 0x0
	[Token(Token = "0x4000384")]
	private const string BinaryToArrayName = "ToArray"; //Field offset: 0x0
	[Nullable(2)]
	[Token(Token = "0x4000385")]
	private static ReflectionObject _reflectionObject; //Field offset: 0x0

	[Address(RVA = "0x1389294", Offset = "0x1389294", Length = "0x8")]
	[Token(Token = "0x60007E3")]
	public BinaryConverter() { }

	[Address(RVA = "0x1389188", Offset = "0x1389188", Length = "0x10C")]
	[Token(Token = "0x60007E2")]
	public virtual bool CanConvert(Type objectType) { }

	[Address(RVA = "0x13889D8", Offset = "0x13889D8", Length = "0x180")]
	[Token(Token = "0x60007DF")]
	private static void EnsureReflectionObject(Type t) { }

	[Address(RVA = "0x13887EC", Offset = "0x13887EC", Length = "0x1EC")]
	[Token(Token = "0x60007DE")]
	private Byte[] GetByteArray(object value) { }

	[Address(RVA = "0x1388F38", Offset = "0x1388F38", Length = "0x250")]
	[Token(Token = "0x60007E1")]
	private Byte[] ReadByteArray(JsonReader reader) { }

	[Address(RVA = "0x1388B58", Offset = "0x1388B58", Length = "0x3E0")]
	[Token(Token = "0x60007E0")]
	public virtual object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	[Address(RVA = "0x1388798", Offset = "0x1388798", Length = "0x54")]
	[Token(Token = "0x60007DD")]
	public virtual void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}

