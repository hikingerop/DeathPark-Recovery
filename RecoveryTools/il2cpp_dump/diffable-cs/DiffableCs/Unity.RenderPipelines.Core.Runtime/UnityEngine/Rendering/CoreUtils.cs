namespace UnityEngine.Rendering;

[Token(Token = "0x20001B4")]
public static class CoreUtils
{
	[CompilerGenerated]
	[Token(Token = "0x20001B7")]
	private sealed class <>c
	{
		[Token(Token = "0x4000892")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000893")]
		public static Func<Assembly, IEnumerable`1<Type>> <>9__97_0; //Field offset: 0x8

		[Address(RVA = "0x194EF5C", Offset = "0x194EF5C", Length = "0x5C")]
		[Token(Token = "0x6000D29")]
		private static <>c() { }

		[Address(RVA = "0x194EFB8", Offset = "0x194EFB8", Length = "0x8")]
		[Token(Token = "0x6000D2A")]
		public <>c() { }

		[Address(RVA = "0x194EFC0", Offset = "0x194EFC0", Length = "0xE4")]
		[Token(Token = "0x6000D2B")]
		internal IEnumerable<Type> <GetAllAssemblyTypes>b__97_0(Assembly t) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20001B8")]
	private sealed class <>c__98
	{
		[Token(Token = "0x4000894")]
		public static readonly <>c__98<T> <>9; //Field offset: 0x0
		[Token(Token = "0x4000895")]
		public static Func<Type, Boolean> <>9__98_0; //Field offset: 0x0

		[Address(RVA = "0xF6B988", Offset = "0xF6B988", Length = "0xD8")]
		[Token(Token = "0x6000D2C")]
		private static <>c__98`1() { }

		[Address(RVA = "0xF6BA60", Offset = "0xF6BA60", Length = "0x8")]
		[Token(Token = "0x6000D2D")]
		public <>c__98`1() { }

		[Address(RVA = "0xF6BA68", Offset = "0xF6BA68", Length = "0x64")]
		[Token(Token = "0x6000D2E")]
		internal bool <GetAllTypesDerivedFrom>b__98_0(Type t) { }

	}

	[Token(Token = "0x20001B6")]
	internal static class Priorities
	{
		[Token(Token = "0x400088D")]
		public const int assetsCreateShaderMenuPriority = 83; //Field offset: 0x0
		[Token(Token = "0x400088E")]
		public const int assetsCreateRenderingMenuPriority = 308; //Field offset: 0x0
		[Token(Token = "0x400088F")]
		public const int editMenuPriority = 320; //Field offset: 0x0
		[Token(Token = "0x4000890")]
		public const int gameObjectMenuPriority = 10; //Field offset: 0x0
		[Token(Token = "0x4000891")]
		public const int srpLensFlareMenuPriority = 303; //Field offset: 0x0

	}

	[Token(Token = "0x20001B5")]
	internal static class Sections
	{
		[Token(Token = "0x4000885")]
		public const int section1 = 10000; //Field offset: 0x0
		[Token(Token = "0x4000886")]
		public const int section2 = 20000; //Field offset: 0x0
		[Token(Token = "0x4000887")]
		public const int section3 = 30000; //Field offset: 0x0
		[Token(Token = "0x4000888")]
		public const int section4 = 40000; //Field offset: 0x0
		[Token(Token = "0x4000889")]
		public const int section5 = 50000; //Field offset: 0x0
		[Token(Token = "0x400088A")]
		public const int section6 = 60000; //Field offset: 0x0
		[Token(Token = "0x400088B")]
		public const int section7 = 70000; //Field offset: 0x0
		[Token(Token = "0x400088C")]
		public const int section8 = 80000; //Field offset: 0x0

	}

	[Token(Token = "0x4000871")]
	public static readonly Vector3[] lookAtList; //Field offset: 0x0
	[Obsolete("Use CoreUtils.Priorities instead", False)]
	[Token(Token = "0x400087B")]
	public const int gameObjectMenuPriority = 10; //Field offset: 0x0
	[Obsolete("Use CoreUtils.Priorities instead", False)]
	[Token(Token = "0x4000879")]
	public const int assetCreateMenuPriority2 = 241; //Field offset: 0x0
	[Obsolete("Use CoreUtils.Priorities instead", False)]
	[Token(Token = "0x4000878")]
	public const int assetCreateMenuPriority1 = 230; //Field offset: 0x0
	[Obsolete("Use CoreUtils.Priorities instead", False)]
	[Token(Token = "0x4000877")]
	public const int editMenuPriority4 = 353; //Field offset: 0x0
	[Obsolete("Use CoreUtils.Priorities instead", False)]
	[Token(Token = "0x400087A")]
	public const int assetCreateMenuPriority3 = 300; //Field offset: 0x0
	[Obsolete("Use CoreUtils.Priorities instead", False)]
	[Token(Token = "0x4000875")]
	public const int editMenuPriority2 = 331; //Field offset: 0x0
	[Obsolete("Use CoreUtils.Priorities instead", False)]
	[Token(Token = "0x4000874")]
	public const int editMenuPriority1 = 320; //Field offset: 0x0
	[Token(Token = "0x4000873")]
	private const string obsoletePriorityMessage = "Use CoreUtils.Priorities instead"; //Field offset: 0x0
	[Obsolete("Use CoreUtils.Priorities instead", False)]
	[Token(Token = "0x4000876")]
	public const int editMenuPriority3 = 342; //Field offset: 0x0
	[Token(Token = "0x4000872")]
	public static readonly Vector3[] upVectorList; //Field offset: 0x8
	[Token(Token = "0x400087C")]
	private static Cubemap m_BlackCubeTexture; //Field offset: 0x10
	[Token(Token = "0x400087D")]
	private static Cubemap m_MagentaCubeTexture; //Field offset: 0x18
	[Token(Token = "0x400087E")]
	private static CubemapArray m_MagentaCubeTextureArray; //Field offset: 0x20
	[Token(Token = "0x400087F")]
	private static Cubemap m_WhiteCubeTexture; //Field offset: 0x28
	[Token(Token = "0x4000880")]
	private static RenderTexture m_EmptyUAV; //Field offset: 0x30
	[Token(Token = "0x4000881")]
	private static GraphicsBuffer m_EmptyBuffer; //Field offset: 0x38
	[Token(Token = "0x4000882")]
	private static Texture3D m_BlackVolumeTexture; //Field offset: 0x40
	[Token(Token = "0x4000883")]
	internal static Texture3D m_WhiteVolumeTexture; //Field offset: 0x48
	[Token(Token = "0x4000884")]
	private static IEnumerable<Type> m_AssemblyTypes; //Field offset: 0x50

	[Token(Token = "0x170001A8")]
	public static Cubemap blackCubeTexture
	{
		[Address(RVA = "0x194A958", Offset = "0x194A958", Length = "0x180")]
		[Token(Token = "0x6000CCD")]
		 get { } //Length: 384
	}

	[Token(Token = "0x170001AE")]
	public static Texture3D blackVolumeTexture
	{
		[Address(RVA = "0x194B1D0", Offset = "0x194B1D0", Length = "0x17C")]
		[Token(Token = "0x6000CD3")]
		 get { } //Length: 380
	}

	[Token(Token = "0x170001AD")]
	public static GraphicsBuffer emptyBuffer
	{
		[Address(RVA = "0x194B0D4", Offset = "0x194B0D4", Length = "0xFC")]
		[Token(Token = "0x6000CD2")]
		 get { } //Length: 252
	}

	[Token(Token = "0x170001AC")]
	public static RenderTexture emptyUAV
	{
		[Address(RVA = "0x194AFA4", Offset = "0x194AFA4", Length = "0x130")]
		[Token(Token = "0x6000CD1")]
		 get { } //Length: 304
	}

	[Token(Token = "0x170001A9")]
	public static Cubemap magentaCubeTexture
	{
		[Address(RVA = "0x194AAD8", Offset = "0x194AAD8", Length = "0x180")]
		[Token(Token = "0x6000CCE")]
		 get { } //Length: 384
	}

	[Token(Token = "0x170001AA")]
	public static CubemapArray magentaCubeTextureArray
	{
		[Address(RVA = "0x194AC58", Offset = "0x194AC58", Length = "0x1CC")]
		[Token(Token = "0x6000CCF")]
		 get { } //Length: 460
	}

	[Token(Token = "0x170001AB")]
	public static Cubemap whiteCubeTexture
	{
		[Address(RVA = "0x194AE24", Offset = "0x194AE24", Length = "0x180")]
		[Token(Token = "0x6000CD0")]
		 get { } //Length: 384
	}

	[Token(Token = "0x170001AF")]
	internal static Texture3D whiteVolumeTexture
	{
		[Address(RVA = "0x194B34C", Offset = "0x194B34C", Length = "0x178")]
		[Token(Token = "0x6000CD4")]
		internal get { } //Length: 376
	}

	[Address(RVA = "0x194EDD4", Offset = "0x194EDD4", Length = "0x188")]
	[Token(Token = "0x6000D28")]
	private static CoreUtils() { }

	[Address(RVA = "0x194E7F4", Offset = "0x194E7F4", Length = "0x8")]
	[Token(Token = "0x6000D16")]
	public static bool AreAnimatedMaterialsEnabled(Camera camera) { }

	[Address(RVA = "0x194E7EC", Offset = "0x194E7EC", Length = "0x8")]
	[Token(Token = "0x6000D15")]
	public static bool ArePostProcessesEnabled(Camera camera) { }

	[Address(RVA = "0x194EBC8", Offset = "0x194EBC8", Length = "0x1A4")]
	[Token(Token = "0x6000D24")]
	public static Vector3[] CalculateViewSpaceCorners(Matrix4x4 proj, float z) { }

	[Address(RVA = "0x194D8B4", Offset = "0x194D8B4", Length = "0x1B4")]
	[Token(Token = "0x6000CFC")]
	public static void ClearCubemap(CommandBuffer cmd, RenderTexture renderTexture, Color clearColor, bool clearMips = false) { }

	[Address(RVA = "0x194B4C4", Offset = "0x194B4C4", Length = "0x24")]
	[Token(Token = "0x6000CD5")]
	public static void ClearRenderTarget(CommandBuffer cmd, ClearFlag clearFlag, Color clearColor) { }

	[Address(RVA = "0x194DF40", Offset = "0x194DF40", Length = "0x7C")]
	[Token(Token = "0x6000D04")]
	public static Color ConvertLinearToActiveColorSpace(Color color) { }

	[Address(RVA = "0x194DEC4", Offset = "0x194DEC4", Length = "0x7C")]
	[Token(Token = "0x6000D03")]
	public static Color ConvertSRGBToActiveColorSpace(Color color) { }

	[Address(RVA = "0x194E448", Offset = "0x194E448", Length = "0x3A4")]
	[Token(Token = "0x6000D14")]
	public static Mesh CreateCubeMesh(Vector3 min, Vector3 max) { }

	[Address(RVA = "0x194DFBC", Offset = "0x194DFBC", Length = "0x17C")]
	[Token(Token = "0x6000D05")]
	public static Material CreateEngineMaterial(string shaderPath) { }

	[Address(RVA = "0x1944D1C", Offset = "0x1944D1C", Length = "0xF8")]
	[Token(Token = "0x6000D06")]
	public static Material CreateEngineMaterial(Shader shader) { }

	[Address(RVA = "0x1945208", Offset = "0x1945208", Length = "0x88")]
	[Token(Token = "0x6000D0F")]
	public static void Destroy(object obj) { }

	[Address(RVA = "0x194EB78", Offset = "0x194EB78", Length = "0x10")]
	[Token(Token = "0x6000D21")]
	public static int DivRoundUp(int value, int divisor) { }

	[Address(RVA = "0x194DE0C", Offset = "0x194DE0C", Length = "0xB8")]
	[Token(Token = "0x6000D02")]
	public static void DrawFullScreen(CommandBuffer commandBuffer, Material material, RenderTargetIdentifier[] colorBuffers, MaterialPropertyBlock properties = null, int shaderPassId = 0) { }

	[Address(RVA = "0x194DD38", Offset = "0x194DD38", Length = "0xD4")]
	[Token(Token = "0x6000D01")]
	public static void DrawFullScreen(CommandBuffer commandBuffer, Material material, RenderTargetIdentifier[] colorBuffers, RenderTargetIdentifier depthStencilBuffer, MaterialPropertyBlock properties = null, int shaderPassId = 0) { }

	[Address(RVA = "0x194DC58", Offset = "0x194DC58", Length = "0xE0")]
	[Token(Token = "0x6000D00")]
	public static void DrawFullScreen(CommandBuffer commandBuffer, Material material, RenderTargetIdentifier colorBuffer, RenderTargetIdentifier depthStencilBuffer, MaterialPropertyBlock properties = null, int shaderPassId = 0) { }

	[Address(RVA = "0x194DB8C", Offset = "0x194DB8C", Length = "0xCC")]
	[Token(Token = "0x6000CFF")]
	public static void DrawFullScreen(CommandBuffer commandBuffer, Material material, RenderTargetIdentifier colorBuffer, MaterialPropertyBlock properties = null, int shaderPassId = 0) { }

	[Address(RVA = "0x194DB0C", Offset = "0x194DB0C", Length = "0x80")]
	[Token(Token = "0x6000CFE")]
	public static void DrawFullScreen(RasterCommandBuffer commandBuffer, Material material, MaterialPropertyBlock properties = null, int shaderPassId = 0) { }

	[Address(RVA = "0x194DA68", Offset = "0x194DA68", Length = "0xA4")]
	[Token(Token = "0x6000CFD")]
	public static void DrawFullScreen(CommandBuffer commandBuffer, Material material, MaterialPropertyBlock properties = null, int shaderPassId = 0) { }

	[Address(RVA = "0x194E824", Offset = "0x194E824", Length = "0x3C")]
	[Token(Token = "0x6000D1C")]
	public static void DrawRendererList(ScriptableRenderContext renderContext, CommandBuffer cmd, RendererList rendererList) { }

	[Address(RVA = "0x194B4E8", Offset = "0x194B4E8", Length = "0x44")]
	[Token(Token = "0x6000CD6")]
	private static int FixupDepthSlice(int depthSlice, RTHandle buffer) { }

	[Address(RVA = "0x194B52C", Offset = "0x194B52C", Length = "0x14")]
	[Token(Token = "0x6000CD7")]
	private static int FixupDepthSlice(int depthSlice, CubemapFace cubemapFace) { }

	[Address(RVA = "0x194A958", Offset = "0x194A958", Length = "0x180")]
	[Token(Token = "0x6000CCD")]
	public static Cubemap get_blackCubeTexture() { }

	[Address(RVA = "0x194B1D0", Offset = "0x194B1D0", Length = "0x17C")]
	[Token(Token = "0x6000CD3")]
	public static Texture3D get_blackVolumeTexture() { }

	[Address(RVA = "0x194B0D4", Offset = "0x194B0D4", Length = "0xFC")]
	[Token(Token = "0x6000CD2")]
	public static GraphicsBuffer get_emptyBuffer() { }

	[Address(RVA = "0x194AFA4", Offset = "0x194AFA4", Length = "0x130")]
	[Token(Token = "0x6000CD1")]
	public static RenderTexture get_emptyUAV() { }

	[Address(RVA = "0x194AAD8", Offset = "0x194AAD8", Length = "0x180")]
	[Token(Token = "0x6000CCE")]
	public static Cubemap get_magentaCubeTexture() { }

	[Address(RVA = "0x194AC58", Offset = "0x194AC58", Length = "0x1CC")]
	[Token(Token = "0x6000CCF")]
	public static CubemapArray get_magentaCubeTextureArray() { }

	[Address(RVA = "0x194AE24", Offset = "0x194AE24", Length = "0x180")]
	[Token(Token = "0x6000CD0")]
	public static Cubemap get_whiteCubeTexture() { }

	[Address(RVA = "0x194B34C", Offset = "0x194B34C", Length = "0x178")]
	[Token(Token = "0x6000CD4")]
	internal static Texture3D get_whiteVolumeTexture() { }

	[Address(RVA = "0x194E29C", Offset = "0x194E29C", Length = "0x18C")]
	[Token(Token = "0x6000D10")]
	public static IEnumerable<Type> GetAllAssemblyTypes() { }

	[Address(RVA = "0xF0CAA4", Offset = "0xF0CAA4", Length = "0x18C")]
	[Token(Token = "0x6000D11")]
	public static IEnumerable<Type> GetAllTypesDerivedFrom() { }

	[Address(RVA = "0x194EB88", Offset = "0x194EB88", Length = "0x40")]
	[Token(Token = "0x6000D23")]
	internal static string GetCorePath() { }

	[Address(RVA = "0x194EDCC", Offset = "0x194EDCC", Length = "0x8")]
	[Token(Token = "0x6000D27")]
	public static DepthBits GetDefaultDepthBufferBits() { }

	[Address(RVA = "0x194ED74", Offset = "0x194ED74", Length = "0x58")]
	[Token(Token = "0x6000D26")]
	public static GraphicsFormat GetDefaultDepthOnlyFormat() { }

	[Address(RVA = "0x194ED6C", Offset = "0x194ED6C", Length = "0x8")]
	[Token(Token = "0x6000D25")]
	public static GraphicsFormat GetDefaultDepthStencilFormat() { }

	[Address(RVA = "0xF0CC30", Offset = "0xF0CC30", Length = "0x104")]
	[Token(Token = "0x6000D22")]
	public static T GetLastEnumValue() { }

	[Address(RVA = "0x194E9FC", Offset = "0x194E9FC", Length = "0xC0")]
	[Token(Token = "0x6000D1F")]
	public static int GetMipCount(int size) { }

	[Address(RVA = "0x194EABC", Offset = "0x194EABC", Length = "0xBC")]
	[Token(Token = "0x6000D20")]
	public static int GetMipCount(float size) { }

	[Address(RVA = "0x194D12C", Offset = "0x194D12C", Length = "0xFC")]
	[Token(Token = "0x6000CF6")]
	public static string GetRenderTargetAutoName(int width, int height, int depth, GraphicsFormat format, string name, bool mips = false, bool enableMSAA = false, MSAASamples msaaSamples = 1) { }

	[Address(RVA = "0x194D228", Offset = "0x194D228", Length = "0x110")]
	[Token(Token = "0x6000CF7")]
	public static string GetRenderTargetAutoName(int width, int height, int depth, GraphicsFormat format, TextureDimension dim, string name, bool mips = false, bool enableMSAA = false, MSAASamples msaaSamples = 1, bool dynamicRes = false, bool dynamicResExplicit = false) { }

	[Address(RVA = "0x194CDB8", Offset = "0x194CDB8", Length = "0xFC")]
	[Token(Token = "0x6000CF5")]
	public static string GetRenderTargetAutoName(int width, int height, int depth, RenderTextureFormat format, string name, bool mips = false, bool enableMSAA = false, MSAASamples msaaSamples = 1) { }

	[Address(RVA = "0x194CEB4", Offset = "0x194CEB4", Length = "0x278")]
	[Token(Token = "0x6000CF8")]
	private static string GetRenderTargetAutoName(int width, int height, int depth, string format, TextureDimension dim, string name, bool mips, bool enableMSAA, MSAASamples msaaSamples, bool dynamicRes, bool dynamicResExplicit) { }

	[Address(RVA = "0x194D420", Offset = "0x194D420", Length = "0x3AC")]
	[Token(Token = "0x6000CFB")]
	private static string GetTextureAutoName(int width, int height, string format, TextureDimension dim = 0, string name = "", bool mips = false, int depth = 0) { }

	[Address(RVA = "0x194D7CC", Offset = "0x194D7CC", Length = "0xE8")]
	[Token(Token = "0x6000CFA")]
	public static string GetTextureAutoName(int width, int height, GraphicsFormat format, TextureDimension dim = 0, string name = "", bool mips = false, int depth = 0) { }

	[Address(RVA = "0x194D338", Offset = "0x194D338", Length = "0xE8")]
	[Token(Token = "0x6000CF9")]
	public static string GetTextureAutoName(int width, int height, TextureFormat format, TextureDimension dim = 0, string name = "", bool mips = false, int depth = 0) { }

	[Address(RVA = "0x194E860", Offset = "0x194E860", Length = "0x170")]
	[Token(Token = "0x6000D1D")]
	public static int GetTextureHash(Texture texture) { }

	[Address(RVA = "0xF0CD34", Offset = "0xF0CD34", Length = "0x1A8")]
	[Token(Token = "0x6000D07")]
	public static bool HasFlag(T mask, T flag) { }

	[Address(RVA = "0x194E804", Offset = "0x194E804", Length = "0x8")]
	[Token(Token = "0x6000D18")]
	public static bool IsLightOverlapDebugEnabled(Camera camera) { }

	[Address(RVA = "0x194E814", Offset = "0x194E814", Length = "0x8")]
	[Token(Token = "0x6000D1A")]
	public static bool IsSceneFilteringEnabled() { }

	[Address(RVA = "0x194E7FC", Offset = "0x194E7FC", Length = "0x8")]
	[Token(Token = "0x6000D17")]
	public static bool IsSceneLightingDisabled(Camera camera) { }

	[Address(RVA = "0x194E80C", Offset = "0x194E80C", Length = "0x8")]
	[Token(Token = "0x6000D19")]
	public static bool IsSceneViewFogEnabled(Camera camera) { }

	[Address(RVA = "0x194E81C", Offset = "0x194E81C", Length = "0x8")]
	[Token(Token = "0x6000D1B")]
	public static bool IsSceneViewPrefabStageContextHidden() { }

	[Address(RVA = "0x194E9D0", Offset = "0x194E9D0", Length = "0x2C")]
	[Token(Token = "0x6000D1E")]
	public static int PreviousPowerOfTwo(int size) { }

	[Address(RVA = "0x194E438", Offset = "0x194E438", Length = "0x10")]
	[Token(Token = "0x6000D13")]
	public static void SafeRelease(ComputeBuffer buffer) { }

	[Address(RVA = "0x194E428", Offset = "0x194E428", Length = "0x10")]
	[Token(Token = "0x6000D12")]
	public static void SafeRelease(GraphicsBuffer buffer) { }

	[Address(RVA = "0x194E1DC", Offset = "0x194E1DC", Length = "0x3C")]
	[Token(Token = "0x6000D0B")]
	public static void SetKeyword(BaseCommandBuffer cmd, string keyword, bool state) { }

	[Address(RVA = "0x194E138", Offset = "0x194E138", Length = "0x2C")]
	[Token(Token = "0x6000D09")]
	public static void SetKeyword(CommandBuffer cmd, string keyword, bool state) { }

	[Address(RVA = "0x194E244", Offset = "0x194E244", Length = "0x2C")]
	[Token(Token = "0x6000D0D")]
	public static void SetKeyword(Material material, LocalKeyword keyword, bool state) { }

	[Address(RVA = "0x194E270", Offset = "0x194E270", Length = "0x2C")]
	[Token(Token = "0x6000D0E")]
	public static void SetKeyword(ComputeShader cs, string keyword, bool state) { }

	[Address(RVA = "0x194E218", Offset = "0x194E218", Length = "0x2C")]
	[Token(Token = "0x6000D0C")]
	public static void SetKeyword(Material material, string keyword, bool state) { }

	[Address(RVA = "0x194E164", Offset = "0x194E164", Length = "0x78")]
	[Token(Token = "0x6000D0A")]
	public static void SetKeyword(CommandBuffer cmd, ComputeShader cs, string keyword, bool state) { }

	[Address(RVA = "0x194B540", Offset = "0x194B540", Length = "0x100")]
	[Token(Token = "0x6000CD8")]
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, ClearFlag clearFlag, Color clearColor, int miplevel = 0, CubemapFace cubemapFace = -1, int depthSlice = -1) { }

	[Address(RVA = "0x194BEE8", Offset = "0x194BEE8", Length = "0xB0")]
	[Token(Token = "0x6000CE3")]
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, ClearFlag clearFlag) { }

	[Address(RVA = "0x194C0B0", Offset = "0x194C0B0", Length = "0x150")]
	[Token(Token = "0x6000CE5")]
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depthBuffer, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, int miplevel = 0, CubemapFace cubemapFace = -1, int depthSlice = -1) { }

	[Address(RVA = "0x194C200", Offset = "0x194C200", Length = "0x17C")]
	[Token(Token = "0x6000CE6")]
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depthBuffer, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlag, Color clearColor, int miplevel = 0, CubemapFace cubemapFace = -1, int depthSlice = -1) { }

	[Address(RVA = "0x194C37C", Offset = "0x194C37C", Length = "0x100")]
	[Token(Token = "0x6000CE7")]
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlag, Color clearColor) { }

	[Address(RVA = "0x194C47C", Offset = "0x194C47C", Length = "0xE8")]
	[Token(Token = "0x6000CE8")]
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depthBuffer, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlag) { }

	[Address(RVA = "0x194C680", Offset = "0x194C680", Length = "0x10C")]
	[Token(Token = "0x6000CEA")]
	public static void SetRenderTarget(CommandBuffer cmd, RTHandle buffer, ClearFlag clearFlag, Color clearColor, int miplevel = 0, CubemapFace cubemapFace = -1, int depthSlice = -1) { }

	[Address(RVA = "0x1946F18", Offset = "0x1946F18", Length = "0xA4")]
	[Token(Token = "0x6000CEB")]
	public static void SetRenderTarget(CommandBuffer cmd, RTHandle buffer, ClearFlag clearFlag = 0, int miplevel = 0, CubemapFace cubemapFace = -1, int depthSlice = -1) { }

	[Address(RVA = "0x194C78C", Offset = "0x194C78C", Length = "0xA8")]
	[Token(Token = "0x6000CEC")]
	public static void SetRenderTarget(CommandBuffer cmd, RTHandle colorBuffer, RTHandle depthBuffer, int miplevel = 0, CubemapFace cubemapFace = -1, int depthSlice = -1) { }

	[Address(RVA = "0x194C958", Offset = "0x194C958", Length = "0xAC")]
	[Token(Token = "0x6000CED")]
	public static void SetRenderTarget(CommandBuffer cmd, RTHandle colorBuffer, RTHandle depthBuffer, ClearFlag clearFlag, int miplevel = 0, CubemapFace cubemapFace = -1, int depthSlice = -1) { }

	[Address(RVA = "0x194C834", Offset = "0x194C834", Length = "0x124")]
	[Token(Token = "0x6000CEE")]
	public static void SetRenderTarget(CommandBuffer cmd, RTHandle colorBuffer, RTHandle depthBuffer, ClearFlag clearFlag, Color clearColor, int miplevel = 0, CubemapFace cubemapFace = -1, int depthSlice = -1) { }

	[Address(RVA = "0x19473E8", Offset = "0x19473E8", Length = "0x118")]
	[Token(Token = "0x6000CEF")]
	public static void SetRenderTarget(CommandBuffer cmd, RTHandle buffer, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, ClearFlag clearFlag, Color clearColor, int miplevel = 0, CubemapFace cubemapFace = -1, int depthSlice = -1) { }

	[Address(RVA = "0x194CA04", Offset = "0x194CA04", Length = "0x160")]
	[Token(Token = "0x6000CF0")]
	public static void SetRenderTarget(CommandBuffer cmd, RTHandle colorBuffer, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RTHandle depthBuffer, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlag, Color clearColor, int miplevel = 0, CubemapFace cubemapFace = -1, int depthSlice = -1) { }

	[Address(RVA = "0x194CC14", Offset = "0x194CC14", Length = "0xB4")]
	[Token(Token = "0x6000CF2")]
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorBuffers, RTHandle depthBuffer, ClearFlag clearFlag = 0) { }

	[Address(RVA = "0x194CB64", Offset = "0x194CB64", Length = "0xB0")]
	[Token(Token = "0x6000CF1")]
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorBuffers, RTHandle depthBuffer) { }

	[Address(RVA = "0x194BDC4", Offset = "0x194BDC4", Length = "0x124")]
	[Token(Token = "0x6000CE2")]
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, ClearFlag clearFlag, Color clearColor, int miplevel = 0, CubemapFace cubemapFace = -1, int depthSlice = -1) { }

	[Address(RVA = "0x194BCD4", Offset = "0x194BCD4", Length = "0xF0")]
	[Token(Token = "0x6000CE1")]
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, int miplevel = 0, CubemapFace cubemapFace = -1, int depthSlice = -1) { }

	[Address(RVA = "0x194BBEC", Offset = "0x194BBEC", Length = "0xE8")]
	[Token(Token = "0x6000CE0")]
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, ClearFlag clearFlag, Color clearColor) { }

	[Address(RVA = "0x194BA60", Offset = "0x194BA60", Length = "0xE4")]
	[Token(Token = "0x6000CDF")]
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorBuffers, RenderTargetIdentifier depthBuffer, ClearFlag clearFlag, Color clearColor) { }

	[Address(RVA = "0x194BB44", Offset = "0x194BB44", Length = "0xA8")]
	[Token(Token = "0x6000CDE")]
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorBuffers, RenderTargetIdentifier depthBuffer, ClearFlag clearFlag = 0) { }

	[Address(RVA = "0x194B9C4", Offset = "0x194B9C4", Length = "0x9C")]
	[Token(Token = "0x6000CDD")]
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorBuffers, RenderTargetIdentifier depthBuffer) { }

	[Address(RVA = "0x194B7D4", Offset = "0x194B7D4", Length = "0x118")]
	[Token(Token = "0x6000CDC")]
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderTargetIdentifier depthBuffer, ClearFlag clearFlag, Color clearColor, int miplevel = 0, CubemapFace cubemapFace = -1, int depthSlice = -1) { }

	[Address(RVA = "0x194B8EC", Offset = "0x194B8EC", Length = "0xD8")]
	[Token(Token = "0x6000CDB")]
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderTargetIdentifier depthBuffer, ClearFlag clearFlag, int miplevel = 0, CubemapFace cubemapFace = -1, int depthSlice = -1) { }

	[Address(RVA = "0x194B700", Offset = "0x194B700", Length = "0xD4")]
	[Token(Token = "0x6000CDA")]
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderTargetIdentifier depthBuffer, int miplevel = 0, CubemapFace cubemapFace = -1, int depthSlice = -1) { }

	[Address(RVA = "0x194B640", Offset = "0x194B640", Length = "0xC0")]
	[Token(Token = "0x6000CD9")]
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, ClearFlag clearFlag = 0, int miplevel = 0, CubemapFace cubemapFace = -1, int depthSlice = -1) { }

	[Address(RVA = "0x194CCC8", Offset = "0x194CCC8", Length = "0xF0")]
	[Token(Token = "0x6000CF3")]
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorBuffers, RTHandle depthBuffer, ClearFlag clearFlag, Color clearColor) { }

	[Address(RVA = "0x194BF98", Offset = "0x194BF98", Length = "0x118")]
	[Token(Token = "0x6000CE4")]
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depthBuffer, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlag, Color clearColor) { }

	[Address(RVA = "0x194C608", Offset = "0x194C608", Length = "0x78")]
	[Token(Token = "0x6000CF4")]
	public static void SetViewport(CommandBuffer cmd, RTHandle target) { }

	[Address(RVA = "0x194C564", Offset = "0x194C564", Length = "0xA4")]
	[Token(Token = "0x6000CE9")]
	private static void SetViewportAndClear(CommandBuffer cmd, RTHandle buffer, ClearFlag clearFlag, Color clearColor) { }

	[Address(RVA = "0xF0CEDC", Offset = "0xF0CEDC", Length = "0x110")]
	[Token(Token = "0x6000D08")]
	public static void Swap(ref T a, ref T b) { }

}

