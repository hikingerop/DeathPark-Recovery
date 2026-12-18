namespace UnityEngine.Rendering;

[Token(Token = "0x200035F")]
[UsedByNativeCode]
internal struct GPUDrivenRendererGroupDataNative
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000AE4")]
	public Int32* rendererGroupID; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000AE5")]
	public Bounds* localBounds; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000AE6")]
	public Vector4* lightmapScaleOffset; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000AE7")]
	public Int32* gameObjectLayer; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000AE8")]
	public UInt32* renderingLayerMask; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000AE9")]
	public Int32* lodGroupID; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000AEA")]
	public MotionVectorGenerationMode* motionVecGenMode; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000AEB")]
	public GPUDrivenPackedRendererData* packedRendererData; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000AEC")]
	public Int32* rendererPriority; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000AED")]
	public Int32* meshIndex; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000AEE")]
	public Int16* subMeshStartIndex; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000AEF")]
	public Int32* materialsOffset; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000AF0")]
	public Int16* materialsCount; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000AF1")]
	public Int32* instancesOffset; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000AF2")]
	public Int32* instancesCount; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000AF3")]
	public GPUDrivenRendererEditorData* editorData; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000AF4")]
	public int rendererGroupCount; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000AF5")]
	public Int32* invalidRendererGroupID; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000AF6")]
	public int invalidRendererGroupIDCount; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000AF7")]
	public Matrix4x4* localToWorldMatrix; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000AF8")]
	public Matrix4x4* prevLocalToWorldMatrix; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000AF9")]
	public Int32* rendererGroupIndex; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000AFA")]
	public int instanceCount; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000AFB")]
	public Int32* meshID; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000AFC")]
	public Int16* subMeshCount; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000AFD")]
	public Int32* subMeshDescOffset; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000AFE")]
	public int meshCount; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x4000AFF")]
	public SubMeshDescriptor* subMeshDesc; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x4000B00")]
	public int subMeshDescCount; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x4000B01")]
	public Int32* materialIndex; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x4000B02")]
	public int materialIndexCount; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x4000B03")]
	public Int32* materialID; //Field offset: 0xF8
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x4000B04")]
	public GPUDrivenPackedMaterialData* packedMaterialData; //Field offset: 0x100
	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x4000B05")]
	public Int32* materialFilterFlags; //Field offset: 0x108
	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x4000B06")]
	public int materialCount; //Field offset: 0x110

}

