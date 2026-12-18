namespace UnityEngine.Experimental.Rendering;

[NativeHeader("Runtime/Graphics/Format.h")]
[NativeHeader("Runtime/Graphics/TextureFormat.h")]
[NativeHeader("Runtime/Graphics/GraphicsFormatUtility.bindings.h")]
[Token(Token = "0x200038A")]
public class GraphicsFormatUtility
{
	[Token(Token = "0x4000C8A")]
	private static readonly GraphicsFormat[] tableNoStencil; //Field offset: 0x0
	[Token(Token = "0x4000C8B")]
	private static readonly GraphicsFormat[] tableStencil; //Field offset: 0x8

	[Address(RVA = "0x1A70934", Offset = "0x1A70934", Length = "0xD0")]
	[Token(Token = "0x600130F")]
	private static GraphicsFormatUtility() { }

	[Address(RVA = "0x1A705EC", Offset = "0x1A705EC", Length = "0x78")]
	[Token(Token = "0x6001302")]
	internal static bool CanDecompressFormat(GraphicsFormat format) { }

	[Address(RVA = "0x1A705A8", Offset = "0x1A705A8", Length = "0x44")]
	[FreeFunction(IsThreadSafe = True)]
	[Token(Token = "0x6001301")]
	private static bool CanDecompressFormat(GraphicsFormat format, bool wholeImage) { }

	[Address(RVA = "0x1A708F8", Offset = "0x1A708F8", Length = "0x3C")]
	[FreeFunction(IsThreadSafe = True)]
	[Token(Token = "0x600130E")]
	public static uint GetBlockSize(GraphicsFormat format) { }

	[Address(RVA = "0x1A704BC", Offset = "0x1A704BC", Length = "0x3C")]
	[FreeFunction(IsThreadSafe = True)]
	[Token(Token = "0x60012FE")]
	public static uint GetComponentCount(GraphicsFormat format) { }

	[Address(RVA = "0x1A70188", Offset = "0x1A70188", Length = "0x3C")]
	[FreeFunction(IsThreadSafe = True)]
	[Token(Token = "0x60012F8")]
	public static int GetDepthBits(GraphicsFormat format) { }

	[Address(RVA = "0x1A70114", Offset = "0x1A70114", Length = "0x74")]
	[Token(Token = "0x60012F7")]
	public static GraphicsFormat GetDepthStencilFormat(int depthBits) { }

	[Address(RVA = "0x1A701C4", Offset = "0x1A701C4", Length = "0x208")]
	[Token(Token = "0x60012F9")]
	public static GraphicsFormat GetDepthStencilFormat(int minimumDepthBits, int minimumStencilBits) { }

	[Address(RVA = "0x1A700D8", Offset = "0x1A700D8", Length = "0x3C")]
	[FreeFunction(IsThreadSafe = True)]
	[Token(Token = "0x60012F6")]
	private static GraphicsFormat GetDepthStencilFormatFromBitsLegacy_Native(int minimumDepthBits) { }

	[Address(RVA = "0x1A6FDB8", Offset = "0x1A6FDB8", Length = "0xCC")]
	[FreeFunction("GetGraphicsFormat_Native_Texture")]
	[Token(Token = "0x60012F0")]
	internal static GraphicsFormat GetFormat(Texture texture) { }

	[Address(RVA = "0x1A6FE84", Offset = "0x1A6FE84", Length = "0x3C")]
	[Token(Token = "0x6001310")]
	private static GraphicsFormat GetFormat_Injected(IntPtr texture) { }

	[Address(RVA = "0x1A70050", Offset = "0x1A70050", Length = "0x88")]
	[Token(Token = "0x60012F5")]
	public static GraphicsFormat GetGraphicsFormat(RenderTextureFormat format, RenderTextureReadWrite readWrite) { }

	[Address(RVA = "0x1A6FEC0", Offset = "0x1A6FEC0", Length = "0x84")]
	[Token(Token = "0x60012F1")]
	public static GraphicsFormat GetGraphicsFormat(TextureFormat format, bool isSRGB) { }

	[Address(RVA = "0x1A6FF88", Offset = "0x1A6FF88", Length = "0x84")]
	[Token(Token = "0x60012F3")]
	public static GraphicsFormat GetGraphicsFormat(RenderTextureFormat format, bool isSRGB) { }

	[Address(RVA = "0x1A7000C", Offset = "0x1A7000C", Length = "0x44")]
	[FreeFunction(IsThreadSafe = False)]
	[Token(Token = "0x60012F4")]
	private static GraphicsFormat GetGraphicsFormat_Native_RenderTextureFormat(RenderTextureFormat format, bool isSRGB) { }

	[Address(RVA = "0x1A6FF44", Offset = "0x1A6FF44", Length = "0x44")]
	[FreeFunction(IsThreadSafe = True)]
	[Token(Token = "0x60012F2")]
	private static GraphicsFormat GetGraphicsFormat_Native_TextureFormat(TextureFormat format, bool isSRGB) { }

	[Address(RVA = "0x1A70444", Offset = "0x1A70444", Length = "0x3C")]
	[FreeFunction(IsThreadSafe = True)]
	[Token(Token = "0x60012FC")]
	public static GraphicsFormat GetLinearFormat(GraphicsFormat format) { }

	[Address(RVA = "0x1A70480", Offset = "0x1A70480", Length = "0x3C")]
	[FreeFunction(IsThreadSafe = True)]
	[Token(Token = "0x60012FD")]
	public static RenderTextureFormat GetRenderTextureFormat(GraphicsFormat format) { }

	[Address(RVA = "0x1A70408", Offset = "0x1A70408", Length = "0x3C")]
	[FreeFunction(IsThreadSafe = True)]
	[Token(Token = "0x60012FB")]
	public static GraphicsFormat GetSRGBFormat(GraphicsFormat format) { }

	[Address(RVA = "0x1A708BC", Offset = "0x1A708BC", Length = "0x3C")]
	[FreeFunction(IsThreadSafe = True)]
	[Token(Token = "0x600130D")]
	public static FormatSwizzle GetSwizzleA(GraphicsFormat format) { }

	[Address(RVA = "0x1A70880", Offset = "0x1A70880", Length = "0x3C")]
	[FreeFunction(IsThreadSafe = True)]
	[Token(Token = "0x600130C")]
	public static FormatSwizzle GetSwizzleB(GraphicsFormat format) { }

	[Address(RVA = "0x1A70844", Offset = "0x1A70844", Length = "0x3C")]
	[FreeFunction(IsThreadSafe = True)]
	[Token(Token = "0x600130B")]
	public static FormatSwizzle GetSwizzleG(GraphicsFormat format) { }

	[Address(RVA = "0x1A70808", Offset = "0x1A70808", Length = "0x3C")]
	[FreeFunction(IsThreadSafe = True)]
	[Token(Token = "0x600130A")]
	public static FormatSwizzle GetSwizzleR(GraphicsFormat format) { }

	[Address(RVA = "0x1A706A0", Offset = "0x1A706A0", Length = "0x3C")]
	[FreeFunction(IsThreadSafe = True)]
	[Token(Token = "0x6001304")]
	public static bool HasAlphaChannel(GraphicsFormat format) { }

	[Address(RVA = "0x1A70664", Offset = "0x1A70664", Length = "0x3C")]
	[FreeFunction(IsThreadSafe = True)]
	[Token(Token = "0x6001303")]
	public static bool IsAlphaOnlyFormat(GraphicsFormat format) { }

	[Address(RVA = "0x1A70534", Offset = "0x1A70534", Length = "0x74")]
	[Token(Token = "0x6001300")]
	public static bool IsCompressedFormat(TextureFormat format) { }

	[Address(RVA = "0x1A704F8", Offset = "0x1A704F8", Length = "0x3C")]
	[FreeFunction(IsThreadSafe = True)]
	[Token(Token = "0x60012FF")]
	private static bool IsCompressedFormat_Native_TextureFormat(TextureFormat format) { }

	[Address(RVA = "0x1A707CC", Offset = "0x1A707CC", Length = "0x3C")]
	[FreeFunction("IsCompressedCrunchTextureFormat", IsThreadSafe = True)]
	[Token(Token = "0x6001309")]
	public static bool IsCrunchFormat(TextureFormat format) { }

	[Address(RVA = "0x1A706DC", Offset = "0x1A706DC", Length = "0x3C")]
	[FreeFunction(IsThreadSafe = True)]
	[Token(Token = "0x6001305")]
	public static bool IsDepthFormat(GraphicsFormat format) { }

	[Address(RVA = "0x1A70754", Offset = "0x1A70754", Length = "0x3C")]
	[FreeFunction(IsThreadSafe = True)]
	[Token(Token = "0x6001307")]
	public static bool IsDepthStencilFormat(GraphicsFormat format) { }

	[Address(RVA = "0x1A70790", Offset = "0x1A70790", Length = "0x3C")]
	[FreeFunction(IsThreadSafe = True)]
	[Token(Token = "0x6001308")]
	public static bool IsPVRTCFormat(GraphicsFormat format) { }

	[Address(RVA = "0x1A703CC", Offset = "0x1A703CC", Length = "0x3C")]
	[FreeFunction(IsThreadSafe = True)]
	[Token(Token = "0x60012FA")]
	public static bool IsSRGBFormat(GraphicsFormat format) { }

	[Address(RVA = "0x1A70718", Offset = "0x1A70718", Length = "0x3C")]
	[FreeFunction(IsThreadSafe = True)]
	[Token(Token = "0x6001306")]
	public static bool IsStencilFormat(GraphicsFormat format) { }

}

