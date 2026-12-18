namespace System.Xml;

[Token(Token = "0x200004B")]
internal class XmlEncodedRawTextWriterIndent : XmlEncodedRawTextWriter
{
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x400017B")]
	protected int indentLevel; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC4")]
	[Token(Token = "0x400017C")]
	protected bool newLineOnAttributes; //Field offset: 0xC4
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x400017D")]
	protected string indentChars; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x400017E")]
	protected bool mixedContent; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x400017F")]
	private BitStack mixedContentStack; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x4000180")]
	protected ConformanceLevel conformanceLevel; //Field offset: 0xE0

	[Address(RVA = "0x160DA1C", Offset = "0x160DA1C", Length = "0x28")]
	[Token(Token = "0x60002B7")]
	public XmlEncodedRawTextWriterIndent(TextWriter writer, XmlWriterSettings settings) { }

	[Address(RVA = "0x160DB3C", Offset = "0x160DB3C", Length = "0x28")]
	[Token(Token = "0x60002B8")]
	public XmlEncodedRawTextWriterIndent(Stream stream, XmlWriterSettings settings) { }

	[Address(RVA = "0x160DA44", Offset = "0x160DA44", Length = "0xF8")]
	[Token(Token = "0x60002CC")]
	private void Init(XmlWriterSettings settings) { }

	[Address(RVA = "0x160DCC8", Offset = "0x160DCC8", Length = "0x8")]
	[Token(Token = "0x60002BC")]
	internal virtual void OnRootElement(ConformanceLevel currentConformanceLevel) { }

	[Address(RVA = "0x160DC78", Offset = "0x160DC78", Length = "0x50")]
	[Token(Token = "0x60002BB")]
	internal virtual void StartElementContent() { }

	[Address(RVA = "0x160DF08", Offset = "0x160DF08", Length = "0xC")]
	[Token(Token = "0x60002CB")]
	public virtual void WriteBase64(Byte[] buffer, int index, int count) { }

	[Address(RVA = "0x160DE14", Offset = "0x160DE14", Length = "0xC")]
	[Token(Token = "0x60002C0")]
	public virtual void WriteCData(string text) { }

	[Address(RVA = "0x160DEB4", Offset = "0x160DEB4", Length = "0xC")]
	[Token(Token = "0x60002C4")]
	public virtual void WriteCharEntity(char ch) { }

	[Address(RVA = "0x160DEE4", Offset = "0x160DEE4", Length = "0xC")]
	[Token(Token = "0x60002C8")]
	public virtual void WriteChars(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x160DE20", Offset = "0x160DE20", Length = "0x40")]
	[Token(Token = "0x60002C1")]
	public virtual void WriteComment(string text) { }

	[Address(RVA = "0x160DB64", Offset = "0x160DB64", Length = "0x60")]
	[Token(Token = "0x60002B9")]
	public virtual void WriteDocType(string name, string pubid, string sysid, string subset) { }

	[Address(RVA = "0x160DCD0", Offset = "0x160DCD0", Length = "0x84")]
	[Token(Token = "0x60002BD")]
	internal virtual void WriteEndElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x160DEA8", Offset = "0x160DEA8", Length = "0xC")]
	[Token(Token = "0x60002C3")]
	public virtual void WriteEntityRef(string name) { }

	[Address(RVA = "0x160DD54", Offset = "0x160DD54", Length = "0x84")]
	[Token(Token = "0x60002BE")]
	internal virtual void WriteFullEndElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x160DBC4", Offset = "0x160DBC4", Length = "0x48")]
	[Token(Token = "0x60002CD")]
	private void WriteIndent() { }

	[Address(RVA = "0x160DE60", Offset = "0x160DE60", Length = "0x48")]
	[Token(Token = "0x60002C2")]
	public virtual void WriteProcessingInstruction(string target, string text) { }

	[Address(RVA = "0x160DEF0", Offset = "0x160DEF0", Length = "0xC")]
	[Token(Token = "0x60002C9")]
	public virtual void WriteRaw(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x160DEFC", Offset = "0x160DEFC", Length = "0xC")]
	[Token(Token = "0x60002CA")]
	public virtual void WriteRaw(string data) { }

	[Address(RVA = "0x160DDD8", Offset = "0x160DDD8", Length = "0x3C")]
	[Token(Token = "0x60002BF")]
	public virtual void WriteStartAttribute(string prefix, string localName, string ns) { }

	[Address(RVA = "0x160DC0C", Offset = "0x160DC0C", Length = "0x6C")]
	[Token(Token = "0x60002BA")]
	public virtual void WriteStartElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x160DED8", Offset = "0x160DED8", Length = "0xC")]
	[Token(Token = "0x60002C7")]
	public virtual void WriteString(string text) { }

	[Address(RVA = "0x160DEC0", Offset = "0x160DEC0", Length = "0xC")]
	[Token(Token = "0x60002C5")]
	public virtual void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	[Address(RVA = "0x160DECC", Offset = "0x160DECC", Length = "0xC")]
	[Token(Token = "0x60002C6")]
	public virtual void WriteWhitespace(string ws) { }

}

