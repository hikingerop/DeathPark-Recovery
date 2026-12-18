namespace UnityEngine.ProBuilder.Poly2Tri;

[Token(Token = "0x2000014")]
internal abstract class TriangulationDebugContext
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000037")]
	protected TriangulationContext _tcx; //Field offset: 0x10

	[Token(Token = "0x600008D")]
	public abstract void Clear() { }

}

