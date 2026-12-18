namespace System.Xml.Schema;

[Token(Token = "0x2000168")]
internal sealed class PlusNode : InteriorNode
{

	[Token(Token = "0x170003F1")]
	public virtual bool IsNullable
	{
		[Address(RVA = "0x1694010", Offset = "0x1694010", Length = "0x1C")]
		[Token(Token = "0x6000F19")]
		 get { } //Length: 28
	}

	[Address(RVA = "0x169402C", Offset = "0x169402C", Length = "0x8")]
	[Token(Token = "0x6000F1A")]
	public PlusNode() { }

	[Address(RVA = "0x1693F74", Offset = "0x1693F74", Length = "0x9C")]
	[Token(Token = "0x6000F18")]
	public virtual void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos) { }

	[Address(RVA = "0x1694010", Offset = "0x1694010", Length = "0x1C")]
	[Token(Token = "0x6000F19")]
	public virtual bool get_IsNullable() { }

}

