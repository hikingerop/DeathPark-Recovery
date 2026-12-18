namespace UnityEngine.Rendering.RendererUtils;

[Token(Token = "0x200036D")]
public struct RendererListDesc
{
	[Token(Token = "0x4000B6C")]
	private static readonly ShaderTagId s_EmptyName; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000B5C")]
	public SortingCriteria sortingCriteria; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000B5D")]
	public PerObjectData rendererConfiguration; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000B5E")]
	public RenderQueueRange renderQueueRange; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B5F")]
	public Nullable<RenderStateBlock> stateBlock; //Field offset: 0x10
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000B60")]
	public Shader overrideShader; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000B61")]
	public Material overrideMaterial; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000B62")]
	public bool excludeObjectMotionVectors; //Field offset: 0x90
	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x4000B63")]
	public int layerMask; //Field offset: 0x94
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000B64")]
	public uint renderingLayerMask; //Field offset: 0x98
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x4000B65")]
	private uint <batchLayerMask>k__BackingField; //Field offset: 0x9C
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000B66")]
	public int overrideMaterialPassIndex; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x4000B67")]
	public int overrideShaderPassIndex; //Field offset: 0xA4
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000B68")]
	private CullingResults <cullingResult>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000B69")]
	private Camera <camera>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000B6A")]
	private ShaderTagId <passName>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000B6B")]
	private ShaderTagId[] <passNames>k__BackingField; //Field offset: 0xC8

	[Token(Token = "0x170002E3")]
	public uint batchLayerMask
	{
		[Address(RVA = "0x1A6D444", Offset = "0x1A6D444", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x60012AF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002E5")]
	internal Camera camera
	{
		[Address(RVA = "0x1A6D458", Offset = "0x1A6D458", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x60012B1")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170002E4")]
	internal CullingResults cullingResult
	{
		[Address(RVA = "0x1A6D44C", Offset = "0x1A6D44C", Length = "0xC")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x60012B0")]
		internal get { } //Length: 12
	}

	[Token(Token = "0x170002E6")]
	internal ShaderTagId passName
	{
		[Address(RVA = "0x1A6D460", Offset = "0x1A6D460", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x60012B2")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170002E7")]
	internal ShaderTagId[] passNames
	{
		[Address(RVA = "0x1A6D468", Offset = "0x1A6D468", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x60012B3")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1A6DCF8", Offset = "0x1A6DCF8", Length = "0x68")]
	[Token(Token = "0x60012B6")]
	private static RendererListDesc() { }

	[Address(RVA = "0x1A6D588", Offset = "0x1A6D588", Length = "0x770")]
	[Token(Token = "0x60012B5")]
	public static RendererListParams ConvertToParameters(in RendererListDesc desc) { }

	[Address(RVA = "0x1A6D444", Offset = "0x1A6D444", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x60012AF")]
	public uint get_batchLayerMask() { }

	[Address(RVA = "0x1A6D458", Offset = "0x1A6D458", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x60012B1")]
	internal Camera get_camera() { }

	[Address(RVA = "0x1A6D44C", Offset = "0x1A6D44C", Length = "0xC")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x60012B0")]
	internal CullingResults get_cullingResult() { }

	[Address(RVA = "0x1A6D460", Offset = "0x1A6D460", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x60012B2")]
	internal ShaderTagId get_passName() { }

	[Address(RVA = "0x1A6D468", Offset = "0x1A6D468", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x60012B3")]
	internal ShaderTagId[] get_passNames() { }

	[Address(RVA = "0x1A6D470", Offset = "0x1A6D470", Length = "0x118")]
	[Token(Token = "0x60012B4")]
	public bool IsValid() { }

}

