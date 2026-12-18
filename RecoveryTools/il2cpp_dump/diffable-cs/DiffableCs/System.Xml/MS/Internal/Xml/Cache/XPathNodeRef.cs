namespace MS.Internal.Xml.Cache;

[Token(Token = "0x2000285")]
internal struct XPathNodeRef
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000E64")]
	private XPathNode[] _page; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000E65")]
	private int _idx; //Field offset: 0x8

	[Token(Token = "0x170006D1")]
	public int Index
	{
		[Address(RVA = "0x16051D8", Offset = "0x16051D8", Length = "0x8")]
		[Token(Token = "0x60019F2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170006D0")]
	public XPathNode[] Page
	{
		[Address(RVA = "0x16051D0", Offset = "0x16051D0", Length = "0x8")]
		[Token(Token = "0x60019F1")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x16051C4", Offset = "0x16051C4", Length = "0xC")]
	[Token(Token = "0x60019F0")]
	public XPathNodeRef(XPathNode[] page, int idx) { }

	[Address(RVA = "0x16051D8", Offset = "0x16051D8", Length = "0x8")]
	[Token(Token = "0x60019F2")]
	public int get_Index() { }

	[Address(RVA = "0x16051D0", Offset = "0x16051D0", Length = "0x8")]
	[Token(Token = "0x60019F1")]
	public XPathNode[] get_Page() { }

	[Address(RVA = "0x16051E0", Offset = "0x16051E0", Length = "0x10")]
	[Token(Token = "0x60019F3")]
	public virtual int GetHashCode() { }

}

