namespace System.Xml.Schema;

[Token(Token = "0x2000161")]
internal abstract class SyntaxTreeNode
{

	[Token(Token = "0x170003E8")]
	public abstract bool IsNullable
	{
		[Token(Token = "0x6000EF9")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170003E9")]
	public override bool IsRangeNode
	{
		[Address(RVA = "0x1693060", Offset = "0x1693060", Length = "0x8")]
		[Token(Token = "0x6000EFA")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1693068", Offset = "0x1693068", Length = "0x8")]
	[Token(Token = "0x6000EFB")]
	protected SyntaxTreeNode() { }

	[Token(Token = "0x6000EF8")]
	public abstract void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos) { }

	[Token(Token = "0x6000EF7")]
	public abstract void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions) { }

	[Token(Token = "0x6000EF9")]
	public abstract bool get_IsNullable() { }

	[Address(RVA = "0x1693060", Offset = "0x1693060", Length = "0x8")]
	[Token(Token = "0x6000EFA")]
	public override bool get_IsRangeNode() { }

}

