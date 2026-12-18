namespace System.Xml;

[Token(Token = "0x200006E")]
internal class XmlUtf8RawTextWriterIndent : XmlUtf8RawTextWriter
{
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000304")]
	protected int indentLevel; //Field offset: 0x90
	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x4000305")]
	protected bool newLineOnAttributes; //Field offset: 0x94
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000306")]
	protected string indentChars; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000307")]
	protected bool mixedContent; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000308")]
	private BitStack mixedContentStack; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000309")]
	protected ConformanceLevel conformanceLevel; //Field offset: 0xB0

	[Address(RVA = "0x161C564", Offset = "0x161C564", Length = "0x28")]
	[Token(Token = "0x60005B7")]
	public XmlUtf8RawTextWriterIndent(Stream stream, XmlWriterSettings settings) { }

	[Address(RVA = "0x161C58C", Offset = "0x161C58C", Length = "0xF8")]
	[Token(Token = "0x60005CB")]
	private void Init(XmlWriterSettings settings) { }

	[Address(RVA = "0x161C7E8", Offset = "0x161C7E8", Length = "0x8")]
	[Token(Token = "0x60005BB")]
	internal virtual void OnRootElement(ConformanceLevel currentConformanceLevel) { }

	[Address(RVA = "0x161C798", Offset = "0x161C798", Length = "0x50")]
	[Token(Token = "0x60005BA")]
	internal virtual void StartElementContent() { }

	[Address(RVA = "0x161CA28", Offset = "0x161CA28", Length = "0x10")]
	[Token(Token = "0x60005CA")]
	public virtual void WriteBase64(Byte[] buffer, int index, int count) { }

	[Address(RVA = "0x161C934", Offset = "0x161C934", Length = "0xC")]
	[Token(Token = "0x60005BF")]
	public virtual void WriteCData(string text) { }

	[Address(RVA = "0x161C9D4", Offset = "0x161C9D4", Length = "0xC")]
	[Token(Token = "0x60005C3")]
	public virtual void WriteCharEntity(char ch) { }

	[Address(RVA = "0x161CA04", Offset = "0x161CA04", Length = "0xC")]
	[Token(Token = "0x60005C7")]
	public virtual void WriteChars(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x161C940", Offset = "0x161C940", Length = "0x40")]
	[Token(Token = "0x60005C0")]
	public virtual void WriteComment(string text) { }

	[Address(RVA = "0x161C684", Offset = "0x161C684", Length = "0x60")]
	[Token(Token = "0x60005B8")]
	public virtual void WriteDocType(string name, string pubid, string sysid, string subset) { }

	[Address(RVA = "0x161C7F0", Offset = "0x161C7F0", Length = "0x84")]
	[Token(Token = "0x60005BC")]
	internal virtual void WriteEndElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x161C9C8", Offset = "0x161C9C8", Length = "0xC")]
	[Token(Token = "0x60005C2")]
	public virtual void WriteEntityRef(string name) { }

	[Address(RVA = "0x161C874", Offset = "0x161C874", Length = "0x84")]
	[Token(Token = "0x60005BD")]
	internal virtual void WriteFullEndElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x161C6E4", Offset = "0x161C6E4", Length = "0x48")]
	[Token(Token = "0x60005CC")]
	private void WriteIndent() { }

	[Address(RVA = "0x161C980", Offset = "0x161C980", Length = "0x48")]
	[Token(Token = "0x60005C1")]
	public virtual void WriteProcessingInstruction(string target, string text) { }

	[Address(RVA = "0x161CA10", Offset = "0x161CA10", Length = "0xC")]
	[Token(Token = "0x60005C8")]
	public virtual void WriteRaw(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x161CA1C", Offset = "0x161CA1C", Length = "0xC")]
	[Token(Token = "0x60005C9")]
	public virtual void WriteRaw(string data) { }

	[Address(RVA = "0x161C8F8", Offset = "0x161C8F8", Length = "0x3C")]
	[Token(Token = "0x60005BE")]
	public virtual void WriteStartAttribute(string prefix, string localName, string ns) { }

	[Address(RVA = "0x161C72C", Offset = "0x161C72C", Length = "0x6C")]
	[Token(Token = "0x60005B9")]
	public virtual void WriteStartElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x161C9F8", Offset = "0x161C9F8", Length = "0xC")]
	[Token(Token = "0x60005C6")]
	public virtual void WriteString(string text) { }

	[Address(RVA = "0x161C9E0", Offset = "0x161C9E0", Length = "0xC")]
	[Token(Token = "0x60005C4")]
	public virtual void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	[Address(RVA = "0x161C9EC", Offset = "0x161C9EC", Length = "0xC")]
	[Token(Token = "0x60005C5")]
	public virtual void WriteWhitespace(string ws) { }

}

