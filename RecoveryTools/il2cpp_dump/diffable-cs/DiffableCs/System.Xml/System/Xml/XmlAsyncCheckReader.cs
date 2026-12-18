namespace System.Xml;

[DefaultMember("Item")]
[Token(Token = "0x2000043")]
internal class XmlAsyncCheckReader : XmlReader
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400014D")]
	private readonly XmlReader coreReader; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400014E")]
	private Task lastTask; //Field offset: 0x18

	[Token(Token = "0x17000064")]
	public virtual int AttributeCount
	{
		[Address(RVA = "0x1607CC4", Offset = "0x1607CC4", Length = "0x2C")]
		[Token(Token = "0x6000206")]
		 get { } //Length: 44
	}

	[Token(Token = "0x1700005C")]
	public virtual string BaseURI
	{
		[Address(RVA = "0x1607B64", Offset = "0x1607B64", Length = "0x2C")]
		[Token(Token = "0x60001FE")]
		 get { } //Length: 44
	}

	[Token(Token = "0x17000069")]
	public virtual bool CanReadValueChunk
	{
		[Address(RVA = "0x1608070", Offset = "0x1608070", Length = "0x2C")]
		[Token(Token = "0x6000219")]
		 get { } //Length: 44
	}

	[Token(Token = "0x17000068")]
	public virtual bool CanResolveEntity
	{
		[Address(RVA = "0x1608018", Offset = "0x1608018", Length = "0x2C")]
		[Token(Token = "0x6000217")]
		 get { } //Length: 44
	}

	[Token(Token = "0x17000053")]
	internal XmlReader CoreReader
	{
		[Address(RVA = "0x16073B0", Offset = "0x16073B0", Length = "0x8")]
		[Token(Token = "0x60001F2")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700005B")]
	public virtual int Depth
	{
		[Address(RVA = "0x1607B3C", Offset = "0x1607B3C", Length = "0x28")]
		[Token(Token = "0x60001FD")]
		 get { } //Length: 40
	}

	[Token(Token = "0x1700006C")]
	internal virtual IDtdInfo DtdInfo
	{
		[Address(RVA = "0x16082D8", Offset = "0x16082D8", Length = "0x2C")]
		[Token(Token = "0x6000225")]
		internal get { } //Length: 44
	}

	[Token(Token = "0x17000065")]
	public virtual bool EOF
	{
		[Address(RVA = "0x1607F00", Offset = "0x1607F00", Length = "0x2C")]
		[Token(Token = "0x6000211")]
		 get { } //Length: 44
	}

	[Token(Token = "0x1700006A")]
	public virtual bool HasAttributes
	{
		[Address(RVA = "0x160823C", Offset = "0x160823C", Length = "0x2C")]
		[Token(Token = "0x6000222")]
		 get { } //Length: 44
	}

	[Token(Token = "0x1700005E")]
	public virtual bool IsDefault
	{
		[Address(RVA = "0x1607BBC", Offset = "0x1607BBC", Length = "0x2C")]
		[Token(Token = "0x6000200")]
		 get { } //Length: 44
	}

	[Token(Token = "0x1700005D")]
	public virtual bool IsEmptyElement
	{
		[Address(RVA = "0x1607B90", Offset = "0x1607B90", Length = "0x2C")]
		[Token(Token = "0x60001FF")]
		 get { } //Length: 44
	}

	[Token(Token = "0x17000057")]
	public virtual string LocalName
	{
		[Address(RVA = "0x1607A9C", Offset = "0x1607A9C", Length = "0x28")]
		[Token(Token = "0x60001F9")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000056")]
	public virtual string Name
	{
		[Address(RVA = "0x1607A74", Offset = "0x1607A74", Length = "0x28")]
		[Token(Token = "0x60001F8")]
		 get { } //Length: 40
	}

	[Token(Token = "0x1700006B")]
	internal virtual XmlNamespaceManager NamespaceManager
	{
		[Address(RVA = "0x16082AC", Offset = "0x16082AC", Length = "0x2C")]
		[Token(Token = "0x6000224")]
		internal get { } //Length: 44
	}

	[Token(Token = "0x17000058")]
	public virtual string NamespaceURI
	{
		[Address(RVA = "0x1607AC4", Offset = "0x1607AC4", Length = "0x28")]
		[Token(Token = "0x60001FA")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000067")]
	public virtual XmlNameTable NameTable
	{
		[Address(RVA = "0x1607FB0", Offset = "0x1607FB0", Length = "0x2C")]
		[Token(Token = "0x6000215")]
		 get { } //Length: 44
	}

	[Token(Token = "0x17000055")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x1607A4C", Offset = "0x1607A4C", Length = "0x28")]
		[Token(Token = "0x60001F7")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000059")]
	public virtual string Prefix
	{
		[Address(RVA = "0x1607AEC", Offset = "0x1607AEC", Length = "0x28")]
		[Token(Token = "0x60001FB")]
		 get { } //Length: 40
	}

	[Token(Token = "0x1700005F")]
	public virtual char QuoteChar
	{
		[Address(RVA = "0x1607BE8", Offset = "0x1607BE8", Length = "0x2C")]
		[Token(Token = "0x6000201")]
		 get { } //Length: 44
	}

	[Token(Token = "0x17000066")]
	public virtual ReadState ReadState
	{
		[Address(RVA = "0x1607F58", Offset = "0x1607F58", Length = "0x2C")]
		[Token(Token = "0x6000213")]
		 get { } //Length: 44
	}

	[Token(Token = "0x17000062")]
	public virtual IXmlSchemaInfo SchemaInfo
	{
		[Address(RVA = "0x1607C6C", Offset = "0x1607C6C", Length = "0x2C")]
		[Token(Token = "0x6000204")]
		 get { } //Length: 44
	}

	[Token(Token = "0x17000054")]
	public virtual XmlReaderSettings Settings
	{
		[Address(RVA = "0x16078C0", Offset = "0x16078C0", Length = "0xA4")]
		[Token(Token = "0x60001F6")]
		 get { } //Length: 164
	}

	[Token(Token = "0x1700005A")]
	public virtual string Value
	{
		[Address(RVA = "0x1607B14", Offset = "0x1607B14", Length = "0x28")]
		[Token(Token = "0x60001FC")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000063")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x1607C98", Offset = "0x1607C98", Length = "0x2C")]
		[Token(Token = "0x6000205")]
		 get { } //Length: 44
	}

	[Token(Token = "0x17000061")]
	public virtual string XmlLang
	{
		[Address(RVA = "0x1607C40", Offset = "0x1607C40", Length = "0x2C")]
		[Token(Token = "0x6000203")]
		 get { } //Length: 44
	}

	[Token(Token = "0x17000060")]
	public virtual XmlSpace XmlSpace
	{
		[Address(RVA = "0x1607C14", Offset = "0x1607C14", Length = "0x2C")]
		[Token(Token = "0x6000202")]
		 get { } //Length: 44
	}

	[Address(RVA = "0x160779C", Offset = "0x160779C", Length = "0xA0")]
	[Token(Token = "0x60001F4")]
	public XmlAsyncCheckReader(XmlReader reader) { }

	[Address(RVA = "0x1607844", Offset = "0x1607844", Length = "0x7C")]
	[Token(Token = "0x60001F5")]
	private void CheckAsync() { }

	[Address(RVA = "0x1607F2C", Offset = "0x1607F2C", Length = "0x2C")]
	[Token(Token = "0x6000212")]
	public virtual void Close() { }

	[Address(RVA = "0x16073B8", Offset = "0x16073B8", Length = "0x184")]
	[Token(Token = "0x60001F3")]
	public static XmlAsyncCheckReader CreateAsyncCheckWrapper(XmlReader reader) { }

	[Address(RVA = "0x1608268", Offset = "0x1608268", Length = "0x30")]
	[Token(Token = "0x6000223")]
	protected virtual void Dispose(bool disposing) { }

	[Address(RVA = "0x1607CC4", Offset = "0x1607CC4", Length = "0x2C")]
	[Token(Token = "0x6000206")]
	public virtual int get_AttributeCount() { }

	[Address(RVA = "0x1607B64", Offset = "0x1607B64", Length = "0x2C")]
	[Token(Token = "0x60001FE")]
	public virtual string get_BaseURI() { }

	[Address(RVA = "0x1608070", Offset = "0x1608070", Length = "0x2C")]
	[Token(Token = "0x6000219")]
	public virtual bool get_CanReadValueChunk() { }

	[Address(RVA = "0x1608018", Offset = "0x1608018", Length = "0x2C")]
	[Token(Token = "0x6000217")]
	public virtual bool get_CanResolveEntity() { }

	[Address(RVA = "0x16073B0", Offset = "0x16073B0", Length = "0x8")]
	[Token(Token = "0x60001F2")]
	internal XmlReader get_CoreReader() { }

	[Address(RVA = "0x1607B3C", Offset = "0x1607B3C", Length = "0x28")]
	[Token(Token = "0x60001FD")]
	public virtual int get_Depth() { }

	[Address(RVA = "0x16082D8", Offset = "0x16082D8", Length = "0x2C")]
	[Token(Token = "0x6000225")]
	internal virtual IDtdInfo get_DtdInfo() { }

	[Address(RVA = "0x1607F00", Offset = "0x1607F00", Length = "0x2C")]
	[Token(Token = "0x6000211")]
	public virtual bool get_EOF() { }

	[Address(RVA = "0x160823C", Offset = "0x160823C", Length = "0x2C")]
	[Token(Token = "0x6000222")]
	public virtual bool get_HasAttributes() { }

	[Address(RVA = "0x1607BBC", Offset = "0x1607BBC", Length = "0x2C")]
	[Token(Token = "0x6000200")]
	public virtual bool get_IsDefault() { }

	[Address(RVA = "0x1607B90", Offset = "0x1607B90", Length = "0x2C")]
	[Token(Token = "0x60001FF")]
	public virtual bool get_IsEmptyElement() { }

	[Address(RVA = "0x1607A9C", Offset = "0x1607A9C", Length = "0x28")]
	[Token(Token = "0x60001F9")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x1607A74", Offset = "0x1607A74", Length = "0x28")]
	[Token(Token = "0x60001F8")]
	public virtual string get_Name() { }

	[Address(RVA = "0x16082AC", Offset = "0x16082AC", Length = "0x2C")]
	[Token(Token = "0x6000224")]
	internal virtual XmlNamespaceManager get_NamespaceManager() { }

	[Address(RVA = "0x1607AC4", Offset = "0x1607AC4", Length = "0x28")]
	[Token(Token = "0x60001FA")]
	public virtual string get_NamespaceURI() { }

	[Address(RVA = "0x1607FB0", Offset = "0x1607FB0", Length = "0x2C")]
	[Token(Token = "0x6000215")]
	public virtual XmlNameTable get_NameTable() { }

	[Address(RVA = "0x1607A4C", Offset = "0x1607A4C", Length = "0x28")]
	[Token(Token = "0x60001F7")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x1607AEC", Offset = "0x1607AEC", Length = "0x28")]
	[Token(Token = "0x60001FB")]
	public virtual string get_Prefix() { }

	[Address(RVA = "0x1607BE8", Offset = "0x1607BE8", Length = "0x2C")]
	[Token(Token = "0x6000201")]
	public virtual char get_QuoteChar() { }

	[Address(RVA = "0x1607F58", Offset = "0x1607F58", Length = "0x2C")]
	[Token(Token = "0x6000213")]
	public virtual ReadState get_ReadState() { }

	[Address(RVA = "0x1607C6C", Offset = "0x1607C6C", Length = "0x2C")]
	[Token(Token = "0x6000204")]
	public virtual IXmlSchemaInfo get_SchemaInfo() { }

	[Address(RVA = "0x16078C0", Offset = "0x16078C0", Length = "0xA4")]
	[Token(Token = "0x60001F6")]
	public virtual XmlReaderSettings get_Settings() { }

	[Address(RVA = "0x1607B14", Offset = "0x1607B14", Length = "0x28")]
	[Token(Token = "0x60001FC")]
	public virtual string get_Value() { }

	[Address(RVA = "0x1607C98", Offset = "0x1607C98", Length = "0x2C")]
	[Token(Token = "0x6000205")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x1607C40", Offset = "0x1607C40", Length = "0x2C")]
	[Token(Token = "0x6000203")]
	public virtual string get_XmlLang() { }

	[Address(RVA = "0x1607C14", Offset = "0x1607C14", Length = "0x2C")]
	[Token(Token = "0x6000202")]
	public virtual XmlSpace get_XmlSpace() { }

	[Address(RVA = "0x1607D2C", Offset = "0x1607D2C", Length = "0x44")]
	[Token(Token = "0x6000208")]
	public virtual string GetAttribute(string name, string namespaceURI) { }

	[Address(RVA = "0x1607D70", Offset = "0x1607D70", Length = "0x3C")]
	[Token(Token = "0x6000209")]
	public virtual string GetAttribute(int i) { }

	[Address(RVA = "0x1607CF0", Offset = "0x1607CF0", Length = "0x3C")]
	[Token(Token = "0x6000207")]
	public virtual string GetAttribute(string name) { }

	[Address(RVA = "0x16081CC", Offset = "0x16081CC", Length = "0x44")]
	[Token(Token = "0x6000220")]
	public virtual bool IsStartElement(string localname, string ns) { }

	[Address(RVA = "0x1607FDC", Offset = "0x1607FDC", Length = "0x3C")]
	[Token(Token = "0x6000216")]
	public virtual string LookupNamespace(string prefix) { }

	[Address(RVA = "0x1607DE8", Offset = "0x1607DE8", Length = "0x3C")]
	[Token(Token = "0x600020B")]
	public virtual void MoveToAttribute(int i) { }

	[Address(RVA = "0x1607DAC", Offset = "0x1607DAC", Length = "0x3C")]
	[Token(Token = "0x600020A")]
	public virtual bool MoveToAttribute(string name) { }

	[Address(RVA = "0x160811C", Offset = "0x160811C", Length = "0x2C")]
	[Token(Token = "0x600021C")]
	public virtual XmlNodeType MoveToContent() { }

	[Address(RVA = "0x1607E7C", Offset = "0x1607E7C", Length = "0x2C")]
	[Token(Token = "0x600020E")]
	public virtual bool MoveToElement() { }

	[Address(RVA = "0x1607E24", Offset = "0x1607E24", Length = "0x2C")]
	[Token(Token = "0x600020C")]
	public virtual bool MoveToFirstAttribute() { }

	[Address(RVA = "0x1607E50", Offset = "0x1607E50", Length = "0x2C")]
	[Token(Token = "0x600020D")]
	public virtual bool MoveToNextAttribute() { }

	[Address(RVA = "0x1607ED4", Offset = "0x1607ED4", Length = "0x2C")]
	[Token(Token = "0x6000210")]
	public virtual bool Read() { }

	[Address(RVA = "0x1607EA8", Offset = "0x1607EA8", Length = "0x2C")]
	[Token(Token = "0x600020F")]
	public virtual bool ReadAttributeValue() { }

	[Address(RVA = "0x1608174", Offset = "0x1608174", Length = "0x2C")]
	[Token(Token = "0x600021E")]
	public virtual string ReadElementString() { }

	[Address(RVA = "0x16081A0", Offset = "0x16081A0", Length = "0x2C")]
	[Token(Token = "0x600021F")]
	public virtual void ReadEndElement() { }

	[Address(RVA = "0x1608210", Offset = "0x1608210", Length = "0x2C")]
	[Token(Token = "0x6000221")]
	public virtual string ReadInnerXml() { }

	[Address(RVA = "0x1608148", Offset = "0x1608148", Length = "0x2C")]
	[Token(Token = "0x600021D")]
	public virtual void ReadStartElement() { }

	[Address(RVA = "0x16080F0", Offset = "0x16080F0", Length = "0x2C")]
	[Token(Token = "0x600021B")]
	public virtual string ReadString() { }

	[Address(RVA = "0x160809C", Offset = "0x160809C", Length = "0x54")]
	[Token(Token = "0x600021A")]
	public virtual int ReadValueChunk(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x1608044", Offset = "0x1608044", Length = "0x2C")]
	[Token(Token = "0x6000218")]
	public virtual void ResolveEntity() { }

	[Address(RVA = "0x1607F84", Offset = "0x1607F84", Length = "0x2C")]
	[Token(Token = "0x6000214")]
	public virtual void Skip() { }

}

