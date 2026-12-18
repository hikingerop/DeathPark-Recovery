namespace MS.Internal.Xml.Cache;

[Token(Token = "0x2000284")]
internal struct XPathNode
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000E5D")]
	private XPathNodeInfoAtom _info; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000E5E")]
	private ushort _idxSibling; //Field offset: 0x8
	[FieldOffset(Offset = "0xA")]
	[Token(Token = "0x4000E5F")]
	private ushort _idxParent; //Field offset: 0xA
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000E60")]
	private ushort _idxSimilar; //Field offset: 0xC
	[FieldOffset(Offset = "0xE")]
	[Token(Token = "0x4000E61")]
	private ushort _posOffset; //Field offset: 0xE
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E62")]
	private uint _props; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E63")]
	private string _value; //Field offset: 0x18

	[Token(Token = "0x170006C8")]
	public int CollapsedLinePosition
	{
		[Address(RVA = "0x16050CC", Offset = "0x16050CC", Length = "0x28")]
		[Token(Token = "0x60019E6")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170006C5")]
	public XPathDocument Document
	{
		[Address(RVA = "0x16049C8", Offset = "0x16049C8", Length = "0x18")]
		[Token(Token = "0x60019E3")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170006CC")]
	public bool HasCollapsedText
	{
		[Address(RVA = "0x1605148", Offset = "0x1605148", Length = "0xC")]
		[Token(Token = "0x60019EC")]
		 get { } //Length: 12
	}

	[Token(Token = "0x170006CE")]
	public bool HasNamespaceDecls
	{
		[Address(RVA = "0x16051B0", Offset = "0x16051B0", Length = "0xC")]
		[Token(Token = "0x60019EE")]
		 get { } //Length: 12
	}

	[Token(Token = "0x170006CB")]
	public bool HasSibling
	{
		[Address(RVA = "0x1605138", Offset = "0x1605138", Length = "0x10")]
		[Token(Token = "0x60019EB")]
		 get { } //Length: 16
	}

	[Token(Token = "0x170006CD")]
	public bool IsText
	{
		[Address(RVA = "0x1605154", Offset = "0x1605154", Length = "0x5C")]
		[Token(Token = "0x60019ED")]
		 get { } //Length: 92
	}

	[Token(Token = "0x170006CA")]
	public bool IsXmlNamespaceNode
	{
		[Address(RVA = "0x1604C08", Offset = "0x1604C08", Length = "0x88")]
		[Token(Token = "0x60019EA")]
		 get { } //Length: 136
	}

	[Token(Token = "0x170006C6")]
	public int LineNumber
	{
		[Address(RVA = "0x1604FF4", Offset = "0x1604FF4", Length = "0x24")]
		[Token(Token = "0x60019E4")]
		 get { } //Length: 36
	}

	[Token(Token = "0x170006C7")]
	public int LinePosition
	{
		[Address(RVA = "0x16050F4", Offset = "0x16050F4", Length = "0x20")]
		[Token(Token = "0x60019E5")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170006C3")]
	public string LocalName
	{
		[Address(RVA = "0x16048C4", Offset = "0x16048C4", Length = "0x18")]
		[Token(Token = "0x60019E1")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170006C4")]
	public string NamespaceUri
	{
		[Address(RVA = "0x1604918", Offset = "0x1604918", Length = "0x18")]
		[Token(Token = "0x60019E2")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170006C1")]
	public XPathNodeType NodeType
	{
		[Address(RVA = "0x160487C", Offset = "0x160487C", Length = "0xC")]
		[Token(Token = "0x60019DF")]
		 get { } //Length: 12
	}

	[Token(Token = "0x170006C9")]
	public XPathNodePageInfo PageInfo
	{
		[Address(RVA = "0x1605120", Offset = "0x1605120", Length = "0x18")]
		[Token(Token = "0x60019E7")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170006C2")]
	public string Prefix
	{
		[Address(RVA = "0x160496C", Offset = "0x160496C", Length = "0x18")]
		[Token(Token = "0x60019E0")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170006CF")]
	public string Value
	{
		[Address(RVA = "0x16051BC", Offset = "0x16051BC", Length = "0x8")]
		[Token(Token = "0x60019EF")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x16050CC", Offset = "0x16050CC", Length = "0x28")]
	[Token(Token = "0x60019E6")]
	public int get_CollapsedLinePosition() { }

	[Address(RVA = "0x16049C8", Offset = "0x16049C8", Length = "0x18")]
	[Token(Token = "0x60019E3")]
	public XPathDocument get_Document() { }

	[Address(RVA = "0x1605148", Offset = "0x1605148", Length = "0xC")]
	[Token(Token = "0x60019EC")]
	public bool get_HasCollapsedText() { }

	[Address(RVA = "0x16051B0", Offset = "0x16051B0", Length = "0xC")]
	[Token(Token = "0x60019EE")]
	public bool get_HasNamespaceDecls() { }

	[Address(RVA = "0x1605138", Offset = "0x1605138", Length = "0x10")]
	[Token(Token = "0x60019EB")]
	public bool get_HasSibling() { }

	[Address(RVA = "0x1605154", Offset = "0x1605154", Length = "0x5C")]
	[Token(Token = "0x60019ED")]
	public bool get_IsText() { }

	[Address(RVA = "0x1604C08", Offset = "0x1604C08", Length = "0x88")]
	[Token(Token = "0x60019EA")]
	public bool get_IsXmlNamespaceNode() { }

	[Address(RVA = "0x1604FF4", Offset = "0x1604FF4", Length = "0x24")]
	[Token(Token = "0x60019E4")]
	public int get_LineNumber() { }

	[Address(RVA = "0x16050F4", Offset = "0x16050F4", Length = "0x20")]
	[Token(Token = "0x60019E5")]
	public int get_LinePosition() { }

	[Address(RVA = "0x16048C4", Offset = "0x16048C4", Length = "0x18")]
	[Token(Token = "0x60019E1")]
	public string get_LocalName() { }

	[Address(RVA = "0x1604918", Offset = "0x1604918", Length = "0x18")]
	[Token(Token = "0x60019E2")]
	public string get_NamespaceUri() { }

	[Address(RVA = "0x160487C", Offset = "0x160487C", Length = "0xC")]
	[Token(Token = "0x60019DF")]
	public XPathNodeType get_NodeType() { }

	[Address(RVA = "0x1605120", Offset = "0x1605120", Length = "0x18")]
	[Token(Token = "0x60019E7")]
	public XPathNodePageInfo get_PageInfo() { }

	[Address(RVA = "0x160496C", Offset = "0x160496C", Length = "0x18")]
	[Token(Token = "0x60019E0")]
	public string get_Prefix() { }

	[Address(RVA = "0x16051BC", Offset = "0x16051BC", Length = "0x8")]
	[Token(Token = "0x60019EF")]
	public string get_Value() { }

	[Address(RVA = "0x1604DCC", Offset = "0x1604DCC", Length = "0x20")]
	[Token(Token = "0x60019E8")]
	public int GetParent(out XPathNode[] pageNode) { }

	[Address(RVA = "0x1604C90", Offset = "0x1604C90", Length = "0x20")]
	[Token(Token = "0x60019E9")]
	public int GetSibling(out XPathNode[] pageNode) { }

}

