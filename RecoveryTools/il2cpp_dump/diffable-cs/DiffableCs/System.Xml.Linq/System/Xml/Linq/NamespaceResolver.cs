namespace System.Xml.Linq;

[Token(Token = "0x2000017")]
internal struct NamespaceResolver
{
	[Token(Token = "0x2000018")]
	private class NamespaceDeclaration
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000033")]
		public string prefix; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000034")]
		public XNamespace ns; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000035")]
		public int scope; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000036")]
		public NamespaceDeclaration prev; //Field offset: 0x28

		[Address(RVA = "0x1549F34", Offset = "0x1549F34", Length = "0x8")]
		[Token(Token = "0x6000096")]
		public NamespaceDeclaration() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000030")]
	private int _scope; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000031")]
	private NamespaceDeclaration _declaration; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000032")]
	private NamespaceDeclaration _rover; //Field offset: 0x10

	[Address(RVA = "0x1549E34", Offset = "0x1549E34", Length = "0x9C")]
	[Token(Token = "0x6000093")]
	public void Add(string prefix, XNamespace ns) { }

	[Address(RVA = "0x1549CD8", Offset = "0x1549CD8", Length = "0x98")]
	[Token(Token = "0x6000094")]
	public void AddFirst(string prefix, XNamespace ns) { }

	[Address(RVA = "0x1549BFC", Offset = "0x1549BFC", Length = "0xDC")]
	[Token(Token = "0x6000095")]
	public string GetPrefixOfNamespace(XNamespace ns, bool allowDefaultNamespace) { }

	[Address(RVA = "0x1549ED0", Offset = "0x1549ED0", Length = "0x64")]
	[Token(Token = "0x6000092")]
	public void PopScope() { }

	[Address(RVA = "0x1549E24", Offset = "0x1549E24", Length = "0x10")]
	[Token(Token = "0x6000091")]
	public void PushScope() { }

}

