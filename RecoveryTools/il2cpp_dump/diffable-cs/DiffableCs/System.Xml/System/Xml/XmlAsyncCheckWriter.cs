namespace System.Xml;

[Token(Token = "0x2000048")]
internal class XmlAsyncCheckWriter : XmlWriter
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000153")]
	private readonly XmlWriter coreWriter; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000154")]
	private Task lastTask; //Field offset: 0x20

	[Token(Token = "0x17000076")]
	public virtual WriteState WriteState
	{
		[Address(RVA = "0x16093D4", Offset = "0x16093D4", Length = "0x2C")]
		[Token(Token = "0x6000252")]
		 get { } //Length: 44
	}

	[Address(RVA = "0x1608D64", Offset = "0x1608D64", Length = "0x7C")]
	[Token(Token = "0x600023A")]
	public XmlAsyncCheckWriter(XmlWriter writer) { }

	[Address(RVA = "0x1608DE0", Offset = "0x1608DE0", Length = "0x7C")]
	[Token(Token = "0x600023B")]
	private void CheckAsync() { }

	[Address(RVA = "0x1609400", Offset = "0x1609400", Length = "0x2C")]
	[Token(Token = "0x6000253")]
	public virtual void Close() { }

	[Address(RVA = "0x1609558", Offset = "0x1609558", Length = "0x24")]
	[Token(Token = "0x6000259")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x160942C", Offset = "0x160942C", Length = "0x2C")]
	[Token(Token = "0x6000254")]
	public virtual void Flush() { }

	[Address(RVA = "0x16093D4", Offset = "0x16093D4", Length = "0x2C")]
	[Token(Token = "0x6000252")]
	public virtual WriteState get_WriteState() { }

	[Address(RVA = "0x1609458", Offset = "0x1609458", Length = "0x3C")]
	[Token(Token = "0x6000255")]
	public virtual string LookupPrefix(string ns) { }

	[Address(RVA = "0x16094D0", Offset = "0x16094D0", Length = "0x44")]
	[Token(Token = "0x6000257")]
	public virtual void WriteAttributes(XmlReader reader, bool defattr) { }

	[Address(RVA = "0x160932C", Offset = "0x160932C", Length = "0x54")]
	[Token(Token = "0x6000250")]
	public virtual void WriteBase64(Byte[] buffer, int index, int count) { }

	[Address(RVA = "0x1609380", Offset = "0x1609380", Length = "0x54")]
	[Token(Token = "0x6000251")]
	public virtual void WriteBinHex(Byte[] buffer, int index, int count) { }

	[Address(RVA = "0x1609058", Offset = "0x1609058", Length = "0x3C")]
	[Token(Token = "0x6000245")]
	public virtual void WriteCData(string text) { }

	[Address(RVA = "0x1609150", Offset = "0x1609150", Length = "0x3C")]
	[Token(Token = "0x6000249")]
	public virtual void WriteCharEntity(char ch) { }

	[Address(RVA = "0x1609248", Offset = "0x1609248", Length = "0x54")]
	[Token(Token = "0x600024D")]
	public virtual void WriteChars(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x1609094", Offset = "0x1609094", Length = "0x3C")]
	[Token(Token = "0x6000246")]
	public virtual void WriteComment(string text) { }

	[Address(RVA = "0x1608EE4", Offset = "0x1608EE4", Length = "0x58")]
	[Token(Token = "0x600023F")]
	public virtual void WriteDocType(string name, string pubid, string sysid, string subset) { }

	[Address(RVA = "0x160902C", Offset = "0x160902C", Length = "0x2C")]
	[Token(Token = "0x6000244")]
	public virtual void WriteEndAttribute() { }

	[Address(RVA = "0x1608EBC", Offset = "0x1608EBC", Length = "0x28")]
	[Token(Token = "0x600023E")]
	public virtual void WriteEndDocument() { }

	[Address(RVA = "0x1608F8C", Offset = "0x1608F8C", Length = "0x28")]
	[Token(Token = "0x6000241")]
	public virtual void WriteEndElement() { }

	[Address(RVA = "0x1609114", Offset = "0x1609114", Length = "0x3C")]
	[Token(Token = "0x6000248")]
	public virtual void WriteEntityRef(string name) { }

	[Address(RVA = "0x1608FB4", Offset = "0x1608FB4", Length = "0x28")]
	[Token(Token = "0x6000242")]
	public virtual void WriteFullEndElement() { }

	[Address(RVA = "0x1609514", Offset = "0x1609514", Length = "0x44")]
	[Token(Token = "0x6000258")]
	public virtual void WriteNode(XmlReader reader, bool defattr) { }

	[Address(RVA = "0x16090D0", Offset = "0x16090D0", Length = "0x44")]
	[Token(Token = "0x6000247")]
	public virtual void WriteProcessingInstruction(string name, string text) { }

	[Address(RVA = "0x160929C", Offset = "0x160929C", Length = "0x54")]
	[Token(Token = "0x600024E")]
	public virtual void WriteRaw(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x16092F0", Offset = "0x16092F0", Length = "0x3C")]
	[Token(Token = "0x600024F")]
	public virtual void WriteRaw(string data) { }

	[Address(RVA = "0x1608FDC", Offset = "0x1608FDC", Length = "0x50")]
	[Token(Token = "0x6000243")]
	public virtual void WriteStartAttribute(string prefix, string localName, string ns) { }

	[Address(RVA = "0x1608E84", Offset = "0x1608E84", Length = "0x38")]
	[Token(Token = "0x600023D")]
	public virtual void WriteStartDocument(bool standalone) { }

	[Address(RVA = "0x1608E5C", Offset = "0x1608E5C", Length = "0x28")]
	[Token(Token = "0x600023C")]
	public virtual void WriteStartDocument() { }

	[Address(RVA = "0x1608F3C", Offset = "0x1608F3C", Length = "0x50")]
	[Token(Token = "0x6000240")]
	public virtual void WriteStartElement(string prefix, string localName, string ns) { }

	[Address(RVA = "0x16091C8", Offset = "0x16091C8", Length = "0x3C")]
	[Token(Token = "0x600024B")]
	public virtual void WriteString(string text) { }

	[Address(RVA = "0x1609204", Offset = "0x1609204", Length = "0x44")]
	[Token(Token = "0x600024C")]
	public virtual void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	[Address(RVA = "0x1609494", Offset = "0x1609494", Length = "0x3C")]
	[Token(Token = "0x6000256")]
	public virtual void WriteValue(string value) { }

	[Address(RVA = "0x160918C", Offset = "0x160918C", Length = "0x3C")]
	[Token(Token = "0x600024A")]
	public virtual void WriteWhitespace(string ws) { }

}

