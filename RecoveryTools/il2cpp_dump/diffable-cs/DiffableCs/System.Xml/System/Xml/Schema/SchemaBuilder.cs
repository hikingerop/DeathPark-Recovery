namespace System.Xml.Schema;

[Token(Token = "0x20001D4")]
internal abstract class SchemaBuilder
{

	[Address(RVA = "0x1574F44", Offset = "0x1574F44", Length = "0x8")]
	[Token(Token = "0x600121B")]
	protected SchemaBuilder() { }

	[Token(Token = "0x600121A")]
	internal abstract void EndChildren() { }

	[Token(Token = "0x6001216")]
	internal abstract bool IsContentParsed() { }

	[Token(Token = "0x6001215")]
	internal abstract void ProcessAttribute(string prefix, string name, string ns, string value) { }

	[Token(Token = "0x6001218")]
	internal abstract void ProcessCData(string value) { }

	[Token(Token = "0x6001214")]
	internal abstract bool ProcessElement(string prefix, string name, string ns) { }

	[Token(Token = "0x6001217")]
	internal abstract void ProcessMarkup(XmlNode[] markup) { }

	[Token(Token = "0x6001219")]
	internal abstract void StartChildren() { }

}

