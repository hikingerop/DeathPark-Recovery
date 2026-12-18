namespace System.Xml;

[Obsolete("Use XmlReader created by XmlReader.Create() method using appropriate XmlReaderSettings instead. https://go.microsoft.com/fwlink/?linkid=14202")]
[Token(Token = "0x200006F")]
public class XmlValidatingReader : XmlReader
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400030A")]
	private XmlValidatingReaderImpl impl; //Field offset: 0x10

	[Token(Token = "0x1700013F")]
	public virtual int AttributeCount
	{
		[Address(RVA = "0x161CB20", Offset = "0x161CB20", Length = "0x20")]
		[Token(Token = "0x60005D5")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700013D")]
	public virtual string BaseURI
	{
		[Address(RVA = "0x161CAE0", Offset = "0x161CAE0", Length = "0x20")]
		[Token(Token = "0x60005D3")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700013C")]
	public virtual int Depth
	{
		[Address(RVA = "0x161CAC4", Offset = "0x161CAC4", Length = "0x1C")]
		[Token(Token = "0x60005D2")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000140")]
	public virtual bool EOF
	{
		[Address(RVA = "0x161CC60", Offset = "0x161CC60", Length = "0x20")]
		[Token(Token = "0x60005DF")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700013E")]
	public virtual bool IsEmptyElement
	{
		[Address(RVA = "0x161CB00", Offset = "0x161CB00", Length = "0x20")]
		[Token(Token = "0x60005D4")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000138")]
	public virtual string LocalName
	{
		[Address(RVA = "0x161CA54", Offset = "0x161CA54", Length = "0x1C")]
		[Token(Token = "0x60005CE")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000143")]
	public bool Namespaces
	{
		[Address(RVA = "0x161CD18", Offset = "0x161CD18", Length = "0x24")]
		[Token(Token = "0x60005E4")]
		 get { } //Length: 36
	}

	[Token(Token = "0x17000139")]
	public virtual string NamespaceURI
	{
		[Address(RVA = "0x161CA70", Offset = "0x161CA70", Length = "0x1C")]
		[Token(Token = "0x60005CF")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000142")]
	public virtual XmlNameTable NameTable
	{
		[Address(RVA = "0x161CCA0", Offset = "0x161CCA0", Length = "0x20")]
		[Token(Token = "0x60005E1")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000137")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x161CA38", Offset = "0x161CA38", Length = "0x1C")]
		[Token(Token = "0x60005CD")]
		 get { } //Length: 28
	}

	[Token(Token = "0x1700013A")]
	public virtual string Prefix
	{
		[Address(RVA = "0x161CA8C", Offset = "0x161CA8C", Length = "0x1C")]
		[Token(Token = "0x60005D0")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000141")]
	public virtual ReadState ReadState
	{
		[Address(RVA = "0x161CC80", Offset = "0x161CC80", Length = "0x20")]
		[Token(Token = "0x60005E0")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700013B")]
	public virtual string Value
	{
		[Address(RVA = "0x161CAA8", Offset = "0x161CAA8", Length = "0x1C")]
		[Token(Token = "0x60005D1")]
		 get { } //Length: 28
	}

	[Address(RVA = "0x161CB20", Offset = "0x161CB20", Length = "0x20")]
	[Token(Token = "0x60005D5")]
	public virtual int get_AttributeCount() { }

	[Address(RVA = "0x161CAE0", Offset = "0x161CAE0", Length = "0x20")]
	[Token(Token = "0x60005D3")]
	public virtual string get_BaseURI() { }

	[Address(RVA = "0x161CAC4", Offset = "0x161CAC4", Length = "0x1C")]
	[Token(Token = "0x60005D2")]
	public virtual int get_Depth() { }

	[Address(RVA = "0x161CC60", Offset = "0x161CC60", Length = "0x20")]
	[Token(Token = "0x60005DF")]
	public virtual bool get_EOF() { }

	[Address(RVA = "0x161CB00", Offset = "0x161CB00", Length = "0x20")]
	[Token(Token = "0x60005D4")]
	public virtual bool get_IsEmptyElement() { }

	[Address(RVA = "0x161CA54", Offset = "0x161CA54", Length = "0x1C")]
	[Token(Token = "0x60005CE")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x161CD18", Offset = "0x161CD18", Length = "0x24")]
	[Token(Token = "0x60005E4")]
	public bool get_Namespaces() { }

	[Address(RVA = "0x161CA70", Offset = "0x161CA70", Length = "0x1C")]
	[Token(Token = "0x60005CF")]
	public virtual string get_NamespaceURI() { }

	[Address(RVA = "0x161CCA0", Offset = "0x161CCA0", Length = "0x20")]
	[Token(Token = "0x60005E1")]
	public virtual XmlNameTable get_NameTable() { }

	[Address(RVA = "0x161CA38", Offset = "0x161CA38", Length = "0x1C")]
	[Token(Token = "0x60005CD")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x161CA8C", Offset = "0x161CA8C", Length = "0x1C")]
	[Token(Token = "0x60005D0")]
	public virtual string get_Prefix() { }

	[Address(RVA = "0x161CC80", Offset = "0x161CC80", Length = "0x20")]
	[Token(Token = "0x60005E0")]
	public virtual ReadState get_ReadState() { }

	[Address(RVA = "0x161CAA8", Offset = "0x161CAA8", Length = "0x1C")]
	[Token(Token = "0x60005D1")]
	public virtual string get_Value() { }

	[Address(RVA = "0x161CB60", Offset = "0x161CB60", Length = "0x20")]
	[Token(Token = "0x60005D7")]
	public virtual string GetAttribute(string localName, string namespaceURI) { }

	[Address(RVA = "0x161CB40", Offset = "0x161CB40", Length = "0x20")]
	[Token(Token = "0x60005D6")]
	public virtual string GetAttribute(string name) { }

	[Address(RVA = "0x161CB80", Offset = "0x161CB80", Length = "0x20")]
	[Token(Token = "0x60005D8")]
	public virtual string GetAttribute(int i) { }

	[Address(RVA = "0x161CCC0", Offset = "0x161CCC0", Length = "0x38")]
	[Token(Token = "0x60005E2")]
	public virtual string LookupNamespace(string prefix) { }

	[Address(RVA = "0x161CBA0", Offset = "0x161CBA0", Length = "0x20")]
	[Token(Token = "0x60005D9")]
	public virtual bool MoveToAttribute(string name) { }

	[Address(RVA = "0x161CC00", Offset = "0x161CC00", Length = "0x20")]
	[Token(Token = "0x60005DC")]
	public virtual bool MoveToElement() { }

	[Address(RVA = "0x161CBC0", Offset = "0x161CBC0", Length = "0x20")]
	[Token(Token = "0x60005DA")]
	public virtual bool MoveToFirstAttribute() { }

	[Address(RVA = "0x161CBE0", Offset = "0x161CBE0", Length = "0x20")]
	[Token(Token = "0x60005DB")]
	public virtual bool MoveToNextAttribute() { }

	[Address(RVA = "0x161CC40", Offset = "0x161CC40", Length = "0x20")]
	[Token(Token = "0x60005DE")]
	public virtual bool Read() { }

	[Address(RVA = "0x161CC20", Offset = "0x161CC20", Length = "0x20")]
	[Token(Token = "0x60005DD")]
	public virtual bool ReadAttributeValue() { }

	[Address(RVA = "0x161CCF8", Offset = "0x161CCF8", Length = "0x20")]
	[Token(Token = "0x60005E3")]
	public virtual void ResolveEntity() { }

}

