namespace System.Xml.Schema;

[Token(Token = "0x2000169")]
internal sealed class QmarkNode : InteriorNode
{

	[Token(Token = "0x170003F2")]
	public virtual bool IsNullable
	{
		[Address(RVA = "0x1694050", Offset = "0x1694050", Length = "0x8")]
		[Token(Token = "0x6000F1C")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1694058", Offset = "0x1694058", Length = "0x8")]
	[Token(Token = "0x6000F1D")]
	public QmarkNode() { }

	[Address(RVA = "0x1694034", Offset = "0x1694034", Length = "0x1C")]
	[Token(Token = "0x6000F1B")]
	public virtual void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos) { }

	[Address(RVA = "0x1694050", Offset = "0x1694050", Length = "0x8")]
	[Token(Token = "0x6000F1C")]
	public virtual bool get_IsNullable() { }

}

