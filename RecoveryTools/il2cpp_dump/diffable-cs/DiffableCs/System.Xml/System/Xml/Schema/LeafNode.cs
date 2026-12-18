namespace System.Xml.Schema;

[Token(Token = "0x2000162")]
internal class LeafNode : SyntaxTreeNode
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400075B")]
	private int pos; //Field offset: 0x10

	[Token(Token = "0x170003EB")]
	public virtual bool IsNullable
	{
		[Address(RVA = "0x16930EC", Offset = "0x16930EC", Length = "0x8")]
		[Token(Token = "0x6000F01")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003EA")]
	public int Pos
	{
		[Address(RVA = "0x1693098", Offset = "0x1693098", Length = "0x8")]
		[Token(Token = "0x6000EFD")]
		 get { } //Length: 8
		[Address(RVA = "0x16930A0", Offset = "0x16930A0", Length = "0x8")]
		[Token(Token = "0x6000EFE")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1693070", Offset = "0x1693070", Length = "0x28")]
	[Token(Token = "0x6000EFC")]
	public LeafNode(int pos) { }

	[Address(RVA = "0x16930AC", Offset = "0x16930AC", Length = "0x40")]
	[Token(Token = "0x6000F00")]
	public virtual void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos) { }

	[Address(RVA = "0x16930A8", Offset = "0x16930A8", Length = "0x4")]
	[Token(Token = "0x6000EFF")]
	public virtual void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions) { }

	[Address(RVA = "0x16930EC", Offset = "0x16930EC", Length = "0x8")]
	[Token(Token = "0x6000F01")]
	public virtual bool get_IsNullable() { }

	[Address(RVA = "0x1693098", Offset = "0x1693098", Length = "0x8")]
	[Token(Token = "0x6000EFD")]
	public int get_Pos() { }

	[Address(RVA = "0x16930A0", Offset = "0x16930A0", Length = "0x8")]
	[Token(Token = "0x6000EFE")]
	public void set_Pos(int value) { }

}

