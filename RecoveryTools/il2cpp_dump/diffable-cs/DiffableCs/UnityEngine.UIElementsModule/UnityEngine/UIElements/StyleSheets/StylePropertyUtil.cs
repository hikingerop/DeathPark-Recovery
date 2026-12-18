namespace UnityEngine.UIElements.StyleSheets;

[Token(Token = "0x20005C1")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal static class StylePropertyUtil
{
	[Token(Token = "0x400153E")]
	internal static readonly Dictionary<String, StylePropertyId> s_NameToId; //Field offset: 0x0
	[Token(Token = "0x400153F")]
	internal static readonly Dictionary<StylePropertyId, String> s_IdToName; //Field offset: 0x8
	[Token(Token = "0x4001540")]
	internal static readonly Dictionary<String, String> s_UssNameToCSharpName; //Field offset: 0x10
	[Token(Token = "0x4001541")]
	internal static readonly Dictionary<String, String> s_CSharpNameToUssName; //Field offset: 0x18
	[Token(Token = "0x4001542")]
	internal static readonly HashSet<StylePropertyId> s_AnimatableProperties; //Field offset: 0x20
	[Token(Token = "0x4001543")]
	internal static readonly Dictionary<StylePropertyId, UsageHints> s_AnimatableWithUsageHintProperties; //Field offset: 0x28

	[Address(RVA = "0x1BFBBE8", Offset = "0x1BFBBE8", Length = "0x4910")]
	[Token(Token = "0x6002842")]
	private static StylePropertyUtil() { }

	[Address(RVA = "0x1BFBB54", Offset = "0x1BFBB54", Length = "0x94")]
	[Token(Token = "0x6002841")]
	public static bool IsAnimatable(StylePropertyId id) { }

	[Address(RVA = "0x1BFB964", Offset = "0x1BFB964", Length = "0x1F0")]
	[Token(Token = "0x6002840")]
	public static bool IsMatchingShorthand(StylePropertyId shorthand, StylePropertyId id) { }

	[Address(RVA = "0x1BF90DC", Offset = "0x1BF90DC", Length = "0x1138")]
	[Token(Token = "0x600283F")]
	public static bool TryGetEnumIntValue(StyleEnumType enumType, string value, out int intValue) { }

}

