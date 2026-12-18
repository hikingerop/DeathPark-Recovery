namespace UnityEngine.ProBuilder.Poly2Tri;

[Token(Token = "0x200000E")]
internal class PointOnEdgeException : NotImplementedException
{
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000025")]
	public readonly TriangulationPoint A; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000026")]
	public readonly TriangulationPoint B; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000027")]
	public readonly TriangulationPoint C; //Field offset: 0xA0

	[Address(RVA = "0x17EDFB4", Offset = "0x17EDFB4", Length = "0x3C")]
	[Token(Token = "0x600006E")]
	public PointOnEdgeException(string message, TriangulationPoint a, TriangulationPoint b, TriangulationPoint c) { }

}

