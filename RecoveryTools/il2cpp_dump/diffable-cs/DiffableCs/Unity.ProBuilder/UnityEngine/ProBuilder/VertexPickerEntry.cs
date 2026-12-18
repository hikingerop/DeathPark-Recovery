namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000068")]
internal struct VertexPickerEntry
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000215")]
	public ProBuilderMesh mesh; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000216")]
	public int vertex; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000217")]
	public float screenDistance; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000218")]
	public Vector3 worldPosition; //Field offset: 0x10

}

