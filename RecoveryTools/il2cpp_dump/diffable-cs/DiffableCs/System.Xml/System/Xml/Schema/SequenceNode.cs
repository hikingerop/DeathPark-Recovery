namespace System.Xml.Schema;

[Token(Token = "0x2000165")]
internal sealed class SequenceNode : InteriorNode
{
	[Token(Token = "0x2000166")]
	private struct SequenceConstructPosContext
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000760")]
		public SequenceNode this_; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000761")]
		public BitSet firstpos; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000762")]
		public BitSet lastpos; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000763")]
		public BitSet lastposLeft; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000764")]
		public BitSet firstposRight; //Field offset: 0x20

		[Address(RVA = "0x1693B84", Offset = "0x1693B84", Length = "0x10")]
		[Token(Token = "0x6000F12")]
		public SequenceConstructPosContext(SequenceNode node, BitSet firstpos, BitSet lastpos) { }

	}


	[Token(Token = "0x170003EF")]
	public virtual bool IsNullable
	{
		[Address(RVA = "0x1693B94", Offset = "0x1693B94", Length = "0x15C")]
		[Token(Token = "0x6000F0F")]
		 get { } //Length: 348
	}

	[Address(RVA = "0x1693CF4", Offset = "0x1693CF4", Length = "0x8")]
	[Token(Token = "0x6000F11")]
	public SequenceNode() { }

	[Address(RVA = "0x1693838", Offset = "0x1693838", Length = "0x34C")]
	[Token(Token = "0x6000F0E")]
	public virtual void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos) { }

	[Address(RVA = "0x1693CF0", Offset = "0x1693CF0", Length = "0x4")]
	[Token(Token = "0x6000F10")]
	public virtual void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions) { }

	[Address(RVA = "0x1693B94", Offset = "0x1693B94", Length = "0x15C")]
	[Token(Token = "0x6000F0F")]
	public virtual bool get_IsNullable() { }

}

