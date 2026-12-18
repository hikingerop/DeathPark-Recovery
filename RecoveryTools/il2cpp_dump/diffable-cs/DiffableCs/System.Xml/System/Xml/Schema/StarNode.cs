namespace System.Xml.Schema;

[Token(Token = "0x200016A")]
internal sealed class StarNode : InteriorNode
{

	[Token(Token = "0x170003F3")]
	public virtual bool IsNullable
	{
		[Address(RVA = "0x16940FC", Offset = "0x16940FC", Length = "0x8")]
		[Token(Token = "0x6000F1F")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1694104", Offset = "0x1694104", Length = "0x8")]
	[Token(Token = "0x6000F20")]
	public StarNode() { }

	[Address(RVA = "0x1694060", Offset = "0x1694060", Length = "0x9C")]
	[Token(Token = "0x6000F1E")]
	public virtual void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos) { }

	[Address(RVA = "0x16940FC", Offset = "0x16940FC", Length = "0x8")]
	[Token(Token = "0x6000F1F")]
	public virtual bool get_IsNullable() { }

}

