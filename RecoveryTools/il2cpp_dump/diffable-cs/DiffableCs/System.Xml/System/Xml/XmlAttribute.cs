namespace System.Xml;

[Token(Token = "0x200008D")]
public class XmlAttribute : XmlNode
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000422")]
	private XmlName name; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000423")]
	private XmlLinkedNode lastChild; //Field offset: 0x20

	[Token(Token = "0x170001C6")]
	public virtual string BaseURI
	{
		[Address(RVA = "0x162D390", Offset = "0x162D390", Length = "0x68")]
		[Token(Token = "0x600076C")]
		 get { } //Length: 104
	}

	[Token(Token = "0x170001C0")]
	public virtual string InnerText
	{
		[Address(RVA = "0x162C948", Offset = "0x162C948", Length = "0x64")]
		[Token(Token = "0x600075A")]
		 set { } //Length: 100
	}

	[Token(Token = "0x170001C5")]
	public virtual string InnerXml
	{
		[Address(RVA = "0x162D1D8", Offset = "0x162D1D8", Length = "0x8C")]
		[Token(Token = "0x6000769")]
		 set { } //Length: 140
	}

	[Token(Token = "0x170001C1")]
	internal virtual bool IsContainer
	{
		[Address(RVA = "0x162CC84", Offset = "0x162CC84", Length = "0x8")]
		[Token(Token = "0x600075D")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170001C2")]
	internal virtual XmlLinkedNode LastNode
	{
		[Address(RVA = "0x162CEAC", Offset = "0x162CEAC", Length = "0x8")]
		[Token(Token = "0x600075F")]
		internal get { } //Length: 8
		[Address(RVA = "0x162CEB4", Offset = "0x162CEB4", Length = "0x8")]
		[Token(Token = "0x6000760")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170001B9")]
	public virtual string LocalName
	{
		[Address(RVA = "0x162C824", Offset = "0x162C824", Length = "0x18")]
		[Token(Token = "0x6000751")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170001B5")]
	internal int LocalNameHash
	{
		[Address(RVA = "0x162C5C4", Offset = "0x162C5C4", Length = "0x18")]
		[Token(Token = "0x600074A")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x170001B8")]
	public virtual string Name
	{
		[Address(RVA = "0x162C80C", Offset = "0x162C80C", Length = "0x18")]
		[Token(Token = "0x6000750")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170001BA")]
	public virtual string NamespaceURI
	{
		[Address(RVA = "0x162C83C", Offset = "0x162C83C", Length = "0x18")]
		[Token(Token = "0x6000752")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170001BC")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x162C900", Offset = "0x162C900", Length = "0x8")]
		[Token(Token = "0x6000755")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001BD")]
	public virtual XmlDocument OwnerDocument
	{
		[Address(RVA = "0x162C908", Offset = "0x162C908", Length = "0x18")]
		[Token(Token = "0x6000756")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170001C4")]
	public override XmlElement OwnerElement
	{
		[Address(RVA = "0x162D15C", Offset = "0x162D15C", Length = "0x7C")]
		[Token(Token = "0x6000768")]
		 get { } //Length: 124
	}

	[Token(Token = "0x170001B7")]
	public virtual XmlNode ParentNode
	{
		[Address(RVA = "0x162C804", Offset = "0x162C804", Length = "0x8")]
		[Token(Token = "0x600074F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001BB")]
	public virtual string Prefix
	{
		[Address(RVA = "0x162C854", Offset = "0x162C854", Length = "0x18")]
		[Token(Token = "0x6000753")]
		 get { } //Length: 24
		[Address(RVA = "0x162C86C", Offset = "0x162C86C", Length = "0x94")]
		[Token(Token = "0x6000754")]
		 set { } //Length: 148
	}

	[Token(Token = "0x170001BF")]
	public virtual IXmlSchemaInfo SchemaInfo
	{
		[Address(RVA = "0x162C940", Offset = "0x162C940", Length = "0x8")]
		[Token(Token = "0x6000759")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001C3")]
	public override bool Specified
	{
		[Address(RVA = "0x162CECC", Offset = "0x162CECC", Length = "0x8")]
		[Token(Token = "0x6000762")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001BE")]
	public virtual string Value
	{
		[Address(RVA = "0x162C920", Offset = "0x162C920", Length = "0x10")]
		[Token(Token = "0x6000757")]
		 get { } //Length: 16
		[Address(RVA = "0x162C930", Offset = "0x162C930", Length = "0x10")]
		[Token(Token = "0x6000758")]
		 set { } //Length: 16
	}

	[Token(Token = "0x170001C8")]
	internal virtual string XmlLang
	{
		[Address(RVA = "0x162D454", Offset = "0x162D454", Length = "0x68")]
		[Token(Token = "0x600076F")]
		internal get { } //Length: 104
	}

	[Token(Token = "0x170001B6")]
	internal XmlName XmlName
	{
		[Address(RVA = "0x162C72C", Offset = "0x162C72C", Length = "0x8")]
		[Token(Token = "0x600074C")]
		internal get { } //Length: 8
		[Address(RVA = "0x162C734", Offset = "0x162C734", Length = "0x8")]
		[Token(Token = "0x600074D")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170001C7")]
	internal virtual XmlSpace XmlSpace
	{
		[Address(RVA = "0x162D400", Offset = "0x162D400", Length = "0x54")]
		[Token(Token = "0x600076E")]
		internal get { } //Length: 84
	}

	[Address(RVA = "0x162C3E8", Offset = "0x162C3E8", Length = "0x108")]
	[Token(Token = "0x6000749")]
	internal XmlAttribute(XmlName name, XmlDocument doc) { }

	[Address(RVA = "0x162C5DC", Offset = "0x162C5DC", Length = "0x3C")]
	[Token(Token = "0x600074B")]
	protected private XmlAttribute(string prefix, string localName, string namespaceURI, XmlDocument doc) { }

	[Address(RVA = "0x162D0E4", Offset = "0x162D0E4", Length = "0x78")]
	[Token(Token = "0x6000767")]
	public virtual XmlNode AppendChild(XmlNode newChild) { }

	[Address(RVA = "0x162CC8C", Offset = "0x162CC8C", Length = "0x168")]
	[Token(Token = "0x600075E")]
	internal virtual XmlNode AppendChildForLoad(XmlNode newChild, XmlDocument doc) { }

	[Address(RVA = "0x162C73C", Offset = "0x162C73C", Length = "0xC8")]
	[Token(Token = "0x600074E")]
	public virtual XmlNode CloneNode(bool deep) { }

	[Address(RVA = "0x162D390", Offset = "0x162D390", Length = "0x68")]
	[Token(Token = "0x600076C")]
	public virtual string get_BaseURI() { }

	[Address(RVA = "0x162CC84", Offset = "0x162CC84", Length = "0x8")]
	[Token(Token = "0x600075D")]
	internal virtual bool get_IsContainer() { }

	[Address(RVA = "0x162CEAC", Offset = "0x162CEAC", Length = "0x8")]
	[Token(Token = "0x600075F")]
	internal virtual XmlLinkedNode get_LastNode() { }

	[Address(RVA = "0x162C824", Offset = "0x162C824", Length = "0x18")]
	[Token(Token = "0x6000751")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x162C5C4", Offset = "0x162C5C4", Length = "0x18")]
	[Token(Token = "0x600074A")]
	internal int get_LocalNameHash() { }

	[Address(RVA = "0x162C80C", Offset = "0x162C80C", Length = "0x18")]
	[Token(Token = "0x6000750")]
	public virtual string get_Name() { }

	[Address(RVA = "0x162C83C", Offset = "0x162C83C", Length = "0x18")]
	[Token(Token = "0x6000752")]
	public virtual string get_NamespaceURI() { }

	[Address(RVA = "0x162C900", Offset = "0x162C900", Length = "0x8")]
	[Token(Token = "0x6000755")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x162C908", Offset = "0x162C908", Length = "0x18")]
	[Token(Token = "0x6000756")]
	public virtual XmlDocument get_OwnerDocument() { }

	[Address(RVA = "0x162D15C", Offset = "0x162D15C", Length = "0x7C")]
	[Token(Token = "0x6000768")]
	public override XmlElement get_OwnerElement() { }

	[Address(RVA = "0x162C804", Offset = "0x162C804", Length = "0x8")]
	[Token(Token = "0x600074F")]
	public virtual XmlNode get_ParentNode() { }

	[Address(RVA = "0x162C854", Offset = "0x162C854", Length = "0x18")]
	[Token(Token = "0x6000753")]
	public virtual string get_Prefix() { }

	[Address(RVA = "0x162C940", Offset = "0x162C940", Length = "0x8")]
	[Token(Token = "0x6000759")]
	public virtual IXmlSchemaInfo get_SchemaInfo() { }

	[Address(RVA = "0x162CECC", Offset = "0x162CECC", Length = "0x8")]
	[Token(Token = "0x6000762")]
	public override bool get_Specified() { }

	[Address(RVA = "0x162C920", Offset = "0x162C920", Length = "0x10")]
	[Token(Token = "0x6000757")]
	public virtual string get_Value() { }

	[Address(RVA = "0x162D454", Offset = "0x162D454", Length = "0x68")]
	[Token(Token = "0x600076F")]
	internal virtual string get_XmlLang() { }

	[Address(RVA = "0x162C72C", Offset = "0x162C72C", Length = "0x8")]
	[Token(Token = "0x600074C")]
	internal XmlName get_XmlName() { }

	[Address(RVA = "0x162D400", Offset = "0x162D400", Length = "0x54")]
	[Token(Token = "0x600076E")]
	internal virtual XmlSpace get_XmlSpace() { }

	[Address(RVA = "0x162CF64", Offset = "0x162CF64", Length = "0x90")]
	[Token(Token = "0x6000764")]
	public virtual XmlNode InsertAfter(XmlNode newChild, XmlNode refChild) { }

	[Address(RVA = "0x162CED4", Offset = "0x162CED4", Length = "0x90")]
	[Token(Token = "0x6000763")]
	public virtual XmlNode InsertBefore(XmlNode newChild, XmlNode refChild) { }

	[Address(RVA = "0x162CEBC", Offset = "0x162CEBC", Length = "0x10")]
	[Token(Token = "0x6000761")]
	internal virtual bool IsValidChildType(XmlNodeType type) { }

	[Address(RVA = "0x162C9AC", Offset = "0x162C9AC", Length = "0xB0")]
	[Token(Token = "0x600075B")]
	internal bool PrepareOwnerElementInElementIdAttrMap() { }

	[Address(RVA = "0x162D06C", Offset = "0x162D06C", Length = "0x78")]
	[Token(Token = "0x6000766")]
	public virtual XmlNode PrependChild(XmlNode newChild) { }

	[Address(RVA = "0x162CFF4", Offset = "0x162CFF4", Length = "0x78")]
	[Token(Token = "0x6000765")]
	public virtual XmlNode RemoveChild(XmlNode oldChild) { }

	[Address(RVA = "0x162CA5C", Offset = "0x162CA5C", Length = "0x7C")]
	[Token(Token = "0x600075C")]
	internal void ResetOwnerElementInElementIdAttrMap(string oldInnerText) { }

	[Address(RVA = "0x162C948", Offset = "0x162C948", Length = "0x64")]
	[Token(Token = "0x600075A")]
	public virtual void set_InnerText(string value) { }

	[Address(RVA = "0x162D1D8", Offset = "0x162D1D8", Length = "0x8C")]
	[Token(Token = "0x6000769")]
	public virtual void set_InnerXml(string value) { }

	[Address(RVA = "0x162CEB4", Offset = "0x162CEB4", Length = "0x8")]
	[Token(Token = "0x6000760")]
	internal virtual void set_LastNode(XmlLinkedNode value) { }

	[Address(RVA = "0x162C86C", Offset = "0x162C86C", Length = "0x94")]
	[Token(Token = "0x6000754")]
	public virtual void set_Prefix(string value) { }

	[Address(RVA = "0x162C930", Offset = "0x162C930", Length = "0x10")]
	[Token(Token = "0x6000758")]
	public virtual void set_Value(string value) { }

	[Address(RVA = "0x162C734", Offset = "0x162C734", Length = "0x8")]
	[Token(Token = "0x600074D")]
	internal void set_XmlName(XmlName value) { }

	[Address(RVA = "0x162D3F8", Offset = "0x162D3F8", Length = "0x8")]
	[Token(Token = "0x600076D")]
	internal virtual void SetParent(XmlNode node) { }

	[Address(RVA = "0x162D328", Offset = "0x162D328", Length = "0x68")]
	[Token(Token = "0x600076B")]
	public virtual void WriteContentTo(XmlWriter w) { }

	[Address(RVA = "0x162D274", Offset = "0x162D274", Length = "0xB4")]
	[Token(Token = "0x600076A")]
	public virtual void WriteTo(XmlWriter w) { }

}

