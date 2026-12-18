namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000025")]
internal sealed class FaceRebuildData
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000084")]
	public Face face; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000085")]
	public List<Vertex> vertices; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000086")]
	public List<Int32> sharedIndexes; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000087")]
	public List<Int32> sharedIndexesUV; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000088")]
	private int _appliedOffset; //Field offset: 0x30

	[Address(RVA = "0x17FB430", Offset = "0x17FB430", Length = "0x8")]
	[Token(Token = "0x600010D")]
	public FaceRebuildData() { }

	[Address(RVA = "0x17FADB8", Offset = "0x17FADB8", Length = "0x17C")]
	[Token(Token = "0x600010B")]
	public static void Apply(IEnumerable<FaceRebuildData> newFaces, ProBuilderMesh mesh, List<Vertex> vertices = null, List<Face> faces = null) { }

	[Address(RVA = "0x17FAF34", Offset = "0x17FAF34", Length = "0x4FC")]
	[Token(Token = "0x600010C")]
	public static void Apply(IEnumerable<FaceRebuildData> newFaces, List<Vertex> vertices, List<Face> faces, Dictionary<Int32, Int32> sharedVertexLookup, Dictionary<Int32, Int32> sharedTextureLookup = null) { }

	[Address(RVA = "0x17FACE8", Offset = "0x17FACE8", Length = "0x8")]
	[Token(Token = "0x6000109")]
	public int Offset() { }

	[Address(RVA = "0x17FACF0", Offset = "0x17FACF0", Length = "0xC8")]
	[Token(Token = "0x600010A")]
	public virtual string ToString() { }

}

