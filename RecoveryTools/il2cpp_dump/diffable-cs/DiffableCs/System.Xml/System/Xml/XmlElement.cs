namespace System.Xml;

[Token(Token = "0x2000098")]
public class XmlElement : XmlLinkedNode
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000461")]
	private XmlName name; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000462")]
	private XmlAttributeCollection attributes; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000463")]
	private XmlLinkedNode lastChild; //Field offset: 0x30

	[Token(Token = "0x1700021F")]
	public virtual XmlAttributeCollection Attributes
	{
		[Address(RVA = "0x1634F70", Offset = "0x1634F70", Length = "0x13C")]
		[Token(Token = "0x600084C")]
		 get { } //Length: 316
	}

	[Token(Token = "0x17000220")]
	public override bool HasAttributes
	{
		[Address(RVA = "0x16350AC", Offset = "0x16350AC", Length = "0x28")]
		[Token(Token = "0x600084D")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000223")]
	public virtual string InnerText
	{
		[Address(RVA = "0x1635B48", Offset = "0x1635B48", Length = "0x8")]
		[Token(Token = "0x6000860")]
		 get { } //Length: 8
		[Address(RVA = "0x1635B50", Offset = "0x1635B50", Length = "0xBC")]
		[Token(Token = "0x6000861")]
		 set { } //Length: 188
	}

	[Token(Token = "0x17000222")]
	public virtual string InnerXml
	{
		[Address(RVA = "0x1635A54", Offset = "0x1635A54", Length = "0x80")]
		[Token(Token = "0x600085F")]
		 set { } //Length: 128
	}

	[Token(Token = "0x1700021C")]
	internal virtual bool IsContainer
	{
		[Address(RVA = "0x1634DC0", Offset = "0x1634DC0", Length = "0x8")]
		[Token(Token = "0x6000845")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700021D")]
	public bool IsEmpty
	{
		[Address(RVA = "0x1634C50", Offset = "0x1634C50", Length = "0x10")]
		[Token(Token = "0x6000847")]
		 get { } //Length: 16
		[Address(RVA = "0x1634C60", Offset = "0x1634C60", Length = "0x40")]
		[Token(Token = "0x6000848")]
		 set { } //Length: 64
	}

	[Token(Token = "0x1700021E")]
	internal virtual XmlLinkedNode LastNode
	{
		[Address(RVA = "0x1634F40", Offset = "0x1634F40", Length = "0x10")]
		[Token(Token = "0x6000849")]
		internal get { } //Length: 16
		[Address(RVA = "0x1634F50", Offset = "0x1634F50", Length = "0x8")]
		[Token(Token = "0x600084A")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000216")]
	public virtual string LocalName
	{
		[Address(RVA = "0x1634CB8", Offset = "0x1634CB8", Length = "0x18")]
		[Token(Token = "0x600083E")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000215")]
	public virtual string Name
	{
		[Address(RVA = "0x1634CA0", Offset = "0x1634CA0", Length = "0x18")]
		[Token(Token = "0x600083D")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000217")]
	public virtual string NamespaceURI
	{
		[Address(RVA = "0x1634CD0", Offset = "0x1634CD0", Length = "0x18")]
		[Token(Token = "0x600083F")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000224")]
	public virtual XmlNode NextSibling
	{
		[Address(RVA = "0x1635C0C", Offset = "0x1635C0C", Length = "0x3C")]
		[Token(Token = "0x6000862")]
		 get { } //Length: 60
	}

	[Token(Token = "0x17000219")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x1634D98", Offset = "0x1634D98", Length = "0x8")]
		[Token(Token = "0x6000842")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700021B")]
	public virtual XmlDocument OwnerDocument
	{
		[Address(RVA = "0x1634DA8", Offset = "0x1634DA8", Length = "0x18")]
		[Token(Token = "0x6000844")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700021A")]
	public virtual XmlNode ParentNode
	{
		[Address(RVA = "0x1634DA0", Offset = "0x1634DA0", Length = "0x8")]
		[Token(Token = "0x6000843")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000218")]
	public virtual string Prefix
	{
		[Address(RVA = "0x1634CE8", Offset = "0x1634CE8", Length = "0x18")]
		[Token(Token = "0x6000840")]
		 get { } //Length: 24
		[Address(RVA = "0x1634D00", Offset = "0x1634D00", Length = "0x98")]
		[Token(Token = "0x6000841")]
		 set { } //Length: 152
	}

	[Token(Token = "0x17000221")]
	public virtual IXmlSchemaInfo SchemaInfo
	{
		[Address(RVA = "0x1635A4C", Offset = "0x1635A4C", Length = "0x8")]
		[Token(Token = "0x600085E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000214")]
	internal XmlName XmlName
	{
		[Address(RVA = "0x1634720", Offset = "0x1634720", Length = "0x8")]
		[Token(Token = "0x600083A")]
		internal get { } //Length: 8
		[Address(RVA = "0x1634728", Offset = "0x1634728", Length = "0x8")]
		[Token(Token = "0x600083B")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x1632884", Offset = "0x1632884", Length = "0x114")]
	[Token(Token = "0x6000838")]
	internal XmlElement(XmlName name, bool empty, XmlDocument doc) { }

	[Address(RVA = "0x16346DC", Offset = "0x16346DC", Length = "0x44")]
	[Token(Token = "0x6000839")]
	protected private XmlElement(string prefix, string localName, string namespaceURI, XmlDocument doc) { }

	[Address(RVA = "0x1634DC8", Offset = "0x1634DC8", Length = "0x170")]
	[Token(Token = "0x6000846")]
	internal virtual XmlNode AppendChildForLoad(XmlNode newChild, XmlDocument doc) { }

	[Address(RVA = "0x1634730", Offset = "0x1634730", Length = "0x520")]
	[Token(Token = "0x600083C")]
	public virtual XmlNode CloneNode(bool deep) { }

	[Address(RVA = "0x1634F70", Offset = "0x1634F70", Length = "0x13C")]
	[Token(Token = "0x600084C")]
	public virtual XmlAttributeCollection get_Attributes() { }

	[Address(RVA = "0x16350AC", Offset = "0x16350AC", Length = "0x28")]
	[Token(Token = "0x600084D")]
	public override bool get_HasAttributes() { }

	[Address(RVA = "0x1635B48", Offset = "0x1635B48", Length = "0x8")]
	[Token(Token = "0x6000860")]
	public virtual string get_InnerText() { }

	[Address(RVA = "0x1634DC0", Offset = "0x1634DC0", Length = "0x8")]
	[Token(Token = "0x6000845")]
	internal virtual bool get_IsContainer() { }

	[Address(RVA = "0x1634C50", Offset = "0x1634C50", Length = "0x10")]
	[Token(Token = "0x6000847")]
	public bool get_IsEmpty() { }

	[Address(RVA = "0x1634F40", Offset = "0x1634F40", Length = "0x10")]
	[Token(Token = "0x6000849")]
	internal virtual XmlLinkedNode get_LastNode() { }

	[Address(RVA = "0x1634CB8", Offset = "0x1634CB8", Length = "0x18")]
	[Token(Token = "0x600083E")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x1634CA0", Offset = "0x1634CA0", Length = "0x18")]
	[Token(Token = "0x600083D")]
	public virtual string get_Name() { }

	[Address(RVA = "0x1634CD0", Offset = "0x1634CD0", Length = "0x18")]
	[Token(Token = "0x600083F")]
	public virtual string get_NamespaceURI() { }

	[Address(RVA = "0x1635C0C", Offset = "0x1635C0C", Length = "0x3C")]
	[Token(Token = "0x6000862")]
	public virtual XmlNode get_NextSibling() { }

	[Address(RVA = "0x1634D98", Offset = "0x1634D98", Length = "0x8")]
	[Token(Token = "0x6000842")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x1634DA8", Offset = "0x1634DA8", Length = "0x18")]
	[Token(Token = "0x6000844")]
	public virtual XmlDocument get_OwnerDocument() { }

	[Address(RVA = "0x1634DA0", Offset = "0x1634DA0", Length = "0x8")]
	[Token(Token = "0x6000843")]
	public virtual XmlNode get_ParentNode() { }

	[Address(RVA = "0x1634CE8", Offset = "0x1634CE8", Length = "0x18")]
	[Token(Token = "0x6000840")]
	public virtual string get_Prefix() { }

	[Address(RVA = "0x1635A4C", Offset = "0x1635A4C", Length = "0x8")]
	[Token(Token = "0x600085E")]
	public virtual IXmlSchemaInfo get_SchemaInfo() { }

	[Address(RVA = "0x1634720", Offset = "0x1634720", Length = "0x8")]
	[Token(Token = "0x600083A")]
	internal XmlName get_XmlName() { }

	[Address(RVA = "0x1635330", Offset = "0x1635330", Length = "0x44")]
	[Token(Token = "0x6000852")]
	public override string GetAttribute(string localName, string namespaceURI) { }

	[Address(RVA = "0x16350D4", Offset = "0x16350D4", Length = "0x44")]
	[Token(Token = "0x600084E")]
	public override string GetAttribute(string name) { }

	[Address(RVA = "0x163544C", Offset = "0x163544C", Length = "0x6C")]
	[Token(Token = "0x6000854")]
	public override XmlAttribute GetAttributeNode(string localName, string namespaceURI) { }

	[Address(RVA = "0x16351BC", Offset = "0x16351BC", Length = "0x64")]
	[Token(Token = "0x6000850")]
	public override XmlAttribute GetAttributeNode(string name) { }

	[Address(RVA = "0x1635568", Offset = "0x1635568", Length = "0x24")]
	[Token(Token = "0x6000856")]
	public override bool HasAttribute(string name) { }

	[Address(RVA = "0x1634F58", Offset = "0x1634F58", Length = "0x18")]
	[Token(Token = "0x600084B")]
	internal virtual bool IsValidChildType(XmlNodeType type) { }

	[Address(RVA = "0x1635A24", Offset = "0x1635A24", Length = "0x28")]
	[Token(Token = "0x600085C")]
	public virtual void RemoveAll() { }

	[Address(RVA = "0x16359EC", Offset = "0x16359EC", Length = "0x38")]
	[Token(Token = "0x600085B")]
	public override void RemoveAllAttributes() { }

	[Address(RVA = "0x1634F38", Offset = "0x1634F38", Length = "0x8")]
	[Token(Token = "0x600085D")]
	internal void RemoveAllChildren() { }

	[Address(RVA = "0x1635B50", Offset = "0x1635B50", Length = "0xBC")]
	[Token(Token = "0x6000861")]
	public virtual void set_InnerText(string value) { }

	[Address(RVA = "0x1635A54", Offset = "0x1635A54", Length = "0x80")]
	[Token(Token = "0x600085F")]
	public virtual void set_InnerXml(string value) { }

	[Address(RVA = "0x1634C60", Offset = "0x1634C60", Length = "0x40")]
	[Token(Token = "0x6000848")]
	public void set_IsEmpty(bool value) { }

	[Address(RVA = "0x1634F50", Offset = "0x1634F50", Length = "0x8")]
	[Token(Token = "0x600084A")]
	internal virtual void set_LastNode(XmlLinkedNode value) { }

	[Address(RVA = "0x1634D00", Offset = "0x1634D00", Length = "0x98")]
	[Token(Token = "0x6000841")]
	public virtual void set_Prefix(string value) { }

	[Address(RVA = "0x1634728", Offset = "0x1634728", Length = "0x8")]
	[Token(Token = "0x600083B")]
	internal void set_XmlName(XmlName value) { }

	[Address(RVA = "0x1635374", Offset = "0x1635374", Length = "0xD8")]
	[Token(Token = "0x6000853")]
	public override string SetAttribute(string localName, string namespaceURI, string value) { }

	[Address(RVA = "0x1635118", Offset = "0x1635118", Length = "0xA4")]
	[Token(Token = "0x600084F")]
	public override void SetAttribute(string name, string value) { }

	[Address(RVA = "0x1635220", Offset = "0x1635220", Length = "0x110")]
	[Token(Token = "0x6000851")]
	public override XmlAttribute SetAttributeNode(XmlAttribute newAttr) { }

	[Address(RVA = "0x16354B8", Offset = "0x16354B8", Length = "0xB0")]
	[Token(Token = "0x6000855")]
	public override XmlAttribute SetAttributeNode(string localName, string namespaceURI) { }

	[Address(RVA = "0x1635C48", Offset = "0x1635C48", Length = "0x8")]
	[Token(Token = "0x6000863")]
	internal virtual void SetParent(XmlNode node) { }

	[Address(RVA = "0x1635984", Offset = "0x1635984", Length = "0x68")]
	[Token(Token = "0x600085A")]
	public virtual void WriteContentTo(XmlWriter w) { }

	[Address(RVA = "0x1635694", Offset = "0x1635694", Length = "0x1D8")]
	[Token(Token = "0x6000858")]
	private static void WriteElementTo(XmlWriter writer, XmlElement e) { }

	[Address(RVA = "0x163586C", Offset = "0x163586C", Length = "0x118")]
	[Token(Token = "0x6000859")]
	private void WriteStartElement(XmlWriter w) { }

	[Address(RVA = "0x163558C", Offset = "0x163558C", Length = "0x108")]
	[Token(Token = "0x6000857")]
	public virtual void WriteTo(XmlWriter w) { }

}

