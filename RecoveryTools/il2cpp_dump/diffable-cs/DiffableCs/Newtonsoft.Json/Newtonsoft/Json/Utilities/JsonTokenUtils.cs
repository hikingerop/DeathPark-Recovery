namespace Newtonsoft.Json.Utilities;

[Token(Token = "0x2000077")]
internal static class JsonTokenUtils
{

	[Address(RVA = "0x1344230", Offset = "0x1344230", Length = "0x10")]
	[Token(Token = "0x600031D")]
	internal static bool IsEndToken(JsonToken token) { }

	[Address(RVA = "0x1344250", Offset = "0x1344250", Length = "0x18")]
	[Token(Token = "0x600031F")]
	internal static bool IsPrimitiveToken(JsonToken token) { }

	[Address(RVA = "0x1344240", Offset = "0x1344240", Length = "0x10")]
	[Token(Token = "0x600031E")]
	internal static bool IsStartToken(JsonToken token) { }

}

