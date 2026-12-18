namespace UnityEngine.Rendering.PostProcessing;

[Preserve]
[Token(Token = "0x2000032")]
internal sealed class MultiScaleVO : IAmbientOcclusionMethod
{
	[Token(Token = "0x2000033")]
	public enum MipLevel
	{
		Original = 0,
		L1 = 1,
		L2 = 2,
		L3 = 3,
		L4 = 4,
		L5 = 5,
		L6 = 6,
	}

	[Token(Token = "0x2000034")]
	private enum Pass
	{
		DepthCopy = 0,
		CompositionDeferred = 1,
		CompositionForward = 2,
		DebugOverlay = 3,
	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000C7")]
	private readonly Single[] m_SampleThickness; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000C8")]
	private readonly Single[] m_InvThicknessTable; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000C9")]
	private readonly Single[] m_SampleWeightTable; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000CA")]
	private readonly Int32[] m_Widths; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000CB")]
	private readonly Int32[] m_Heights; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000CC")]
	private readonly Int32[] m_ScaledWidths; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000CD")]
	private readonly Int32[] m_ScaledHeights; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000CE")]
	private AmbientOcclusion m_Settings; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40000CF")]
	private PropertySheet m_PropertySheet; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40000D0")]
	private PostProcessResources m_Resources; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40000D1")]
	private RenderTexture m_AmbientOnlyAO; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40000D2")]
	private RenderTextureFormat m_R8Format; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x40000D3")]
	private RenderTextureFormat m_R16Format; //Field offset: 0x6C
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40000D4")]
	private bool float4Texture; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40000D5")]
	private readonly RenderTargetIdentifier[] m_MRT; //Field offset: 0x78

	[Address(RVA = "0x17AD0CC", Offset = "0x17AD0CC", Length = "0x380")]
	[Token(Token = "0x600005F")]
	public MultiScaleVO(AmbientOcclusion settings) { }

	[Address(RVA = "0x17B6C14", Offset = "0x17B6C14", Length = "0x13C")]
	[Token(Token = "0x6000062")]
	private void Alloc(CommandBuffer cmd, int id, MipLevel size, RenderTextureFormat format, bool uav, bool dynamicScale) { }

	[Address(RVA = "0x17B6D50", Offset = "0x17B6D50", Length = "0x140")]
	[Token(Token = "0x6000063")]
	private void AllocArray(CommandBuffer cmd, int id, MipLevel size, RenderTextureFormat format, bool uav, bool dynamicScale) { }

	[Address(RVA = "0x17B6F18", Offset = "0x17B6F18", Length = "0x60")]
	[Token(Token = "0x6000066")]
	private float CalculateTanHalfFovHeight(Camera camera) { }

	[Address(RVA = "0x17B6EAC", Offset = "0x17B6EAC", Length = "0x6C")]
	[Token(Token = "0x6000065")]
	private Vector4 CalculateZBufferParams(Camera camera) { }

	[Address(RVA = "0x17B92D0", Offset = "0x17B92D0", Length = "0x208")]
	[Token(Token = "0x6000070")]
	private void CheckAOTexture(PostProcessRenderContext context) { }

	[Address(RVA = "0x17B994C", Offset = "0x17B994C", Length = "0x1A0")]
	[Token(Token = "0x6000074")]
	public override void CompositeAmbientOnly(PostProcessRenderContext context) { }

	[Address(RVA = "0x17B702C", Offset = "0x17B702C", Length = "0x724")]
	[Token(Token = "0x6000069")]
	public void GenerateAOMap(CommandBuffer cmd, Camera camera, RenderTargetIdentifier destination, Nullable<RenderTargetIdentifier> depthMap, bool invert, bool isMSAA) { }

	[Address(RVA = "0x17B6C04", Offset = "0x17B6C04", Length = "0x8")]
	[Token(Token = "0x6000060")]
	public override DepthTextureMode GetCameraFlags() { }

	[Address(RVA = "0x17B6F78", Offset = "0x17B6F78", Length = "0x58")]
	[Token(Token = "0x6000067")]
	private Vector2 GetSize(MipLevel mip) { }

	[Address(RVA = "0x17B6FD0", Offset = "0x17B6FD0", Length = "0x5C")]
	[Token(Token = "0x6000068")]
	private Vector3 GetSizeArray(MipLevel mip) { }

	[Address(RVA = "0x17B91E8", Offset = "0x17B91E8", Length = "0xE8")]
	[Token(Token = "0x600006F")]
	private void PreparePropertySheet(PostProcessRenderContext context) { }

	[Address(RVA = "0x17B7750", Offset = "0x17B7750", Length = "0x5A4")]
	[Token(Token = "0x600006A")]
	private void PushAllocCommands(CommandBuffer cmd, bool isMSAA, Camera camera) { }

	[Address(RVA = "0x17B94D8", Offset = "0x17B94D8", Length = "0x84")]
	[Token(Token = "0x6000071")]
	private void PushDebug(PostProcessRenderContext context) { }

	[Address(RVA = "0x17B7CF4", Offset = "0x17B7CF4", Length = "0x7B8")]
	[Token(Token = "0x600006B")]
	private void PushDownsampleCommands(CommandBuffer cmd, Camera camera, Nullable<RenderTargetIdentifier> depthMap, bool isMSAA) { }

	[Address(RVA = "0x17B9014", Offset = "0x17B9014", Length = "0x1D4")]
	[Token(Token = "0x600006E")]
	private void PushReleaseCommands(CommandBuffer cmd) { }

	[Address(RVA = "0x17B84AC", Offset = "0x17B84AC", Length = "0x5D8")]
	[Token(Token = "0x600006C")]
	private void PushRenderCommands(CommandBuffer cmd, int source, int destination, Vector3 sourceSize, float tanHalfFovH, bool isMSAA) { }

	[Address(RVA = "0x17B8A84", Offset = "0x17B8A84", Length = "0x590")]
	[Token(Token = "0x600006D")]
	private void PushUpsampleCommands(CommandBuffer cmd, int lowResDepth, int interleavedAO, int highResDepth, Nullable<Int32> highResAO, RenderTargetIdentifier dest, Vector3 lowResDepthSize, Vector2 highResDepthSize, bool isMSAA, bool invert = false) { }

	[Address(RVA = "0x17B6E90", Offset = "0x17B6E90", Length = "0x1C")]
	[Token(Token = "0x6000064")]
	private void Release(CommandBuffer cmd, int id) { }

	[Address(RVA = "0x17B9AEC", Offset = "0x17B9AEC", Length = "0x64")]
	[Token(Token = "0x6000075")]
	public override void Release() { }

	[Address(RVA = "0x17B955C", Offset = "0x17B955C", Length = "0x2EC")]
	[Token(Token = "0x6000072")]
	public override void RenderAfterOpaque(PostProcessRenderContext context) { }

	[Address(RVA = "0x17B9848", Offset = "0x17B9848", Length = "0x104")]
	[Token(Token = "0x6000073")]
	public override void RenderAmbientOnly(PostProcessRenderContext context) { }

	[Address(RVA = "0x17B6C0C", Offset = "0x17B6C0C", Length = "0x8")]
	[Token(Token = "0x6000061")]
	public void SetResources(PostProcessResources resources) { }

}

