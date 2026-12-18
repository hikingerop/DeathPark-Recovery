namespace System.Xml;

[Token(Token = "0x2000035")]
internal class QueryOutputWriter : XmlRawWriter
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400010C")]
	private XmlRawWriter wrapped; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400010D")]
	private bool inCDataSection; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400010E")]
	private Dictionary<XmlQualifiedName, Int32> lookupCDataElems; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400010F")]
	private BitStack bitsCData; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000110")]
	private XmlQualifiedName qnameCData; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000111")]
	private bool outputDocType; //Field offset: 0x50
	[FieldOffset(Offset = "0x51")]
	[Token(Token = "0x4000112")]
	private bool checkWellFormedDoc; //Field offset: 0x51
	[FieldOffset(Offset = "0x52")]
	[Token(Token = "0x4000113")]
	private bool hasDocElem; //Field offset: 0x52
	[FieldOffset(Offset = "0x53")]
	[Token(Token = "0x4000114")]
	private bool inAttr; //Field offset: 0x53
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000115")]
	private string systemId; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000116")]
	private string publicId; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000117")]
	private int depth; //Field offset: 0x68

	[Token(Token = "0x17000045")]
	internal virtual IXmlNamespaceResolver NamespaceResolver
	{
		[Address(RVA = "0x1605CC4", Offset = "0x1605CC4", Length = "0x28")]
		[Token(Token = "0x6000180")]
		internal set { } //Length: 40
	}

	[Token(Token = "0x17000046")]
	internal virtual bool SupportsNamespaceDeclarationInChunks
	{
		[Address(RVA = "0x1606074", Offset = "0x1606074", Length = "0x20")]
		[Token(Token = "0x600018B")]
		internal get { } //Length: 32
	}

	[Address(RVA = "0x16059A4", Offset = "0x16059A4", Length = "0x318")]
	[Token(Token = "0x600017F")]
	public QueryOutputWriter(XmlRawWriter writer, XmlWriterSettings settings) { }

	[Address(RVA = "0x16064A0", Offset = "0x16064A0", Length = "0xA4")]
	[Token(Token = "0x6000199")]
	public virtual void Close() { }

	[Address(RVA = "0x1605F1C", Offset = "0x1605F1C", Length = "0x8")]
	[Token(Token = "0x600019C")]
	private void EndCDataSection() { }

	[Address(RVA = "0x1606544", Offset = "0x1606544", Length = "0x20")]
	[Token(Token = "0x600019A")]
	public virtual void Flush() { }

	[Address(RVA = "0x1606074", Offset = "0x1606074", Length = "0x20")]
	[Token(Token = "0x600018B")]
	internal virtual bool get_SupportsNamespaceDeclarationInChunks() { }

	[Address(RVA = "0x1605CC4", Offset = "0x1605CC4", Length = "0x28")]
	[Token(Token = "0x6000180")]
	internal virtual void set_NamespaceResolver(IXmlNamespaceResolver value) { }

	[Address(RVA = "0x16061B0", Offset = "0x16061B0", Length = "0x40")]
	[Token(Token = "0x600019B")]
	private bool StartCDataSection() { }

	[Address(RVA = "0x1605FE4", Offset = "0x1605FE4", Length = "0x20")]
	[Token(Token = "0x6000187")]
	internal virtual void StartElementContent() { }

	[Address(RVA = "0x16060D4", Offset = "0x16060D4", Length = "0x20")]
	[Token(Token = "0x600018E")]
	public virtual void WriteCData(string text) { }

	[Address(RVA = "0x1606334", Offset = "0x1606334", Length = "0x28")]
	[Token(Token = "0x6000195")]
	public virtual void WriteCharEntity(char ch) { }

	[Address(RVA = "0x160625C", Offset = "0x160625C", Length = "0xB0")]
	[Token(Token = "0x6000193")]
	public virtual void WriteChars(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x16060F4", Offset = "0x16060F4", Length = "0x28")]
	[Token(Token = "0x600018F")]
	public virtual void WriteComment(string text) { }

	[Address(RVA = "0x1605D2C", Offset = "0x1605D2C", Length = "0x30")]
	[Token(Token = "0x6000183")]
	public virtual void WriteDocType(string name, string pubid, string sysid, string subset) { }

	[Address(RVA = "0x160602C", Offset = "0x160602C", Length = "0x28")]
	[Token(Token = "0x6000189")]
	public virtual void WriteEndAttribute() { }

	[Address(RVA = "0x1605F24", Offset = "0x1605F24", Length = "0x60")]
	[Token(Token = "0x6000185")]
	internal virtual void WriteEndElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x16060B4", Offset = "0x16060B4", Length = "0x20")]
	[Token(Token = "0x600018D")]
	internal virtual void WriteEndNamespaceDeclaration() { }

	[Address(RVA = "0x160630C", Offset = "0x160630C", Length = "0x28")]
	[Token(Token = "0x6000194")]
	public virtual void WriteEntityRef(string name) { }

	[Address(RVA = "0x1605F84", Offset = "0x1605F84", Length = "0x60")]
	[Token(Token = "0x6000186")]
	internal virtual void WriteFullEndElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x1606054", Offset = "0x1606054", Length = "0x20")]
	[Token(Token = "0x600018A")]
	internal virtual void WriteNamespaceDeclaration(string prefix, string ns) { }

	[Address(RVA = "0x160611C", Offset = "0x160611C", Length = "0x28")]
	[Token(Token = "0x6000190")]
	public virtual void WriteProcessingInstruction(string name, string text) { }

	[Address(RVA = "0x1606384", Offset = "0x1606384", Length = "0xB0")]
	[Token(Token = "0x6000197")]
	public virtual void WriteRaw(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x1606434", Offset = "0x1606434", Length = "0x6C")]
	[Token(Token = "0x6000198")]
	public virtual void WriteRaw(string data) { }

	[Address(RVA = "0x1606004", Offset = "0x1606004", Length = "0x28")]
	[Token(Token = "0x6000188")]
	public virtual void WriteStartAttribute(string prefix, string localName, string ns) { }

	[Address(RVA = "0x1605D5C", Offset = "0x1605D5C", Length = "0x1C0")]
	[Token(Token = "0x6000184")]
	public virtual void WriteStartElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x1606094", Offset = "0x1606094", Length = "0x20")]
	[Token(Token = "0x600018C")]
	internal virtual void WriteStartNamespaceDeclaration(string prefix) { }

	[Address(RVA = "0x16061F0", Offset = "0x16061F0", Length = "0x6C")]
	[Token(Token = "0x6000192")]
	public virtual void WriteString(string text) { }

	[Address(RVA = "0x160635C", Offset = "0x160635C", Length = "0x28")]
	[Token(Token = "0x6000196")]
	public virtual void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	[Address(RVA = "0x1606144", Offset = "0x1606144", Length = "0x6C")]
	[Token(Token = "0x6000191")]
	public virtual void WriteWhitespace(string ws) { }

	[Address(RVA = "0x1605CEC", Offset = "0x1605CEC", Length = "0x20")]
	[Token(Token = "0x6000181")]
	internal virtual void WriteXmlDeclaration(XmlStandalone standalone) { }

	[Address(RVA = "0x1605D0C", Offset = "0x1605D0C", Length = "0x20")]
	[Token(Token = "0x6000182")]
	internal virtual void WriteXmlDeclaration(string xmldecl) { }

}

