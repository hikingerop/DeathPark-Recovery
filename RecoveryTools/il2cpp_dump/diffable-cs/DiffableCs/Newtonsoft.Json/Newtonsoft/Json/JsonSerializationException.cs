namespace Newtonsoft.Json;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000028")]
public class JsonSerializationException : JsonException
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x400007C")]
	private readonly int <LineNumber>k__BackingField; //Field offset: 0x8C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400007D")]
	private readonly int <LinePosition>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[FieldOffset(Offset = "0x98")]
	[Nullable(2)]
	[Token(Token = "0x400007E")]
	private readonly string <Path>k__BackingField; //Field offset: 0x98

	[Address(RVA = "0x132189C", Offset = "0x132189C", Length = "0x4")]
	[Token(Token = "0x6000090")]
	public JsonSerializationException() { }

	[Address(RVA = "0x13218A0", Offset = "0x13218A0", Length = "0x4")]
	[Token(Token = "0x6000091")]
	public JsonSerializationException(string message) { }

	[Address(RVA = "0x13218A4", Offset = "0x13218A4", Length = "0x4")]
	[Token(Token = "0x6000092")]
	public JsonSerializationException(string message, Exception innerException) { }

	[Address(RVA = "0x13218A8", Offset = "0x13218A8", Length = "0x4")]
	[Token(Token = "0x6000093")]
	public JsonSerializationException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x13218AC", Offset = "0x13218AC", Length = "0x3C")]
	[Token(Token = "0x6000094")]
	public JsonSerializationException(string message, string path, int lineNumber, int linePosition, Exception innerException) { }

	[Address(RVA = "0x1321284", Offset = "0x1321284", Length = "0x8")]
	[Token(Token = "0x6000095")]
	internal static JsonSerializationException Create(JsonReader reader, string message) { }

	[Address(RVA = "0x13218E8", Offset = "0x13218E8", Length = "0x84")]
	[Token(Token = "0x6000096")]
	internal static JsonSerializationException Create(JsonReader reader, string message, Exception ex) { }

	[Address(RVA = "0x132196C", Offset = "0x132196C", Length = "0x1F8")]
	[Token(Token = "0x6000097")]
	internal static JsonSerializationException Create(IJsonLineInfo lineInfo, string path, string message, Exception ex) { }

}

