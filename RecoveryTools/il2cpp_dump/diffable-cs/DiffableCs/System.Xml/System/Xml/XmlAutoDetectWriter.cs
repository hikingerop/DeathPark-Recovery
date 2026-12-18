namespace System.Xml;

[Token(Token = "0x2000049")]
internal class XmlAutoDetectWriter : XmlRawWriter
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000155")]
	private XmlRawWriter wrapped; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000156")]
	private OnRemoveWriter onRemove; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000157")]
	private XmlWriterSettings writerSettings; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000158")]
	private XmlEventCache eventCache; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000159")]
	private TextWriter textWriter; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400015A")]
	private Stream strm; //Field offset: 0x50

	[Token(Token = "0x17000077")]
	internal virtual IXmlNamespaceResolver NamespaceResolver
	{
		[Address(RVA = "0x1609F08", Offset = "0x1609F08", Length = "0x30")]
		[Token(Token = "0x6000271")]
		internal set { } //Length: 48
	}

	[Token(Token = "0x17000078")]
	internal virtual bool SupportsNamespaceDeclarationInChunks
	{
		[Address(RVA = "0x160A084", Offset = "0x160A084", Length = "0x20")]
		[Token(Token = "0x6000278")]
		internal get { } //Length: 32
	}

	[Address(RVA = "0x160957C", Offset = "0x160957C", Length = "0xB4")]
	[Token(Token = "0x600025A")]
	private XmlAutoDetectWriter(XmlWriterSettings writerSettings) { }

	[Address(RVA = "0x1609660", Offset = "0x1609660", Length = "0x28")]
	[Token(Token = "0x600025B")]
	public XmlAutoDetectWriter(TextWriter textWriter, XmlWriterSettings writerSettings) { }

	[Address(RVA = "0x1609688", Offset = "0x1609688", Length = "0x28")]
	[Token(Token = "0x600025C")]
	public XmlAutoDetectWriter(Stream strm, XmlWriterSettings writerSettings) { }

	[Address(RVA = "0x1609E44", Offset = "0x1609E44", Length = "0x3C")]
	[Token(Token = "0x600026E")]
	public virtual void Close() { }

	[Address(RVA = "0x16098BC", Offset = "0x16098BC", Length = "0x138")]
	[Token(Token = "0x600027E")]
	private void CreateWrappedWriter(XmlOutputMethod outMethod) { }

	[Address(RVA = "0x1609718", Offset = "0x1609718", Length = "0x10")]
	[Token(Token = "0x600027C")]
	private void EnsureWrappedWriter(XmlOutputMethod outMethod) { }

	[Address(RVA = "0x1609E80", Offset = "0x1609E80", Length = "0x3C")]
	[Token(Token = "0x600026F")]
	public virtual void Flush() { }

	[Address(RVA = "0x160A084", Offset = "0x160A084", Length = "0x20")]
	[Token(Token = "0x6000278")]
	internal virtual bool get_SupportsNamespaceDeclarationInChunks() { }

	[Address(RVA = "0x16097A8", Offset = "0x16097A8", Length = "0x114")]
	[Token(Token = "0x600027B")]
	private static bool IsHtmlTag(string tagName) { }

	[Address(RVA = "0x1609F08", Offset = "0x1609F08", Length = "0x30")]
	[Token(Token = "0x6000271")]
	internal virtual void set_NamespaceResolver(IXmlNamespaceResolver value) { }

	[Address(RVA = "0x1609FD0", Offset = "0x1609FD0", Length = "0x20")]
	[Token(Token = "0x6000274")]
	internal virtual void StartElementContent() { }

	[Address(RVA = "0x1609ABC", Offset = "0x1609ABC", Length = "0x60")]
	[Token(Token = "0x600027D")]
	private bool TextBlockCreatesWriter(string textBlock) { }

	[Address(RVA = "0x1609D7C", Offset = "0x1609D7C", Length = "0x64")]
	[Token(Token = "0x600026C")]
	public virtual void WriteBase64(Byte[] buffer, int index, int count) { }

	[Address(RVA = "0x1609DE0", Offset = "0x1609DE0", Length = "0x64")]
	[Token(Token = "0x600026D")]
	public virtual void WriteBinHex(Byte[] buffer, int index, int count) { }

	[Address(RVA = "0x1609A74", Offset = "0x1609A74", Length = "0x48")]
	[Token(Token = "0x6000261")]
	public virtual void WriteCData(string text) { }

	[Address(RVA = "0x1609CDC", Offset = "0x1609CDC", Length = "0x4C")]
	[Token(Token = "0x600026A")]
	public virtual void WriteCharEntity(char ch) { }

	[Address(RVA = "0x1609BE8", Offset = "0x1609BE8", Length = "0x30")]
	[Token(Token = "0x6000266")]
	public virtual void WriteChars(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x1609B1C", Offset = "0x1609B1C", Length = "0x2C")]
	[Token(Token = "0x6000262")]
	public virtual void WriteComment(string text) { }

	[Address(RVA = "0x16096B0", Offset = "0x16096B0", Length = "0x68")]
	[Token(Token = "0x600025D")]
	public virtual void WriteDocType(string name, string pubid, string sysid, string subset) { }

	[Address(RVA = "0x1609A54", Offset = "0x1609A54", Length = "0x20")]
	[Token(Token = "0x6000260")]
	public virtual void WriteEndAttribute() { }

	[Address(RVA = "0x1609FF0", Offset = "0x1609FF0", Length = "0x20")]
	[Token(Token = "0x6000275")]
	internal virtual void WriteEndElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x160A0F0", Offset = "0x160A0F0", Length = "0x20")]
	[Token(Token = "0x600027A")]
	internal virtual void WriteEndNamespaceDeclaration() { }

	[Address(RVA = "0x1609C90", Offset = "0x1609C90", Length = "0x4C")]
	[Token(Token = "0x6000269")]
	public virtual void WriteEntityRef(string name) { }

	[Address(RVA = "0x160A010", Offset = "0x160A010", Length = "0x20")]
	[Token(Token = "0x6000276")]
	internal virtual void WriteFullEndElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x160A030", Offset = "0x160A030", Length = "0x54")]
	[Token(Token = "0x6000277")]
	internal virtual void WriteNamespaceDeclaration(string prefix, string ns) { }

	[Address(RVA = "0x1609B48", Offset = "0x1609B48", Length = "0x2C")]
	[Token(Token = "0x6000263")]
	public virtual void WriteProcessingInstruction(string name, string text) { }

	[Address(RVA = "0x1609C18", Offset = "0x1609C18", Length = "0x30")]
	[Token(Token = "0x6000267")]
	public virtual void WriteRaw(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x1609C48", Offset = "0x1609C48", Length = "0x48")]
	[Token(Token = "0x6000268")]
	public virtual void WriteRaw(string data) { }

	[Address(RVA = "0x16099F4", Offset = "0x16099F4", Length = "0x60")]
	[Token(Token = "0x600025F")]
	public virtual void WriteStartAttribute(string prefix, string localName, string ns) { }

	[Address(RVA = "0x1609728", Offset = "0x1609728", Length = "0x80")]
	[Token(Token = "0x600025E")]
	public virtual void WriteStartElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x160A0A4", Offset = "0x160A0A4", Length = "0x4C")]
	[Token(Token = "0x6000279")]
	internal virtual void WriteStartNamespaceDeclaration(string prefix) { }

	[Address(RVA = "0x1609BA0", Offset = "0x1609BA0", Length = "0x48")]
	[Token(Token = "0x6000265")]
	public virtual void WriteString(string text) { }

	[Address(RVA = "0x1609D28", Offset = "0x1609D28", Length = "0x54")]
	[Token(Token = "0x600026B")]
	public virtual void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	[Address(RVA = "0x1609EBC", Offset = "0x1609EBC", Length = "0x4C")]
	[Token(Token = "0x6000270")]
	public virtual void WriteValue(string value) { }

	[Address(RVA = "0x1609B74", Offset = "0x1609B74", Length = "0x2C")]
	[Token(Token = "0x6000264")]
	public virtual void WriteWhitespace(string ws) { }

	[Address(RVA = "0x1609F38", Offset = "0x1609F38", Length = "0x4C")]
	[Token(Token = "0x6000272")]
	internal virtual void WriteXmlDeclaration(XmlStandalone standalone) { }

	[Address(RVA = "0x1609F84", Offset = "0x1609F84", Length = "0x4C")]
	[Token(Token = "0x6000273")]
	internal virtual void WriteXmlDeclaration(string xmldecl) { }

}

