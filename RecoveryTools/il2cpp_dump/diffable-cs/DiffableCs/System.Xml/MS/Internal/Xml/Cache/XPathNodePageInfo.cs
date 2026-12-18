namespace MS.Internal.Xml.Cache;

[Token(Token = "0x2000287")]
internal sealed class XPathNodePageInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E66")]
	private int _pageNum; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000E67")]
	private int _nodeCount; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E68")]
	private XPathNode[] _pageNext; //Field offset: 0x18

	[Token(Token = "0x170006D4")]
	public XPathNode[] NextPage
	{
		[Address(RVA = "0x1605238", Offset = "0x1605238", Length = "0x8")]
		[Token(Token = "0x60019FC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170006D3")]
	public int NodeCount
	{
		[Address(RVA = "0x1605230", Offset = "0x1605230", Length = "0x8")]
		[Token(Token = "0x60019FB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170006D2")]
	public int PageNumber
	{
		[Address(RVA = "0x1605228", Offset = "0x1605228", Length = "0x8")]
		[Token(Token = "0x60019FA")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1605238", Offset = "0x1605238", Length = "0x8")]
	[Token(Token = "0x60019FC")]
	public XPathNode[] get_NextPage() { }

	[Address(RVA = "0x1605230", Offset = "0x1605230", Length = "0x8")]
	[Token(Token = "0x60019FB")]
	public int get_NodeCount() { }

	[Address(RVA = "0x1605228", Offset = "0x1605228", Length = "0x8")]
	[Token(Token = "0x60019FA")]
	public int get_PageNumber() { }

}

