namespace UnityEngine.Rendering;

[Token(Token = "0x20001D1")]
public static class HDROutputUtils
{
	[Token(Token = "0x20001D3")]
	internal struct HDRDisplayInformation
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000900")]
		public int maxFullFrameToneMapLuminance; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000901")]
		public int maxToneMapLuminance; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000902")]
		public int minToneMapLuminance; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000903")]
		public float paperWhiteNits; //Field offset: 0xC

		[Address(RVA = "0x1952BC0", Offset = "0x1952BC0", Length = "0x10")]
		[Token(Token = "0x6000D82")]
		public HDRDisplayInformation(int maxFullFrameToneMapLuminance, int maxToneMapLuminance, int minToneMapLuminance, float hdrPaperWhiteNits) { }

	}

	[Flags]
	[Token(Token = "0x20001D2")]
	internal enum Operation
	{
		None = 0,
		ColorConversion = 1,
		ColorEncoding = 2,
	}

	[Token(Token = "0x20001D4")]
	internal static class ShaderKeywords
	{
		[Token(Token = "0x4000904")]
		public const string HDR_COLORSPACE_CONVERSION = "HDR_COLORSPACE_CONVERSION"; //Field offset: 0x0
		[Token(Token = "0x4000905")]
		public const string HDR_ENCODING = "HDR_ENCODING"; //Field offset: 0x0
		[Token(Token = "0x4000906")]
		public const string HDR_COLORSPACE_CONVERSION_AND_ENCODING = "HDR_COLORSPACE_CONVERSION_AND_ENCODING"; //Field offset: 0x0
		[Token(Token = "0x4000907")]
		public const string HDR_INPUT = "HDR_INPUT"; //Field offset: 0x0
		[Token(Token = "0x4000908")]
		internal static readonly ShaderKeyword HDRColorSpaceConversion; //Field offset: 0x0
		[Token(Token = "0x4000909")]
		internal static readonly ShaderKeyword HDREncoding; //Field offset: 0x10
		[Token(Token = "0x400090A")]
		internal static readonly ShaderKeyword HDRColorSpaceConversionAndEncoding; //Field offset: 0x20
		[Token(Token = "0x400090B")]
		internal static readonly ShaderKeyword HDRInput; //Field offset: 0x30

		[Address(RVA = "0x1952BD0", Offset = "0x1952BD0", Length = "0x134")]
		[Token(Token = "0x6000D83")]
		private static ShaderKeywords() { }

	}

	[Token(Token = "0x20001D5")]
	private static class ShaderPropertyId
	{
		[Token(Token = "0x400090C")]
		public static readonly int hdrColorSpace; //Field offset: 0x0
		[Token(Token = "0x400090D")]
		public static readonly int hdrEncoding; //Field offset: 0x4

		[Address(RVA = "0x1952D04", Offset = "0x1952D04", Length = "0xA0")]
		[Token(Token = "0x6000D84")]
		private static ShaderPropertyId() { }

	}


	[Address(RVA = "0x1952378", Offset = "0x1952378", Length = "0x254")]
	[Token(Token = "0x6000D7D")]
	public static void ConfigureHDROutput(Material material, ColorGamut gamut, Operation operations) { }

	[Address(RVA = "0x19525CC", Offset = "0x19525CC", Length = "0xCC")]
	[Token(Token = "0x6000D7E")]
	public static void ConfigureHDROutput(MaterialPropertyBlock properties, ColorGamut gamut) { }

	[Address(RVA = "0x1952698", Offset = "0x1952698", Length = "0x1C8")]
	[Token(Token = "0x6000D7F")]
	public static void ConfigureHDROutput(Material material, Operation operations) { }

	[Address(RVA = "0x1952860", Offset = "0x1952860", Length = "0x254")]
	[Token(Token = "0x6000D80")]
	public static void ConfigureHDROutput(ComputeShader computeShader, ColorGamut gamut, Operation operations) { }

	[Address(RVA = "0x1952200", Offset = "0x1952200", Length = "0x178")]
	[Token(Token = "0x6000D7C")]
	public static bool GetColorEncodingForGamut(ColorGamut gamut, out int encoding) { }

	[Address(RVA = "0x1952004", Offset = "0x1952004", Length = "0x1FC")]
	[Token(Token = "0x6000D7B")]
	public static bool GetColorSpaceForGamut(ColorGamut gamut, out int colorspace) { }

	[Address(RVA = "0x1952AB4", Offset = "0x1952AB4", Length = "0x10C")]
	[Token(Token = "0x6000D81")]
	public static bool IsShaderVariantValid(ShaderKeywordSet shaderKeywordSet, bool isHDREnabled) { }

}

