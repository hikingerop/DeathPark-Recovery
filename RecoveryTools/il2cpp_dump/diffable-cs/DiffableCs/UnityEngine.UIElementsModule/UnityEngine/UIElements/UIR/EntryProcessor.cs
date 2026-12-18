namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x2000521")]
internal class EntryProcessor
{
	[Token(Token = "0x2000522")]
	private struct MaskMesh
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400110F")]
		public NativeSlice<Vertex> vertices; //Field offset: 0x0
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001110")]
		public NativeSlice<UInt16> indices; //Field offset: 0x10
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001111")]
		public int indexOffset; //Field offset: 0x20

	}

	[Token(Token = "0x400110B")]
	private static Material s_blitMaterial_LinearToGamma; //Field offset: 0x0
	[Token(Token = "0x400110C")]
	private static Material s_blitMaterial_GammaToLinear; //Field offset: 0x8
	[Token(Token = "0x400110D")]
	private static Material s_blitMaterial_NoChange; //Field offset: 0x10
	[Token(Token = "0x400110E")]
	private static Shader s_blitShader; //Field offset: 0x18
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40010E5")]
	private EntryPreProcessor m_PreProcessor; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40010E6")]
	private RenderChain m_RenderChain; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40010E7")]
	private VisualElement m_CurrentElement; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40010E8")]
	private int m_MaskDepth; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40010E9")]
	private int m_MaskDepthPopped; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40010EA")]
	private int m_MaskDepthPushed; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40010EB")]
	private int m_StencilRef; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40010EC")]
	private int m_StencilRefPopped; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40010ED")]
	private int m_StencilRefPushed; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40010EE")]
	private BMPAlloc m_ClipRectId; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40010EF")]
	private BMPAlloc m_ClipRectIdPopped; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40010F0")]
	private BMPAlloc m_ClipRectIdPushed; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40010F1")]
	private bool m_IsDrawingMask; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40010F2")]
	private Stack<MaskMesh> m_MaskMeshes; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40010F3")]
	private bool m_VertexDataComputed; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x40010F4")]
	private Matrix4x4 m_Transform; //Field offset: 0x6C
	[FieldOffset(Offset = "0xAC")]
	[Token(Token = "0x40010F5")]
	private Color32 m_TransformData; //Field offset: 0xAC
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x40010F6")]
	private Color32 m_OpacityData; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB4")]
	[Token(Token = "0x40010F7")]
	private Color32 m_TextCoreSettingsPage; //Field offset: 0xB4
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x40010F8")]
	private MeshHandle m_Mesh; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x40010F9")]
	private NativeSlice<Vertex> m_Verts; //Field offset: 0xC0
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x40010FA")]
	private NativeSlice<UInt16> m_Indices; //Field offset: 0xD0
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x40010FB")]
	private ushort m_IndexOffset; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE4")]
	[Token(Token = "0x40010FC")]
	private int m_AllocVertexCount; //Field offset: 0xE4
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x40010FD")]
	private int m_AllocIndex; //Field offset: 0xE8
	[FieldOffset(Offset = "0xEC")]
	[Token(Token = "0x40010FE")]
	private int m_VertsFilled; //Field offset: 0xEC
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x40010FF")]
	private int m_IndicesFilled; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF4")]
	[Token(Token = "0x4001100")]
	private VertexFlags m_RenderType; //Field offset: 0xF4
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x4001101")]
	private bool m_RemapUVs; //Field offset: 0xF8
	[FieldOffset(Offset = "0xFC")]
	[Token(Token = "0x4001102")]
	private Rect m_AtlasRect; //Field offset: 0xFC
	[FieldOffset(Offset = "0x10C")]
	[Token(Token = "0x4001103")]
	private int m_GradientSettingIndexOffset; //Field offset: 0x10C
	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x4001104")]
	private bool m_IsTail; //Field offset: 0x110
	[FieldOffset(Offset = "0x118")]
	[Token(Token = "0x4001105")]
	private RenderChainCommand m_FirstCommand; //Field offset: 0x118
	[FieldOffset(Offset = "0x120")]
	[Token(Token = "0x4001106")]
	private RenderChainCommand m_LastCommand; //Field offset: 0x120
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x128")]
	[Token(Token = "0x4001107")]
	private RenderChainCommand <firstHeadCommand>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x130")]
	[Token(Token = "0x4001108")]
	private RenderChainCommand <lastHeadCommand>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x138")]
	[Token(Token = "0x4001109")]
	private RenderChainCommand <firstTailCommand>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x140")]
	[Token(Token = "0x400110A")]
	private RenderChainCommand <lastTailCommand>k__BackingField; //Field offset: 0x140

	[Token(Token = "0x1700097E")]
	public private RenderChainCommand firstHeadCommand
	{
		[Address(RVA = "0x1BCAB1C", Offset = "0x1BCAB1C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60024B9")]
		 get { } //Length: 8
		[Address(RVA = "0x1BCAB24", Offset = "0x1BCAB24", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60024BA")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000980")]
	public private RenderChainCommand firstTailCommand
	{
		[Address(RVA = "0x1BCAB3C", Offset = "0x1BCAB3C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60024BD")]
		 get { } //Length: 8
		[Address(RVA = "0x1BCAB44", Offset = "0x1BCAB44", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60024BE")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700097F")]
	public private RenderChainCommand lastHeadCommand
	{
		[Address(RVA = "0x1BCAB2C", Offset = "0x1BCAB2C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60024BB")]
		 get { } //Length: 8
		[Address(RVA = "0x1BCAB34", Offset = "0x1BCAB34", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60024BC")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000981")]
	public private RenderChainCommand lastTailCommand
	{
		[Address(RVA = "0x1BCAB4C", Offset = "0x1BCAB4C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60024BF")]
		 get { } //Length: 8
		[Address(RVA = "0x1BCAB54", Offset = "0x1BCAB54", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60024C0")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1BCCB70", Offset = "0x1BCCB70", Length = "0x184")]
	[Token(Token = "0x60024CF")]
	public EntryProcessor() { }

	[Address(RVA = "0x1BCC85C", Offset = "0x1BCC85C", Length = "0x40")]
	[Token(Token = "0x60024C9")]
	private void AppendCommand(RenderChainCommand next) { }

	[Address(RVA = "0x1BCADAC", Offset = "0x1BCADAC", Length = "0x38")]
	[Token(Token = "0x60024C2")]
	public void ClearReferences() { }

	[Address(RVA = "0x1BCC98C", Offset = "0x1BCC98C", Length = "0x1E4")]
	[Token(Token = "0x60024CD")]
	private static Material CreateBlitShader(float colorConversion) { }

	[Address(RVA = "0x1BCC7E0", Offset = "0x1BCC7E0", Length = "0x7C")]
	[Token(Token = "0x60024C8")]
	private RenderChainCommand CreateMeshDrawCommand(MeshHandle mesh, int indexCount, int indexOffset, Material material, TextureId texture) { }

	[Address(RVA = "0x1BCC0A8", Offset = "0x1BCC0A8", Length = "0x3CC")]
	[Token(Token = "0x60024C7")]
	private void DrawReverseMask() { }

	[Address(RVA = "0x1BCAB1C", Offset = "0x1BCAB1C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60024B9")]
	public RenderChainCommand get_firstHeadCommand() { }

	[Address(RVA = "0x1BCAB3C", Offset = "0x1BCAB3C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60024BD")]
	public RenderChainCommand get_firstTailCommand() { }

	[Address(RVA = "0x1BCAB2C", Offset = "0x1BCAB2C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60024BB")]
	public RenderChainCommand get_lastHeadCommand() { }

	[Address(RVA = "0x1BCAB4C", Offset = "0x1BCAB4C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60024BF")]
	public RenderChainCommand get_lastTailCommand() { }

	[Address(RVA = "0x1BCC474", Offset = "0x1BCC474", Length = "0x218")]
	[Token(Token = "0x60024CE")]
	private static Material GetBlitMaterial(RenderTargetMode mode) { }

	[Address(RVA = "0x1BCAB5C", Offset = "0x1BCAB5C", Length = "0x250")]
	[Token(Token = "0x60024C1")]
	public void Init(Entry root, RenderChain renderChain, VisualElement ve) { }

	[Address(RVA = "0x1BCAE44", Offset = "0x1BCAE44", Length = "0x138")]
	[Token(Token = "0x60024CA")]
	private void ProcessFirstAlloc(List<AllocSize> allocList, ref MeshHandle mesh) { }

	[Address(RVA = "0x1BCADE4", Offset = "0x1BCADE4", Length = "0x60")]
	[Token(Token = "0x60024C3")]
	public void ProcessHead() { }

	[Address(RVA = "0x1BCBA18", Offset = "0x1BCBA18", Length = "0x690")]
	[Token(Token = "0x60024C6")]
	private void ProcessMeshEntry(Entry entry, TextureId textureId) { }

	[Address(RVA = "0x1BCC68C", Offset = "0x1BCC68C", Length = "0x154")]
	[Token(Token = "0x60024CB")]
	private void ProcessNextAlloc() { }

	[Address(RVA = "0x1BCAF7C", Offset = "0x1BCAF7C", Length = "0x994")]
	[Token(Token = "0x60024C5")]
	private void ProcessRange(int first, int last) { }

	[Address(RVA = "0x1BCB910", Offset = "0x1BCB910", Length = "0x108")]
	[Token(Token = "0x60024C4")]
	public void ProcessTail() { }

	[Address(RVA = "0x1BCAB24", Offset = "0x1BCAB24", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60024BA")]
	private void set_firstHeadCommand(RenderChainCommand value) { }

	[Address(RVA = "0x1BCAB44", Offset = "0x1BCAB44", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60024BE")]
	private void set_firstTailCommand(RenderChainCommand value) { }

	[Address(RVA = "0x1BCAB34", Offset = "0x1BCAB34", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60024BC")]
	private void set_lastHeadCommand(RenderChainCommand value) { }

	[Address(RVA = "0x1BCAB54", Offset = "0x1BCAB54", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60024C0")]
	private void set_lastTailCommand(RenderChainCommand value) { }

	[Address(RVA = "0x1BCC89C", Offset = "0x1BCC89C", Length = "0xF0")]
	[Token(Token = "0x60024CC")]
	private static void UpdateOrAllocate(ref MeshHandle data, int vertexCount, int indexCount, UIRenderDevice device, out NativeSlice<Vertex>& verts, out NativeSlice<UInt16>& indices, out ushort indexOffset, ref ChainBuilderStats stats) { }

}

