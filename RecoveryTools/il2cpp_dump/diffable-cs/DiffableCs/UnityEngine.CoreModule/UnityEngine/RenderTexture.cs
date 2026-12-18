namespace UnityEngine;

[NativeHeader("Runtime/Graphics/RenderTexture.h")]
[NativeHeader("Runtime/Camera/Camera.h")]
[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
[NativeHeader("Runtime/Graphics/RenderBufferManager.h")]
[Token(Token = "0x200010C")]
[UsedByNativeCode]
public class RenderTexture : Texture
{

	[Token(Token = "0x17000133")]
	public static RenderTexture active
	{
		[Address(RVA = "0x1A192A0", Offset = "0x1A192A0", Length = "0x4")]
		[Token(Token = "0x60006A5")]
		 get { } //Length: 4
		[Address(RVA = "0x1A192A4", Offset = "0x1A192A4", Length = "0x4")]
		[Token(Token = "0x60006A6")]
		 set { } //Length: 4
	}

	[Token(Token = "0x1700012E")]
	public int antiAliasing
	{
		[Address(RVA = "0x1A18BA0", Offset = "0x1A18BA0", Length = "0x78")]
		[Token(Token = "0x600069B")]
		 get { } //Length: 120
	}

	[Token(Token = "0x1700012C")]
	public bool autoGenerateMips
	{
		[Address(RVA = "0x1A18964", Offset = "0x1A18964", Length = "0x80")]
		[Token(Token = "0x6000698")]
		 set { } //Length: 128
	}

	[Token(Token = "0x1700012F")]
	public bool bindTextureMS
	{
		[Address(RVA = "0x1A18C54", Offset = "0x1A18C54", Length = "0x78")]
		[Token(Token = "0x600069C")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000134")]
	public RenderBuffer colorBuffer
	{
		[Address(RVA = "0x1A195D8", Offset = "0x1A195D8", Length = "0x4")]
		[Token(Token = "0x60006AB")]
		 get { } //Length: 4
	}

	[Token(Token = "0x17000135")]
	public RenderBuffer depthBuffer
	{
		[Address(RVA = "0x1A195DC", Offset = "0x1A195DC", Length = "0x4")]
		[Token(Token = "0x60006AC")]
		 get { } //Length: 4
	}

	[Token(Token = "0x1700012B")]
	public GraphicsFormat depthStencilFormat
	{
		[Address(RVA = "0x1A187EC", Offset = "0x1A187EC", Length = "0x78")]
		[Token(Token = "0x6000696")]
		 get { } //Length: 120
		[Address(RVA = "0x1A188A0", Offset = "0x1A188A0", Length = "0x80")]
		[Token(Token = "0x6000697")]
		 set { } //Length: 128
	}

	[Token(Token = "0x17000136")]
	public RenderTextureDescriptor descriptor
	{
		[Address(RVA = "0x1A1A1A4", Offset = "0x1A1A1A4", Length = "0x3C")]
		[Token(Token = "0x60006C8")]
		 get { } //Length: 60
	}

	[Token(Token = "0x17000127")]
	public virtual TextureDimension dimension
	{
		[Address(RVA = "0x1A18204", Offset = "0x1A18204", Length = "0x78")]
		[Token(Token = "0x600068D")]
		 get { } //Length: 120
		[Address(RVA = "0x1A182B8", Offset = "0x1A182B8", Length = "0x80")]
		[Token(Token = "0x600068E")]
		 set { } //Length: 128
	}

	[Token(Token = "0x17000130")]
	public bool enableRandomWrite
	{
		[Address(RVA = "0x1A18D08", Offset = "0x1A18D08", Length = "0x78")]
		[Token(Token = "0x600069D")]
		 get { } //Length: 120
		[Address(RVA = "0x1A18DBC", Offset = "0x1A18DBC", Length = "0x80")]
		[Token(Token = "0x600069E")]
		 set { } //Length: 128
	}

	[Token(Token = "0x1700012A")]
	public RenderTextureFormat format
	{
		[Address(RVA = "0x1A18688", Offset = "0x1A18688", Length = "0xB0")]
		[Token(Token = "0x6000695")]
		 get { } //Length: 176
	}

	[Token(Token = "0x17000128")]
	public GraphicsFormat graphicsFormat
	{
		[Address(RVA = "0x1A18504", Offset = "0x1A18504", Length = "0x8")]
		[Token(Token = "0x6000691")]
		 get { } //Length: 8
		[Address(RVA = "0x1A1850C", Offset = "0x1A1850C", Length = "0x4")]
		[Token(Token = "0x6000692")]
		 set { } //Length: 4
	}

	[Token(Token = "0x17000126")]
	public virtual int height
	{
		[Address(RVA = "0x1A1808C", Offset = "0x1A1808C", Length = "0x78")]
		[Token(Token = "0x600068B")]
		 get { } //Length: 120
		[Address(RVA = "0x1A18140", Offset = "0x1A18140", Length = "0x80")]
		[Token(Token = "0x600068C")]
		 set { } //Length: 128
	}

	[Token(Token = "0x17000131")]
	public bool useDynamicScale
	{
		[Address(RVA = "0x1A18E80", Offset = "0x1A18E80", Length = "0x78")]
		[Token(Token = "0x600069F")]
		 get { } //Length: 120
		[Address(RVA = "0x1A18F34", Offset = "0x1A18F34", Length = "0x80")]
		[Token(Token = "0x60006A0")]
		 set { } //Length: 128
	}

	[Token(Token = "0x17000132")]
	public bool useDynamicScaleExplicit
	{
		[Address(RVA = "0x1A18FF8", Offset = "0x1A18FF8", Length = "0x78")]
		[Token(Token = "0x60006A1")]
		 get { } //Length: 120
	}

	[NativeProperty("MipMap")]
	[Token(Token = "0x17000129")]
	public bool useMipMap
	{
		[Address(RVA = "0x1A18510", Offset = "0x1A18510", Length = "0x78")]
		[Token(Token = "0x6000693")]
		 get { } //Length: 120
		[Address(RVA = "0x1A185C4", Offset = "0x1A185C4", Length = "0x80")]
		[Token(Token = "0x6000694")]
		 set { } //Length: 128
	}

	[Token(Token = "0x1700012D")]
	public int volumeDepth
	{
		[Address(RVA = "0x1A18A28", Offset = "0x1A18A28", Length = "0x78")]
		[Token(Token = "0x6000699")]
		 get { } //Length: 120
		[Address(RVA = "0x1A18ADC", Offset = "0x1A18ADC", Length = "0x80")]
		[Token(Token = "0x600069A")]
		 set { } //Length: 128
	}

	[Token(Token = "0x17000125")]
	public virtual int width
	{
		[Address(RVA = "0x1A17F14", Offset = "0x1A17F14", Length = "0x78")]
		[Token(Token = "0x6000689")]
		 get { } //Length: 120
		[Address(RVA = "0x1A17FC8", Offset = "0x1A17FC8", Length = "0x80")]
		[Token(Token = "0x600068A")]
		 set { } //Length: 128
	}

	[Address(RVA = "0x1A19B64", Offset = "0x1A19B64", Length = "0x54")]
	[RequiredByNativeCode]
	[Token(Token = "0x60006B6")]
	protected private RenderTexture() { }

	[Address(RVA = "0x1A1A040", Offset = "0x1A1A040", Length = "0x164")]
	[Token(Token = "0x60006B8")]
	public RenderTexture(RenderTexture textureToCopy) { }

	[Address(RVA = "0x1A1A1E0", Offset = "0x1A1A1E0", Length = "0x134")]
	[ExcludeFromDocs]
	[Token(Token = "0x60006B9")]
	public RenderTexture(int width, int height, int depth, DefaultFormat format) { }

	[Address(RVA = "0x1A1A4EC", Offset = "0x1A1A4EC", Length = "0x90")]
	[ExcludeFromDocs]
	[Token(Token = "0x60006BA")]
	public RenderTexture(int width, int height, int depth, GraphicsFormat format) { }

	[Address(RVA = "0x1A1A57C", Offset = "0x1A1A57C", Length = "0x190")]
	[ExcludeFromDocs]
	[Token(Token = "0x60006BB")]
	public RenderTexture(int width, int height, int depth, GraphicsFormat format, int mipCount) { }

	[Address(RVA = "0x1A1AA4C", Offset = "0x1A1AA4C", Length = "0xA0")]
	[ExcludeFromDocs]
	[Token(Token = "0x60006C1")]
	public RenderTexture(int width, int height, int depth, RenderTextureFormat format, int mipCount) { }

	[Address(RVA = "0x1A1AAEC", Offset = "0x1A1AAEC", Length = "0x8")]
	[ExcludeFromDocs]
	[Token(Token = "0x60006C0")]
	public RenderTexture(int width, int height, int depth) { }

	[Address(RVA = "0x1A1A9BC", Offset = "0x1A1A9BC", Length = "0x90")]
	[ExcludeFromDocs]
	[Token(Token = "0x60006BF")]
	public RenderTexture(int width, int height, int depth, RenderTextureFormat format) { }

	[Address(RVA = "0x1A1A358", Offset = "0x1A1A358", Length = "0x184")]
	[ExcludeFromDocs]
	[Token(Token = "0x60006BC")]
	public RenderTexture(int width, int height, GraphicsFormat colorFormat, GraphicsFormat depthStencilFormat, int mipCount) { }

	[Address(RVA = "0x1A1A7A4", Offset = "0x1A1A7A4", Length = "0xA8")]
	[Token(Token = "0x60006BE")]
	public RenderTexture(int width, int height, int depth, RenderTextureFormat format, RenderTextureReadWrite readWrite) { }

	[Address(RVA = "0x1A1A714", Offset = "0x1A1A714", Length = "0x90")]
	[ExcludeFromDocs]
	[Token(Token = "0x60006BD")]
	public RenderTexture(int width, int height, GraphicsFormat colorFormat, GraphicsFormat depthStencilFormat) { }

	[Address(RVA = "0x1A19BB8", Offset = "0x1A19BB8", Length = "0xC0")]
	[Token(Token = "0x60006B7")]
	public RenderTexture(RenderTextureDescriptor desc) { }

	[Address(RVA = "0x1A190AC", Offset = "0x1A190AC", Length = "0x78")]
	[Token(Token = "0x60006A2")]
	public void ApplyDynamicScale() { }

	[Address(RVA = "0x1A19124", Offset = "0x1A19124", Length = "0x3C")]
	[Token(Token = "0x60006EE")]
	private static void ApplyDynamicScale_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A195E0", Offset = "0x1A195E0", Length = "0x78")]
	[Token(Token = "0x60006AD")]
	public bool Create() { }

	[Address(RVA = "0x1A19658", Offset = "0x1A19658", Length = "0x3C")]
	[Token(Token = "0x60006F5")]
	private static bool Create_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A192A0", Offset = "0x1A192A0", Length = "0x4")]
	[Token(Token = "0x60006A5")]
	public static RenderTexture get_active() { }

	[Address(RVA = "0x1A18BA0", Offset = "0x1A18BA0", Length = "0x78")]
	[Token(Token = "0x600069B")]
	public int get_antiAliasing() { }

	[Address(RVA = "0x1A18C18", Offset = "0x1A18C18", Length = "0x3C")]
	[Token(Token = "0x60006E7")]
	private static int get_antiAliasing_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A18C54", Offset = "0x1A18C54", Length = "0x78")]
	[Token(Token = "0x600069C")]
	public bool get_bindTextureMS() { }

	[Address(RVA = "0x1A18CCC", Offset = "0x1A18CCC", Length = "0x3C")]
	[Token(Token = "0x60006E8")]
	private static bool get_bindTextureMS_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A195D8", Offset = "0x1A195D8", Length = "0x4")]
	[Token(Token = "0x60006AB")]
	public RenderBuffer get_colorBuffer() { }

	[Address(RVA = "0x1A195DC", Offset = "0x1A195DC", Length = "0x4")]
	[Token(Token = "0x60006AC")]
	public RenderBuffer get_depthBuffer() { }

	[Address(RVA = "0x1A187EC", Offset = "0x1A187EC", Length = "0x78")]
	[Token(Token = "0x6000696")]
	public GraphicsFormat get_depthStencilFormat() { }

	[Address(RVA = "0x1A18864", Offset = "0x1A18864", Length = "0x3C")]
	[Token(Token = "0x60006E2")]
	private static GraphicsFormat get_depthStencilFormat_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A1A1A4", Offset = "0x1A1A1A4", Length = "0x3C")]
	[Token(Token = "0x60006C8")]
	public RenderTextureDescriptor get_descriptor() { }

	[Address(RVA = "0x1A18204", Offset = "0x1A18204", Length = "0x78")]
	[Token(Token = "0x600068D")]
	public virtual TextureDimension get_dimension() { }

	[Address(RVA = "0x1A1827C", Offset = "0x1A1827C", Length = "0x3C")]
	[Token(Token = "0x60006DC")]
	private static TextureDimension get_dimension_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A18D08", Offset = "0x1A18D08", Length = "0x78")]
	[Token(Token = "0x600069D")]
	public bool get_enableRandomWrite() { }

	[Address(RVA = "0x1A18D80", Offset = "0x1A18D80", Length = "0x3C")]
	[Token(Token = "0x60006E9")]
	private static bool get_enableRandomWrite_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A18688", Offset = "0x1A18688", Length = "0xB0")]
	[Token(Token = "0x6000695")]
	public RenderTextureFormat get_format() { }

	[Address(RVA = "0x1A18504", Offset = "0x1A18504", Length = "0x8")]
	[Token(Token = "0x6000691")]
	public GraphicsFormat get_graphicsFormat() { }

	[Address(RVA = "0x1A1808C", Offset = "0x1A1808C", Length = "0x78")]
	[Token(Token = "0x600068B")]
	public virtual int get_height() { }

	[Address(RVA = "0x1A18104", Offset = "0x1A18104", Length = "0x3C")]
	[Token(Token = "0x60006DA")]
	private static int get_height_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A18E80", Offset = "0x1A18E80", Length = "0x78")]
	[Token(Token = "0x600069F")]
	public bool get_useDynamicScale() { }

	[Address(RVA = "0x1A18EF8", Offset = "0x1A18EF8", Length = "0x3C")]
	[Token(Token = "0x60006EB")]
	private static bool get_useDynamicScale_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A18FF8", Offset = "0x1A18FF8", Length = "0x78")]
	[Token(Token = "0x60006A1")]
	public bool get_useDynamicScaleExplicit() { }

	[Address(RVA = "0x1A19070", Offset = "0x1A19070", Length = "0x3C")]
	[Token(Token = "0x60006ED")]
	private static bool get_useDynamicScaleExplicit_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A18510", Offset = "0x1A18510", Length = "0x78")]
	[Token(Token = "0x6000693")]
	public bool get_useMipMap() { }

	[Address(RVA = "0x1A18588", Offset = "0x1A18588", Length = "0x3C")]
	[Token(Token = "0x60006E0")]
	private static bool get_useMipMap_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A18A28", Offset = "0x1A18A28", Length = "0x78")]
	[Token(Token = "0x6000699")]
	public int get_volumeDepth() { }

	[Address(RVA = "0x1A18AA0", Offset = "0x1A18AA0", Length = "0x3C")]
	[Token(Token = "0x60006E5")]
	private static int get_volumeDepth_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A17F14", Offset = "0x1A17F14", Length = "0x78")]
	[Token(Token = "0x6000689")]
	public virtual int get_width() { }

	[Address(RVA = "0x1A17F8C", Offset = "0x1A17F8C", Length = "0x3C")]
	[Token(Token = "0x60006D8")]
	private static int get_width_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A19160", Offset = "0x1A19160", Length = "0x60")]
	[FreeFunction("RenderTexture::GetActiveAsRenderTexture")]
	[Token(Token = "0x60006A3")]
	private static RenderTexture GetActive() { }

	[Address(RVA = "0x1A191C0", Offset = "0x1A191C0", Length = "0x28")]
	[Token(Token = "0x60006EF")]
	private static IntPtr GetActive_Injected() { }

	[Address(RVA = "0x1A192A8", Offset = "0x1A192A8", Length = "0x90")]
	[FreeFunction(Name = "RenderTextureScripting::GetColorBuffer", HasExplicitThis = True)]
	[Token(Token = "0x60006A7")]
	private RenderBuffer GetColorBuffer() { }

	[Address(RVA = "0x1A19338", Offset = "0x1A19338", Length = "0x44")]
	[Token(Token = "0x60006F1")]
	private static void GetColorBuffer_Injected(IntPtr _unity_self, out RenderBuffer ret) { }

	[Address(RVA = "0x1A1837C", Offset = "0x1A1837C", Length = "0x80")]
	[NativeName("GetColorFormat")]
	[Token(Token = "0x600068F")]
	private GraphicsFormat GetColorFormat(bool suppressWarnings) { }

	[Address(RVA = "0x1A183FC", Offset = "0x1A183FC", Length = "0x44")]
	[Token(Token = "0x60006DE")]
	private static GraphicsFormat GetColorFormat_Injected(IntPtr _unity_self, bool suppressWarnings) { }

	[Address(RVA = "0x1A1AAF4", Offset = "0x1A1AAF4", Length = "0x158")]
	[Token(Token = "0x60006CF")]
	internal static GraphicsFormat GetCompatibleFormat(RenderTextureFormat renderTextureFormat, RenderTextureReadWrite readWrite) { }

	[Address(RVA = "0x1A1A314", Offset = "0x1A1A314", Length = "0x1C")]
	[Token(Token = "0x60006CA")]
	internal static GraphicsFormat GetDefaultColorFormat(DefaultFormat format) { }

	[Address(RVA = "0x1A1A330", Offset = "0x1A1A330", Length = "0x28")]
	[Token(Token = "0x60006CB")]
	internal static GraphicsFormat GetDefaultDepthStencilFormat(DefaultFormat format, int depth) { }

	[Address(RVA = "0x1A1937C", Offset = "0x1A1937C", Length = "0x90")]
	[FreeFunction(Name = "RenderTextureScripting::GetDepthBuffer", HasExplicitThis = True)]
	[Token(Token = "0x60006A8")]
	private RenderBuffer GetDepthBuffer() { }

	[Address(RVA = "0x1A1940C", Offset = "0x1A1940C", Length = "0x44")]
	[Token(Token = "0x60006F2")]
	private static void GetDepthBuffer_Injected(IntPtr _unity_self, out RenderBuffer ret) { }

	[Address(RVA = "0x1A1AC4C", Offset = "0x1A1AC4C", Length = "0x3C")]
	[Token(Token = "0x60006C4")]
	internal static GraphicsFormat GetDepthStencilFormatLegacy(int depthBits, RenderTextureFormat format, bool disableFallback = false) { }

	[Address(RVA = "0x1A1AE74", Offset = "0x1A1AE74", Length = "0xC")]
	[Token(Token = "0x60006C5")]
	internal static GraphicsFormat GetDepthStencilFormatLegacy(int depthBits, DefaultFormat format) { }

	[Address(RVA = "0x1A1AE80", Offset = "0x1A1AE80", Length = "0xC")]
	[Token(Token = "0x60006C6")]
	internal static GraphicsFormat GetDepthStencilFormatLegacy(int depthBits, ShadowSamplingMode shadowSamplingMode) { }

	[Address(RVA = "0x1A1AC98", Offset = "0x1A1AC98", Length = "0x11C")]
	[Token(Token = "0x60006C7")]
	internal static GraphicsFormat GetDepthStencilFormatLegacy(int depthBits, bool requestedShadowMap) { }

	[Address(RVA = "0x1A1A70C", Offset = "0x1A1A70C", Length = "0x8")]
	[Token(Token = "0x60006C3")]
	internal static GraphicsFormat GetDepthStencilFormatLegacy(int depthBits, GraphicsFormat colorFormat) { }

	[Address(RVA = "0x1A18738", Offset = "0x1A18738", Length = "0xB4")]
	[NativeName("GetRenderTextureDesc")]
	[Token(Token = "0x60006B3")]
	private RenderTextureDescriptor GetDescriptor() { }

	[Address(RVA = "0x1A199C0", Offset = "0x1A199C0", Length = "0x44")]
	[Token(Token = "0x60006FA")]
	private static void GetDescriptor_Injected(IntPtr _unity_self, out RenderTextureDescriptor ret) { }

	[Address(RVA = "0x1A1A4DC", Offset = "0x1A1A4DC", Length = "0x10")]
	[Token(Token = "0x60006CD")]
	internal static ShadowSamplingMode GetShadowSamplingModeForFormat(DefaultFormat format) { }

	[Address(RVA = "0x1A1AC88", Offset = "0x1A1AC88", Length = "0x10")]
	[Token(Token = "0x60006CC")]
	internal static ShadowSamplingMode GetShadowSamplingModeForFormat(RenderTextureFormat format) { }

	[Address(RVA = "0x1A1B1A8", Offset = "0x1A1B1A8", Length = "0x1C")]
	[ExcludeFromDocs]
	[Token(Token = "0x60006D3")]
	public static RenderTexture GetTemporary(int width, int height, int depthBuffer, RenderTextureFormat format, RenderTextureReadWrite readWrite, int antiAliasing, RenderTextureMemoryless memorylessMode, VRTextureUsage vrUsage) { }

	[Address(RVA = "0x1A1AF10", Offset = "0x1A1AF10", Length = "0x44")]
	[Token(Token = "0x60006D0")]
	public static RenderTexture GetTemporary(RenderTextureDescriptor desc) { }

	[Address(RVA = "0x1A1B104", Offset = "0x1A1B104", Length = "0xA4")]
	[Token(Token = "0x60006D2")]
	public static RenderTexture GetTemporary(int width, int height, int depthBuffer, RenderTextureFormat format, RenderTextureReadWrite readWrite, int antiAliasing, RenderTextureMemoryless memorylessMode, VRTextureUsage vrUsage, bool useDynamicScale) { }

	[Address(RVA = "0x1A1B230", Offset = "0x1A1B230", Length = "0x2C")]
	[ExcludeFromDocs]
	[Token(Token = "0x60006D7")]
	public static RenderTexture GetTemporary(int width, int height, int depthBuffer, RenderTextureFormat format) { }

	[Address(RVA = "0x1A1B208", Offset = "0x1A1B208", Length = "0x28")]
	[ExcludeFromDocs]
	[Token(Token = "0x60006D6")]
	public static RenderTexture GetTemporary(int width, int height, int depthBuffer, RenderTextureFormat format, RenderTextureReadWrite readWrite) { }

	[Address(RVA = "0x1A1B1E4", Offset = "0x1A1B1E4", Length = "0x24")]
	[ExcludeFromDocs]
	[Token(Token = "0x60006D5")]
	public static RenderTexture GetTemporary(int width, int height, int depthBuffer, RenderTextureFormat format, RenderTextureReadWrite readWrite, int antiAliasing) { }

	[Address(RVA = "0x1A1B1C4", Offset = "0x1A1B1C4", Length = "0x20")]
	[ExcludeFromDocs]
	[Token(Token = "0x60006D4")]
	public static RenderTexture GetTemporary(int width, int height, int depthBuffer, RenderTextureFormat format, RenderTextureReadWrite readWrite, int antiAliasing, RenderTextureMemoryless memorylessMode) { }

	[Address(RVA = "0x1A19A04", Offset = "0x1A19A04", Length = "0x6C")]
	[FreeFunction("GetRenderBufferManager().GetTextures().GetTempBuffer")]
	[Token(Token = "0x60006B4")]
	private static RenderTexture GetTemporary_Internal(RenderTextureDescriptor desc) { }

	[Address(RVA = "0x1A19A70", Offset = "0x1A19A70", Length = "0x3C")]
	[Token(Token = "0x60006FB")]
	private static IntPtr GetTemporary_Internal_Injected(in RenderTextureDescriptor desc) { }

	[Address(RVA = "0x1A1AF74", Offset = "0x1A1AF74", Length = "0xB0")]
	[Token(Token = "0x60006D1")]
	private static RenderTexture GetTemporaryImpl(int width, int height, GraphicsFormat depthStencilFormat, GraphicsFormat colorFormat, int antiAliasing = 1, RenderTextureMemoryless memorylessMode = 0, VRTextureUsage vrUsage = 0, bool useDynamicScale = false, ShadowSamplingMode shadowSamplingMode = 2) { }

	[Address(RVA = "0x1A1A84C", Offset = "0x1A1A84C", Length = "0x170")]
	[Token(Token = "0x60006C2")]
	private void Initialize(int width, int height, int depth, RenderTextureFormat format, RenderTextureReadWrite readWrite, int mipCount) { }

	[Address(RVA = "0x1A198C0", Offset = "0x1A198C0", Length = "0x3C")]
	[FreeFunction("RenderTextureScripting::Create")]
	[Token(Token = "0x60006B1")]
	private static void Internal_Create(RenderTexture rt) { }

	[Address(RVA = "0x1A19748", Offset = "0x1A19748", Length = "0x78")]
	[Token(Token = "0x60006AF")]
	public bool IsCreated() { }

	[Address(RVA = "0x1A197C0", Offset = "0x1A197C0", Length = "0x3C")]
	[Token(Token = "0x60006F7")]
	private static bool IsCreated_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A19694", Offset = "0x1A19694", Length = "0x78")]
	[Token(Token = "0x60006AE")]
	public void Release() { }

	[Address(RVA = "0x1A1970C", Offset = "0x1A1970C", Length = "0x3C")]
	[Token(Token = "0x60006F6")]
	private static void Release_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A19AAC", Offset = "0x1A19AAC", Length = "0x7C")]
	[FreeFunction("GetRenderBufferManager().GetTextures().ReleaseTempBuffer")]
	[Token(Token = "0x60006B5")]
	public static void ReleaseTemporary(RenderTexture temp) { }

	[Address(RVA = "0x1A19B28", Offset = "0x1A19B28", Length = "0x3C")]
	[Token(Token = "0x60006FC")]
	private static void ReleaseTemporary_Injected(IntPtr temp) { }

	[Address(RVA = "0x1A192A4", Offset = "0x1A192A4", Length = "0x4")]
	[Token(Token = "0x60006A6")]
	public static void set_active(RenderTexture value) { }

	[Address(RVA = "0x1A18964", Offset = "0x1A18964", Length = "0x80")]
	[Token(Token = "0x6000698")]
	public void set_autoGenerateMips(bool value) { }

	[Address(RVA = "0x1A189E4", Offset = "0x1A189E4", Length = "0x44")]
	[Token(Token = "0x60006E4")]
	private static void set_autoGenerateMips_Injected(IntPtr _unity_self, bool value) { }

	[Address(RVA = "0x1A188A0", Offset = "0x1A188A0", Length = "0x80")]
	[Token(Token = "0x6000697")]
	public void set_depthStencilFormat(GraphicsFormat value) { }

	[Address(RVA = "0x1A18920", Offset = "0x1A18920", Length = "0x44")]
	[Token(Token = "0x60006E3")]
	private static void set_depthStencilFormat_Injected(IntPtr _unity_self, GraphicsFormat value) { }

	[Address(RVA = "0x1A182B8", Offset = "0x1A182B8", Length = "0x80")]
	[Token(Token = "0x600068E")]
	public virtual void set_dimension(TextureDimension value) { }

	[Address(RVA = "0x1A18338", Offset = "0x1A18338", Length = "0x44")]
	[Token(Token = "0x60006DD")]
	private static void set_dimension_Injected(IntPtr _unity_self, TextureDimension value) { }

	[Address(RVA = "0x1A18DBC", Offset = "0x1A18DBC", Length = "0x80")]
	[Token(Token = "0x600069E")]
	public void set_enableRandomWrite(bool value) { }

	[Address(RVA = "0x1A18E3C", Offset = "0x1A18E3C", Length = "0x44")]
	[Token(Token = "0x60006EA")]
	private static void set_enableRandomWrite_Injected(IntPtr _unity_self, bool value) { }

	[Address(RVA = "0x1A1850C", Offset = "0x1A1850C", Length = "0x4")]
	[Token(Token = "0x6000692")]
	public void set_graphicsFormat(GraphicsFormat value) { }

	[Address(RVA = "0x1A18140", Offset = "0x1A18140", Length = "0x80")]
	[Token(Token = "0x600068C")]
	public virtual void set_height(int value) { }

	[Address(RVA = "0x1A181C0", Offset = "0x1A181C0", Length = "0x44")]
	[Token(Token = "0x60006DB")]
	private static void set_height_Injected(IntPtr _unity_self, int value) { }

	[Address(RVA = "0x1A18F34", Offset = "0x1A18F34", Length = "0x80")]
	[Token(Token = "0x60006A0")]
	public void set_useDynamicScale(bool value) { }

	[Address(RVA = "0x1A18FB4", Offset = "0x1A18FB4", Length = "0x44")]
	[Token(Token = "0x60006EC")]
	private static void set_useDynamicScale_Injected(IntPtr _unity_self, bool value) { }

	[Address(RVA = "0x1A185C4", Offset = "0x1A185C4", Length = "0x80")]
	[Token(Token = "0x6000694")]
	public void set_useMipMap(bool value) { }

	[Address(RVA = "0x1A18644", Offset = "0x1A18644", Length = "0x44")]
	[Token(Token = "0x60006E1")]
	private static void set_useMipMap_Injected(IntPtr _unity_self, bool value) { }

	[Address(RVA = "0x1A18ADC", Offset = "0x1A18ADC", Length = "0x80")]
	[Token(Token = "0x600069A")]
	public void set_volumeDepth(int value) { }

	[Address(RVA = "0x1A18B5C", Offset = "0x1A18B5C", Length = "0x44")]
	[Token(Token = "0x60006E6")]
	private static void set_volumeDepth_Injected(IntPtr _unity_self, int value) { }

	[Address(RVA = "0x1A17FC8", Offset = "0x1A17FC8", Length = "0x80")]
	[Token(Token = "0x600068A")]
	public virtual void set_width(int value) { }

	[Address(RVA = "0x1A18048", Offset = "0x1A18048", Length = "0x44")]
	[Token(Token = "0x60006D9")]
	private static void set_width_Injected(IntPtr _unity_self, int value) { }

	[Address(RVA = "0x1A191E8", Offset = "0x1A191E8", Length = "0x7C")]
	[FreeFunction("RenderTextureScripting::SetActive")]
	[Token(Token = "0x60006A4")]
	private static void SetActive(RenderTexture rt) { }

	[Address(RVA = "0x1A19264", Offset = "0x1A19264", Length = "0x3C")]
	[Token(Token = "0x60006F0")]
	private static void SetActive_Injected(IntPtr rt) { }

	[Address(RVA = "0x1A18440", Offset = "0x1A18440", Length = "0x80")]
	[NativeName("SetColorFormat")]
	[Token(Token = "0x6000690")]
	private void SetColorFormat(GraphicsFormat format) { }

	[Address(RVA = "0x1A184C0", Offset = "0x1A184C0", Length = "0x44")]
	[Token(Token = "0x60006DF")]
	private static void SetColorFormat_Injected(IntPtr _unity_self, GraphicsFormat format) { }

	[Address(RVA = "0x1A19450", Offset = "0x1A19450", Length = "0x80")]
	[Token(Token = "0x60006A9")]
	private void SetMipMapCount(int count) { }

	[Address(RVA = "0x1A194D0", Offset = "0x1A194D0", Length = "0x44")]
	[Token(Token = "0x60006F3")]
	private static void SetMipMapCount_Injected(IntPtr _unity_self, int count) { }

	[Address(RVA = "0x1A198FC", Offset = "0x1A198FC", Length = "0x80")]
	[NativeName("SetRenderTextureDescFromScript")]
	[Token(Token = "0x60006B2")]
	private void SetRenderTextureDescriptor(RenderTextureDescriptor desc) { }

	[Address(RVA = "0x1A1997C", Offset = "0x1A1997C", Length = "0x44")]
	[Token(Token = "0x60006F9")]
	private static void SetRenderTextureDescriptor_Injected(IntPtr _unity_self, in RenderTextureDescriptor desc) { }

	[Address(RVA = "0x1A19514", Offset = "0x1A19514", Length = "0x80")]
	[Token(Token = "0x60006AA")]
	internal void SetShadowSamplingMode(ShadowSamplingMode samplingMode) { }

	[Address(RVA = "0x1A19594", Offset = "0x1A19594", Length = "0x44")]
	[Token(Token = "0x60006F4")]
	private static void SetShadowSamplingMode_Injected(IntPtr _unity_self, ShadowSamplingMode samplingMode) { }

	[Address(RVA = "0x1A197FC", Offset = "0x1A197FC", Length = "0x80")]
	[Token(Token = "0x60006B0")]
	internal void SetSRGBReadWrite(bool srgb) { }

	[Address(RVA = "0x1A1987C", Offset = "0x1A1987C", Length = "0x44")]
	[Token(Token = "0x60006F8")]
	private static void SetSRGBReadWrite_Injected(IntPtr _unity_self, bool srgb) { }

	[Address(RVA = "0x1A19C78", Offset = "0x1A19C78", Length = "0x3C8")]
	[Token(Token = "0x60006C9")]
	private static void ValidateRenderTextureDesc(ref RenderTextureDescriptor desc) { }

	[Address(RVA = "0x1A1ADB4", Offset = "0x1A1ADB4", Length = "0xC0")]
	[Token(Token = "0x60006CE")]
	internal static void WarnAboutFallbackTo16BitsDepth(RenderTextureFormat format) { }

}

