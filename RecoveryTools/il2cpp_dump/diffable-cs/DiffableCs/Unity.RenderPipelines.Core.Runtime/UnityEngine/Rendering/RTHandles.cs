namespace UnityEngine.Rendering;

[Token(Token = "0x2000194")]
public static class RTHandles
{
	[Token(Token = "0x40007C7")]
	private static RTHandleSystem s_DefaultInstance; //Field offset: 0x0

	[Token(Token = "0x17000166")]
	public static int maxHeight
	{
		[Address(RVA = "0x1939A6C", Offset = "0x1939A6C", Length = "0x64")]
		[Token(Token = "0x6000B37")]
		 get { } //Length: 100
	}

	[Token(Token = "0x17000165")]
	public static int maxWidth
	{
		[Address(RVA = "0x1939A08", Offset = "0x1939A08", Length = "0x64")]
		[Token(Token = "0x6000B36")]
		 get { } //Length: 100
	}

	[Token(Token = "0x17000167")]
	public static RTHandleProperties rtHandleProperties
	{
		[Address(RVA = "0x1939AD0", Offset = "0x1939AD0", Length = "0x74")]
		[Token(Token = "0x6000B38")]
		 get { } //Length: 116
	}

	[Address(RVA = "0x193C784", Offset = "0x193C784", Length = "0x6C")]
	[Token(Token = "0x6000B55")]
	private static RTHandles() { }

	[Address(RVA = "0x193BF04", Offset = "0x193BF04", Length = "0x70")]
	[Token(Token = "0x6000B4D")]
	private static RTHandle Alloc(RTHandle tex) { }

	[Address(RVA = "0x193BDC4", Offset = "0x193BDC4", Length = "0x94")]
	[Token(Token = "0x6000B4C")]
	public static RTHandle Alloc(RenderTargetIdentifier tex, string name) { }

	[Address(RVA = "0x1939130", Offset = "0x1939130", Length = "0x84")]
	[Token(Token = "0x6000B4B")]
	public static RTHandle Alloc(RenderTargetIdentifier tex) { }

	[Address(RVA = "0x193BBF8", Offset = "0x193BBF8", Length = "0x78")]
	[Token(Token = "0x6000B4A")]
	public static RTHandle Alloc(RenderTexture tex, bool transferOwnership = false) { }

	[Address(RVA = "0x193BABC", Offset = "0x193BABC", Length = "0x68")]
	[Token(Token = "0x6000B49")]
	public static RTHandle Alloc(Texture tex) { }

	[Address(RVA = "0x193B994", Offset = "0x193B994", Length = "0x94")]
	[Token(Token = "0x6000B48")]
	public static RTHandle Alloc(ScaleFunc scaleFunc, RTHandleAllocInfo info) { }

	[Address(RVA = "0x193B744", Offset = "0x193B744", Length = "0x250")]
	[Token(Token = "0x6000B47")]
	public static RTHandle Alloc(ScaleFunc scaleFunc, in RenderTextureDescriptor descriptor, FilterMode filterMode = 0, TextureWrapMode wrapMode = 0, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0, string name = "") { }

	[Address(RVA = "0x193B504", Offset = "0x193B504", Length = "0x144")]
	[Token(Token = "0x6000B46")]
	public static RTHandle Alloc(ScaleFunc scaleFunc, GraphicsFormat format, int slices = 1, FilterMode filterMode = 0, TextureWrapMode wrapMode = 0, TextureDimension dimension = 2, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0, MSAASamples msaaSamples = 1, bool bindTextureMS = false, bool useDynamicScale = false, bool useDynamicScaleExplicit = false, RenderTextureMemoryless memoryless = 0, VRTextureUsage vrUsage = 0, string name = "") { }

	[Address(RVA = "0x193AFCC", Offset = "0x193AFCC", Length = "0x9C")]
	[Token(Token = "0x6000B44")]
	public static RTHandle Alloc(Vector2 scaleFactor, RTHandleAllocInfo info) { }

	[Address(RVA = "0x193AD70", Offset = "0x193AD70", Length = "0x25C")]
	[Token(Token = "0x6000B43")]
	public static RTHandle Alloc(Vector2 scaleFactor, in RenderTextureDescriptor descriptor, FilterMode filterMode = 0, TextureWrapMode wrapMode = 0, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0, string name = "") { }

	[Address(RVA = "0x193AB1C", Offset = "0x193AB1C", Length = "0x150")]
	[Token(Token = "0x6000B42")]
	public static RTHandle Alloc(Vector2 scaleFactor, GraphicsFormat format, int slices = 1, FilterMode filterMode = 0, TextureWrapMode wrapMode = 0, TextureDimension dimension = 2, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0, MSAASamples msaaSamples = 1, bool bindTextureMS = false, bool useDynamicScale = false, bool useDynamicScaleExplicit = false, RenderTextureMemoryless memoryless = 0, VRTextureUsage vrUsage = 0, string name = "") { }

	[Address(RVA = "0x193B270", Offset = "0x193B270", Length = "0x150")]
	[Token(Token = "0x6000B45")]
	public static RTHandle Alloc(ScaleFunc scaleFunc, int slices = 1, DepthBits depthBufferBits = 0, GraphicsFormat colorFormat = 4, FilterMode filterMode = 0, TextureWrapMode wrapMode = 0, TextureDimension dimension = 2, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0, MSAASamples msaaSamples = 1, bool bindTextureMS = false, bool useDynamicScale = false, bool useDynamicScaleExplicit = false, RenderTextureMemoryless memoryless = 0, VRTextureUsage vrUsage = 0, string name = "") { }

	[Address(RVA = "0x193A5E8", Offset = "0x193A5E8", Length = "0x278")]
	[Token(Token = "0x6000B3F")]
	public static RTHandle Alloc(in RenderTextureDescriptor descriptor, FilterMode filterMode = 0, TextureWrapMode wrapMode = 0, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0, string name = "") { }

	[Address(RVA = "0x193A3CC", Offset = "0x193A3CC", Length = "0x9C")]
	[Token(Token = "0x6000B3E")]
	public static RTHandle Alloc(int width, int height, RTHandleAllocInfo info) { }

	[Address(RVA = "0x193A0EC", Offset = "0x193A0EC", Length = "0x168")]
	[Token(Token = "0x6000B3D")]
	public static RTHandle Alloc(int width, int height, TextureWrapMode wrapModeU, TextureWrapMode wrapModeV, TextureWrapMode wrapModeW = 0, int slices = 1, DepthBits depthBufferBits = 0, GraphicsFormat colorFormat = 4, FilterMode filterMode = 0, TextureDimension dimension = 2, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0, MSAASamples msaaSamples = 1, bool bindTextureMS = false, bool useDynamicScale = false, bool useDynamicScaleExplicit = false, RenderTextureMemoryless memoryless = 0, VRTextureUsage vrUsage = 0, string name = "") { }

	[Address(RVA = "0x1933FD4", Offset = "0x1933FD4", Length = "0x158")]
	[Token(Token = "0x6000B3C")]
	public static RTHandle Alloc(int width, int height, GraphicsFormat format, int slices = 1, FilterMode filterMode = 0, TextureWrapMode wrapMode = 0, TextureDimension dimension = 2, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0, MSAASamples msaaSamples = 1, bool bindTextureMS = false, bool useDynamicScale = false, bool useDynamicScaleExplicit = false, RenderTextureMemoryless memoryless = 0, VRTextureUsage vrUsage = 0, string name = "") { }

	[Address(RVA = "0x1939E28", Offset = "0x1939E28", Length = "0x158")]
	[Token(Token = "0x6000B3B")]
	public static RTHandle Alloc(int width, int height, int slices = 1, DepthBits depthBufferBits = 0, GraphicsFormat colorFormat = 4, FilterMode filterMode = 0, TextureWrapMode wrapMode = 0, TextureDimension dimension = 2, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0, MSAASamples msaaSamples = 1, bool bindTextureMS = false, bool useDynamicScale = false, bool useDynamicScaleExplicit = false, RenderTextureMemoryless memoryless = 0, VRTextureUsage vrUsage = 0, string name = "") { }

	[Address(RVA = "0x193A860", Offset = "0x193A860", Length = "0x15C")]
	[Token(Token = "0x6000B41")]
	public static RTHandle Alloc(Vector2 scaleFactor, int slices = 1, DepthBits depthBufferBits = 0, GraphicsFormat colorFormat = 4, FilterMode filterMode = 0, TextureWrapMode wrapMode = 0, TextureDimension dimension = 2, bool enableRandomWrite = false, bool useMipMap = false, bool autoGenerateMips = true, bool isShadowMap = false, int anisoLevel = 1, float mipMapBias = 0, MSAASamples msaaSamples = 1, bool bindTextureMS = false, bool useDynamicScale = false, bool useDynamicScaleExplicit = false, RenderTextureMemoryless memoryless = 0, VRTextureUsage vrUsage = 0, string name = "") { }

	[Address(RVA = "0x1939D7C", Offset = "0x1939D7C", Length = "0x68")]
	[Token(Token = "0x6000B3A")]
	public static Vector2Int CalculateDimensions(ScaleFunc scaleFunc) { }

	[Address(RVA = "0x1939B44", Offset = "0x1939B44", Length = "0x78")]
	[Token(Token = "0x6000B39")]
	public static Vector2Int CalculateDimensions(Vector2 scaleFactor) { }

	[Address(RVA = "0x193C6FC", Offset = "0x193C6FC", Length = "0x88")]
	[Token(Token = "0x6000B54")]
	public static Vector2 CalculateRatioAgainstMaxSize(int width, int height) { }

	[Address(RVA = "0x1939A6C", Offset = "0x1939A6C", Length = "0x64")]
	[Token(Token = "0x6000B37")]
	public static int get_maxHeight() { }

	[Address(RVA = "0x1939A08", Offset = "0x1939A08", Length = "0x64")]
	[Token(Token = "0x6000B36")]
	public static int get_maxWidth() { }

	[Address(RVA = "0x1939AD0", Offset = "0x1939AD0", Length = "0x74")]
	[Token(Token = "0x6000B38")]
	public static RTHandleProperties get_rtHandleProperties() { }

	[Address(RVA = "0x1935DEC", Offset = "0x1935DEC", Length = "0xC")]
	[Token(Token = "0x6000B40")]
	internal static GraphicsFormat GetFormat(GraphicsFormat colorFormat, GraphicsFormat depthStencilFormat) { }

	[Address(RVA = "0x193C2F4", Offset = "0x193C2F4", Length = "0x90")]
	[Obsolete("useLegacyDynamicResControl is deprecated. Please use SetHardwareDynamicResolutionState() instead.")]
	[Token(Token = "0x6000B4F")]
	public static void Initialize(int width, int height, bool useLegacyDynamicResControl = false) { }

	[Address(RVA = "0x193BF74", Offset = "0x193BF74", Length = "0x78")]
	[Token(Token = "0x6000B4E")]
	public static void Initialize(int width, int height) { }

	[Address(RVA = "0x193C3B0", Offset = "0x193C3B0", Length = "0x78")]
	[Token(Token = "0x6000B50")]
	public static void Release(RTHandle rth) { }

	[Address(RVA = "0x193C67C", Offset = "0x193C67C", Length = "0x80")]
	[Token(Token = "0x6000B53")]
	public static void ResetReferenceSize(int width, int height) { }

	[Address(RVA = "0x193C428", Offset = "0x193C428", Length = "0x68")]
	[Token(Token = "0x6000B51")]
	public static void SetHardwareDynamicResolutionState(bool hwDynamicResRequested) { }

	[Address(RVA = "0x193C600", Offset = "0x193C600", Length = "0x7C")]
	[Token(Token = "0x6000B52")]
	public static void SetReferenceSize(int width, int height) { }

}

