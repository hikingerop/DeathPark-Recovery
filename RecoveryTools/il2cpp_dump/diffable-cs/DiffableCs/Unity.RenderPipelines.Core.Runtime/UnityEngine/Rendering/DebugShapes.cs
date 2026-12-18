namespace UnityEngine.Rendering;

[Token(Token = "0x2000094")]
public class DebugShapes
{
	[Token(Token = "0x40001F6")]
	private static DebugShapes s_Instance; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001F7")]
	private Mesh m_sphereMesh; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001F8")]
	private Mesh m_boxMesh; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001F9")]
	private Mesh m_coneMesh; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001FA")]
	private Mesh m_pyramidMesh; //Field offset: 0x28

	[Token(Token = "0x17000062")]
	public static DebugShapes instance
	{
		[Address(RVA = "0x18F2CC8", Offset = "0x18F2CC8", Length = "0x78")]
		[Token(Token = "0x60005E0")]
		 get { } //Length: 120
	}

	[Address(RVA = "0x18F2D40", Offset = "0x18F2D40", Length = "0x8")]
	[Token(Token = "0x60005EC")]
	public DebugShapes() { }

	[Address(RVA = "0x18F3440", Offset = "0x18F3440", Length = "0x748")]
	[Token(Token = "0x60005E2")]
	private void BuildBox(ref Mesh outputMesh, float length, float width, float height) { }

	[Address(RVA = "0x18F3B88", Offset = "0x18F3B88", Length = "0x918")]
	[Token(Token = "0x60005E3")]
	private void BuildCone(ref Mesh outputMesh, float height, float topRadius, float bottomRadius, int nbSides) { }

	[Address(RVA = "0x18F4990", Offset = "0x18F4990", Length = "0x94")]
	[Token(Token = "0x60005E8")]
	public Mesh BuildCustomSphereMesh(float radius, uint longSubdiv, uint latSubdiv) { }

	[Address(RVA = "0x18F44A0", Offset = "0x18F44A0", Length = "0x2F8")]
	[Token(Token = "0x60005E4")]
	private void BuildPyramid(ref Mesh outputMesh, float width, float height, float depth) { }

	[Address(RVA = "0x18F4798", Offset = "0x18F4798", Length = "0xF0")]
	[Token(Token = "0x60005E5")]
	private void BuildShapes() { }

	[Address(RVA = "0x18F2D48", Offset = "0x18F2D48", Length = "0x6F8")]
	[Token(Token = "0x60005E1")]
	private void BuildSphere(ref Mesh outputMesh, float radius, uint longSubdiv, uint latSubdiv) { }

	[Address(RVA = "0x18F2CC8", Offset = "0x18F2CC8", Length = "0x78")]
	[Token(Token = "0x60005E0")]
	public static DebugShapes get_instance() { }

	[Address(RVA = "0x18F4888", Offset = "0x18F4888", Length = "0xF0")]
	[Token(Token = "0x60005E6")]
	private void RebuildResources() { }

	[Address(RVA = "0x18F4A24", Offset = "0x18F4A24", Length = "0x18")]
	[Token(Token = "0x60005E9")]
	public Mesh RequestBoxMesh() { }

	[Address(RVA = "0x18F4A3C", Offset = "0x18F4A3C", Length = "0x18")]
	[Token(Token = "0x60005EA")]
	public Mesh RequestConeMesh() { }

	[Address(RVA = "0x18F4A54", Offset = "0x18F4A54", Length = "0x18")]
	[Token(Token = "0x60005EB")]
	public Mesh RequestPyramidMesh() { }

	[Address(RVA = "0x18F4978", Offset = "0x18F4978", Length = "0x18")]
	[Token(Token = "0x60005E7")]
	public Mesh RequestSphereMesh() { }

}

