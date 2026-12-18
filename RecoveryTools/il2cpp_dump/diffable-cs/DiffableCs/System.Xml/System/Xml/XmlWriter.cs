namespace System.Xml;

[Token(Token = "0x2000081")]
public abstract class XmlWriter : IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003A9")]
	private Char[] writeNodeBuffer; //Field offset: 0x10

	[Token(Token = "0x17000169")]
	public abstract WriteState WriteState
	{
		[Token(Token = "0x6000695")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x1626A6C", Offset = "0x1626A6C", Length = "0x8")]
	[Token(Token = "0x60006A1")]
	protected XmlWriter() { }

	[Address(RVA = "0x16259A4", Offset = "0x16259A4", Length = "0x4")]
	[Token(Token = "0x6000696")]
	public override void Close() { }

	[Address(RVA = "0x16261A0", Offset = "0x16261A0", Length = "0x68")]
	[Token(Token = "0x600069F")]
	public static XmlWriter Create(Stream output, XmlWriterSettings settings) { }

	[Address(RVA = "0x1626700", Offset = "0x1626700", Length = "0x68")]
	[Token(Token = "0x60006A0")]
	public static XmlWriter Create(TextWriter output, XmlWriterSettings settings) { }

	[Address(RVA = "0x162615C", Offset = "0x162615C", Length = "0x44")]
	[Token(Token = "0x600069E")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x1626148", Offset = "0x1626148", Length = "0x14")]
	[Token(Token = "0x600069D")]
	public override void Dispose() { }

	[Token(Token = "0x6000697")]
	public abstract void Flush() { }

	[Token(Token = "0x6000695")]
	public abstract WriteState get_WriteState() { }

	[Token(Token = "0x6000698")]
	public abstract string LookupPrefix(string ns) { }

	[Address(RVA = "0x16259C0", Offset = "0x16259C0", Length = "0x27C")]
	[Token(Token = "0x600069A")]
	public override void WriteAttributes(XmlReader reader, bool defattr) { }

	[Address(RVA = "0x1625938", Offset = "0x1625938", Length = "0x50")]
	[Token(Token = "0x6000685")]
	public void WriteAttributeString(string prefix, string localName, string ns, string value) { }

	[Address(RVA = "0x1625880", Offset = "0x1625880", Length = "0x5C")]
	[Token(Token = "0x6000683")]
	public void WriteAttributeString(string localName, string ns, string value) { }

	[Address(RVA = "0x16258DC", Offset = "0x16258DC", Length = "0x5C")]
	[Token(Token = "0x6000684")]
	public void WriteAttributeString(string localName, string value) { }

	[Token(Token = "0x6000693")]
	public abstract void WriteBase64(Byte[] buffer, int index, int count) { }

	[Address(RVA = "0x1625988", Offset = "0x1625988", Length = "0x1C")]
	[Token(Token = "0x6000694")]
	public override void WriteBinHex(Byte[] buffer, int index, int count) { }

	[Token(Token = "0x6000688")]
	public abstract void WriteCData(string text) { }

	[Token(Token = "0x600068C")]
	public abstract void WriteCharEntity(char ch) { }

	[Token(Token = "0x6000690")]
	public abstract void WriteChars(Char[] buffer, int index, int count) { }

	[Token(Token = "0x6000689")]
	public abstract void WriteComment(string text) { }

	[Token(Token = "0x600067E")]
	public abstract void WriteDocType(string name, string pubid, string sysid, string subset) { }

	[Address(RVA = "0x16260E4", Offset = "0x16260E4", Length = "0x64")]
	[Token(Token = "0x600069C")]
	public void WriteElementString(string localName, string ns, string value) { }

	[Token(Token = "0x6000687")]
	public abstract void WriteEndAttribute() { }

	[Token(Token = "0x600067D")]
	public abstract void WriteEndDocument() { }

	[Token(Token = "0x6000681")]
	public abstract void WriteEndElement() { }

	[Token(Token = "0x600068B")]
	public abstract void WriteEntityRef(string name) { }

	[Token(Token = "0x6000682")]
	public abstract void WriteFullEndElement() { }

	[Address(RVA = "0x1625C3C", Offset = "0x1625C3C", Length = "0x4A8")]
	[Token(Token = "0x600069B")]
	public override void WriteNode(XmlReader reader, bool defattr) { }

	[Token(Token = "0x600068A")]
	public abstract void WriteProcessingInstruction(string name, string text) { }

	[Token(Token = "0x6000691")]
	public abstract void WriteRaw(Char[] buffer, int index, int count) { }

	[Token(Token = "0x6000692")]
	public abstract void WriteRaw(string data) { }

	[Token(Token = "0x6000686")]
	public abstract void WriteStartAttribute(string prefix, string localName, string ns) { }

	[Token(Token = "0x600067B")]
	public abstract void WriteStartDocument() { }

	[Token(Token = "0x600067C")]
	public abstract void WriteStartDocument(bool standalone) { }

	[Token(Token = "0x6000680")]
	public abstract void WriteStartElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x1625868", Offset = "0x1625868", Length = "0x18")]
	[Token(Token = "0x600067F")]
	public void WriteStartElement(string localName, string ns) { }

	[Token(Token = "0x600068E")]
	public abstract void WriteString(string text) { }

	[Token(Token = "0x600068F")]
	public abstract void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	[Address(RVA = "0x16259A8", Offset = "0x16259A8", Length = "0x18")]
	[Token(Token = "0x6000699")]
	public override void WriteValue(string value) { }

	[Token(Token = "0x600068D")]
	public abstract void WriteWhitespace(string ws) { }

}

