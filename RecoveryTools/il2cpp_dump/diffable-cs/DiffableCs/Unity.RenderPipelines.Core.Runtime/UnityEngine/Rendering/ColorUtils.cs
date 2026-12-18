namespace UnityEngine.Rendering;

[Token(Token = "0x20001B2")]
public static class ColorUtils
{
	[Token(Token = "0x400086F")]
	public static float s_LightMeterCalibrationConstant; //Field offset: 0x0
	[Token(Token = "0x4000870")]
	public static float s_LensAttenuation; //Field offset: 0x4

	[Token(Token = "0x170001A7")]
	public static float lensImperfectionExposureScale
	{
		[Address(RVA = "0x19498F0", Offset = "0x19498F0", Length = "0x70")]
		[Token(Token = "0x6000CB6")]
		 get { } //Length: 112
	}

	[Address(RVA = "0x194A478", Offset = "0x194A478", Length = "0x50")]
	[Token(Token = "0x6000CC5")]
	private static ColorUtils() { }

	[Address(RVA = "0x194998C", Offset = "0x194998C", Length = "0x90")]
	[Token(Token = "0x6000CB8")]
	public static Vector3 CIExyToLMS(float x, float y) { }

	[Address(RVA = "0x1949A1C", Offset = "0x1949A1C", Length = "0x15C")]
	[Token(Token = "0x6000CB9")]
	public static Vector3 ColorBalanceToLMSCoeffs(float temperature, float tint) { }

	[Address(RVA = "0x194A108", Offset = "0x194A108", Length = "0x8C")]
	[Token(Token = "0x6000CBE")]
	public static float ComputeEV100(float aperture, float shutterSpeed, float ISO) { }

	[Address(RVA = "0x194A2C0", Offset = "0x194A2C0", Length = "0xC0")]
	[Token(Token = "0x6000CC1")]
	public static float ComputeEV100FromAvgLuminance(float avgLuminance) { }

	[Address(RVA = "0x194A380", Offset = "0x194A380", Length = "0x3C")]
	[Token(Token = "0x6000CC2")]
	public static float ComputeISO(float aperture, float shutterSpeed, float targetEV100) { }

	[Address(RVA = "0x194A194", Offset = "0x194A194", Length = "0x74")]
	[Token(Token = "0x6000CBF")]
	public static float ConvertEV100ToExposure(float EV100) { }

	[Address(RVA = "0x194A208", Offset = "0x194A208", Length = "0xB8")]
	[Token(Token = "0x6000CC0")]
	public static float ConvertExposureToEV100(float exposure) { }

	[Address(RVA = "0x19498F0", Offset = "0x19498F0", Length = "0x70")]
	[Token(Token = "0x6000CB6")]
	public static float get_lensImperfectionExposureScale() { }

	[Address(RVA = "0x194A028", Offset = "0x194A028", Length = "0x30")]
	[Token(Token = "0x6000CBD")]
	public static float Luminance(in Color color) { }

	[Address(RVA = "0x1949D68", Offset = "0x1949D68", Length = "0x2C0")]
	[Token(Token = "0x6000CBB")]
	public static ValueTuple<Vector4, Vector4, Vector4> PrepareLiftGammaGain(in Vector4 inLift, in Vector4 inGamma, in Vector4 inGain) { }

	[Address(RVA = "0x1949B78", Offset = "0x1949B78", Length = "0x1F0")]
	[Token(Token = "0x6000CBA")]
	public static ValueTuple<Vector4, Vector4, Vector4> PrepareShadowsMidtonesHighlights(in Vector4 inShadows, in Vector4 inMidtones, in Vector4 inHighlights) { }

	[Address(RVA = "0x194A058", Offset = "0x194A058", Length = "0xB0")]
	[Token(Token = "0x6000CBC")]
	public static ValueTuple<Vector4, Vector4> PrepareSplitToning(in Vector4 inShadows, in Vector4 inHighlights, float balance) { }

	[Address(RVA = "0x1949960", Offset = "0x1949960", Length = "0x2C")]
	[Token(Token = "0x6000CB7")]
	public static float StandardIlluminantY(float x) { }

	[Address(RVA = "0x194A3BC", Offset = "0x194A3BC", Length = "0x70")]
	[Token(Token = "0x6000CC3")]
	public static uint ToHex(Color c) { }

	[Address(RVA = "0x194A42C", Offset = "0x194A42C", Length = "0x4C")]
	[Token(Token = "0x6000CC4")]
	public static Color ToRGBA(uint hex) { }

}

