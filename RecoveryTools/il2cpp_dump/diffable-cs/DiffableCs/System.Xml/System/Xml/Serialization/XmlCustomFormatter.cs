namespace System.Xml.Serialization;

[Token(Token = "0x200010E")]
internal class XmlCustomFormatter
{
	[Token(Token = "0x400062C")]
	private static String[] allTimeFormats; //Field offset: 0x0

	[Address(RVA = "0x166AD78", Offset = "0x166AD78", Length = "0x3D4")]
	[Token(Token = "0x6000C6D")]
	private static XmlCustomFormatter() { }

	[Address(RVA = "0x1669F50", Offset = "0x1669F50", Length = "0x274")]
	[Token(Token = "0x6000C68")]
	internal static string FromEnum(long value, String[] values, Int64[] ids, string typeName) { }

	[Address(RVA = "0x166A1C4", Offset = "0x166A1C4", Length = "0x58")]
	[Token(Token = "0x6000C69")]
	internal static string FromXmlName(string name) { }

	[Address(RVA = "0x166A21C", Offset = "0x166A21C", Length = "0x58")]
	[Token(Token = "0x6000C6A")]
	internal static string FromXmlNCName(string ncName) { }

	[Address(RVA = "0x166A274", Offset = "0x166A274", Length = "0xB04")]
	[Token(Token = "0x6000C6C")]
	internal static object FromXmlString(TypeData type, string value) { }

	[Address(RVA = "0x1668D0C", Offset = "0x1668D0C", Length = "0xC3C")]
	[Token(Token = "0x6000C6B")]
	internal static string ToXmlString(TypeData type, object value) { }

}

