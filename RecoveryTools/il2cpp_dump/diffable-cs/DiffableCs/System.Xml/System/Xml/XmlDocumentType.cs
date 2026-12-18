namespace System.Xml;

[Token(Token = "0x2000097")]
public class XmlDocumentType : XmlLinkedNode
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000459")]
	private string name; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400045A")]
	private string publicId; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400045B")]
	private string systemId; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400045C")]
	private string internalSubset; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400045D")]
	private bool namespaces; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400045E")]
	private XmlNamedNodeMap entities; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400045F")]
	private XmlNamedNodeMap notations; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000460")]
	private SchemaInfo schemaInfo; //Field offset: 0x58

	[Token(Token = "0x17000213")]
	internal SchemaInfo DtdSchemaInfo
	{
		[Address(RVA = "0x16346CC", Offset = "0x16346CC", Length = "0x8")]
		[Token(Token = "0x6000836")]
		internal get { } //Length: 8
		[Address(RVA = "0x16346D4", Offset = "0x16346D4", Length = "0x8")]
		[Token(Token = "0x6000837")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700020D")]
	public XmlNamedNodeMap Entities
	{
		[Address(RVA = "0x16338D4", Offset = "0x16338D4", Length = "0x68")]
		[Token(Token = "0x600082E")]
		 get { } //Length: 104
	}

	[Token(Token = "0x17000211")]
	public string InternalSubset
	{
		[Address(RVA = "0x1634690", Offset = "0x1634690", Length = "0x8")]
		[Token(Token = "0x6000832")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700020C")]
	public virtual bool IsReadOnly
	{
		[Address(RVA = "0x1634610", Offset = "0x1634610", Length = "0x8")]
		[Token(Token = "0x600082D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700020A")]
	public virtual string LocalName
	{
		[Address(RVA = "0x16345C4", Offset = "0x16345C4", Length = "0x8")]
		[Token(Token = "0x600082A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000209")]
	public virtual string Name
	{
		[Address(RVA = "0x16345BC", Offset = "0x16345BC", Length = "0x8")]
		[Token(Token = "0x6000829")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700020B")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x16345CC", Offset = "0x16345CC", Length = "0x8")]
		[Token(Token = "0x600082B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700020E")]
	public XmlNamedNodeMap Notations
	{
		[Address(RVA = "0x1634618", Offset = "0x1634618", Length = "0x68")]
		[Token(Token = "0x600082F")]
		 get { } //Length: 104
	}

	[Token(Token = "0x17000212")]
	internal bool ParseWithNamespaces
	{
		[Address(RVA = "0x1634698", Offset = "0x1634698", Length = "0x8")]
		[Token(Token = "0x6000833")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700020F")]
	public string PublicId
	{
		[Address(RVA = "0x1634680", Offset = "0x1634680", Length = "0x8")]
		[Token(Token = "0x6000830")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000210")]
	public string SystemId
	{
		[Address(RVA = "0x1634688", Offset = "0x1634688", Length = "0x8")]
		[Token(Token = "0x6000831")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1631580", Offset = "0x1631580", Length = "0xC8")]
	[Token(Token = "0x6000828")]
	protected private XmlDocumentType(string name, string publicId, string systemId, string internalSubset, XmlDocument doc) { }

	[Address(RVA = "0x16345D4", Offset = "0x16345D4", Length = "0x3C")]
	[Token(Token = "0x600082C")]
	public virtual XmlNode CloneNode(bool deep) { }

	[Address(RVA = "0x16346CC", Offset = "0x16346CC", Length = "0x8")]
	[Token(Token = "0x6000836")]
	internal SchemaInfo get_DtdSchemaInfo() { }

	[Address(RVA = "0x16338D4", Offset = "0x16338D4", Length = "0x68")]
	[Token(Token = "0x600082E")]
	public XmlNamedNodeMap get_Entities() { }

	[Address(RVA = "0x1634690", Offset = "0x1634690", Length = "0x8")]
	[Token(Token = "0x6000832")]
	public string get_InternalSubset() { }

	[Address(RVA = "0x1634610", Offset = "0x1634610", Length = "0x8")]
	[Token(Token = "0x600082D")]
	public virtual bool get_IsReadOnly() { }

	[Address(RVA = "0x16345C4", Offset = "0x16345C4", Length = "0x8")]
	[Token(Token = "0x600082A")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x16345BC", Offset = "0x16345BC", Length = "0x8")]
	[Token(Token = "0x6000829")]
	public virtual string get_Name() { }

	[Address(RVA = "0x16345CC", Offset = "0x16345CC", Length = "0x8")]
	[Token(Token = "0x600082B")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x1634618", Offset = "0x1634618", Length = "0x68")]
	[Token(Token = "0x600082F")]
	public XmlNamedNodeMap get_Notations() { }

	[Address(RVA = "0x1634698", Offset = "0x1634698", Length = "0x8")]
	[Token(Token = "0x6000833")]
	internal bool get_ParseWithNamespaces() { }

	[Address(RVA = "0x1634680", Offset = "0x1634680", Length = "0x8")]
	[Token(Token = "0x6000830")]
	public string get_PublicId() { }

	[Address(RVA = "0x1634688", Offset = "0x1634688", Length = "0x8")]
	[Token(Token = "0x6000831")]
	public string get_SystemId() { }

	[Address(RVA = "0x16346D4", Offset = "0x16346D4", Length = "0x8")]
	[Token(Token = "0x6000837")]
	internal void set_DtdSchemaInfo(SchemaInfo value) { }

	[Address(RVA = "0x16346C8", Offset = "0x16346C8", Length = "0x4")]
	[Token(Token = "0x6000835")]
	public virtual void WriteContentTo(XmlWriter w) { }

	[Address(RVA = "0x16346A0", Offset = "0x16346A0", Length = "0x28")]
	[Token(Token = "0x6000834")]
	public virtual void WriteTo(XmlWriter w) { }

}

