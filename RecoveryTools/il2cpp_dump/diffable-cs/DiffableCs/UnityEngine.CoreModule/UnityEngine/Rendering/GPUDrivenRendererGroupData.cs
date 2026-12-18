namespace UnityEngine.Rendering;

[Token(Token = "0x2000363")]
internal struct GPUDrivenRendererGroupData
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B19")]
	public NativeArray<Int32> rendererGroupID; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B1A")]
	public NativeArray<Bounds> localBounds; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000B1B")]
	public NativeArray<Vector4> lightmapScaleOffset; //Field offset: 0x20
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000B1C")]
	public NativeArray<Int32> gameObjectLayer; //Field offset: 0x30
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000B1D")]
	public NativeArray<UInt32> renderingLayerMask; //Field offset: 0x40
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000B1E")]
	public NativeArray<Int32> lodGroupID; //Field offset: 0x50
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000B1F")]
	public NativeArray<Int32> lightmapIndex; //Field offset: 0x60
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000B20")]
	public NativeArray<GPUDrivenPackedRendererData> packedRendererData; //Field offset: 0x70
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000B21")]
	public NativeArray<Int32> rendererPriority; //Field offset: 0x80
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000B22")]
	public NativeArray<Int32> meshIndex; //Field offset: 0x90
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000B23")]
	public NativeArray<Int16> subMeshStartIndex; //Field offset: 0xA0
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000B24")]
	public NativeArray<Int32> materialsOffset; //Field offset: 0xB0
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000B25")]
	public NativeArray<Int16> materialsCount; //Field offset: 0xC0
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000B26")]
	public NativeArray<Int32> instancesOffset; //Field offset: 0xD0
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x4000B27")]
	public NativeArray<Int32> instancesCount; //Field offset: 0xE0
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x4000B28")]
	public NativeArray<GPUDrivenRendererEditorData> editorData; //Field offset: 0xF0
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x4000B29")]
	public NativeArray<Int32> invalidRendererGroupID; //Field offset: 0x100
	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x4000B2A")]
	public NativeArray<Matrix4x4> localToWorldMatrix; //Field offset: 0x110
	[FieldOffset(Offset = "0x120")]
	[Token(Token = "0x4000B2B")]
	public NativeArray<Matrix4x4> prevLocalToWorldMatrix; //Field offset: 0x120
	[FieldOffset(Offset = "0x130")]
	[Token(Token = "0x4000B2C")]
	public NativeArray<Int32> rendererGroupIndex; //Field offset: 0x130
	[FieldOffset(Offset = "0x140")]
	[Token(Token = "0x4000B2D")]
	public NativeArray<Int32> meshID; //Field offset: 0x140
	[FieldOffset(Offset = "0x150")]
	[Token(Token = "0x4000B2E")]
	public NativeArray<Int16> subMeshCount; //Field offset: 0x150
	[FieldOffset(Offset = "0x160")]
	[Token(Token = "0x4000B2F")]
	public NativeArray<Int32> subMeshDescOffset; //Field offset: 0x160
	[FieldOffset(Offset = "0x170")]
	[Token(Token = "0x4000B30")]
	public NativeArray<SubMeshDescriptor> subMeshDesc; //Field offset: 0x170
	[FieldOffset(Offset = "0x180")]
	[Token(Token = "0x4000B31")]
	public NativeArray<Int32> materialIndex; //Field offset: 0x180
	[FieldOffset(Offset = "0x190")]
	[Token(Token = "0x4000B32")]
	public NativeArray<Int32> materialID; //Field offset: 0x190
	[FieldOffset(Offset = "0x1A0")]
	[Token(Token = "0x4000B33")]
	public NativeArray<GPUDrivenPackedMaterialData> packedMaterialData; //Field offset: 0x1A0
	[FieldOffset(Offset = "0x1B0")]
	[Token(Token = "0x4000B34")]
	public NativeArray<Int32> materialFilterFlags; //Field offset: 0x1B0

}

