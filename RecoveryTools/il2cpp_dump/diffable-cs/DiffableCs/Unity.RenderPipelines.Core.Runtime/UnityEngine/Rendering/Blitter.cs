namespace UnityEngine.Rendering;

[Token(Token = "0x20001AB")]
public static class Blitter
{
	[Token(Token = "0x20001AE")]
	private enum BlitColorAndDepthPassNames
	{
		ColorOnly = 0,
		ColorAndDepth = 1,
	}

	[Token(Token = "0x20001AC")]
	private static class BlitShaderIDs
	{
		[Token(Token = "0x4000841")]
		public static readonly int _BlitTexture; //Field offset: 0x0
		[Token(Token = "0x4000842")]
		public static readonly int _BlitCubeTexture; //Field offset: 0x4
		[Token(Token = "0x4000843")]
		public static readonly int _BlitScaleBias; //Field offset: 0x8
		[Token(Token = "0x4000844")]
		public static readonly int _BlitScaleBiasRt; //Field offset: 0xC
		[Token(Token = "0x4000845")]
		public static readonly int _BlitMipLevel; //Field offset: 0x10
		[Token(Token = "0x4000846")]
		public static readonly int _BlitTexArraySlice; //Field offset: 0x14
		[Token(Token = "0x4000847")]
		public static readonly int _BlitTextureSize; //Field offset: 0x18
		[Token(Token = "0x4000848")]
		public static readonly int _BlitPaddingSize; //Field offset: 0x1C
		[Token(Token = "0x4000849")]
		public static readonly int _BlitDecodeInstructions; //Field offset: 0x20
		[Token(Token = "0x400084A")]
		public static readonly int _InputDepth; //Field offset: 0x24

		[Address(RVA = "0x1948EAC", Offset = "0x1948EAC", Length = "0x238")]
		[Token(Token = "0x6000CAC")]
		private static BlitShaderIDs() { }

	}

	[Token(Token = "0x20001AD")]
	private enum BlitShaderPassNames
	{
		Nearest = 0,
		Bilinear = 1,
		NearestQuad = 2,
		BilinearQuad = 3,
		NearestQuadPadding = 4,
		BilinearQuadPadding = 5,
		NearestQuadPaddingRepeat = 6,
		BilinearQuadPaddingRepeat = 7,
		BilinearQuadPaddingOctahedral = 8,
		NearestQuadPaddingAlphaBlend = 9,
		BilinearQuadPaddingAlphaBlend = 10,
		NearestQuadPaddingAlphaBlendRepeat = 11,
		BilinearQuadPaddingAlphaBlendRepeat = 12,
		BilinearQuadPaddingAlphaBlendOctahedral = 13,
		CubeToOctahedral = 14,
		CubeToOctahedralLuminance = 15,
		CubeToOctahedralAlpha = 16,
		CubeToOctahedralRed = 17,
		BilinearQuadLuminance = 18,
		BilinearQuadAlpha = 19,
		BilinearQuadRed = 20,
		NearestCubeToOctahedralPadding = 21,
		BilinearCubeToOctahedralPadding = 22,
	}

	[Token(Token = "0x4000836")]
	private static Material s_Copy; //Field offset: 0x0
	[Token(Token = "0x4000837")]
	private static Material s_Blit; //Field offset: 0x8
	[Token(Token = "0x4000838")]
	private static Material s_BlitTexArray; //Field offset: 0x10
	[Token(Token = "0x4000839")]
	private static Material s_BlitTexArraySingleSlice; //Field offset: 0x18
	[Token(Token = "0x400083A")]
	private static Material s_BlitColorAndDepth; //Field offset: 0x20
	[Token(Token = "0x400083B")]
	private static MaterialPropertyBlock s_PropertyBlock; //Field offset: 0x28
	[Token(Token = "0x400083C")]
	private static Mesh s_TriangleMesh; //Field offset: 0x30
	[Token(Token = "0x400083D")]
	private static Mesh s_QuadMesh; //Field offset: 0x38
	[Token(Token = "0x400083E")]
	private static LocalKeyword s_DecodeHdrKeyword; //Field offset: 0x40
	[Token(Token = "0x400083F")]
	private static Int32[] s_BlitShaderPassIndicesMap; //Field offset: 0x58
	[Token(Token = "0x4000840")]
	private static Int32[] s_BlitColorAndDepthShaderPassIndicesMap; //Field offset: 0x60

	[Address(RVA = "0x1948E3C", Offset = "0x1948E3C", Length = "0x70")]
	[Token(Token = "0x6000CA7")]
	private static Blitter() { }

	[Address(RVA = "0x1944EC4", Offset = "0x1944EC4", Length = "0xD4")]
	[CompilerGenerated]
	[Token(Token = "0x6000CA9")]
	internal static Vector2[] <Initialize>g__GetFullScreenTriangleTexCoord|14_1() { }

	[Address(RVA = "0x1944E14", Offset = "0x1944E14", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000CA8")]
	internal static Vector3[] <Initialize>g__GetFullScreenTriangleVertexPosition|14_0(float z) { }

	[Address(RVA = "0x194503C", Offset = "0x194503C", Length = "0xB8")]
	[CompilerGenerated]
	[Token(Token = "0x6000CAB")]
	internal static Vector2[] <Initialize>g__GetQuadTexCoord|14_3() { }

	[Address(RVA = "0x1944F98", Offset = "0x1944F98", Length = "0xA4")]
	[CompilerGenerated]
	[Token(Token = "0x6000CAA")]
	internal static Vector3[] <Initialize>g__GetQuadVertexPosition|14_2(float z) { }

	[Address(RVA = "0x1947500", Offset = "0x1947500", Length = "0xF8")]
	[Token(Token = "0x6000C9C")]
	public static void BlitCameraTexture(CommandBuffer cmd, RTHandle source, RTHandle destination, Vector4 scaleBias, float mipLevel = 0, bool bilinear = false) { }

	[Address(RVA = "0x1946DBC", Offset = "0x1946DBC", Length = "0x15C")]
	[Token(Token = "0x6000C98")]
	public static void BlitCameraTexture(CommandBuffer cmd, RTHandle source, RTHandle destination, float mipLevel = 0, bool bilinear = false) { }

	[Address(RVA = "0x1947118", Offset = "0x1947118", Length = "0x154")]
	[Token(Token = "0x6000C9A")]
	public static void BlitCameraTexture(CommandBuffer cmd, RTHandle source, RTHandle destination, Material material, int pass) { }

	[Address(RVA = "0x194726C", Offset = "0x194726C", Length = "0x17C")]
	[Token(Token = "0x6000C9B")]
	public static void BlitCameraTexture(CommandBuffer cmd, RTHandle source, RTHandle destination, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, Material material, int pass) { }

	[Address(RVA = "0x19475F8", Offset = "0x19475F8", Length = "0x19C")]
	[Token(Token = "0x6000C9D")]
	public static void BlitCameraTexture(CommandBuffer cmd, RTHandle source, RTHandle destination, Rect destViewport, float mipLevel = 0, bool bilinear = false) { }

	[Address(RVA = "0x1946FBC", Offset = "0x1946FBC", Length = "0x15C")]
	[Token(Token = "0x6000C99")]
	public static void BlitCameraTexture2D(CommandBuffer cmd, RTHandle source, RTHandle destination, float mipLevel = 0, bool bilinear = false) { }

	[Address(RVA = "0x19463EC", Offset = "0x19463EC", Length = "0x200")]
	[Token(Token = "0x6000C8F")]
	public static void BlitColorAndDepth(CommandBuffer cmd, Texture sourceColor, RenderTexture sourceDepth, Vector4 scaleBias, float mipLevel, bool blitDepth) { }

	[Address(RVA = "0x194632C", Offset = "0x194632C", Length = "0xC0")]
	[Token(Token = "0x6000C8E")]
	public static void BlitColorAndDepth(RasterCommandBuffer cmd, Texture sourceColor, RenderTexture sourceDepth, Vector4 scaleBias, float mipLevel, bool blitDepth) { }

	[Address(RVA = "0x194837C", Offset = "0x194837C", Length = "0x1B8")]
	[Token(Token = "0x6000CA3")]
	public static void BlitCubeToOctahedral2DQuad(CommandBuffer cmd, Texture source, Vector4 scaleBiasRT, int mipLevelTex) { }

	[Address(RVA = "0x19488F4", Offset = "0x19488F4", Length = "0x294")]
	[Token(Token = "0x6000CA5")]
	public static void BlitCubeToOctahedral2DQuadSingleChannel(CommandBuffer cmd, Texture source, Vector4 scaleBiasRT, int mipLevelTex) { }

	[Address(RVA = "0x1948534", Offset = "0x1948534", Length = "0x3C0")]
	[Token(Token = "0x6000CA4")]
	public static void BlitCubeToOctahedral2DQuadWithPadding(CommandBuffer cmd, Texture source, Vector2 textureSize, Vector4 scaleBiasRT, int mipLevelTex, bool bilinear, int paddingInPixels, Nullable<Vector4> decodeInstructions = null) { }

	[Address(RVA = "0x1947F0C", Offset = "0x1947F0C", Length = "0x238")]
	[Token(Token = "0x6000CA1")]
	public static void BlitOctahedralWithPadding(CommandBuffer cmd, Texture source, Vector2 textureSize, Vector4 scaleBiasTex, Vector4 scaleBiasRT, int mipLevelTex, bool bilinear, int paddingInPixels) { }

	[Address(RVA = "0x1948144", Offset = "0x1948144", Length = "0x238")]
	[Token(Token = "0x6000CA2")]
	public static void BlitOctahedralWithPaddingMultiply(CommandBuffer cmd, Texture source, Vector2 textureSize, Vector4 scaleBiasTex, Vector4 scaleBiasRT, int mipLevelTex, bool bilinear, int paddingInPixels) { }

	[Address(RVA = "0x1947794", Offset = "0x1947794", Length = "0x200")]
	[Token(Token = "0x6000C9E")]
	public static void BlitQuad(CommandBuffer cmd, Texture source, Vector4 scaleBiasTex, Vector4 scaleBiasRT, int mipLevelTex, bool bilinear) { }

	[Address(RVA = "0x1948B88", Offset = "0x1948B88", Length = "0x2B4")]
	[Token(Token = "0x6000CA6")]
	public static void BlitQuadSingleChannel(CommandBuffer cmd, Texture source, Vector4 scaleBiasTex, Vector4 scaleBiasRT, int mipLevelTex) { }

	[Address(RVA = "0x1947994", Offset = "0x1947994", Length = "0x2BC")]
	[Token(Token = "0x6000C9F")]
	public static void BlitQuadWithPadding(CommandBuffer cmd, Texture source, Vector2 textureSize, Vector4 scaleBiasTex, Vector4 scaleBiasRT, int mipLevelTex, bool bilinear, int paddingInPixels) { }

	[Address(RVA = "0x1947C50", Offset = "0x1947C50", Length = "0x2BC")]
	[Token(Token = "0x6000CA0")]
	public static void BlitQuadWithPaddingMultiply(CommandBuffer cmd, Texture source, Vector2 textureSize, Vector4 scaleBiasTex, Vector4 scaleBiasRT, int mipLevelTex, bool bilinear, int paddingInPixels) { }

	[Address(RVA = "0x1946A3C", Offset = "0x1946A3C", Length = "0x1A0")]
	[Token(Token = "0x6000C95")]
	public static void BlitTexture(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, Material material, int pass) { }

	[Address(RVA = "0x1946CCC", Offset = "0x1946CCC", Length = "0xF0")]
	[Token(Token = "0x6000C97")]
	public static void BlitTexture(RasterCommandBuffer cmd, Vector4 scaleBias, Material material, int pass) { }

	[Address(RVA = "0x1946BDC", Offset = "0x1946BDC", Length = "0xF0")]
	[Token(Token = "0x6000C96")]
	public static void BlitTexture(CommandBuffer cmd, Vector4 scaleBias, Material material, int pass) { }

	[Address(RVA = "0x1946768", Offset = "0x1946768", Length = "0x14C")]
	[Token(Token = "0x6000C93")]
	public static void BlitTexture(CommandBuffer cmd, RenderTargetIdentifier source, Vector4 scaleBias, Material material, int pass) { }

	[Address(RVA = "0x194669C", Offset = "0x194669C", Length = "0xCC")]
	[Token(Token = "0x6000C92")]
	public static void BlitTexture(RasterCommandBuffer cmd, RenderTargetIdentifier source, Vector4 scaleBias, Material material, int pass) { }

	[Address(RVA = "0x1945DA4", Offset = "0x1945DA4", Length = "0x138")]
	[Token(Token = "0x6000C91")]
	public static void BlitTexture(CommandBuffer cmd, RTHandle source, Vector4 scaleBias, Material material, int pass) { }

	[Address(RVA = "0x19465EC", Offset = "0x19465EC", Length = "0xB0")]
	[Token(Token = "0x6000C90")]
	public static void BlitTexture(RasterCommandBuffer cmd, RTHandle source, Vector4 scaleBias, Material material, int pass) { }

	[Address(RVA = "0x1945F94", Offset = "0x1945F94", Length = "0x184")]
	[Token(Token = "0x6000C8B")]
	public static void BlitTexture(CommandBuffer cmd, RTHandle source, Vector4 scaleBias, float mipLevel, bool bilinear) { }

	[Address(RVA = "0x1945EDC", Offset = "0x1945EDC", Length = "0xB8")]
	[Token(Token = "0x6000C8A")]
	public static void BlitTexture(RasterCommandBuffer cmd, RTHandle source, Vector4 scaleBias, float mipLevel, bool bilinear) { }

	[Address(RVA = "0x1945C60", Offset = "0x1945C60", Length = "0x144")]
	[Token(Token = "0x6000C89")]
	internal static void BlitTexture(CommandBuffer cmd, RTHandle source, Vector4 scaleBias, Material material, int pass, float sourceMipLevel, int sourceDepthSlice) { }

	[Address(RVA = "0x1945B4C", Offset = "0x1945B4C", Length = "0x114")]
	[Token(Token = "0x6000C88")]
	internal static void BlitTexture(CommandBuffer cmd, RTHandle source, Vector4 scaleBias, float sourceMipLevel, int sourceDepthSlice, bool bilinear) { }

	[Address(RVA = "0x19468B4", Offset = "0x19468B4", Length = "0x188")]
	[Token(Token = "0x6000C94")]
	public static void BlitTexture(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, Material material, int pass) { }

	[Address(RVA = "0x19461D0", Offset = "0x19461D0", Length = "0x15C")]
	[Token(Token = "0x6000C8D")]
	public static void BlitTexture2D(CommandBuffer cmd, RTHandle source, Vector4 scaleBias, float mipLevel, bool bilinear) { }

	[Address(RVA = "0x1946118", Offset = "0x1946118", Length = "0xB8")]
	[Token(Token = "0x6000C8C")]
	public static void BlitTexture2D(RasterCommandBuffer cmd, RTHandle source, Vector4 scaleBias, float mipLevel, bool bilinear) { }

	[Address(RVA = "0x194592C", Offset = "0x194592C", Length = "0x80")]
	[Token(Token = "0x6000C85")]
	internal static bool CanCopyMSAA() { }

	[Address(RVA = "0x19459AC", Offset = "0x19459AC", Length = "0xB0")]
	[Token(Token = "0x6000C86")]
	internal static bool CanCopyMSAA(in TextureDesc sourceDesc) { }

	[Address(RVA = "0x19450F4", Offset = "0x19450F4", Length = "0x114")]
	[Token(Token = "0x6000C7C")]
	public static void Cleanup() { }

	[Address(RVA = "0x1945A5C", Offset = "0x1945A5C", Length = "0xF0")]
	[Token(Token = "0x6000C87")]
	internal static void CopyTexture(RasterCommandBuffer cmd, bool isMSAA, bool force2DForXR = false) { }

	[Address(RVA = "0x1945748", Offset = "0x1945748", Length = "0x16C")]
	[Token(Token = "0x6000C84")]
	internal static void DrawQuad(CommandBuffer cmd, Material material, int shaderPass, MaterialPropertyBlock propertyBlock) { }

	[Address(RVA = "0x19458B4", Offset = "0x19458B4", Length = "0x78")]
	[Token(Token = "0x6000C83")]
	internal static void DrawQuad(CommandBuffer cmd, Material material, int shaderPass) { }

	[Address(RVA = "0x19456C8", Offset = "0x19456C8", Length = "0x80")]
	[Token(Token = "0x6000C82")]
	internal static void DrawQuad(RasterCommandBuffer cmd, Material material, int shaderPass, MaterialPropertyBlock propertyBlock) { }

	[Address(RVA = "0x19455DC", Offset = "0x19455DC", Length = "0xEC")]
	[Token(Token = "0x6000C81")]
	internal static void DrawQuadMesh(CommandBuffer cmd, Material material, int shaderPass, MaterialPropertyBlock propertyBlock) { }

	[Address(RVA = "0x1945470", Offset = "0x1945470", Length = "0x16C")]
	[Token(Token = "0x6000C80")]
	internal static void DrawTriangle(CommandBuffer cmd, Material material, int shaderPass, MaterialPropertyBlock propertyBlock) { }

	[Address(RVA = "0x19453F8", Offset = "0x19453F8", Length = "0x78")]
	[Token(Token = "0x6000C7F")]
	internal static void DrawTriangle(CommandBuffer cmd, Material material, int shaderPass) { }

	[Address(RVA = "0x1945380", Offset = "0x1945380", Length = "0x78")]
	[Token(Token = "0x6000C7E")]
	internal static void DrawTriangle(RasterCommandBuffer cmd, Material material, int shaderPass) { }

	[Address(RVA = "0x1945290", Offset = "0x1945290", Length = "0xF0")]
	[Token(Token = "0x6000C7D")]
	public static Material GetBlitMaterial(TextureDimension dimension, bool singleSlice = false) { }

	[Address(RVA = "0x19445B4", Offset = "0x19445B4", Length = "0x768")]
	[Token(Token = "0x6000C7B")]
	public static void Initialize(Shader blitPS, Shader blitColorAndDepthPS) { }

}

