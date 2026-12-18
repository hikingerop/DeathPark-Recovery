namespace UnityEngine.UIElements;

[NativeContainer]
[Token(Token = "0x20002AC")]
public struct MeshGenerationNode
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000ACF")]
	private UnsafeMeshGenerationNode m_UnsafeNode; //Field offset: 0x0

	[Address(RVA = "0x1CC4CC8", Offset = "0x1CC4CC8", Length = "0x8")]
	[Token(Token = "0x60012A1")]
	internal static void Create(GCHandle handle, out MeshGenerationNode node) { }

	[Address(RVA = "0x1CC4CD0", Offset = "0x1CC4CD0", Length = "0x20")]
	[Token(Token = "0x60012A2")]
	internal Entry GetParentEntry() { }

}

