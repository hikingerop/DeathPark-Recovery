namespace Newtonsoft.Json.Linq;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000EA")]
public class JRaw : JValue
{

	[Address(RVA = "0x137B670", Offset = "0x137B670", Length = "0x4")]
	[Token(Token = "0x6000712")]
	internal JRaw(JRaw other, JsonCloneSettings settings) { }

	[Address(RVA = "0x137B734", Offset = "0x137B734", Length = "0x8")]
	[NullableContext(2)]
	[Token(Token = "0x6000713")]
	public JRaw(object rawJson) { }

	[Address(RVA = "0x137BA90", Offset = "0x137BA90", Length = "0x68")]
	[Token(Token = "0x6000715")]
	internal virtual JToken CloneToken(JsonCloneSettings settings) { }

	[Address(RVA = "0x137B7B0", Offset = "0x137B7B0", Length = "0x2E0")]
	[Token(Token = "0x6000714")]
	public static JRaw Create(JsonReader reader) { }

}

