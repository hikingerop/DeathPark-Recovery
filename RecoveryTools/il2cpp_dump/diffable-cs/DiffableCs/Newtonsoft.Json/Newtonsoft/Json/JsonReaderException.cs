namespace Newtonsoft.Json;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000026")]
public class JsonReaderException : JsonException
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x4000079")]
	private readonly int <LineNumber>k__BackingField; //Field offset: 0x8C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400007A")]
	private readonly int <LinePosition>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[FieldOffset(Offset = "0x98")]
	[Nullable(2)]
	[Token(Token = "0x400007B")]
	private readonly string <Path>k__BackingField; //Field offset: 0x98

	[Address(RVA = "0x1321658", Offset = "0x1321658", Length = "0x4")]
	[Token(Token = "0x6000089")]
	public JsonReaderException() { }

	[Address(RVA = "0x132165C", Offset = "0x132165C", Length = "0x4")]
	[Token(Token = "0x600008A")]
	public JsonReaderException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1321660", Offset = "0x1321660", Length = "0x3C")]
	[Token(Token = "0x600008B")]
	public JsonReaderException(string message, string path, int lineNumber, int linePosition, Exception innerException) { }

	[Address(RVA = "0x131DE48", Offset = "0x131DE48", Length = "0x8")]
	[Token(Token = "0x600008C")]
	internal static JsonReaderException Create(JsonReader reader, string message) { }

	[Address(RVA = "0x131E460", Offset = "0x131E460", Length = "0x84")]
	[Token(Token = "0x600008D")]
	internal static JsonReaderException Create(JsonReader reader, string message, Exception ex) { }

	[Address(RVA = "0x132169C", Offset = "0x132169C", Length = "0x1F8")]
	[Token(Token = "0x600008E")]
	internal static JsonReaderException Create(IJsonLineInfo lineInfo, string path, string message, Exception ex) { }

}

