namespace UnityEngine.Rendering;

[Token(Token = "0x20001BA")]
public static class FSRUtils
{
	[Token(Token = "0x20001BB")]
	private static class ShaderConstants
	{
		[Token(Token = "0x4000899")]
		public static readonly int _FsrEasuConstants0; //Field offset: 0x0
		[Token(Token = "0x400089A")]
		public static readonly int _FsrEasuConstants1; //Field offset: 0x4
		[Token(Token = "0x400089B")]
		public static readonly int _FsrEasuConstants2; //Field offset: 0x8
		[Token(Token = "0x400089C")]
		public static readonly int _FsrEasuConstants3; //Field offset: 0xC
		[Token(Token = "0x400089D")]
		public static readonly int _FsrRcasConstants; //Field offset: 0x10

		[Address(RVA = "0x194F4B0", Offset = "0x194F4B0", Length = "0x138")]
		[Token(Token = "0x6000D36")]
		private static ShaderConstants() { }

	}

	[Token(Token = "0x4000896")]
	internal const float kMaxSharpnessStops = 2.5; //Field offset: 0x0
	[Token(Token = "0x4000897")]
	public const float kDefaultSharpnessStops = 0.2; //Field offset: 0x0
	[Token(Token = "0x4000898")]
	public const float kDefaultSharpnessLinear = 0.92; //Field offset: 0x0

	[Address(RVA = "0x194F494", Offset = "0x194F494", Length = "0x1C")]
	[Token(Token = "0x6000D35")]
	public static bool IsSupported() { }

	[Address(RVA = "0x194F220", Offset = "0x194F220", Length = "0x180")]
	[Token(Token = "0x6000D30")]
	public static void SetEasuConstants(CommandBuffer cmd, Vector2 inputViewportSizeInPixels, Vector2 inputImageSizeInPixels, Vector2 outputImageSizeInPixels) { }

	[Address(RVA = "0x194F3A0", Offset = "0x194F3A0", Length = "0x14")]
	[Token(Token = "0x6000D31")]
	public static void SetEasuConstants(BaseCommandBuffer cmd, Vector2 inputViewportSizeInPixels, Vector2 inputImageSizeInPixels, Vector2 outputImageSizeInPixels) { }

	[Address(RVA = "0x194F3B4", Offset = "0x194F3B4", Length = "0xA8")]
	[Token(Token = "0x6000D32")]
	public static void SetRcasConstants(CommandBuffer cmd, float sharpnessStops = 0.2) { }

	[Address(RVA = "0x194F45C", Offset = "0x194F45C", Length = "0x14")]
	[Token(Token = "0x6000D33")]
	public static void SetRcasConstantsLinear(CommandBuffer cmd, float sharpnessLinear = 0.92) { }

	[Address(RVA = "0x194F470", Offset = "0x194F470", Length = "0x24")]
	[Token(Token = "0x6000D34")]
	public static void SetRcasConstantsLinear(RasterCommandBuffer cmd, float sharpnessLinear = 0.92) { }

}

