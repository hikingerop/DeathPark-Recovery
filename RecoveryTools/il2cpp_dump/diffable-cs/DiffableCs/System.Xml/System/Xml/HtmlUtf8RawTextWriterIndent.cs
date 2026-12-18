namespace System.Xml;

[Token(Token = "0x2000025")]
internal class HtmlUtf8RawTextWriterIndent : HtmlUtf8RawTextWriter
{
	[FieldOffset(Offset = "0xBC")]
	[Token(Token = "0x4000101")]
	private int indentLevel; //Field offset: 0xBC
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000102")]
	private int endBlockPos; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000103")]
	private string indentChars; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000104")]
	private bool newLineOnAttributes; //Field offset: 0xD0

	[Address(RVA = "0x1605304", Offset = "0x1605304", Length = "0x40")]
	[Token(Token = "0x600012C")]
	public HtmlUtf8RawTextWriterIndent(Stream stream, XmlWriterSettings settings) { }

	[Address(RVA = "0x1605848", Offset = "0x1605848", Length = "0x28")]
	[Token(Token = "0x6000132")]
	protected virtual void FlushBuffer() { }

	[Address(RVA = "0x1605344", Offset = "0x1605344", Length = "0x24")]
	[Token(Token = "0x6000133")]
	private void Init(XmlWriterSettings settings) { }

	[Address(RVA = "0x16056B0", Offset = "0x16056B0", Length = "0x78")]
	[Token(Token = "0x600012F")]
	internal virtual void StartElementContent() { }

	[Address(RVA = "0x1605368", Offset = "0x1605368", Length = "0x20")]
	[Token(Token = "0x600012D")]
	public virtual void WriteDocType(string name, string pubid, string sysid, string subset) { }

	[Address(RVA = "0x1605728", Offset = "0x1605728", Length = "0xA8")]
	[Token(Token = "0x6000130")]
	internal virtual void WriteEndElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x1605660", Offset = "0x1605660", Length = "0x50")]
	[Token(Token = "0x6000134")]
	private void WriteIndent() { }

	[Address(RVA = "0x16057D0", Offset = "0x16057D0", Length = "0x78")]
	[Token(Token = "0x6000131")]
	public virtual void WriteStartAttribute(string prefix, string localName, string ns) { }

	[Address(RVA = "0x1605388", Offset = "0x1605388", Length = "0x1A4")]
	[Token(Token = "0x600012E")]
	public virtual void WriteStartElement(string prefix, string localName, string ns) { }

}

