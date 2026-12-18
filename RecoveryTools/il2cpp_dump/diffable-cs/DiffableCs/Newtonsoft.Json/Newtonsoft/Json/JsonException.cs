namespace Newtonsoft.Json;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200001C")]
public class JsonException : Exception
{

	[Address(RVA = "0x131C768", Offset = "0x131C768", Length = "0x58")]
	[Token(Token = "0x6000031")]
	public JsonException() { }

	[Address(RVA = "0x131C7C0", Offset = "0x131C7C0", Length = "0x68")]
	[Token(Token = "0x6000032")]
	public JsonException(string message) { }

	[Address(RVA = "0x131C828", Offset = "0x131C828", Length = "0x70")]
	[Token(Token = "0x6000033")]
	public JsonException(string message, Exception innerException) { }

	[Address(RVA = "0x131C898", Offset = "0x131C898", Length = "0x80")]
	[Token(Token = "0x6000034")]
	public JsonException(SerializationInfo info, StreamingContext context) { }

}

