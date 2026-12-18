namespace UnityEngine.ProBuilder.Poly2Tri;

[Token(Token = "0x2000008")]
internal class DTSweepBasin
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000012")]
	public AdvancingFrontNode leftNode; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000013")]
	public AdvancingFrontNode bottomNode; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000014")]
	public AdvancingFrontNode rightNode; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000015")]
	public double width; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000016")]
	public bool leftHighest; //Field offset: 0x30

	[Address(RVA = "0x17EED78", Offset = "0x17EED78", Length = "0x8")]
	[Token(Token = "0x6000051")]
	public DTSweepBasin() { }

}

