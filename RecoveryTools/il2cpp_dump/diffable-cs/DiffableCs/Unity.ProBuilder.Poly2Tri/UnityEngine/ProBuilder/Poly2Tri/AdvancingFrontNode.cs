namespace UnityEngine.ProBuilder.Poly2Tri;

[Token(Token = "0x2000006")]
internal class AdvancingFrontNode
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400000D")]
	public AdvancingFrontNode Next; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400000E")]
	public AdvancingFrontNode Prev; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400000F")]
	public double Value; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000010")]
	public TriangulationPoint Point; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000011")]
	public DelaunayTriangle Triangle; //Field offset: 0x30

	[Token(Token = "0x17000004")]
	public bool HasNext
	{
		[Address(RVA = "0x17EB940", Offset = "0x17EB940", Length = "0x10")]
		[Token(Token = "0x600002F")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000005")]
	public bool HasPrev
	{
		[Address(RVA = "0x17EB950", Offset = "0x17EB950", Length = "0x10")]
		[Token(Token = "0x6000030")]
		 get { } //Length: 16
	}

	[Address(RVA = "0x17EB908", Offset = "0x17EB908", Length = "0x38")]
	[Token(Token = "0x600002E")]
	public AdvancingFrontNode(TriangulationPoint point) { }

	[Address(RVA = "0x17EB940", Offset = "0x17EB940", Length = "0x10")]
	[Token(Token = "0x600002F")]
	public bool get_HasNext() { }

	[Address(RVA = "0x17EB950", Offset = "0x17EB950", Length = "0x10")]
	[Token(Token = "0x6000030")]
	public bool get_HasPrev() { }

}

