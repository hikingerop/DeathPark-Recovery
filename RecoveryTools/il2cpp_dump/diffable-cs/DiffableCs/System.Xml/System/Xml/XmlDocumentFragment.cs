namespace System.Xml;

[Token(Token = "0x2000096")]
public class XmlDocumentFragment : XmlNode
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000458")]
	private XmlLinkedNode lastChild; //Field offset: 0x18

	[Token(Token = "0x17000206")]
	public virtual string InnerXml
	{
		[Address(RVA = "0x1633E34", Offset = "0x1633E34", Length = "0x8C")]
		[Token(Token = "0x600081E")]
		 set { } //Length: 140
	}

	[Token(Token = "0x17000207")]
	internal virtual bool IsContainer
	{
		[Address(RVA = "0x1634148", Offset = "0x1634148", Length = "0x8")]
		[Token(Token = "0x6000820")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000208")]
	internal virtual XmlLinkedNode LastNode
	{
		[Address(RVA = "0x1634150", Offset = "0x1634150", Length = "0x8")]
		[Token(Token = "0x6000821")]
		internal get { } //Length: 8
		[Address(RVA = "0x1634158", Offset = "0x1634158", Length = "0x8")]
		[Token(Token = "0x6000822")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000202")]
	public virtual string LocalName
	{
		[Address(RVA = "0x1633D84", Offset = "0x1633D84", Length = "0x28")]
		[Token(Token = "0x600081A")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000201")]
	public virtual string Name
	{
		[Address(RVA = "0x1633D5C", Offset = "0x1633D5C", Length = "0x28")]
		[Token(Token = "0x6000819")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000203")]
	public virtual XmlNodeType NodeType
	{
		[Address(RVA = "0x1633DAC", Offset = "0x1633DAC", Length = "0x8")]
		[Token(Token = "0x600081B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000205")]
	public virtual XmlDocument OwnerDocument
	{
		[Address(RVA = "0x1633DBC", Offset = "0x1633DBC", Length = "0x78")]
		[Token(Token = "0x600081D")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000204")]
	public virtual XmlNode ParentNode
	{
		[Address(RVA = "0x1633DB4", Offset = "0x1633DB4", Length = "0x8")]
		[Token(Token = "0x600081C")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x16316A0", Offset = "0x16316A0", Length = "0x7C")]
	[Token(Token = "0x6000818")]
	protected private XmlDocumentFragment(XmlDocument ownerDocument) { }

	[Address(RVA = "0x16341D4", Offset = "0x16341D4", Length = "0x70")]
	[Token(Token = "0x6000824")]
	internal virtual bool CanInsertAfter(XmlNode newChild, XmlNode refChild) { }

	[Address(RVA = "0x1634244", Offset = "0x1634244", Length = "0x68")]
	[Token(Token = "0x6000825")]
	internal virtual bool CanInsertBefore(XmlNode newChild, XmlNode refChild) { }

	[Address(RVA = "0x16340C4", Offset = "0x16340C4", Length = "0x84")]
	[Token(Token = "0x600081F")]
	public virtual XmlNode CloneNode(bool deep) { }

	[Address(RVA = "0x1634148", Offset = "0x1634148", Length = "0x8")]
	[Token(Token = "0x6000820")]
	internal virtual bool get_IsContainer() { }

	[Address(RVA = "0x1634150", Offset = "0x1634150", Length = "0x8")]
	[Token(Token = "0x6000821")]
	internal virtual XmlLinkedNode get_LastNode() { }

	[Address(RVA = "0x1633D84", Offset = "0x1633D84", Length = "0x28")]
	[Token(Token = "0x600081A")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x1633D5C", Offset = "0x1633D5C", Length = "0x28")]
	[Token(Token = "0x6000819")]
	public virtual string get_Name() { }

	[Address(RVA = "0x1633DAC", Offset = "0x1633DAC", Length = "0x8")]
	[Token(Token = "0x600081B")]
	public virtual XmlNodeType get_NodeType() { }

	[Address(RVA = "0x1633DBC", Offset = "0x1633DBC", Length = "0x78")]
	[Token(Token = "0x600081D")]
	public virtual XmlDocument get_OwnerDocument() { }

	[Address(RVA = "0x1633DB4", Offset = "0x1633DB4", Length = "0x8")]
	[Token(Token = "0x600081C")]
	public virtual XmlNode get_ParentNode() { }

	[Address(RVA = "0x1634160", Offset = "0x1634160", Length = "0x74")]
	[Token(Token = "0x6000823")]
	internal virtual bool IsValidChildType(XmlNodeType type) { }

	[Address(RVA = "0x1633E34", Offset = "0x1633E34", Length = "0x8C")]
	[Token(Token = "0x600081E")]
	public virtual void set_InnerXml(string value) { }

	[Address(RVA = "0x1634158", Offset = "0x1634158", Length = "0x8")]
	[Token(Token = "0x6000822")]
	internal virtual void set_LastNode(XmlLinkedNode value) { }

	[Address(RVA = "0x16342BC", Offset = "0x16342BC", Length = "0x298")]
	[Token(Token = "0x6000827")]
	public virtual void WriteContentTo(XmlWriter w) { }

	[Address(RVA = "0x16342AC", Offset = "0x16342AC", Length = "0x10")]
	[Token(Token = "0x6000826")]
	public virtual void WriteTo(XmlWriter w) { }

}

