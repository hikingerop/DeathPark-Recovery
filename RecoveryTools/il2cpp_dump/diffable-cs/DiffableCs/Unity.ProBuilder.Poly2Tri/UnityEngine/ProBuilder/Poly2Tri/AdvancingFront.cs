namespace UnityEngine.ProBuilder.Poly2Tri;

[Token(Token = "0x2000005")]
internal class AdvancingFront
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400000A")]
	public AdvancingFrontNode Head; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400000B")]
	public AdvancingFrontNode Tail; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400000C")]
	protected AdvancingFrontNode Search; //Field offset: 0x20

	[Address(RVA = "0x17EB67C", Offset = "0x17EB67C", Length = "0x30")]
	[Token(Token = "0x6000026")]
	public AdvancingFront(AdvancingFrontNode head, AdvancingFrontNode tail) { }

	[Address(RVA = "0x17EB6AC", Offset = "0x17EB6AC", Length = "0x4")]
	[Token(Token = "0x6000027")]
	public void AddNode(AdvancingFrontNode node) { }

	[Address(RVA = "0x17EB7A0", Offset = "0x17EB7A0", Length = "0x8")]
	[Token(Token = "0x600002A")]
	private AdvancingFrontNode FindSearchNode(double x) { }

	[Address(RVA = "0x17EB7A8", Offset = "0x17EB7A8", Length = "0x14")]
	[Token(Token = "0x600002B")]
	public AdvancingFrontNode LocateNode(TriangulationPoint point) { }

	[Address(RVA = "0x17EB7BC", Offset = "0x17EB7BC", Length = "0x5C")]
	[Token(Token = "0x600002C")]
	private AdvancingFrontNode LocateNode(double x) { }

	[Address(RVA = "0x17EB818", Offset = "0x17EB818", Length = "0xF0")]
	[Token(Token = "0x600002D")]
	public AdvancingFrontNode LocatePoint(TriangulationPoint point) { }

	[Address(RVA = "0x17EB6B0", Offset = "0x17EB6B0", Length = "0x4")]
	[Token(Token = "0x6000028")]
	public void RemoveNode(AdvancingFrontNode node) { }

	[Address(RVA = "0x17EB6B4", Offset = "0x17EB6B4", Length = "0xEC")]
	[Token(Token = "0x6000029")]
	public virtual string ToString() { }

}

