namespace UnityEngine.UIElements;

[NativeContainer]
[NativeContainerIsReadOnly]
[Token(Token = "0x20002B5")]
public struct TempMeshAllocator
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000AF1")]
	private GCHandle m_Handle; //Field offset: 0x0

	[Address(RVA = "0x1CC5EE8", Offset = "0x1CC5EE8", Length = "0x154")]
	[Token(Token = "0x60012EB")]
	public void AllocateTempMesh(int vertexCount, int indexCount, out NativeSlice<Vertex>& vertices, out NativeSlice<UInt16>& indices) { }

	[Address(RVA = "0x1CC6FBC", Offset = "0x1CC6FBC", Length = "0x8")]
	[Token(Token = "0x60012EA")]
	internal static void Create(GCHandle handle, out TempMeshAllocator allocator) { }

}

