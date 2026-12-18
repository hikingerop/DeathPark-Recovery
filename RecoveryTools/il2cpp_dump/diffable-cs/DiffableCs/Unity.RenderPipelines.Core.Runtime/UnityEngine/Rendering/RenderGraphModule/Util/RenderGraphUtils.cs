namespace UnityEngine.Rendering.RenderGraphModule.Util;

[Extension]
[Token(Token = "0x2000277")]
public static class RenderGraphUtils
{
	[CompilerGenerated]
	[Token(Token = "0x200027E")]
	private sealed class <>c
	{
		[Token(Token = "0x4000B3E")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000B3F")]
		public static BaseRenderFunc<CopyPassData, RasterGraphContext> <>9__8_0; //Field offset: 0x8
		[Token(Token = "0x4000B40")]
		public static BaseRenderFunc<BlitPassData, UnsafeGraphContext> <>9__14_0; //Field offset: 0x10
		[Token(Token = "0x4000B41")]
		public static BaseRenderFunc<BlitMaterialPassData, UnsafeGraphContext> <>9__20_0; //Field offset: 0x18

		[Address(RVA = "0x197CA80", Offset = "0x197CA80", Length = "0x5C")]
		[Token(Token = "0x6001180")]
		private static <>c() { }

		[Address(RVA = "0x197CADC", Offset = "0x197CADC", Length = "0x8")]
		[Token(Token = "0x6001181")]
		public <>c() { }

		[Address(RVA = "0x197CB50", Offset = "0x197CB50", Length = "0x64")]
		[Token(Token = "0x6001183")]
		internal void <AddBlitPass>b__14_0(BlitPassData data, UnsafeGraphContext context) { }

		[Address(RVA = "0x197CBB4", Offset = "0x197CBB4", Length = "0x64")]
		[Token(Token = "0x6001184")]
		internal void <AddBlitPass>b__20_0(BlitMaterialPassData data, UnsafeGraphContext context) { }

		[Address(RVA = "0x197CAE4", Offset = "0x197CAE4", Length = "0x6C")]
		[Token(Token = "0x6001182")]
		internal void <AddCopyPass>b__8_0(CopyPassData data, RasterGraphContext context) { }

	}

	[Token(Token = "0x2000279")]
	internal enum BlitFilterMode
	{
		ClampNearest = 0,
		ClampBilinear = 1,
	}

	[Token(Token = "0x200027C")]
	internal struct BlitMaterialParameters
	{
		[Token(Token = "0x4000B15")]
		private static readonly int blitTextureProperty; //Field offset: 0x0
		[Token(Token = "0x4000B16")]
		private static readonly int blitSliceProperty; //Field offset: 0x4
		[Token(Token = "0x4000B17")]
		private static readonly int blitMipProperty; //Field offset: 0x8
		[Token(Token = "0x4000B18")]
		private static readonly int blitScaleBias; //Field offset: 0xC
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000B19")]
		public TextureHandle source; //Field offset: 0x0
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B1A")]
		public TextureHandle destination; //Field offset: 0x10
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000B1B")]
		public Vector2 scale; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000B1C")]
		public Vector2 offset; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000B1D")]
		public int sourceSlice; //Field offset: 0x30
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000B1E")]
		public int destinationSlice; //Field offset: 0x34
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000B1F")]
		public int numSlices; //Field offset: 0x38
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000B20")]
		public int sourceMip; //Field offset: 0x3C
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000B21")]
		public int destinationMip; //Field offset: 0x40
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000B22")]
		public int numMips; //Field offset: 0x44
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000B23")]
		public Material material; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000B24")]
		public int shaderPass; //Field offset: 0x50
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000B25")]
		public MaterialPropertyBlock propertyBlock; //Field offset: 0x58
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000B26")]
		public int sourceTexturePropertyID; //Field offset: 0x60
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x4000B27")]
		public int sourceSlicePropertyID; //Field offset: 0x64
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000B28")]
		public int sourceMipPropertyID; //Field offset: 0x68
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x4000B29")]
		public int scaleBiasPropertyID; //Field offset: 0x6C
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000B2A")]
		public FullScreenGeometryType geometry; //Field offset: 0x70

		[Address(RVA = "0x197C970", Offset = "0x197C970", Length = "0x108")]
		[Token(Token = "0x600117E")]
		private static BlitMaterialParameters() { }

		[Address(RVA = "0x197C1E4", Offset = "0x197C1E4", Length = "0x120")]
		[Token(Token = "0x6001178")]
		public BlitMaterialParameters(TextureHandle source, TextureHandle destination, Material material, int shaderPass) { }

		[Address(RVA = "0x197C304", Offset = "0x197C304", Length = "0xEC")]
		[Token(Token = "0x6001179")]
		public BlitMaterialParameters(TextureHandle source, TextureHandle destination, Vector2 scale, Vector2 offset, Material material, int shaderPass) { }

		[Address(RVA = "0x197C3F0", Offset = "0x197C3F0", Length = "0x17C")]
		[Token(Token = "0x600117A")]
		public BlitMaterialParameters(TextureHandle source, TextureHandle destination, Material material, int shaderPass, MaterialPropertyBlock mpb, int destinationSlice, int destinationMip, int numSlices = -1, int numMips = 1, int sourceSlice = -1, int sourceMip = -1, FullScreenGeometryType geometry = 0, int sourceTexturePropertyID = -1, int sourceSlicePropertyID = -1, int sourceMipPropertyID = -1) { }

		[Address(RVA = "0x197C56C", Offset = "0x197C56C", Length = "0x180")]
		[Token(Token = "0x600117B")]
		public BlitMaterialParameters(TextureHandle source, TextureHandle destination, Vector2 scale, Vector2 offset, Material material, int shaderPass, MaterialPropertyBlock mpb, int destinationSlice, int destinationMip, int numSlices = -1, int numMips = 1, int sourceSlice = -1, int sourceMip = -1, FullScreenGeometryType geometry = 0, int sourceTexturePropertyID = -1, int sourceSlicePropertyID = -1, int sourceMipPropertyID = -1, int scaleBiasPropertyID = -1) { }

		[Address(RVA = "0x197C6EC", Offset = "0x197C6EC", Length = "0x15C")]
		[Token(Token = "0x600117C")]
		public BlitMaterialParameters(TextureHandle source, TextureHandle destination, Material material, int shaderPass, MaterialPropertyBlock mpb, FullScreenGeometryType geometry = 0, int sourceTexturePropertyID = -1, int sourceSlicePropertyID = -1, int sourceMipPropertyID = -1) { }

		[Address(RVA = "0x197C848", Offset = "0x197C848", Length = "0x128")]
		[Token(Token = "0x600117D")]
		public BlitMaterialParameters(TextureHandle source, TextureHandle destination, Vector2 scale, Vector2 offset, Material material, int shaderPass, MaterialPropertyBlock mpb, FullScreenGeometryType geometry = 0, int sourceTexturePropertyID = -1, int sourceSlicePropertyID = -1, int sourceMipPropertyID = -1, int scaleBiasPropertyID = -1) { }

	}

	[Token(Token = "0x200027D")]
	private class BlitMaterialPassData
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B2B")]
		public int sourceTexturePropertyID; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000B2C")]
		public TextureHandle source; //Field offset: 0x14
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000B2D")]
		public TextureHandle destination; //Field offset: 0x24
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000B2E")]
		public Vector2 scale; //Field offset: 0x34
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000B2F")]
		public Vector2 offset; //Field offset: 0x3C
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000B30")]
		public Material material; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000B31")]
		public int shaderPass; //Field offset: 0x50
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000B32")]
		public MaterialPropertyBlock propertyBlock; //Field offset: 0x58
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000B33")]
		public int sourceSlice; //Field offset: 0x60
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x4000B34")]
		public int destinationSlice; //Field offset: 0x64
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000B35")]
		public int numSlices; //Field offset: 0x68
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x4000B36")]
		public int sourceMip; //Field offset: 0x6C
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000B37")]
		public int destinationMip; //Field offset: 0x70
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000B38")]
		public int numMips; //Field offset: 0x74
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000B39")]
		public FullScreenGeometryType geometry; //Field offset: 0x78
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x4000B3A")]
		public int sourceSlicePropertyID; //Field offset: 0x7C
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4000B3B")]
		public int sourceMipPropertyID; //Field offset: 0x80
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x4000B3C")]
		public int scaleBiasPropertyID; //Field offset: 0x84
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000B3D")]
		public bool isXR; //Field offset: 0x88

		[Address(RVA = "0x197CA78", Offset = "0x197CA78", Length = "0x8")]
		[Token(Token = "0x600117F")]
		public BlitMaterialPassData() { }

	}

	[Token(Token = "0x200027A")]
	private class BlitPassData
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B05")]
		public TextureHandle source; //Field offset: 0x10
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000B06")]
		public TextureHandle destination; //Field offset: 0x20
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000B07")]
		public Vector2 scale; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000B08")]
		public Vector2 offset; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000B09")]
		public int sourceSlice; //Field offset: 0x40
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000B0A")]
		public int destinationSlice; //Field offset: 0x44
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000B0B")]
		public int numSlices; //Field offset: 0x48
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000B0C")]
		public int sourceMip; //Field offset: 0x4C
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000B0D")]
		public int destinationMip; //Field offset: 0x50
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000B0E")]
		public int numMips; //Field offset: 0x54
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000B0F")]
		public BlitFilterMode filterMode; //Field offset: 0x58
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000B10")]
		public bool isXR; //Field offset: 0x5C

		[Address(RVA = "0x197C1DC", Offset = "0x197C1DC", Length = "0x8")]
		[Token(Token = "0x6001177")]
		public BlitPassData() { }

	}

	[Token(Token = "0x2000278")]
	private class CopyPassData
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B00")]
		public bool isMSAA; //Field offset: 0x10
		[FieldOffset(Offset = "0x11")]
		[Token(Token = "0x4000B01")]
		public bool force2DForXR; //Field offset: 0x11

		[Address(RVA = "0x197C1D4", Offset = "0x197C1D4", Length = "0x8")]
		[Token(Token = "0x6001176")]
		public CopyPassData() { }

	}

	[Token(Token = "0x200027B")]
	internal enum FullScreenGeometryType
	{
		Mesh = 0,
		ProceduralTriangle = 1,
		ProceduralQuad = 2,
	}

	[Token(Token = "0x4000AFD")]
	private static MaterialPropertyBlock s_PropertyBlock; //Field offset: 0x0
	[Token(Token = "0x4000AFE")]
	private const string DisableTexture2DXArray = "DISABLE_TEXTURE2D_X_ARRAY"; //Field offset: 0x0
	[Token(Token = "0x4000AFF")]
	private static Vector4 s_BlitScaleBias; //Field offset: 0x8

	[Address(RVA = "0x197C158", Offset = "0x197C158", Length = "0x7C")]
	[Token(Token = "0x6001175")]
	private static RenderGraphUtils() { }

	[Address(RVA = "0x197A8AC", Offset = "0x197A8AC", Length = "0x678")]
	[Extension]
	[Token(Token = "0x6001171")]
	public static void AddBlitPass(RenderGraph graph, TextureHandle source, TextureHandle destination, Vector2 scale, Vector2 offset, int sourceSlice = 0, int destinationSlice = 0, int numSlices = -1, int sourceMip = 0, int destinationMip = 0, int numMips = 1, BlitFilterMode filterMode = 1, string passName = "Blit Pass Utility", string file = "", int line = 0) { }

	[Address(RVA = "0x197B22C", Offset = "0x197B22C", Length = "0x9AC")]
	[Extension]
	[Token(Token = "0x6001173")]
	public static void AddBlitPass(RenderGraph graph, BlitMaterialParameters blitParameters, string passName = "Blit Pass Utility w. Material", string file = "", int line = 0) { }

	[Address(RVA = "0x1979FDC", Offset = "0x1979FDC", Length = "0x664")]
	[Extension]
	[Token(Token = "0x600116D")]
	public static void AddCopyPass(RenderGraph graph, TextureHandle source, TextureHandle destination, string passName = "Copy Pass Utility", string file = "", int line = 0) { }

	[Address(RVA = "0x197A640", Offset = "0x197A640", Length = "0xA8")]
	[Extension]
	[Token(Token = "0x600116E")]
	public static void AddCopyPass(RenderGraph graph, TextureHandle source, TextureHandle destination, int sourceSlice, int destinationSlice = 0, int sourceMip = 0, int destinationMip = 0, string passName = "Copy Pass Utility", string file = "", int line = 0) { }

	[Address(RVA = "0x197BBD8", Offset = "0x197BBD8", Length = "0x580")]
	[Token(Token = "0x6001174")]
	private static void BlitMaterialRenderFunc(BlitMaterialPassData data, UnsafeGraphContext context) { }

	[Address(RVA = "0x197AF24", Offset = "0x197AF24", Length = "0x308")]
	[Token(Token = "0x6001172")]
	private static void BlitRenderFunc(BlitPassData data, UnsafeGraphContext context) { }

	[Address(RVA = "0x1979DBC", Offset = "0x1979DBC", Length = "0x8C")]
	[Token(Token = "0x6001168")]
	public static bool CanAddCopyPassMSAA() { }

	[Address(RVA = "0x1979E8C", Offset = "0x1979E8C", Length = "0x94")]
	[Token(Token = "0x6001169")]
	public static bool CanAddCopyPassMSAA(in TextureDesc sourceDesc) { }

	[Address(RVA = "0x197A6E8", Offset = "0x197A6E8", Length = "0x7C")]
	[Token(Token = "0x600116F")]
	private static void CopyRenderFunc(CopyPassData data, RasterGraphContext rgContext) { }

	[Address(RVA = "0x1979E48", Offset = "0x1979E48", Length = "0x44")]
	[Token(Token = "0x600116B")]
	internal static bool IsFramebufferFetchEmulationMSAASupportedOnCurrentPlatform() { }

	[Address(RVA = "0x1979F20", Offset = "0x1979F20", Length = "0x8")]
	[Token(Token = "0x600116A")]
	internal static bool IsFramebufferFetchEmulationSupportedOnCurrentPlatform() { }

	[Address(RVA = "0x1979F28", Offset = "0x1979F28", Length = "0xB4")]
	[Extension]
	[Token(Token = "0x600116C")]
	public static bool IsFramebufferFetchSupportedOnCurrentPlatform(RenderGraph graph, in TextureHandle tex) { }

	[Address(RVA = "0x197A764", Offset = "0x197A764", Length = "0x148")]
	[Token(Token = "0x6001170")]
	internal static bool IsTextureXR(ref TextureDesc destDesc, int sourceSlice, int destinationSlice, int numSlices, int numMips) { }

}

