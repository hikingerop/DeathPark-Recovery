namespace System.Xml.Schema;

[Token(Token = "0x200016B")]
internal sealed class LeafRangeNode : LeafNode
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000765")]
	private decimal min; //Field offset: 0x18
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000766")]
	private decimal max; //Field offset: 0x28
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000767")]
	private BitSet nextIteration; //Field offset: 0x38

	[Token(Token = "0x170003F7")]
	public virtual bool IsRangeNode
	{
		[Address(RVA = "0x16941CC", Offset = "0x16941CC", Length = "0x8")]
		[Token(Token = "0x6000F27")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003F4")]
	public decimal Max
	{
		[Address(RVA = "0x16941A4", Offset = "0x16941A4", Length = "0xC")]
		[Token(Token = "0x6000F23")]
		 get { } //Length: 12
	}

	[Token(Token = "0x170003F5")]
	public decimal Min
	{
		[Address(RVA = "0x16941B0", Offset = "0x16941B0", Length = "0xC")]
		[Token(Token = "0x6000F24")]
		 get { } //Length: 12
	}

	[Token(Token = "0x170003F6")]
	public BitSet NextIteration
	{
		[Address(RVA = "0x16941BC", Offset = "0x16941BC", Length = "0x8")]
		[Token(Token = "0x6000F25")]
		 get { } //Length: 8
		[Address(RVA = "0x16941C4", Offset = "0x16941C4", Length = "0x8")]
		[Token(Token = "0x6000F26")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x169410C", Offset = "0x169410C", Length = "0x48")]
	[Token(Token = "0x6000F21")]
	public LeafRangeNode(decimal min, decimal max) { }

	[Address(RVA = "0x1694154", Offset = "0x1694154", Length = "0x50")]
	[Token(Token = "0x6000F22")]
	public LeafRangeNode(int pos, decimal min, decimal max) { }

	[Address(RVA = "0x16941D4", Offset = "0x16941D4", Length = "0x34")]
	[Token(Token = "0x6000F28")]
	public virtual void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions) { }

	[Address(RVA = "0x16941CC", Offset = "0x16941CC", Length = "0x8")]
	[Token(Token = "0x6000F27")]
	public virtual bool get_IsRangeNode() { }

	[Address(RVA = "0x16941A4", Offset = "0x16941A4", Length = "0xC")]
	[Token(Token = "0x6000F23")]
	public decimal get_Max() { }

	[Address(RVA = "0x16941B0", Offset = "0x16941B0", Length = "0xC")]
	[Token(Token = "0x6000F24")]
	public decimal get_Min() { }

	[Address(RVA = "0x16941BC", Offset = "0x16941BC", Length = "0x8")]
	[Token(Token = "0x6000F25")]
	public BitSet get_NextIteration() { }

	[Address(RVA = "0x16941C4", Offset = "0x16941C4", Length = "0x8")]
	[Token(Token = "0x6000F26")]
	public void set_NextIteration(BitSet value) { }

}

