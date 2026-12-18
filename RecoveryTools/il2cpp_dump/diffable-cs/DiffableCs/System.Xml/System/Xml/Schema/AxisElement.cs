namespace System.Xml.Schema;

[Token(Token = "0x2000149")]
internal class AxisElement
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006FA")]
	internal DoubleLinkAxis curNode; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006FB")]
	internal int rootDepth; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40006FC")]
	internal int curDepth; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40006FD")]
	internal bool isMatch; //Field offset: 0x20

	[Token(Token = "0x170003B1")]
	internal DoubleLinkAxis CurNode
	{
		[Address(RVA = "0x168B324", Offset = "0x168B324", Length = "0x8")]
		[Token(Token = "0x6000E45")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x168B32C", Offset = "0x168B32C", Length = "0x34")]
	[Token(Token = "0x6000E46")]
	internal AxisElement(DoubleLinkAxis node, int depth) { }

	[Address(RVA = "0x168B324", Offset = "0x168B324", Length = "0x8")]
	[Token(Token = "0x6000E45")]
	internal DoubleLinkAxis get_CurNode() { }

	[Address(RVA = "0x168B478", Offset = "0x168B478", Length = "0x164")]
	[Token(Token = "0x6000E49")]
	internal bool MoveToChild(string name, string URN, int depth, ForwardAxis parent) { }

	[Address(RVA = "0x168B368", Offset = "0x168B368", Length = "0x110")]
	[Token(Token = "0x6000E48")]
	internal void MoveToParent(int depth, ForwardAxis parent) { }

	[Address(RVA = "0x168B360", Offset = "0x168B360", Length = "0x8")]
	[Token(Token = "0x6000E47")]
	internal void SetDepth(int depth) { }

}

