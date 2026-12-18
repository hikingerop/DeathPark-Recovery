namespace System.Xml;

[Token(Token = "0x2000050")]
internal abstract class XmlRawWriter : XmlWriter
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001B1")]
	protected XmlRawWriterBase64Encoder base64Encoder; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001B2")]
	protected IXmlNamespaceResolver resolver; //Field offset: 0x20

	[Token(Token = "0x1700008B")]
	internal override IXmlNamespaceResolver NamespaceResolver
	{
		[Address(RVA = "0x160EFE4", Offset = "0x160EFE4", Length = "0x8")]
		[Token(Token = "0x6000321")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700008C")]
	internal override bool SupportsNamespaceDeclarationInChunks
	{
		[Address(RVA = "0x160F008", Offset = "0x160F008", Length = "0x8")]
		[Token(Token = "0x6000329")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700008A")]
	public virtual WriteState WriteState
	{
		[Address(RVA = "0x160ED04", Offset = "0x160ED04", Length = "0x58")]
		[Token(Token = "0x6000316")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x1605CBC", Offset = "0x1605CBC", Length = "0x8")]
	[Token(Token = "0x600032E")]
	protected XmlRawWriter() { }

	[Address(RVA = "0x160F098", Offset = "0x160F098", Length = "0x10")]
	[Token(Token = "0x600032D")]
	internal override void Close(WriteState currentState) { }

	[Address(RVA = "0x160F008", Offset = "0x160F008", Length = "0x8")]
	[Token(Token = "0x6000329")]
	internal override bool get_SupportsNamespaceDeclarationInChunks() { }

	[Address(RVA = "0x160ED04", Offset = "0x160ED04", Length = "0x58")]
	[Token(Token = "0x6000316")]
	public virtual WriteState get_WriteState() { }

	[Address(RVA = "0x160ECAC", Offset = "0x160ECAC", Length = "0x58")]
	[Token(Token = "0x6000315")]
	public virtual string LookupPrefix(string ns) { }

	[Address(RVA = "0x160EFF4", Offset = "0x160EFF4", Length = "0x4")]
	[Token(Token = "0x6000325")]
	internal override void OnRootElement(ConformanceLevel conformanceLevel) { }

	[Address(RVA = "0x160EFE4", Offset = "0x160EFE4", Length = "0x8")]
	[Token(Token = "0x6000321")]
	internal override void set_NamespaceResolver(IXmlNamespaceResolver value) { }

	[Token(Token = "0x6000324")]
	internal abstract void StartElementContent() { }

	[Address(RVA = "0x160EF34", Offset = "0x160EF34", Length = "0x58")]
	[Token(Token = "0x600031F")]
	public virtual void WriteAttributes(XmlReader reader, bool defattr) { }

	[Address(RVA = "0x160DF14", Offset = "0x160DF14", Length = "0x94")]
	[Token(Token = "0x6000314")]
	public virtual void WriteBase64(Byte[] buffer, int index, int count) { }

	[Address(RVA = "0x160ED5C", Offset = "0x160ED5C", Length = "0x10")]
	[Token(Token = "0x6000317")]
	public virtual void WriteCData(string text) { }

	[Address(RVA = "0x160ED6C", Offset = "0x160ED6C", Length = "0x94")]
	[Token(Token = "0x6000318")]
	public virtual void WriteCharEntity(char ch) { }

	[Address(RVA = "0x160EEB4", Offset = "0x160EEB4", Length = "0x30")]
	[Token(Token = "0x600031B")]
	public virtual void WriteChars(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x160EBF8", Offset = "0x160EBF8", Length = "0x4")]
	[Token(Token = "0x6000311")]
	public virtual void WriteDocType(string name, string pubid, string sysid, string subset) { }

	[Address(RVA = "0x160F080", Offset = "0x160F080", Length = "0x18")]
	[Token(Token = "0x600032C")]
	internal override void WriteEndBase64() { }

	[Address(RVA = "0x160EBA0", Offset = "0x160EBA0", Length = "0x58")]
	[Token(Token = "0x6000310")]
	public virtual void WriteEndDocument() { }

	[Address(RVA = "0x160EBFC", Offset = "0x160EBFC", Length = "0x58")]
	[Token(Token = "0x6000312")]
	public virtual void WriteEndElement() { }

	[Token(Token = "0x6000326")]
	internal abstract void WriteEndElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x160F048", Offset = "0x160F048", Length = "0x38")]
	[Token(Token = "0x600032B")]
	internal override void WriteEndNamespaceDeclaration() { }

	[Address(RVA = "0x160EC54", Offset = "0x160EC54", Length = "0x58")]
	[Token(Token = "0x6000313")]
	public virtual void WriteFullEndElement() { }

	[Address(RVA = "0x160EFF8", Offset = "0x160EFF8", Length = "0x10")]
	[Token(Token = "0x6000327")]
	internal override void WriteFullEndElement(string prefix, string localName, string ns) { }

	[Token(Token = "0x6000328")]
	internal abstract void WriteNamespaceDeclaration(string prefix, string ns) { }

	[Address(RVA = "0x160EF8C", Offset = "0x160EF8C", Length = "0x58")]
	[Token(Token = "0x6000320")]
	public virtual void WriteNode(XmlReader reader, bool defattr) { }

	[Address(RVA = "0x160EEE4", Offset = "0x160EEE4", Length = "0x30")]
	[Token(Token = "0x600031C")]
	public virtual void WriteRaw(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x160EF14", Offset = "0x160EF14", Length = "0x10")]
	[Token(Token = "0x600031D")]
	public virtual void WriteRaw(string data) { }

	[Address(RVA = "0x160EAF0", Offset = "0x160EAF0", Length = "0x58")]
	[Token(Token = "0x600030E")]
	public virtual void WriteStartDocument() { }

	[Address(RVA = "0x160EB48", Offset = "0x160EB48", Length = "0x58")]
	[Token(Token = "0x600030F")]
	public virtual void WriteStartDocument(bool standalone) { }

	[Address(RVA = "0x160F010", Offset = "0x160F010", Length = "0x38")]
	[Token(Token = "0x600032A")]
	internal override void WriteStartNamespaceDeclaration(string prefix) { }

	[Address(RVA = "0x160EE00", Offset = "0x160EE00", Length = "0xA4")]
	[Token(Token = "0x6000319")]
	public virtual void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	[Address(RVA = "0x160EF24", Offset = "0x160EF24", Length = "0x10")]
	[Token(Token = "0x600031E")]
	public virtual void WriteValue(string value) { }

	[Address(RVA = "0x160EEA4", Offset = "0x160EEA4", Length = "0x10")]
	[Token(Token = "0x600031A")]
	public virtual void WriteWhitespace(string ws) { }

	[Address(RVA = "0x160EFEC", Offset = "0x160EFEC", Length = "0x4")]
	[Token(Token = "0x6000322")]
	internal override void WriteXmlDeclaration(XmlStandalone standalone) { }

	[Address(RVA = "0x160EFF0", Offset = "0x160EFF0", Length = "0x4")]
	[Token(Token = "0x6000323")]
	internal override void WriteXmlDeclaration(string xmldecl) { }

}

