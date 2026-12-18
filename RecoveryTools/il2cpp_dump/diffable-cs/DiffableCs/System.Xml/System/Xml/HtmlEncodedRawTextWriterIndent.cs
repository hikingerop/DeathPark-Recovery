namespace System.Xml;

[Token(Token = "0x2000022")]
internal class HtmlEncodedRawTextWriterIndent : HtmlEncodedRawTextWriter
{
	[FieldOffset(Offset = "0xEC")]
	[Token(Token = "0x40000F2")]
	private int indentLevel; //Field offset: 0xEC
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x40000F3")]
	private int endBlockPos; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x40000F4")]
	private string indentChars; //Field offset: 0xF8
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x40000F5")]
	private bool newLineOnAttributes; //Field offset: 0x100

	[Address(RVA = "0x1541830", Offset = "0x1541830", Length = "0x4C")]
	[Token(Token = "0x600010A")]
	public HtmlEncodedRawTextWriterIndent(TextWriter writer, XmlWriterSettings settings) { }

	[Address(RVA = "0x15418A0", Offset = "0x15418A0", Length = "0x4C")]
	[Token(Token = "0x600010B")]
	public HtmlEncodedRawTextWriterIndent(Stream stream, XmlWriterSettings settings) { }

	[Address(RVA = "0x1541CA0", Offset = "0x1541CA0", Length = "0x28")]
	[Token(Token = "0x6000111")]
	protected virtual void FlushBuffer() { }

	[Address(RVA = "0x154187C", Offset = "0x154187C", Length = "0x24")]
	[Token(Token = "0x6000112")]
	private void Init(XmlWriterSettings settings) { }

	[Address(RVA = "0x1541B1C", Offset = "0x1541B1C", Length = "0x70")]
	[Token(Token = "0x600010E")]
	internal virtual void StartElementContent() { }

	[Address(RVA = "0x15418EC", Offset = "0x15418EC", Length = "0x1C")]
	[Token(Token = "0x600010C")]
	public virtual void WriteDocType(string name, string pubid, string sysid, string subset) { }

	[Address(RVA = "0x1541B8C", Offset = "0x1541B8C", Length = "0xA0")]
	[Token(Token = "0x600010F")]
	internal virtual void WriteEndElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x1541ACC", Offset = "0x1541ACC", Length = "0x50")]
	[Token(Token = "0x6000113")]
	private void WriteIndent() { }

	[Address(RVA = "0x1541C2C", Offset = "0x1541C2C", Length = "0x74")]
	[Token(Token = "0x6000110")]
	public virtual void WriteStartAttribute(string prefix, string localName, string ns) { }

	[Address(RVA = "0x1541908", Offset = "0x1541908", Length = "0x1C4")]
	[Token(Token = "0x600010D")]
	public virtual void WriteStartElement(string prefix, string localName, string ns) { }

}

