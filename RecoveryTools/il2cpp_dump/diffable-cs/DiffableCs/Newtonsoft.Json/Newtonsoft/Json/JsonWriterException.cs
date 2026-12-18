namespace Newtonsoft.Json;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000031")]
public class JsonWriterException : JsonException
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x90")]
	[Nullable(2)]
	[Token(Token = "0x400010D")]
	private readonly string <Path>k__BackingField; //Field offset: 0x90

	[Address(RVA = "0x1333430", Offset = "0x1333430", Length = "0x8")]
	[Token(Token = "0x60001CF")]
	public JsonWriterException() { }

	[Address(RVA = "0x1333438", Offset = "0x1333438", Length = "0x8")]
	[Token(Token = "0x60001D0")]
	public JsonWriterException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1333440", Offset = "0x1333440", Length = "0x2C")]
	[Token(Token = "0x60001D1")]
	public JsonWriterException(string message, string path, Exception innerException) { }

	[Address(RVA = "0x133346C", Offset = "0x133346C", Length = "0x34")]
	[Token(Token = "0x60001D2")]
	internal static JsonWriterException Create(JsonWriter writer, string message, Exception ex) { }

	[Address(RVA = "0x13334A0", Offset = "0x13334A0", Length = "0xB4")]
	[Token(Token = "0x60001D3")]
	internal static JsonWriterException Create(string path, string message, Exception ex) { }

}

