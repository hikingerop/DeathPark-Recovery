namespace MS.Internal.Xml.Cache;

[Token(Token = "0x2000283")]
internal sealed class XPathDocumentNavigator : XPathNavigator, IXmlLineInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E59")]
	private XPathNode[] _pageCurrent; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E5A")]
	private XPathNode[] _pageParent; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000E5B")]
	private int _idxCurrent; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000E5C")]
	private int _idxParent; //Field offset: 0x24

	[Token(Token = "0x170006BF")]
	public override int LineNumber
	{
		[Address(RVA = "0x1604F68", Offset = "0x1604F68", Length = "0x8C")]
		[Token(Token = "0x60019DC")]
		 get { } //Length: 140
	}

	[Token(Token = "0x170006C0")]
	public override int LinePosition
	{
		[Address(RVA = "0x1605018", Offset = "0x1605018", Length = "0xB4")]
		[Token(Token = "0x60019DD")]
		 get { } //Length: 180
	}

	[Token(Token = "0x170006BA")]
	public virtual string LocalName
	{
		[Address(RVA = "0x1604888", Offset = "0x1604888", Length = "0x3C")]
		[Token(Token = "0x60019D2")]
		 get { } //Length: 60
	}

	[Token(Token = "0x170006BB")]
	public virtual string NamespaceURI
	{
		[Address(RVA = "0x16048DC", Offset = "0x16048DC", Length = "0x3C")]
		[Token(Token = "0x60019D3")]
		 get { } //Length: 60
	}

	[Token(Token = "0x170006BD")]
	public virtual XmlNameTable NameTable
	{
		[Address(RVA = "0x1604984", Offset = "0x1604984", Length = "0x44")]
		[Token(Token = "0x60019D5")]
		 get { } //Length: 68
	}

	[Token(Token = "0x170006B9")]
	public virtual XPathNodeType NodeType
	{
		[Address(RVA = "0x1604844", Offset = "0x1604844", Length = "0x38")]
		[Token(Token = "0x60019D1")]
		 get { } //Length: 56
	}

	[Token(Token = "0x170006BC")]
	public virtual string Prefix
	{
		[Address(RVA = "0x1604930", Offset = "0x1604930", Length = "0x3C")]
		[Token(Token = "0x60019D4")]
		 get { } //Length: 60
	}

	[Token(Token = "0x170006BE")]
	public virtual object UnderlyingObject
	{
		[Address(RVA = "0x1604F14", Offset = "0x1604F14", Length = "0x10")]
		[Token(Token = "0x60019DA")]
		 get { } //Length: 16
	}

	[Token(Token = "0x170006B8")]
	public virtual string Value
	{
		[Address(RVA = "0x16043F8", Offset = "0x16043F8", Length = "0x1F8")]
		[Token(Token = "0x60019CF")]
		 get { } //Length: 504
	}

	[Address(RVA = "0x1604374", Offset = "0x1604374", Length = "0x84")]
	[Token(Token = "0x60019CE")]
	public XPathDocumentNavigator(XPathNode[] pageCurrent, int idxCurrent, XPathNode[] pageParent, int idxParent) { }

	[Address(RVA = "0x16047D0", Offset = "0x16047D0", Length = "0x74")]
	[Token(Token = "0x60019D0")]
	public virtual XPathNavigator Clone() { }

	[Address(RVA = "0x1604F68", Offset = "0x1604F68", Length = "0x8C")]
	[Token(Token = "0x60019DC")]
	public override int get_LineNumber() { }

	[Address(RVA = "0x1605018", Offset = "0x1605018", Length = "0xB4")]
	[Token(Token = "0x60019DD")]
	public override int get_LinePosition() { }

	[Address(RVA = "0x1604888", Offset = "0x1604888", Length = "0x3C")]
	[Token(Token = "0x60019D2")]
	public virtual string get_LocalName() { }

	[Address(RVA = "0x16048DC", Offset = "0x16048DC", Length = "0x3C")]
	[Token(Token = "0x60019D3")]
	public virtual string get_NamespaceURI() { }

	[Address(RVA = "0x1604984", Offset = "0x1604984", Length = "0x44")]
	[Token(Token = "0x60019D5")]
	public virtual XmlNameTable get_NameTable() { }

	[Address(RVA = "0x1604844", Offset = "0x1604844", Length = "0x38")]
	[Token(Token = "0x60019D1")]
	public virtual XPathNodeType get_NodeType() { }

	[Address(RVA = "0x1604930", Offset = "0x1604930", Length = "0x3C")]
	[Token(Token = "0x60019D4")]
	public virtual string get_Prefix() { }

	[Address(RVA = "0x1604F14", Offset = "0x1604F14", Length = "0x10")]
	[Token(Token = "0x60019DA")]
	public virtual object get_UnderlyingObject() { }

	[Address(RVA = "0x16043F8", Offset = "0x16043F8", Length = "0x1F8")]
	[Token(Token = "0x60019CF")]
	public virtual string get_Value() { }

	[Address(RVA = "0x1605114", Offset = "0x1605114", Length = "0xC")]
	[Token(Token = "0x60019DE")]
	public int GetPositionHashCode() { }

	[Address(RVA = "0x1604F24", Offset = "0x1604F24", Length = "0x44")]
	[Token(Token = "0x60019DB")]
	public override bool HasLineInfo() { }

	[Address(RVA = "0x1604E74", Offset = "0x1604E74", Length = "0xA0")]
	[Token(Token = "0x60019D9")]
	public virtual bool IsSamePosition(XPathNavigator other) { }

	[Address(RVA = "0x16049E0", Offset = "0x16049E0", Length = "0xEC")]
	[Token(Token = "0x60019D6")]
	public virtual bool MoveToFirstNamespace(XPathNamespaceScope namespaceScope) { }

	[Address(RVA = "0x1604CB0", Offset = "0x1604CB0", Length = "0x11C")]
	[Token(Token = "0x60019D7")]
	public virtual bool MoveToNextNamespace(XPathNamespaceScope scope) { }

	[Address(RVA = "0x1604DEC", Offset = "0x1604DEC", Length = "0x2C")]
	[Token(Token = "0x60019D8")]
	public virtual bool MoveToParent() { }

}

