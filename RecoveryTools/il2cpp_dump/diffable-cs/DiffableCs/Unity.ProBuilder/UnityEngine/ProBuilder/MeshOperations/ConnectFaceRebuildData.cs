namespace UnityEngine.ProBuilder.MeshOperations;

[Token(Token = "0x20000A2")]
internal sealed class ConnectFaceRebuildData
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002CE")]
	public FaceRebuildData faceRebuildData; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002CF")]
	public List<Int32> newVertexIndexes; //Field offset: 0x18

	[Address(RVA = "0x1858108", Offset = "0x1858108", Length = "0x2C")]
	[Token(Token = "0x6000508")]
	public ConnectFaceRebuildData(FaceRebuildData faceRebuildData, List<Int32> newVertexIndexes) { }

}

