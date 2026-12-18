namespace System.Xml;

[Token(Token = "0x2000021")]
internal class HtmlEncodedRawTextWriter : XmlEncodedRawTextWriter
{
	[Token(Token = "0x40000F0")]
	protected static TernaryTreeReadOnly elementPropertySearch; //Field offset: 0x0
	[Token(Token = "0x40000F1")]
	protected static TernaryTreeReadOnly attributePropertySearch; //Field offset: 0x8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x40000E9")]
	protected ByteStack elementScope; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x40000EA")]
	protected ElementProperties currentElementProperties; //Field offset: 0xC8
	[FieldOffset(Offset = "0xCC")]
	[Token(Token = "0x40000EB")]
	private AttributeProperties currentAttributeProperties; //Field offset: 0xCC
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x40000EC")]
	private bool endsWithAmpersand; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x40000ED")]
	private Byte[] uriEscapingBuffer; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x40000EE")]
	private string mediaType; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x40000EF")]
	private bool doNotEscapeUriAttributes; //Field offset: 0xE8

	[Address(RVA = "0x1540374", Offset = "0x1540374", Length = "0x2C")]
	[Token(Token = "0x60000F2")]
	public HtmlEncodedRawTextWriter(TextWriter writer, XmlWriterSettings settings) { }

	[Address(RVA = "0x1540510", Offset = "0x1540510", Length = "0x2C")]
	[Token(Token = "0x60000F3")]
	public HtmlEncodedRawTextWriter(Stream stream, XmlWriterSettings settings) { }

	[Address(RVA = "0x15403A0", Offset = "0x15403A0", Length = "0x170")]
	[Token(Token = "0x6000103")]
	private void Init(XmlWriterSettings settings) { }

	[Address(RVA = "0x1540E4C", Offset = "0x1540E4C", Length = "0x94")]
	[Token(Token = "0x6000109")]
	private void OutputRestAmps() { }

	[Address(RVA = "0x15408BC", Offset = "0x15408BC", Length = "0x54")]
	[Token(Token = "0x60000F8")]
	internal virtual void StartElementContent() { }

	[Address(RVA = "0x1541138", Offset = "0x1541138", Length = "0x58")]
	[Token(Token = "0x6000100")]
	public virtual void WriteCharEntity(char ch) { }

	[Address(RVA = "0x15411E8", Offset = "0x15411E8", Length = "0x90")]
	[Token(Token = "0x6000102")]
	public virtual void WriteChars(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x1540544", Offset = "0x1540544", Length = "0x24C")]
	[Token(Token = "0x60000F6")]
	public virtual void WriteDocType(string name, string pubid, string sysid, string subset) { }

	[Address(RVA = "0x1540DB8", Offset = "0x1540DB8", Length = "0x94")]
	[Token(Token = "0x60000FC")]
	public virtual void WriteEndAttribute() { }

	[Address(RVA = "0x1540A2C", Offset = "0x1540A2C", Length = "0x104")]
	[Token(Token = "0x60000F9")]
	internal virtual void WriteEndElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x15410E0", Offset = "0x15410E0", Length = "0x58")]
	[Token(Token = "0x60000FF")]
	public virtual void WriteEntityRef(string name) { }

	[Address(RVA = "0x1540B30", Offset = "0x1540B30", Length = "0x104")]
	[Token(Token = "0x60000FA")]
	internal virtual void WriteFullEndElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x15415D0", Offset = "0x15415D0", Length = "0x260")]
	[Token(Token = "0x6000107")]
	private void WriteHtmlAttributeText(Char* pSrc, Char* pSrcEnd) { }

	[Address(RVA = "0x1541084", Offset = "0x1541084", Length = "0x44")]
	[Token(Token = "0x6000106")]
	protected void WriteHtmlAttributeTextBlock(Char* pSrc, Char* pSrcEnd) { }

	[Address(RVA = "0x15410C8", Offset = "0x15410C8", Length = "0x18")]
	[Token(Token = "0x6000105")]
	protected void WriteHtmlElementTextBlock(Char* pSrc, Char* pSrcEnd) { }

	[Address(RVA = "0x1540910", Offset = "0x1540910", Length = "0x11C")]
	[Token(Token = "0x6000104")]
	protected void WriteMetaElement() { }

	[Address(RVA = "0x1540EE0", Offset = "0x1540EE0", Length = "0x134")]
	[Token(Token = "0x60000FD")]
	public virtual void WriteProcessingInstruction(string target, string text) { }

	[Address(RVA = "0x1540C34", Offset = "0x1540C34", Length = "0x184")]
	[Token(Token = "0x60000FB")]
	public virtual void WriteStartAttribute(string prefix, string localName, string ns) { }

	[Address(RVA = "0x1540790", Offset = "0x1540790", Length = "0x12C")]
	[Token(Token = "0x60000F7")]
	public virtual void WriteStartElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x1541014", Offset = "0x1541014", Length = "0x70")]
	[Token(Token = "0x60000FE")]
	public virtual void WriteString(string text) { }

	[Address(RVA = "0x1541190", Offset = "0x1541190", Length = "0x58")]
	[Token(Token = "0x6000101")]
	public virtual void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	[Address(RVA = "0x1541278", Offset = "0x1541278", Length = "0x358")]
	[Token(Token = "0x6000108")]
	private void WriteUriAttributeText(Char* pSrc, Char* pSrcEnd) { }

	[Address(RVA = "0x1540540", Offset = "0x1540540", Length = "0x4")]
	[Token(Token = "0x60000F5")]
	internal virtual void WriteXmlDeclaration(string xmldecl) { }

	[Address(RVA = "0x154053C", Offset = "0x154053C", Length = "0x4")]
	[Token(Token = "0x60000F4")]
	internal virtual void WriteXmlDeclaration(XmlStandalone standalone) { }

}

