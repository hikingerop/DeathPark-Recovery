namespace UnityEngine.UIElements;

[Token(Token = "0x20000C2")]
internal static class EnumFieldHelpers
{
	[Token(Token = "0x40003CD")]
	internal static readonly UxmlTypeAttributeDescription<Enum> type; //Field offset: 0x0
	[Token(Token = "0x40003CE")]
	internal static readonly UxmlStringAttributeDescription value; //Field offset: 0x8
	[Token(Token = "0x40003CF")]
	internal static readonly UxmlBoolAttributeDescription includeObsoleteValues; //Field offset: 0x10

	[Address(RVA = "0x1C2C22C", Offset = "0x1C2C22C", Length = "0x180")]
	[Token(Token = "0x600062B")]
	private static EnumFieldHelpers() { }

	[Address(RVA = "0x1C2BEDC", Offset = "0x1C2BEDC", Length = "0x350")]
	[Token(Token = "0x600062A")]
	internal static bool ExtractValue(IUxmlAttributes bag, CreationContext cc, out Type resEnumType, out Enum resEnumValue, out bool resIncludeObsoleteValues) { }

}

