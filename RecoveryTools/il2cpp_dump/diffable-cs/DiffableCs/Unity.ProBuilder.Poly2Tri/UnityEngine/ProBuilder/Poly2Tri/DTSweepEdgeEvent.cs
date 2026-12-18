namespace UnityEngine.ProBuilder.Poly2Tri;

[Token(Token = "0x200000C")]
internal class DTSweepEdgeEvent
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000023")]
	public DTSweepConstraint ConstrainedEdge; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000024")]
	public bool Right; //Field offset: 0x18

	[Address(RVA = "0x17EEF90", Offset = "0x17EEF90", Length = "0x8")]
	[Token(Token = "0x600006B")]
	public DTSweepEdgeEvent() { }

}

