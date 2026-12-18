namespace System.Xml;

[Token(Token = "0x200003E")]
internal class TextEncodedRawTextWriter : XmlEncodedRawTextWriter
{

	[Token(Token = "0x17000047")]
	internal virtual bool SupportsNamespaceDeclarationInChunks
	{
		[Address(RVA = "0x1606EA0", Offset = "0x1606EA0", Length = "0x8")]
		[Token(Token = "0x60001B5")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1606B04", Offset = "0x1606B04", Length = "0x4")]
	[Token(Token = "0x60001A9")]
	public TextEncodedRawTextWriter(TextWriter writer, XmlWriterSettings settings) { }

	[Address(RVA = "0x1606BE0", Offset = "0x1606BE0", Length = "0x4")]
	[Token(Token = "0x60001AA")]
	public TextEncodedRawTextWriter(Stream stream, XmlWriterSettings settings) { }

	[Address(RVA = "0x1606EA0", Offset = "0x1606EA0", Length = "0x8")]
	[Token(Token = "0x60001B5")]
	internal virtual bool get_SupportsNamespaceDeclarationInChunks() { }

	[Address(RVA = "0x1606E84", Offset = "0x1606E84", Length = "0x4")]
	[Token(Token = "0x60001B1")]
	internal virtual void StartElementContent() { }

	[Address(RVA = "0x1606EA8", Offset = "0x1606EA8", Length = "0x4")]
	[Token(Token = "0x60001B6")]
	public virtual void WriteCData(string text) { }

	[Address(RVA = "0x1606F1C", Offset = "0x1606F1C", Length = "0x4")]
	[Token(Token = "0x60001BA")]
	public virtual void WriteCharEntity(char ch) { }

	[Address(RVA = "0x1606F44", Offset = "0x1606F44", Length = "0x10")]
	[Token(Token = "0x60001BE")]
	public virtual void WriteChars(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x1606F10", Offset = "0x1606F10", Length = "0x4")]
	[Token(Token = "0x60001B7")]
	public virtual void WriteComment(string text) { }

	[Address(RVA = "0x1606E74", Offset = "0x1606E74", Length = "0x4")]
	[Token(Token = "0x60001AD")]
	public virtual void WriteDocType(string name, string pubid, string sysid, string subset) { }

	[Address(RVA = "0x1606E94", Offset = "0x1606E94", Length = "0x8")]
	[Token(Token = "0x60001B3")]
	public virtual void WriteEndAttribute() { }

	[Address(RVA = "0x1606E7C", Offset = "0x1606E7C", Length = "0x4")]
	[Token(Token = "0x60001AF")]
	internal virtual void WriteEndElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x1606F18", Offset = "0x1606F18", Length = "0x4")]
	[Token(Token = "0x60001B9")]
	public virtual void WriteEntityRef(string name) { }

	[Address(RVA = "0x1606E80", Offset = "0x1606E80", Length = "0x4")]
	[Token(Token = "0x60001B0")]
	internal virtual void WriteFullEndElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x1606E9C", Offset = "0x1606E9C", Length = "0x4")]
	[Token(Token = "0x60001B4")]
	internal virtual void WriteNamespaceDeclaration(string prefix, string ns) { }

	[Address(RVA = "0x1606F14", Offset = "0x1606F14", Length = "0x4")]
	[Token(Token = "0x60001B8")]
	public virtual void WriteProcessingInstruction(string name, string text) { }

	[Address(RVA = "0x1606FD0", Offset = "0x1606FD0", Length = "0x10")]
	[Token(Token = "0x60001BF")]
	public virtual void WriteRaw(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x1606FE0", Offset = "0x1606FE0", Length = "0x10")]
	[Token(Token = "0x60001C0")]
	public virtual void WriteRaw(string data) { }

	[Address(RVA = "0x1606E88", Offset = "0x1606E88", Length = "0xC")]
	[Token(Token = "0x60001B2")]
	public virtual void WriteStartAttribute(string prefix, string localName, string ns) { }

	[Address(RVA = "0x1606E78", Offset = "0x1606E78", Length = "0x4")]
	[Token(Token = "0x60001AE")]
	public virtual void WriteStartElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x1606F34", Offset = "0x1606F34", Length = "0x10")]
	[Token(Token = "0x60001BD")]
	public virtual void WriteString(string textBlock) { }

	[Address(RVA = "0x1606F20", Offset = "0x1606F20", Length = "0x4")]
	[Token(Token = "0x60001BB")]
	public virtual void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	[Address(RVA = "0x1606F24", Offset = "0x1606F24", Length = "0x10")]
	[Token(Token = "0x60001BC")]
	public virtual void WriteWhitespace(string ws) { }

	[Address(RVA = "0x1606E70", Offset = "0x1606E70", Length = "0x4")]
	[Token(Token = "0x60001AC")]
	internal virtual void WriteXmlDeclaration(string xmldecl) { }

	[Address(RVA = "0x1606E6C", Offset = "0x1606E6C", Length = "0x4")]
	[Token(Token = "0x60001AB")]
	internal virtual void WriteXmlDeclaration(XmlStandalone standalone) { }

}

