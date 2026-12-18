namespace Newtonsoft.Json.Utilities;

[Extension]
[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000091")]
internal static class StringReferenceExtensions
{

	[Address(RVA = "0x133BA3C", Offset = "0x133BA3C", Length = "0xC4")]
	[Extension]
	[Token(Token = "0x60003B8")]
	public static bool EndsWith(StringReference s, string text) { }

	[Address(RVA = "0x133C88C", Offset = "0x133C88C", Length = "0x90")]
	[Extension]
	[Token(Token = "0x60003B6")]
	public static int IndexOf(StringReference s, char c, int startIndex, int length) { }

	[Address(RVA = "0x133B97C", Offset = "0x133B97C", Length = "0xC0")]
	[Extension]
	[Token(Token = "0x60003B7")]
	public static bool StartsWith(StringReference s, string text) { }

}

