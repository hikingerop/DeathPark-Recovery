namespace UnityEngine.UIElements;

[Token(Token = "0x20002AD")]
internal struct UnsafeMeshGenerationNode
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000AD0")]
	private GCHandle m_Handle; //Field offset: 0x0

	[Address(RVA = "0x1CC4DD0", Offset = "0x1CC4DD0", Length = "0x8")]
	[Token(Token = "0x60012A4")]
	internal static void Create(GCHandle handle, out UnsafeMeshGenerationNode node) { }

	[Address(RVA = "0x1CC4F50", Offset = "0x1CC4F50", Length = "0x54")]
	[Token(Token = "0x60012A7")]
	internal void DrawGradientsInternal(NativeSlice<Vertex> vertices, NativeSlice<UInt16> indices, VectorImage gradientsOwner) { }

	[Address(RVA = "0x1CC4DD8", Offset = "0x1CC4DD8", Length = "0x58")]
	[Token(Token = "0x60012A5")]
	public void DrawMesh(NativeSlice<Vertex> vertices, NativeSlice<UInt16> indices, Texture texture = null) { }

	[Address(RVA = "0x1CC4EEC", Offset = "0x1CC4EEC", Length = "0x64")]
	[Token(Token = "0x60012A6")]
	internal void DrawMeshInternal(NativeSlice<Vertex> vertices, NativeSlice<UInt16> indices, Texture texture = null, bool skipAtlas = false) { }

	[Address(RVA = "0x1CC4CF0", Offset = "0x1CC4CF0", Length = "0xE0")]
	[Token(Token = "0x60012A3")]
	private MeshGenerationNodeImpl GetManaged() { }

	[Address(RVA = "0x1CC5090", Offset = "0x1CC5090", Length = "0x20")]
	[Token(Token = "0x60012A8")]
	internal Entry GetParentEntry() { }

}

