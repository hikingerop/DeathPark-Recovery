namespace System.Xml.Schema;

[Token(Token = "0x2000164")]
internal abstract class InteriorNode : SyntaxTreeNode
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400075E")]
	private SyntaxTreeNode leftChild; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400075F")]
	private SyntaxTreeNode rightChild; //Field offset: 0x18

	[Token(Token = "0x170003ED")]
	public SyntaxTreeNode LeftChild
	{
		[Address(RVA = "0x16935D8", Offset = "0x16935D8", Length = "0x8")]
		[Token(Token = "0x6000F07")]
		 get { } //Length: 8
		[Address(RVA = "0x16935E0", Offset = "0x16935E0", Length = "0x8")]
		[Token(Token = "0x6000F08")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170003EE")]
	public SyntaxTreeNode RightChild
	{
		[Address(RVA = "0x16935E8", Offset = "0x16935E8", Length = "0x8")]
		[Token(Token = "0x6000F09")]
		 get { } //Length: 8
		[Address(RVA = "0x16935F0", Offset = "0x16935F0", Length = "0x8")]
		[Token(Token = "0x6000F0A")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1693830", Offset = "0x1693830", Length = "0x8")]
	[Token(Token = "0x6000F0D")]
	protected InteriorNode() { }

	[Address(RVA = "0x16937CC", Offset = "0x16937CC", Length = "0x64")]
	[Token(Token = "0x6000F0C")]
	public virtual void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions) { }

	[Address(RVA = "0x16935F8", Offset = "0x16935F8", Length = "0x1D4")]
	[Token(Token = "0x6000F0B")]
	protected void ExpandTreeNoRecursive(InteriorNode parent, SymbolsDictionary symbols, Positions positions) { }

	[Address(RVA = "0x16935D8", Offset = "0x16935D8", Length = "0x8")]
	[Token(Token = "0x6000F07")]
	public SyntaxTreeNode get_LeftChild() { }

	[Address(RVA = "0x16935E8", Offset = "0x16935E8", Length = "0x8")]
	[Token(Token = "0x6000F09")]
	public SyntaxTreeNode get_RightChild() { }

	[Address(RVA = "0x16935E0", Offset = "0x16935E0", Length = "0x8")]
	[Token(Token = "0x6000F08")]
	public void set_LeftChild(SyntaxTreeNode value) { }

	[Address(RVA = "0x16935F0", Offset = "0x16935F0", Length = "0x8")]
	[Token(Token = "0x6000F0A")]
	public void set_RightChild(SyntaxTreeNode value) { }

}

