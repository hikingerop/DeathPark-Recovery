namespace System.Xml;

[Token(Token = "0x2000024")]
internal class HtmlUtf8RawTextWriter : XmlUtf8RawTextWriter
{
	[Token(Token = "0x40000FF")]
	protected static TernaryTreeReadOnly elementPropertySearch; //Field offset: 0x0
	[Token(Token = "0x4000100")]
	protected static TernaryTreeReadOnly attributePropertySearch; //Field offset: 0x8
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40000F8")]
	protected ByteStack elementScope; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40000F9")]
	protected ElementProperties currentElementProperties; //Field offset: 0x98
	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x40000FA")]
	private AttributeProperties currentAttributeProperties; //Field offset: 0x9C
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40000FB")]
	private bool endsWithAmpersand; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40000FC")]
	private Byte[] uriEscapingBuffer; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x40000FD")]
	private string mediaType; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x40000FE")]
	private bool doNotEscapeUriAttributes; //Field offset: 0xB8

	[Address(RVA = "0x1541D98", Offset = "0x1541D98", Length = "0x2C")]
	[Token(Token = "0x6000115")]
	public HtmlUtf8RawTextWriter(Stream stream, XmlWriterSettings settings) { }

	[Address(RVA = "0x1541DC4", Offset = "0x1541DC4", Length = "0x170")]
	[Token(Token = "0x6000125")]
	private void Init(XmlWriterSettings settings) { }

	[Address(RVA = "0x15427B8", Offset = "0x15427B8", Length = "0xC4")]
	[Token(Token = "0x600012B")]
	private void OutputRestAmps() { }

	[Address(RVA = "0x1542290", Offset = "0x1542290", Length = "0x58")]
	[Token(Token = "0x600011A")]
	internal virtual void StartElementContent() { }

	[Address(RVA = "0x1542AA0", Offset = "0x1542AA0", Length = "0x58")]
	[Token(Token = "0x6000122")]
	public virtual void WriteCharEntity(char ch) { }

	[Address(RVA = "0x1542B50", Offset = "0x1542B50", Length = "0x44")]
	[Token(Token = "0x6000124")]
	public virtual void WriteChars(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x1541F3C", Offset = "0x1541F3C", Length = "0x248")]
	[Token(Token = "0x6000118")]
	public virtual void WriteDocType(string name, string pubid, string sysid, string subset) { }

	[Address(RVA = "0x1542740", Offset = "0x1542740", Length = "0x78")]
	[Token(Token = "0x600011E")]
	public virtual void WriteEndAttribute() { }

	[Address(RVA = "0x1542404", Offset = "0x1542404", Length = "0xE4")]
	[Token(Token = "0x600011B")]
	internal virtual void WriteEndElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x1542A48", Offset = "0x1542A48", Length = "0x58")]
	[Token(Token = "0x6000121")]
	public virtual void WriteEntityRef(string name) { }

	[Address(RVA = "0x15424E8", Offset = "0x15424E8", Length = "0xE4")]
	[Token(Token = "0x600011C")]
	internal virtual void WriteFullEndElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x1542ED4", Offset = "0x1542ED4", Length = "0x264")]
	[Token(Token = "0x6000129")]
	private void WriteHtmlAttributeText(Char* pSrc, Char* pSrcEnd) { }

	[Address(RVA = "0x15429EC", Offset = "0x15429EC", Length = "0x44")]
	[Token(Token = "0x6000128")]
	protected void WriteHtmlAttributeTextBlock(Char* pSrc, Char* pSrcEnd) { }

	[Address(RVA = "0x1542A30", Offset = "0x1542A30", Length = "0x18")]
	[Token(Token = "0x6000127")]
	protected void WriteHtmlElementTextBlock(Char* pSrc, Char* pSrcEnd) { }

	[Address(RVA = "0x15422E8", Offset = "0x15422E8", Length = "0x11C")]
	[Token(Token = "0x6000126")]
	protected void WriteMetaElement() { }

	[Address(RVA = "0x154287C", Offset = "0x154287C", Length = "0x120")]
	[Token(Token = "0x600011F")]
	public virtual void WriteProcessingInstruction(string target, string text) { }

	[Address(RVA = "0x15425CC", Offset = "0x15425CC", Length = "0x174")]
	[Token(Token = "0x600011D")]
	public virtual void WriteStartAttribute(string prefix, string localName, string ns) { }

	[Address(RVA = "0x1542184", Offset = "0x1542184", Length = "0x10C")]
	[Token(Token = "0x6000119")]
	public virtual void WriteStartElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x154299C", Offset = "0x154299C", Length = "0x50")]
	[Token(Token = "0x6000120")]
	public virtual void WriteString(string text) { }

	[Address(RVA = "0x1542AF8", Offset = "0x1542AF8", Length = "0x58")]
	[Token(Token = "0x6000123")]
	public virtual void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	[Address(RVA = "0x1542B94", Offset = "0x1542B94", Length = "0x340")]
	[Token(Token = "0x600012A")]
	private void WriteUriAttributeText(Char* pSrc, Char* pSrcEnd) { }

	[Address(RVA = "0x1541F38", Offset = "0x1541F38", Length = "0x4")]
	[Token(Token = "0x6000117")]
	internal virtual void WriteXmlDeclaration(string xmldecl) { }

	[Address(RVA = "0x1541F34", Offset = "0x1541F34", Length = "0x4")]
	[Token(Token = "0x6000116")]
	internal virtual void WriteXmlDeclaration(XmlStandalone standalone) { }

}

