namespace System.Xml.Schema;

[Token(Token = "0x2000167")]
internal sealed class ChoiceNode : InteriorNode
{

	[Token(Token = "0x170003F0")]
	public virtual bool IsNullable
	{
		[Address(RVA = "0x1693EE0", Offset = "0x1693EE0", Length = "0x90")]
		[Token(Token = "0x6000F15")]
		 get { } //Length: 144
	}

	[Address(RVA = "0x1693560", Offset = "0x1693560", Length = "0x8")]
	[Token(Token = "0x6000F17")]
	public ChoiceNode() { }

	[Address(RVA = "0x1693CFC", Offset = "0x1693CFC", Length = "0xD4")]
	[Token(Token = "0x6000F13")]
	private static void ConstructChildPos(SyntaxTreeNode child, BitSet firstpos, BitSet lastpos, BitSet[] followpos) { }

	[Address(RVA = "0x1693DD0", Offset = "0x1693DD0", Length = "0x110")]
	[Token(Token = "0x6000F14")]
	public virtual void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos) { }

	[Address(RVA = "0x1693F70", Offset = "0x1693F70", Length = "0x4")]
	[Token(Token = "0x6000F16")]
	public virtual void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions) { }

	[Address(RVA = "0x1693EE0", Offset = "0x1693EE0", Length = "0x90")]
	[Token(Token = "0x6000F15")]
	public virtual bool get_IsNullable() { }

}

