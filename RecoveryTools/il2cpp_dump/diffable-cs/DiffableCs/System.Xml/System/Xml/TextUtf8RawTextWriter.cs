namespace System.Xml;

[Token(Token = "0x200003F")]
internal class TextUtf8RawTextWriter : XmlUtf8RawTextWriter
{

	[Token(Token = "0x17000048")]
	internal virtual bool SupportsNamespaceDeclarationInChunks
	{
		[Address(RVA = "0x160702C", Offset = "0x160702C", Length = "0x8")]
		[Token(Token = "0x60001CC")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1606FF0", Offset = "0x1606FF0", Length = "0x8")]
	[Token(Token = "0x60001C1")]
	public TextUtf8RawTextWriter(Stream stream, XmlWriterSettings settings) { }

	[Address(RVA = "0x160702C", Offset = "0x160702C", Length = "0x8")]
	[Token(Token = "0x60001CC")]
	internal virtual bool get_SupportsNamespaceDeclarationInChunks() { }

	[Address(RVA = "0x1607010", Offset = "0x1607010", Length = "0x4")]
	[Token(Token = "0x60001C8")]
	internal virtual void StartElementContent() { }

	[Address(RVA = "0x1607034", Offset = "0x1607034", Length = "0x8")]
	[Token(Token = "0x60001CD")]
	public virtual void WriteCData(string text) { }

	[Address(RVA = "0x1607048", Offset = "0x1607048", Length = "0x4")]
	[Token(Token = "0x60001D1")]
	public virtual void WriteCharEntity(char ch) { }

	[Address(RVA = "0x1607078", Offset = "0x1607078", Length = "0x14")]
	[Token(Token = "0x60001D5")]
	public virtual void WriteChars(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x160703C", Offset = "0x160703C", Length = "0x4")]
	[Token(Token = "0x60001CE")]
	public virtual void WriteComment(string text) { }

	[Address(RVA = "0x1607000", Offset = "0x1607000", Length = "0x4")]
	[Token(Token = "0x60001C4")]
	public virtual void WriteDocType(string name, string pubid, string sysid, string subset) { }

	[Address(RVA = "0x1607020", Offset = "0x1607020", Length = "0x8")]
	[Token(Token = "0x60001CA")]
	public virtual void WriteEndAttribute() { }

	[Address(RVA = "0x1607008", Offset = "0x1607008", Length = "0x4")]
	[Token(Token = "0x60001C6")]
	internal virtual void WriteEndElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x1607044", Offset = "0x1607044", Length = "0x4")]
	[Token(Token = "0x60001D0")]
	public virtual void WriteEntityRef(string name) { }

	[Address(RVA = "0x160700C", Offset = "0x160700C", Length = "0x4")]
	[Token(Token = "0x60001C7")]
	internal virtual void WriteFullEndElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x1607028", Offset = "0x1607028", Length = "0x4")]
	[Token(Token = "0x60001CB")]
	internal virtual void WriteNamespaceDeclaration(string prefix, string ns) { }

	[Address(RVA = "0x1607040", Offset = "0x1607040", Length = "0x4")]
	[Token(Token = "0x60001CF")]
	public virtual void WriteProcessingInstruction(string name, string text) { }

	[Address(RVA = "0x16070A0", Offset = "0x16070A0", Length = "0x14")]
	[Token(Token = "0x60001D7")]
	public virtual void WriteRaw(string data) { }

	[Address(RVA = "0x160708C", Offset = "0x160708C", Length = "0x14")]
	[Token(Token = "0x60001D6")]
	public virtual void WriteRaw(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x1607014", Offset = "0x1607014", Length = "0xC")]
	[Token(Token = "0x60001C9")]
	public virtual void WriteStartAttribute(string prefix, string localName, string ns) { }

	[Address(RVA = "0x1607004", Offset = "0x1607004", Length = "0x4")]
	[Token(Token = "0x60001C5")]
	public virtual void WriteStartElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x1607064", Offset = "0x1607064", Length = "0x14")]
	[Token(Token = "0x60001D4")]
	public virtual void WriteString(string textBlock) { }

	[Address(RVA = "0x160704C", Offset = "0x160704C", Length = "0x4")]
	[Token(Token = "0x60001D2")]
	public virtual void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	[Address(RVA = "0x1607050", Offset = "0x1607050", Length = "0x14")]
	[Token(Token = "0x60001D3")]
	public virtual void WriteWhitespace(string ws) { }

	[Address(RVA = "0x1606FF8", Offset = "0x1606FF8", Length = "0x4")]
	[Token(Token = "0x60001C2")]
	internal virtual void WriteXmlDeclaration(XmlStandalone standalone) { }

	[Address(RVA = "0x1606FFC", Offset = "0x1606FFC", Length = "0x4")]
	[Token(Token = "0x60001C3")]
	internal virtual void WriteXmlDeclaration(string xmldecl) { }

}

