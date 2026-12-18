namespace System.Xml.Schema;

[Token(Token = "0x2000163")]
internal class NamespaceListNode : SyntaxTreeNode
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400075C")]
	protected NamespaceList namespaceList; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400075D")]
	protected object particle; //Field offset: 0x18

	[Token(Token = "0x170003EC")]
	public virtual bool IsNullable
	{
		[Address(RVA = "0x16935A0", Offset = "0x16935A0", Length = "0x38")]
		[Token(Token = "0x6000F06")]
		 get { } //Length: 56
	}

	[Address(RVA = "0x16930F4", Offset = "0x16930F4", Length = "0x2C")]
	[Token(Token = "0x6000F02")]
	public NamespaceListNode(NamespaceList namespaceList, object particle) { }

	[Address(RVA = "0x1693568", Offset = "0x1693568", Length = "0x38")]
	[Token(Token = "0x6000F05")]
	public virtual void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos) { }

	[Address(RVA = "0x169313C", Offset = "0x169313C", Length = "0x424")]
	[Token(Token = "0x6000F04")]
	public virtual void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions) { }

	[Address(RVA = "0x16935A0", Offset = "0x16935A0", Length = "0x38")]
	[Token(Token = "0x6000F06")]
	public virtual bool get_IsNullable() { }

	[Address(RVA = "0x1693120", Offset = "0x1693120", Length = "0x1C")]
	[Token(Token = "0x6000F03")]
	public override ICollection GetResolvedSymbols(SymbolsDictionary symbols) { }

}

