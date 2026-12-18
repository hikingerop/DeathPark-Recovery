namespace UnityEngine.Experimental.Rendering;

[Token(Token = "0x2000014")]
public static class XRSystem
{
	[Token(Token = "0x4000065")]
	private static XRLayoutStack s_Layout; //Field offset: 0x0
	[Token(Token = "0x4000066")]
	private static Func<XRPassCreateInfo, XRPass> s_PassAllocator; //Field offset: 0x8
	[Token(Token = "0x4000067")]
	private static MSAASamples s_MSAASamples; //Field offset: 0x10
	[Token(Token = "0x4000068")]
	private static Material s_OcclusionMeshMaterial; //Field offset: 0x18
	[Token(Token = "0x4000069")]
	private static Material s_MirrorViewMaterial; //Field offset: 0x20
	[Token(Token = "0x400006A")]
	private static Action<XRLayout, Camera> s_LayoutOverride; //Field offset: 0x28
	[Token(Token = "0x400006B")]
	public static readonly XRPass emptyPass; //Field offset: 0x30
	[CompilerGenerated]
	[Token(Token = "0x400006C")]
	private static bool <singlePassAllowed>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[Token(Token = "0x400006D")]
	private static FoveatedRenderingCaps <foveatedRenderingCaps>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	[Token(Token = "0x400006E")]
	private static bool <dumpDebugInfo>k__BackingField; //Field offset: 0x40

	[Token(Token = "0x17000021")]
	public static bool displayActive
	{
		[Address(RVA = "0x18D86A4", Offset = "0x18D86A4", Length = "0x8")]
		[Token(Token = "0x600007A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000025")]
	public static bool dumpDebugInfo
	{
		[Address(RVA = "0x18DAE08", Offset = "0x18DAE08", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x6000080")]
		 get { } //Length: 88
		[Address(RVA = "0x18DAE60", Offset = "0x18DAE60", Length = "0x60")]
		[CompilerGenerated]
		[Token(Token = "0x6000081")]
		 set { } //Length: 96
	}

	[Token(Token = "0x17000024")]
	public static FoveatedRenderingCaps foveatedRenderingCaps
	{
		[Address(RVA = "0x18DAD54", Offset = "0x18DAD54", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x600007E")]
		 get { } //Length: 88
		[Address(RVA = "0x18DADAC", Offset = "0x18DADAC", Length = "0x5C")]
		[CompilerGenerated]
		[Token(Token = "0x600007F")]
		 set { } //Length: 92
	}

	[Token(Token = "0x17000022")]
	public static bool isHDRDisplayOutputActive
	{
		[Address(RVA = "0x18DAC94", Offset = "0x18DAC94", Length = "0x8")]
		[Token(Token = "0x600007B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000023")]
	public static bool singlePassAllowed
	{
		[Address(RVA = "0x18DAC9C", Offset = "0x18DAC9C", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x600007C")]
		 get { } //Length: 88
		[Address(RVA = "0x18DACF4", Offset = "0x18DACF4", Length = "0x60")]
		[CompilerGenerated]
		[Token(Token = "0x600007D")]
		 set { } //Length: 96
	}

	[Address(RVA = "0x18DB784", Offset = "0x18DB784", Length = "0xC4")]
	[Token(Token = "0x6000095")]
	private static XRSystem() { }

	[Address(RVA = "0x18D86B0", Offset = "0x18D86B0", Length = "0x4")]
	[Token(Token = "0x6000093")]
	internal static void CreateDefaultLayout(Camera camera, XRLayout layout) { }

	[Address(RVA = "0x18DB4E4", Offset = "0x18DB4E4", Length = "0x184")]
	[Token(Token = "0x600008E")]
	public static void Dispose() { }

	[Address(RVA = "0x18DB408", Offset = "0x18DB408", Length = "0xD8")]
	[Token(Token = "0x600008C")]
	public static void EndLayout() { }

	[Address(RVA = "0x18D86A4", Offset = "0x18D86A4", Length = "0x8")]
	[Token(Token = "0x600007A")]
	public static bool get_displayActive() { }

	[Address(RVA = "0x18DAE08", Offset = "0x18DAE08", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x6000080")]
	public static bool get_dumpDebugInfo() { }

	[Address(RVA = "0x18DAD54", Offset = "0x18DAD54", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x600007E")]
	public static FoveatedRenderingCaps get_foveatedRenderingCaps() { }

	[Address(RVA = "0x18DAC94", Offset = "0x18DAC94", Length = "0x8")]
	[Token(Token = "0x600007B")]
	public static bool get_isHDRDisplayOutputActive() { }

	[Address(RVA = "0x18DAC9C", Offset = "0x18DAC9C", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x600007C")]
	public static bool get_singlePassAllowed() { }

	[Address(RVA = "0x18DB32C", Offset = "0x18DB32C", Length = "0x58")]
	[Token(Token = "0x6000084")]
	public static MSAASamples GetDisplayMSAASamples() { }

	[Address(RVA = "0x18DB394", Offset = "0x18DB394", Length = "0x8")]
	[Token(Token = "0x6000088")]
	internal static int GetMirrorViewMode() { }

	[Address(RVA = "0x18DB388", Offset = "0x18DB388", Length = "0x8")]
	[Token(Token = "0x6000086")]
	internal static float GetOcclusionMeshScale() { }

	[Address(RVA = "0x18DB3A0", Offset = "0x18DB3A0", Length = "0x8")]
	[Token(Token = "0x600008A")]
	public static float GetRenderViewportScale() { }

	[Address(RVA = "0x18DAEC0", Offset = "0x18DAEC0", Length = "0x3EC")]
	[Token(Token = "0x6000082")]
	public static void Initialize(Func<XRPassCreateInfo, XRPass> passAllocator, Shader occlusionMeshPS, Shader mirrorViewPS) { }

	[Address(RVA = "0x18DB3A8", Offset = "0x18DB3A8", Length = "0x60")]
	[Token(Token = "0x600008B")]
	public static XRLayout NewLayout() { }

	[Address(RVA = "0x18D87B4", Offset = "0x18D87B4", Length = "0x4")]
	[Token(Token = "0x6000094")]
	internal static void ReconfigurePass(XRPass xrPass, Camera camera) { }

	[Address(RVA = "0x18DB2AC", Offset = "0x18DB2AC", Length = "0x4")]
	[Token(Token = "0x6000092")]
	private static void RefreshDeviceInfo() { }

	[Address(RVA = "0x18DB4E0", Offset = "0x18DB4E0", Length = "0x4")]
	[Token(Token = "0x600008D")]
	public static void RenderMirrorView(CommandBuffer cmd, Camera camera) { }

	[Address(RVA = "0x18DAE60", Offset = "0x18DAE60", Length = "0x60")]
	[CompilerGenerated]
	[Token(Token = "0x6000081")]
	public static void set_dumpDebugInfo(bool value) { }

	[Address(RVA = "0x18DADAC", Offset = "0x18DADAC", Length = "0x5C")]
	[CompilerGenerated]
	[Token(Token = "0x600007F")]
	public static void set_foveatedRenderingCaps(FoveatedRenderingCaps value) { }

	[Address(RVA = "0x18DACF4", Offset = "0x18DACF4", Length = "0x60")]
	[CompilerGenerated]
	[Token(Token = "0x600007D")]
	public static void set_singlePassAllowed(bool value) { }

	[Address(RVA = "0x18DB2B0", Offset = "0x18DB2B0", Length = "0x7C")]
	[Token(Token = "0x6000083")]
	public static void SetDisplayMSAASamples(MSAASamples msaaSamples) { }

	[Address(RVA = "0x18D86AC", Offset = "0x18D86AC", Length = "0x4")]
	[Token(Token = "0x600008F")]
	internal static void SetDisplayZRange(float zNear, float zFar) { }

	[Address(RVA = "0x18DB668", Offset = "0x18DB668", Length = "0x5C")]
	[Token(Token = "0x6000090")]
	private static void SetLayoutOverride(Action<XRLayout, Camera> action) { }

	[Address(RVA = "0x18DB390", Offset = "0x18DB390", Length = "0x4")]
	[Token(Token = "0x6000087")]
	internal static void SetMirrorViewMode(int mirrorBlitMode) { }

	[Address(RVA = "0x18DB384", Offset = "0x18DB384", Length = "0x4")]
	[Token(Token = "0x6000085")]
	internal static void SetOcclusionMeshScale(float occlusionMeshScale) { }

	[Address(RVA = "0x18DB39C", Offset = "0x18DB39C", Length = "0x4")]
	[Token(Token = "0x6000089")]
	public static void SetRenderScale(float renderScale) { }

	[Address(RVA = "0x18DB6C4", Offset = "0x18DB6C4", Length = "0xC0")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSplashScreen (3))]
	[Token(Token = "0x6000091")]
	private static void XRSystemInit() { }

}

