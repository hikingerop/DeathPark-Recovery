namespace UnityEngine.Rendering;

[Token(Token = "0x2000198")]
public class RTHandleSystem : IDisposable
{
	[Token(Token = "0x2000199")]
	public enum ResizeMode
	{
		Auto = 0,
		OnDemand = 1,
	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40007DF")]
	private bool m_HardwareDynamicResRequested; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40007E0")]
	private HashSet<RTHandle> m_AutoSizedRTs; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40007E1")]
	private RTHandle[] m_AutoSizedRTsArray; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40007E2")]
	private HashSet<RTHandle> m_ResizeOnDemandRTs; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40007E3")]
	private RTHandleProperties m_RTHandleProperties; //Field offset: 0x30
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40007E4")]
	private int m_MaxWidths; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x40007E5")]
	private int m_MaxHeights; //Field offset: 0x64

	[Token(Token = "0x1700017A")]
	public RTHandleProperties rtHandleProperties
	{
		[Address(RVA = "0x193CA94", Offset = "0x193CA94", Length = "0x14")]
		[Token(Token = "0x6000B7F")]
		 get { } //Length: 20
	}

	[Address(RVA = "0x1937040", Offset = "0x1937040", Length = "0xA0")]
	[Token(Token = "0x6000B80")]
	public RTHandleSystem() { }

	[Address(RVA = "0x193A254", Offset = "0x193A254", Length = "0x178")]
	[Token(Token = "0x6000B93")]
	public RTHandle Alloc(int width, int height, TextureWrapMode wrapModeU, TextureWrapMode wrapModeV, TextureWrapMode wrapModeW = 0, int slices = 1, DepthBits depthBufferBits = 0, GraphicsFormat colorFormat = 4, FilterMode filterMode = 0, TextureDimension dimension = 2, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0, MSAASamples msaaSamples = 1, bool bindTextureMS = false, bool useDynamicScale = false, bool useDynamicScaleExplicit = false, RenderTextureMemoryless memoryless = 0, VRTextureUsage vrUsage = 0, string name = "") { }

	[Address(RVA = "0x193A468", Offset = "0x193A468", Length = "0x180")]
	[Token(Token = "0x6000B96")]
	public RTHandle Alloc(int width, int height, RTHandleAllocInfo info) { }

	[Address(RVA = "0x193D380", Offset = "0x193D380", Length = "0x23C")]
	[Token(Token = "0x6000B94")]
	public RTHandle Alloc(int width, int height, GraphicsFormat format, TextureWrapMode wrapModeU, TextureWrapMode wrapModeV, TextureWrapMode wrapModeW = 0, int slices = 1, FilterMode filterMode = 0, TextureDimension dimension = 2, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0, MSAASamples msaaSamples = 1, bool bindTextureMS = false, bool useDynamicScale = false, bool useDynamicScaleExplicit = false, RenderTextureMemoryless memoryless = 0, VRTextureUsage vrUsage = 0, string name = "") { }

	[Address(RVA = "0x19370E0", Offset = "0x19370E0", Length = "0x9C")]
	[Token(Token = "0x6000B92")]
	public RTHandle Alloc(int width, int height, GraphicsFormat format, int slices = 1, FilterMode filterMode = 0, TextureWrapMode wrapMode = 0, TextureDimension dimension = 2, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0, MSAASamples msaaSamples = 1, bool bindTextureMS = false, bool useDynamicScale = false, bool useDynamicScaleExplicit = false, RenderTextureMemoryless memoryless = 0, VRTextureUsage vrUsage = 0, string name = "") { }

	[Address(RVA = "0x1939F80", Offset = "0x1939F80", Length = "0x16C")]
	[Token(Token = "0x6000B91")]
	public RTHandle Alloc(int width, int height, int slices = 1, DepthBits depthBufferBits = 0, GraphicsFormat colorFormat = 4, FilterMode filterMode = 0, TextureWrapMode wrapMode = 0, TextureDimension dimension = 2, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0, MSAASamples msaaSamples = 1, bool bindTextureMS = false, bool useDynamicScale = false, bool useDynamicScaleExplicit = false, RenderTextureMemoryless memoryless = 0, VRTextureUsage vrUsage = 0, string name = "") { }

	[Address(RVA = "0x193B068", Offset = "0x193B068", Length = "0x208")]
	[Token(Token = "0x6000B9A")]
	public RTHandle Alloc(Vector2 scaleFactor, RTHandleAllocInfo info) { }

	[Address(RVA = "0x193B3C0", Offset = "0x193B3C0", Length = "0x144")]
	[Token(Token = "0x6000B9C")]
	public RTHandle Alloc(ScaleFunc scaleFunc, int slices = 1, DepthBits depthBufferBits = 0, GraphicsFormat colorFormat = 4, FilterMode filterMode = 0, TextureWrapMode wrapMode = 0, TextureDimension dimension = 2, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0, MSAASamples msaaSamples = 1, bool bindTextureMS = false, bool useDynamicScale = false, bool useDynamicScaleExplicit = false, RenderTextureMemoryless memoryless = 0, VRTextureUsage vrUsage = 0, string name = "") { }

	[Address(RVA = "0x193AC6C", Offset = "0x193AC6C", Length = "0x104")]
	[Token(Token = "0x6000B98")]
	public RTHandle Alloc(Vector2 scaleFactor, GraphicsFormat format, int slices = 1, FilterMode filterMode = 0, TextureWrapMode wrapMode = 0, TextureDimension dimension = 2, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0, MSAASamples msaaSamples = 1, bool bindTextureMS = false, bool useDynamicScale = false, bool useDynamicScaleExplicit = false, RenderTextureMemoryless memoryless = 0, VRTextureUsage vrUsage = 0, string name = "") { }

	[Address(RVA = "0x193B648", Offset = "0x193B648", Length = "0xFC")]
	[Token(Token = "0x6000B9D")]
	public RTHandle Alloc(ScaleFunc scaleFunc, GraphicsFormat format, int slices = 1, FilterMode filterMode = 0, TextureWrapMode wrapMode = 0, TextureDimension dimension = 2, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0, MSAASamples msaaSamples = 1, bool bindTextureMS = false, bool useDynamicScale = false, bool useDynamicScaleExplicit = false, RenderTextureMemoryless memoryless = 0, VRTextureUsage vrUsage = 0, string name = "") { }

	[Address(RVA = "0x193BA28", Offset = "0x193BA28", Length = "0x94")]
	[Token(Token = "0x6000B9E")]
	public RTHandle Alloc(ScaleFunc scaleFunc, RTHandleAllocInfo info) { }

	[Address(RVA = "0x193A9BC", Offset = "0x193A9BC", Length = "0x160")]
	[Token(Token = "0x6000B99")]
	public RTHandle Alloc(Vector2 scaleFactor, int slices = 1, DepthBits depthBufferBits = 0, GraphicsFormat colorFormat = 4, FilterMode filterMode = 0, TextureWrapMode wrapMode = 0, TextureDimension dimension = 2, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0, MSAASamples msaaSamples = 1, bool bindTextureMS = false, bool useDynamicScale = false, bool useDynamicScaleExplicit = false, RenderTextureMemoryless memoryless = 0, VRTextureUsage vrUsage = 0, string name = "") { }

	[Address(RVA = "0x193BC70", Offset = "0x193BC70", Length = "0xE0")]
	[Token(Token = "0x6000BA1")]
	public RTHandle Alloc(RenderTexture texture, bool transferOwnership = false) { }

	[Address(RVA = "0x193BB24", Offset = "0x193BB24", Length = "0xD4")]
	[Token(Token = "0x6000BA2")]
	public RTHandle Alloc(Texture texture) { }

	[Address(RVA = "0x193BD50", Offset = "0x193BD50", Length = "0x74")]
	[Token(Token = "0x6000BA3")]
	public RTHandle Alloc(RenderTargetIdentifier texture) { }

	[Address(RVA = "0x193BE58", Offset = "0x193BE58", Length = "0xAC")]
	[Token(Token = "0x6000BA4")]
	public RTHandle Alloc(RenderTargetIdentifier texture, string name) { }

	[Address(RVA = "0x193DF24", Offset = "0x193DF24", Length = "0x70")]
	[Token(Token = "0x6000BA5")]
	private static RTHandle Alloc(RTHandle tex) { }

	[Address(RVA = "0x193DB58", Offset = "0x193DB58", Length = "0x22C")]
	[Token(Token = "0x6000B9F")]
	private RTHandle AllocAutoSizedRenderTexture(int width, int height, int slices, GraphicsFormat format, FilterMode filterMode, TextureWrapMode wrapMode, TextureDimension dimension, bool enableRandomWrite, bool useMipMap, bool autoGenerateMips, bool isShadowMap, int anisoLevel, float mipMapBias, MSAASamples msaaSamples, bool bindTextureMS, bool useDynamicScale, bool useDynamicScaleExplicit, RenderTextureMemoryless memoryless, VRTextureUsage vrUsage, string name) { }

	[Address(RVA = "0x193DD84", Offset = "0x193DD84", Length = "0x1A0")]
	[Token(Token = "0x6000BA0")]
	private RTHandle AllocAutoSizedRenderTexture(int width, int height, RTHandleAllocInfo info) { }

	[Address(RVA = "0x1939DE4", Offset = "0x1939DE4", Length = "0x44")]
	[Token(Token = "0x6000B9B")]
	public Vector2Int CalculateDimensions(ScaleFunc scaleFunc) { }

	[Address(RVA = "0x1939BBC", Offset = "0x1939BBC", Length = "0x1C0")]
	[Token(Token = "0x6000B97")]
	public Vector2Int CalculateDimensions(Vector2 scaleFactor) { }

	[Address(RVA = "0x19369FC", Offset = "0x19369FC", Length = "0x1FC")]
	[Token(Token = "0x6000B89")]
	internal Vector2 CalculateRatioAgainstMaxSize(in Vector2Int viewportSize) { }

	[Address(RVA = "0x193D5BC", Offset = "0x193D5BC", Length = "0x518")]
	[Token(Token = "0x6000B95")]
	private RenderTexture CreateRenderTexture(int width, int height, GraphicsFormat format, int slices, FilterMode filterMode, TextureWrapMode wrapModeU, TextureWrapMode wrapModeV, TextureWrapMode wrapModeW, TextureDimension dimension, bool enableRandomWrite, bool useMipMap, bool autoGenerateMips, bool isShadowMap, int anisoLevel, float mipMapBias, MSAASamples msaaSamples, bool bindTextureMS, bool useDynamicScale, bool useDynamicScaleExplicit, RenderTextureMemoryless memoryless, VRTextureUsage vrUsage, string name) { }

	[Address(RVA = "0x193D0E4", Offset = "0x193D0E4", Length = "0x28C")]
	[Token(Token = "0x6000B8C")]
	private void DemandResize(RTHandle rth) { }

	[Address(RVA = "0x193CAA8", Offset = "0x193CAA8", Length = "0x1A0")]
	[Token(Token = "0x6000B8F")]
	private void Dispose(bool disposing) { }

	[Address(RVA = "0x1936F8C", Offset = "0x1936F8C", Length = "0x8")]
	[Token(Token = "0x6000B81")]
	public override void Dispose() { }

	[Address(RVA = "0x193DF94", Offset = "0x193DF94", Length = "0x2E8")]
	[Token(Token = "0x6000BA6")]
	internal string DumpRTInfo() { }

	[Address(RVA = "0x193CA94", Offset = "0x193CA94", Length = "0x14")]
	[Token(Token = "0x6000B7F")]
	public RTHandleProperties get_rtHandleProperties() { }

	[Address(RVA = "0x193D378", Offset = "0x193D378", Length = "0x8")]
	[Token(Token = "0x6000B8E")]
	public int GetMaxHeight() { }

	[Address(RVA = "0x193D370", Offset = "0x193D370", Length = "0x8")]
	[Token(Token = "0x6000B8D")]
	public int GetMaxWidth() { }

	[Address(RVA = "0x193DAD4", Offset = "0x193DAD4", Length = "0x84")]
	[Token(Token = "0x6000BA7")]
	private GraphicsFormat GetStencilFormat(GraphicsFormat depthStencilFormat) { }

	[Address(RVA = "0x193C384", Offset = "0x193C384", Length = "0x2C")]
	[Obsolete("useLegacyDynamicResControl is deprecated. Please use SetHardwareDynamicResolutionState() instead.")]
	[Token(Token = "0x6000B83")]
	public void Initialize(int width, int height, bool useLegacyDynamicResControl = false) { }

	[Address(RVA = "0x193BFEC", Offset = "0x193BFEC", Length = "0x308")]
	[Token(Token = "0x6000B82")]
	public void Initialize(int width, int height) { }

	[Address(RVA = "0x1936058", Offset = "0x1936058", Length = "0x10")]
	[Token(Token = "0x6000B84")]
	public void Release(RTHandle rth) { }

	[Address(RVA = "0x19394DC", Offset = "0x19394DC", Length = "0x58")]
	[Token(Token = "0x6000B85")]
	internal void Remove(RTHandle rth) { }

	[Address(RVA = "0x1936918", Offset = "0x1936918", Length = "0xC")]
	[Token(Token = "0x6000B86")]
	public void ResetReferenceSize(int width, int height) { }

	[Address(RVA = "0x193CDD0", Offset = "0x193CDD0", Length = "0x314")]
	[Token(Token = "0x6000B90")]
	private void Resize(int width, int height, bool sizeChanged) { }

	[Address(RVA = "0x193C490", Offset = "0x193C490", Length = "0x170")]
	[Token(Token = "0x6000B8A")]
	public void SetHardwareDynamicResolutionState(bool enableHWDynamicRes) { }

	[Address(RVA = "0x193CC48", Offset = "0x193CC48", Length = "0x188")]
	[Token(Token = "0x6000B88")]
	public void SetReferenceSize(int width, int height, bool reset) { }

	[Address(RVA = "0x19368F4", Offset = "0x19368F4", Length = "0x8")]
	[Token(Token = "0x6000B87")]
	public void SetReferenceSize(int width, int height) { }

	[Address(RVA = "0x1935ABC", Offset = "0x1935ABC", Length = "0x114")]
	[Token(Token = "0x6000B8B")]
	internal void SwitchResizeMode(RTHandle rth, ResizeMode mode) { }

}

