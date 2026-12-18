namespace UnityEngine.UIElements;

[Token(Token = "0x20002A8")]
public class MeshWriteData
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000AB8")]
	internal NativeSlice<Vertex> m_Vertices; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000AB9")]
	internal NativeSlice<UInt16> m_Indices; //Field offset: 0x20
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000ABA")]
	internal int currentIndex; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000ABB")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal int currentVertex; //Field offset: 0x34

	[Address(RVA = "0x1CC4330", Offset = "0x1CC4330", Length = "0x8")]
	[Token(Token = "0x6001287")]
	internal MeshWriteData() { }

}

