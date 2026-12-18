namespace System.Data;

[Token(Token = "0x2000092")]
internal class XMLSchema
{

	[Address(RVA = "0x14A3EF0", Offset = "0x14A3EF0", Length = "0x8")]
	[Token(Token = "0x6000767")]
	public XMLSchema() { }

	[Address(RVA = "0x14A40F8", Offset = "0x14A40F8", Length = "0x74")]
	[Token(Token = "0x6000764")]
	internal static bool FEqualIdentity(XmlNode node, string name, string ns) { }

	[Address(RVA = "0x14A5E08", Offset = "0x14A5E08", Length = "0x128")]
	[Token(Token = "0x6000766")]
	internal static string GenUniqueColumnName(string proposedName, DataTable table) { }

	[Address(RVA = "0x14A9C68", Offset = "0x14A9C68", Length = "0x150")]
	[Token(Token = "0x6000765")]
	internal static bool GetBooleanAttribute(XmlElement element, string attrName, string attrNS, bool defVal) { }

	[Address(RVA = "0x14A9C10", Offset = "0x14A9C10", Length = "0x58")]
	[Token(Token = "0x6000762")]
	internal static TypeConverter GetConverter(Type type) { }

	[Address(RVA = "0x14A6304", Offset = "0x14A6304", Length = "0x418")]
	[Token(Token = "0x6000763")]
	internal static void SetProperties(object instance, XmlAttributeCollection attrs) { }

}

