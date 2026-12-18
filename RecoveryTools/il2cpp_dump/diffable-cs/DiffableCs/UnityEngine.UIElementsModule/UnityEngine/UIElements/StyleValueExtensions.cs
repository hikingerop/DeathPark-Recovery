namespace UnityEngine.UIElements;

[Extension]
[Token(Token = "0x20003E6")]
internal static class StyleValueExtensions
{

	[Address(RVA = "0xF54130", Offset = "0xF54130", Length = "0x98")]
	[Extension]
	[Token(Token = "0x6001E0A")]
	internal static void CopyFrom(List<T> list, List<T> other) { }

	[Address(RVA = "0xF541C8", Offset = "0xF541C8", Length = "0x264")]
	[Extension]
	[Token(Token = "0x6001E03")]
	internal static string DebugString(IStyleValue<T> styleValue) { }

	[Address(RVA = "0x1B8407C", Offset = "0x1B8407C", Length = "0x14C")]
	[Extension]
	[Token(Token = "0x6001E04")]
	internal static LayoutValue ToLayoutValue(Length length) { }

	[Address(RVA = "0x1B841C8", Offset = "0x1B841C8", Length = "0x100")]
	[Extension]
	[Token(Token = "0x6001E05")]
	internal static Length ToLength(StyleKeyword keyword) { }

	[Address(RVA = "0x1B84684", Offset = "0x1B84684", Length = "0x30")]
	[Extension]
	[Token(Token = "0x6001E09")]
	internal static Length ToLength(StyleLength styleLength) { }

	[Address(RVA = "0x1B842C8", Offset = "0x1B842C8", Length = "0x16C")]
	[Extension]
	[Token(Token = "0x6001E06")]
	internal static Rotate ToRotate(StyleKeyword keyword) { }

	[Address(RVA = "0x1B84434", Offset = "0x1B84434", Length = "0x108")]
	[Extension]
	[Token(Token = "0x6001E07")]
	internal static Scale ToScale(StyleKeyword keyword) { }

	[Address(RVA = "0x1B8453C", Offset = "0x1B8453C", Length = "0x148")]
	[Extension]
	[Token(Token = "0x6001E08")]
	internal static Translate ToTranslate(StyleKeyword keyword) { }

}

