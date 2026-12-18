namespace UnityEngine.Experimental.Rendering;

[Token(Token = "0x2000012")]
public class XRPass
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000055")]
	private readonly List<XRView> m_Views; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000056")]
	private readonly XROcclusionMesh m_OcclusionMesh; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000057")]
	private bool <copyDepth>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x21")]
	[Token(Token = "0x4000058")]
	private bool <hasMotionVectorPass>k__BackingField; //Field offset: 0x21
	[CompilerGenerated]
	[FieldOffset(Offset = "0x22")]
	[Token(Token = "0x4000059")]
	private bool <spaceWarpRightHandedNDC>k__BackingField; //Field offset: 0x22
	[CompilerGenerated]
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400005A")]
	private int <multipassId>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400005B")]
	private int <cullingPassId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400005C")]
	private RenderTargetIdentifier <renderTarget>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400005D")]
	private RenderTextureDescriptor <renderTargetDesc>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400005E")]
	private RenderTargetIdentifier <motionVectorRenderTarget>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x400005F")]
	private RenderTextureDescriptor <motionVectorRenderTargetDesc>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x4000060")]
	private ScriptableCullingParameters <cullingParams>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x728")]
	[Token(Token = "0x4000061")]
	private IntPtr <foveatedRenderingInfo>k__BackingField; //Field offset: 0x728
	[CompilerGenerated]
	[FieldOffset(Offset = "0x730")]
	[Token(Token = "0x4000062")]
	private float <occlusionMeshScale>k__BackingField; //Field offset: 0x730

	[Token(Token = "0x1700000D")]
	public private bool copyDepth
	{
		[Address(RVA = "0x18DA02C", Offset = "0x18DA02C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000046")]
		 get { } //Length: 8
		[Address(RVA = "0x18DA034", Offset = "0x18DA034", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000047")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000018")]
	public private ScriptableCullingParameters cullingParams
	{
		[Address(RVA = "0x18DA1C8", Offset = "0x18DA1C8", Length = "0x10")]
		[CompilerGenerated]
		[Token(Token = "0x600005A")]
		 get { } //Length: 16
		[Address(RVA = "0x18DA1D8", Offset = "0x18DA1D8", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x600005B")]
		private set { } //Length: 12
	}

	[Token(Token = "0x17000013")]
	public private int cullingPassId
	{
		[Address(RVA = "0x18DA0E8", Offset = "0x18DA0E8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000050")]
		 get { } //Length: 8
		[Address(RVA = "0x18DA0F0", Offset = "0x18DA0F0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000051")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700000B")]
	public bool enabled
	{
		[Address(RVA = "0x18D87AC", Offset = "0x18D87AC", Length = "0x8")]
		[Token(Token = "0x6000044")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700001B")]
	public private IntPtr foveatedRenderingInfo
	{
		[Address(RVA = "0x18DA1E4", Offset = "0x18DA1E4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600005E")]
		 get { } //Length: 8
		[Address(RVA = "0x18DA1EC", Offset = "0x18DA1EC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600005F")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700000E")]
	public private bool hasMotionVectorPass
	{
		[Address(RVA = "0x18DA03C", Offset = "0x18DA03C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000048")]
		 get { } //Length: 8
		[Address(RVA = "0x18DA044", Offset = "0x18DA044", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000049")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000020")]
	public bool hasValidOcclusionMesh
	{
		[Address(RVA = "0x18DA540", Offset = "0x18DA540", Length = "0x20")]
		[Token(Token = "0x6000070")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700001D")]
	public ColorGamut hdrDisplayOutputColorGamut
	{
		[Address(RVA = "0x18DA1FC", Offset = "0x18DA1FC", Length = "0x8")]
		[Token(Token = "0x6000061")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700001E")]
	public HDRDisplayInformation hdrDisplayOutputInformation
	{
		[Address(RVA = "0x18DA204", Offset = "0x18DA204", Length = "0x3C")]
		[Token(Token = "0x6000062")]
		 get { } //Length: 60
	}

	[Token(Token = "0x17000010")]
	public bool isFirstCameraPass
	{
		[Address(RVA = "0x18DA05C", Offset = "0x18DA05C", Length = "0x10")]
		[Token(Token = "0x600004C")]
		 get { } //Length: 16
	}

	[Token(Token = "0x1700001C")]
	public bool isHDRDisplayOutputActive
	{
		[Address(RVA = "0x18DA1F4", Offset = "0x18DA1F4", Length = "0x8")]
		[Token(Token = "0x6000060")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000011")]
	public bool isLastCameraPass
	{
		[Address(RVA = "0x18DA06C", Offset = "0x18DA06C", Length = "0x6C")]
		[Token(Token = "0x600004D")]
		 get { } //Length: 108
	}

	[Token(Token = "0x17000016")]
	public private RenderTargetIdentifier motionVectorRenderTarget
	{
		[Address(RVA = "0x18DA160", Offset = "0x18DA160", Length = "0x14")]
		[CompilerGenerated]
		[Token(Token = "0x6000056")]
		 get { } //Length: 20
		[Address(RVA = "0x18DA174", Offset = "0x18DA174", Length = "0x14")]
		[CompilerGenerated]
		[Token(Token = "0x6000057")]
		private set { } //Length: 20
	}

	[Token(Token = "0x17000017")]
	public private RenderTextureDescriptor motionVectorRenderTargetDesc
	{
		[Address(RVA = "0x18DA188", Offset = "0x18DA188", Length = "0x20")]
		[CompilerGenerated]
		[Token(Token = "0x6000058")]
		 get { } //Length: 32
		[Address(RVA = "0x18DA1A8", Offset = "0x18DA1A8", Length = "0x20")]
		[CompilerGenerated]
		[Token(Token = "0x6000059")]
		private set { } //Length: 32
	}

	[Token(Token = "0x17000012")]
	public private int multipassId
	{
		[Address(RVA = "0x18DA0D8", Offset = "0x18DA0D8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600004E")]
		 get { } //Length: 8
		[Address(RVA = "0x18DA0E0", Offset = "0x18DA0E0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600004F")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700001F")]
	public private float occlusionMeshScale
	{
		[Address(RVA = "0x18DA240", Offset = "0x18DA240", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000063")]
		 get { } //Length: 8
		[Address(RVA = "0x18DA248", Offset = "0x18DA248", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000064")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000014")]
	public private RenderTargetIdentifier renderTarget
	{
		[Address(RVA = "0x18DA0F8", Offset = "0x18DA0F8", Length = "0x14")]
		[CompilerGenerated]
		[Token(Token = "0x6000052")]
		 get { } //Length: 20
		[Address(RVA = "0x18DA10C", Offset = "0x18DA10C", Length = "0x14")]
		[CompilerGenerated]
		[Token(Token = "0x6000053")]
		private set { } //Length: 20
	}

	[Token(Token = "0x17000015")]
	public private RenderTextureDescriptor renderTargetDesc
	{
		[Address(RVA = "0x18DA120", Offset = "0x18DA120", Length = "0x20")]
		[CompilerGenerated]
		[Token(Token = "0x6000054")]
		 get { } //Length: 32
		[Address(RVA = "0x18DA140", Offset = "0x18DA140", Length = "0x20")]
		[CompilerGenerated]
		[Token(Token = "0x6000055")]
		private set { } //Length: 32
	}

	[Token(Token = "0x1700001A")]
	public bool singlePassEnabled
	{
		[Address(RVA = "0x18D9538", Offset = "0x18D9538", Length = "0x18")]
		[Token(Token = "0x600005D")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700000F")]
	public private bool spaceWarpRightHandedNDC
	{
		[Address(RVA = "0x18DA04C", Offset = "0x18DA04C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600004A")]
		 get { } //Length: 8
		[Address(RVA = "0x18DA054", Offset = "0x18DA054", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600004B")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700000C")]
	public bool supportsFoveatedRendering
	{
		[Address(RVA = "0x18DA024", Offset = "0x18DA024", Length = "0x8")]
		[Token(Token = "0x6000045")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000019")]
	public int viewCount
	{
		[Address(RVA = "0x18D8DEC", Offset = "0x18D8DEC", Length = "0x48")]
		[Token(Token = "0x600005C")]
		 get { } //Length: 72
	}

	[Address(RVA = "0x18D9B94", Offset = "0x18D9B94", Length = "0xB4")]
	[Token(Token = "0x6000041")]
	public XRPass() { }

	[Address(RVA = "0x18DAB00", Offset = "0x18DAB00", Length = "0x194")]
	[Token(Token = "0x6000079")]
	internal void AddView(XRView xrView) { }

	[Address(RVA = "0x18DA844", Offset = "0x18DA844", Length = "0x144")]
	[Token(Token = "0x6000074")]
	public Vector4 ApplyXRViewCenterOffset(Vector2 center) { }

	[Address(RVA = "0x18DAA74", Offset = "0x18DAA74", Length = "0x8C")]
	[Token(Token = "0x6000076")]
	internal void AssignCullingParams(int cullingPassId, ScriptableCullingParameters cullingParams) { }

	[Address(RVA = "0x18DA988", Offset = "0x18DA988", Length = "0xEC")]
	[Token(Token = "0x6000075")]
	internal void AssignView(int viewId, XRView xrView) { }

	[Address(RVA = "0x18D9C48", Offset = "0x18D9C48", Length = "0xDC")]
	[Token(Token = "0x6000042")]
	public static XRPass CreateDefault(XRPassCreateInfo createInfo) { }

	[Address(RVA = "0x18DA02C", Offset = "0x18DA02C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000046")]
	public bool get_copyDepth() { }

	[Address(RVA = "0x18DA1C8", Offset = "0x18DA1C8", Length = "0x10")]
	[CompilerGenerated]
	[Token(Token = "0x600005A")]
	public ScriptableCullingParameters get_cullingParams() { }

	[Address(RVA = "0x18DA0E8", Offset = "0x18DA0E8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000050")]
	public int get_cullingPassId() { }

	[Address(RVA = "0x18D87AC", Offset = "0x18D87AC", Length = "0x8")]
	[Token(Token = "0x6000044")]
	public bool get_enabled() { }

	[Address(RVA = "0x18DA1E4", Offset = "0x18DA1E4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600005E")]
	public IntPtr get_foveatedRenderingInfo() { }

	[Address(RVA = "0x18DA03C", Offset = "0x18DA03C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000048")]
	public bool get_hasMotionVectorPass() { }

	[Address(RVA = "0x18DA540", Offset = "0x18DA540", Length = "0x20")]
	[Token(Token = "0x6000070")]
	public bool get_hasValidOcclusionMesh() { }

	[Address(RVA = "0x18DA1FC", Offset = "0x18DA1FC", Length = "0x8")]
	[Token(Token = "0x6000061")]
	public ColorGamut get_hdrDisplayOutputColorGamut() { }

	[Address(RVA = "0x18DA204", Offset = "0x18DA204", Length = "0x3C")]
	[Token(Token = "0x6000062")]
	public HDRDisplayInformation get_hdrDisplayOutputInformation() { }

	[Address(RVA = "0x18DA05C", Offset = "0x18DA05C", Length = "0x10")]
	[Token(Token = "0x600004C")]
	public bool get_isFirstCameraPass() { }

	[Address(RVA = "0x18DA1F4", Offset = "0x18DA1F4", Length = "0x8")]
	[Token(Token = "0x6000060")]
	public bool get_isHDRDisplayOutputActive() { }

	[Address(RVA = "0x18DA06C", Offset = "0x18DA06C", Length = "0x6C")]
	[Token(Token = "0x600004D")]
	public bool get_isLastCameraPass() { }

	[Address(RVA = "0x18DA160", Offset = "0x18DA160", Length = "0x14")]
	[CompilerGenerated]
	[Token(Token = "0x6000056")]
	public RenderTargetIdentifier get_motionVectorRenderTarget() { }

	[Address(RVA = "0x18DA188", Offset = "0x18DA188", Length = "0x20")]
	[CompilerGenerated]
	[Token(Token = "0x6000058")]
	public RenderTextureDescriptor get_motionVectorRenderTargetDesc() { }

	[Address(RVA = "0x18DA0D8", Offset = "0x18DA0D8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600004E")]
	public int get_multipassId() { }

	[Address(RVA = "0x18DA240", Offset = "0x18DA240", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000063")]
	public float get_occlusionMeshScale() { }

	[Address(RVA = "0x18DA0F8", Offset = "0x18DA0F8", Length = "0x14")]
	[CompilerGenerated]
	[Token(Token = "0x6000052")]
	public RenderTargetIdentifier get_renderTarget() { }

	[Address(RVA = "0x18DA120", Offset = "0x18DA120", Length = "0x20")]
	[CompilerGenerated]
	[Token(Token = "0x6000054")]
	public RenderTextureDescriptor get_renderTargetDesc() { }

	[Address(RVA = "0x18D9538", Offset = "0x18D9538", Length = "0x18")]
	[Token(Token = "0x600005D")]
	public bool get_singlePassEnabled() { }

	[Address(RVA = "0x18DA04C", Offset = "0x18DA04C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600004A")]
	public bool get_spaceWarpRightHandedNDC() { }

	[Address(RVA = "0x18DA024", Offset = "0x18DA024", Length = "0x8")]
	[Token(Token = "0x6000045")]
	public bool get_supportsFoveatedRendering() { }

	[Address(RVA = "0x18D8DEC", Offset = "0x18D8DEC", Length = "0x48")]
	[Token(Token = "0x600005C")]
	public int get_viewCount() { }

	[Address(RVA = "0x18D9550", Offset = "0x18D9550", Length = "0x74")]
	[Token(Token = "0x600006A")]
	public Mesh GetOcclusionMesh(int viewIndex = 0) { }

	[Address(RVA = "0x18DA3E0", Offset = "0x18DA3E0", Length = "0x8C")]
	[Token(Token = "0x6000068")]
	public Matrix4x4 GetPrevViewMatrix(int viewIndex = 0) { }

	[Address(RVA = "0x18DA368", Offset = "0x18DA368", Length = "0x78")]
	[Token(Token = "0x6000067")]
	public bool GetPrevViewValid(int viewIndex = 0) { }

	[Address(RVA = "0x18DA250", Offset = "0x18DA250", Length = "0x8C")]
	[Token(Token = "0x6000065")]
	public Matrix4x4 GetProjMatrix(int viewIndex = 0) { }

	[Address(RVA = "0x18D8D78", Offset = "0x18D8D78", Length = "0x74")]
	[Token(Token = "0x600006B")]
	public int GetTextureArraySlice(int viewIndex = 0) { }

	[Address(RVA = "0x18DA2DC", Offset = "0x18DA2DC", Length = "0x8C")]
	[Token(Token = "0x6000066")]
	public Matrix4x4 GetViewMatrix(int viewIndex = 0) { }

	[Address(RVA = "0x18D8D00", Offset = "0x18D8D00", Length = "0x78")]
	[Token(Token = "0x6000069")]
	public Rect GetViewport(int viewIndex = 0) { }

	[Address(RVA = "0x18D9D24", Offset = "0x18D9D24", Length = "0x294")]
	[Token(Token = "0x6000078")]
	public void InitBase(XRPassCreateInfo createInfo) { }

	[Address(RVA = "0x18D9FB8", Offset = "0x18D9FB8", Length = "0x6C")]
	[Token(Token = "0x6000043")]
	public override void Release() { }

	[Address(RVA = "0x18DA5BC", Offset = "0x18DA5BC", Length = "0x288")]
	[Token(Token = "0x6000073")]
	public void RenderDebugXRViewsFrustum() { }

	[Address(RVA = "0x18DA560", Offset = "0x18DA560", Length = "0x28")]
	[Token(Token = "0x6000071")]
	public void RenderOcclusionMesh(CommandBuffer cmd, bool renderIntoTexture = false) { }

	[Address(RVA = "0x18DA588", Offset = "0x18DA588", Length = "0x34")]
	[Token(Token = "0x6000072")]
	public void RenderOcclusionMesh(RasterCommandBuffer cmd, bool renderIntoTexture = false) { }

	[Address(RVA = "0x18DA034", Offset = "0x18DA034", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000047")]
	private void set_copyDepth(bool value) { }

	[Address(RVA = "0x18DA1D8", Offset = "0x18DA1D8", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x600005B")]
	private void set_cullingParams(ScriptableCullingParameters value) { }

	[Address(RVA = "0x18DA0F0", Offset = "0x18DA0F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000051")]
	private void set_cullingPassId(int value) { }

	[Address(RVA = "0x18DA1EC", Offset = "0x18DA1EC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600005F")]
	private void set_foveatedRenderingInfo(IntPtr value) { }

	[Address(RVA = "0x18DA044", Offset = "0x18DA044", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000049")]
	private void set_hasMotionVectorPass(bool value) { }

	[Address(RVA = "0x18DA174", Offset = "0x18DA174", Length = "0x14")]
	[CompilerGenerated]
	[Token(Token = "0x6000057")]
	private void set_motionVectorRenderTarget(RenderTargetIdentifier value) { }

	[Address(RVA = "0x18DA1A8", Offset = "0x18DA1A8", Length = "0x20")]
	[CompilerGenerated]
	[Token(Token = "0x6000059")]
	private void set_motionVectorRenderTargetDesc(RenderTextureDescriptor value) { }

	[Address(RVA = "0x18DA0E0", Offset = "0x18DA0E0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600004F")]
	private void set_multipassId(int value) { }

	[Address(RVA = "0x18DA248", Offset = "0x18DA248", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000064")]
	private void set_occlusionMeshScale(float value) { }

	[Address(RVA = "0x18DA10C", Offset = "0x18DA10C", Length = "0x14")]
	[CompilerGenerated]
	[Token(Token = "0x6000053")]
	private void set_renderTarget(RenderTargetIdentifier value) { }

	[Address(RVA = "0x18DA140", Offset = "0x18DA140", Length = "0x20")]
	[CompilerGenerated]
	[Token(Token = "0x6000055")]
	private void set_renderTargetDesc(RenderTextureDescriptor value) { }

	[Address(RVA = "0x18DA054", Offset = "0x18DA054", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600004B")]
	private void set_spaceWarpRightHandedNDC(bool value) { }

	[Address(RVA = "0x18DA46C", Offset = "0x18DA46C", Length = "0xA0")]
	[Token(Token = "0x600006D")]
	public void StartSinglePass(IRasterCommandBuffer cmd) { }

	[Address(RVA = "0x18D9644", Offset = "0x18D9644", Length = "0x38")]
	[Token(Token = "0x600006C")]
	public void StartSinglePass(CommandBuffer cmd) { }

	[Address(RVA = "0x18D9618", Offset = "0x18D9618", Length = "0x2C")]
	[Token(Token = "0x600006E")]
	public void StopSinglePass(CommandBuffer cmd) { }

	[Address(RVA = "0x18DA50C", Offset = "0x18DA50C", Length = "0x34")]
	[Token(Token = "0x600006F")]
	public void StopSinglePass(BaseCommandBuffer cmd) { }

	[Address(RVA = "0x18D87B8", Offset = "0x18D87B8", Length = "0x14")]
	[Token(Token = "0x6000077")]
	internal void UpdateCombinedOcclusionMesh() { }

}

