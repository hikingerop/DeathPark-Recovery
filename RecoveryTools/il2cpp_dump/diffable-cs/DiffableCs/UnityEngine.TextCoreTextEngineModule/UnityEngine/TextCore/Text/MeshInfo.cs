namespace UnityEngine.TextCore.Text;

[Token(Token = "0x2000027")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
internal struct MeshInfo
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000C3")]
	public int vertexCount; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40000C4")]
	public TextCoreVertex[] vertexData; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000C5")]
	public Material material; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Ignore]
	[Token(Token = "0x40000C6")]
	public int vertexBufferSize; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Ignore]
	[Token(Token = "0x40000C7")]
	public bool applySDF; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000C8")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal GlyphRenderMode glyphRenderMode; //Field offset: 0x20

	[Address(RVA = "0x1AD29D0", Offset = "0x1AD29D0", Length = "0x98")]
	[Token(Token = "0x6000065")]
	public MeshInfo(int size, bool isIMGUI) { }

	[Address(RVA = "0x1AD2ADC", Offset = "0x1AD2ADC", Length = "0x40")]
	[Token(Token = "0x6000067")]
	internal void Clear(bool uploadChanges) { }

	[Address(RVA = "0x1AD2B1C", Offset = "0x1AD2B1C", Length = "0x48")]
	[Token(Token = "0x6000068")]
	internal void ClearUnusedVertices() { }

	[Address(RVA = "0x1AD2A68", Offset = "0x1AD2A68", Length = "0x74")]
	[Token(Token = "0x6000066")]
	internal void ResizeMeshInfo(int size, bool isIMGUI) { }

}

