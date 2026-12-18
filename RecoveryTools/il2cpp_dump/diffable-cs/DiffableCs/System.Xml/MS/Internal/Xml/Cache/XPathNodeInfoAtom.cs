namespace MS.Internal.Xml.Cache;

[Token(Token = "0x2000288")]
internal sealed class XPathNodeInfoAtom
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E69")]
	private string _localName; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E6A")]
	private string _namespaceUri; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000E6B")]
	private string _prefix; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000E6C")]
	private XPathNode[] _pageParent; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000E6D")]
	private XPathNode[] _pageSibling; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000E6E")]
	private XPathDocument _doc; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000E6F")]
	private int _lineNumBase; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000E70")]
	private int _linePosBase; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000E71")]
	private XPathNodePageInfo _pageInfo; //Field offset: 0x48

	[Token(Token = "0x170006DB")]
	public XPathDocument Document
	{
		[Address(RVA = "0x1605270", Offset = "0x1605270", Length = "0x8")]
		[Token(Token = "0x6001A03")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170006DC")]
	public int LineNumberBase
	{
		[Address(RVA = "0x1605278", Offset = "0x1605278", Length = "0x8")]
		[Token(Token = "0x6001A04")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170006DD")]
	public int LinePositionBase
	{
		[Address(RVA = "0x1605280", Offset = "0x1605280", Length = "0x8")]
		[Token(Token = "0x6001A05")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170006D6")]
	public string LocalName
	{
		[Address(RVA = "0x1605248", Offset = "0x1605248", Length = "0x8")]
		[Token(Token = "0x60019FE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170006D7")]
	public string NamespaceUri
	{
		[Address(RVA = "0x1605250", Offset = "0x1605250", Length = "0x8")]
		[Token(Token = "0x60019FF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170006D5")]
	public XPathNodePageInfo PageInfo
	{
		[Address(RVA = "0x1605240", Offset = "0x1605240", Length = "0x8")]
		[Token(Token = "0x60019FD")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170006DA")]
	public XPathNode[] ParentPage
	{
		[Address(RVA = "0x1605268", Offset = "0x1605268", Length = "0x8")]
		[Token(Token = "0x6001A02")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170006D8")]
	public string Prefix
	{
		[Address(RVA = "0x1605258", Offset = "0x1605258", Length = "0x8")]
		[Token(Token = "0x6001A00")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170006D9")]
	public XPathNode[] SiblingPage
	{
		[Address(RVA = "0x1605260", Offset = "0x1605260", Length = "0x8")]
		[Token(Token = "0x6001A01")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1605270", Offset = "0x1605270", Length = "0x8")]
	[Token(Token = "0x6001A03")]
	public XPathDocument get_Document() { }

	[Address(RVA = "0x1605278", Offset = "0x1605278", Length = "0x8")]
	[Token(Token = "0x6001A04")]
	public int get_LineNumberBase() { }

	[Address(RVA = "0x1605280", Offset = "0x1605280", Length = "0x8")]
	[Token(Token = "0x6001A05")]
	public int get_LinePositionBase() { }

	[Address(RVA = "0x1605248", Offset = "0x1605248", Length = "0x8")]
	[Token(Token = "0x60019FE")]
	public string get_LocalName() { }

	[Address(RVA = "0x1605250", Offset = "0x1605250", Length = "0x8")]
	[Token(Token = "0x60019FF")]
	public string get_NamespaceUri() { }

	[Address(RVA = "0x1605240", Offset = "0x1605240", Length = "0x8")]
	[Token(Token = "0x60019FD")]
	public XPathNodePageInfo get_PageInfo() { }

	[Address(RVA = "0x1605268", Offset = "0x1605268", Length = "0x8")]
	[Token(Token = "0x6001A02")]
	public XPathNode[] get_ParentPage() { }

	[Address(RVA = "0x1605258", Offset = "0x1605258", Length = "0x8")]
	[Token(Token = "0x6001A00")]
	public string get_Prefix() { }

	[Address(RVA = "0x1605260", Offset = "0x1605260", Length = "0x8")]
	[Token(Token = "0x6001A01")]
	public XPathNode[] get_SiblingPage() { }

}

