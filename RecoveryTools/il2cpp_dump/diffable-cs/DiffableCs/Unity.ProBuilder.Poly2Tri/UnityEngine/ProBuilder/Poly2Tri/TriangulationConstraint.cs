namespace UnityEngine.ProBuilder.Poly2Tri;

[Token(Token = "0x2000012")]
internal class TriangulationConstraint
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400002E")]
	public TriangulationPoint P; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400002F")]
	public TriangulationPoint Q; //Field offset: 0x18

	[Address(RVA = "0x17EEDF0", Offset = "0x17EEDF0", Length = "0x8")]
	[Token(Token = "0x600007D")]
	public TriangulationConstraint() { }

}

