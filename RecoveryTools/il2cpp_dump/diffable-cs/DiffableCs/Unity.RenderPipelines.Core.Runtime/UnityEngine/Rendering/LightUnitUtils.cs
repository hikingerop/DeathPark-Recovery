namespace UnityEngine.Rendering;

[Token(Token = "0x20001D6")]
public static class LightUnitUtils
{
	[Token(Token = "0x400090E")]
	public const float SphereSolidAngle = 12.566371; //Field offset: 0x0

	[Token(Token = "0x170001BF")]
	private static float k_EvToLuminanceFactor
	{
		[Address(RVA = "0x1952E5C", Offset = "0x1952E5C", Length = "0x14")]
		[Token(Token = "0x6000D86")]
		private get { } //Length: 20
	}

	[Token(Token = "0x170001BE")]
	private static float k_LuminanceToEvFactor
	{
		[Address(RVA = "0x1952DA4", Offset = "0x1952DA4", Length = "0xB8")]
		[Token(Token = "0x6000D85")]
		private get { } //Length: 184
	}

	[Address(RVA = "0x19532A4", Offset = "0x19532A4", Length = "0x4")]
	[Token(Token = "0x6000D9A")]
	public static float CandelaToEv100(float candela) { }

	[Address(RVA = "0x19531C8", Offset = "0x19531C8", Length = "0x8")]
	[Token(Token = "0x6000D92")]
	public static float CandelaToLumen(float candela, float solidAngle) { }

	[Address(RVA = "0x19531EC", Offset = "0x19531EC", Length = "0xC")]
	[Token(Token = "0x6000D96")]
	public static float CandelaToLux(float candela, float distance) { }

	[Address(RVA = "0x19537B4", Offset = "0x19537B4", Length = "0x15C")]
	[Token(Token = "0x6000D9C")]
	public static float ConvertIntensity(Light light, float intensity, LightUnit fromUnit, LightUnit toUnit) { }

	[Address(RVA = "0x19532A8", Offset = "0x19532A8", Length = "0x50C")]
	[Token(Token = "0x6000D9B")]
	internal static float ConvertIntensityInternal(float intensity, LightUnit fromUnit, LightUnit toUnit, LightType lightType, float area, float luxAtDistance, float solidAngle) { }

	[Address(RVA = "0x1953284", Offset = "0x1953284", Length = "0x20")]
	[Token(Token = "0x6000D99")]
	public static float Ev100ToCandela(float ev100) { }

	[Address(RVA = "0x19531F8", Offset = "0x19531F8", Length = "0x20")]
	[Token(Token = "0x6000D97")]
	public static float Ev100ToNits(float ev100) { }

	[Address(RVA = "0x1952E5C", Offset = "0x1952E5C", Length = "0x14")]
	[Token(Token = "0x6000D86")]
	private static float get_k_EvToLuminanceFactor() { }

	[Address(RVA = "0x1952DA4", Offset = "0x1952DA4", Length = "0xB8")]
	[Token(Token = "0x6000D85")]
	private static float get_k_LuminanceToEvFactor() { }

	[Address(RVA = "0x195318C", Offset = "0x195318C", Length = "0x18")]
	[Token(Token = "0x6000D8F")]
	public static float GetAreaFromDiscLight(float discRadius) { }

	[Address(RVA = "0x1953174", Offset = "0x1953174", Length = "0x18")]
	[Token(Token = "0x6000D8E")]
	public static float GetAreaFromRectangleLight(Vector2 rectSize) { }

	[Address(RVA = "0x195315C", Offset = "0x195315C", Length = "0x18")]
	[Token(Token = "0x6000D8D")]
	public static float GetAreaFromRectangleLight(float rectSizeX, float rectSizeY) { }

	[Address(RVA = "0x19531A4", Offset = "0x19531A4", Length = "0x1C")]
	[Token(Token = "0x6000D90")]
	public static float GetAreaFromTubeLight(float tubeLength) { }

	[Address(RVA = "0x1952E70", Offset = "0x1952E70", Length = "0x50")]
	[Token(Token = "0x6000D87")]
	public static LightUnit GetNativeLightUnit(LightType lightType) { }

	[Address(RVA = "0x195309C", Offset = "0x195309C", Length = "0xC0")]
	[Token(Token = "0x6000D8C")]
	internal static float GetSolidAngle(LightType lightType, bool spotReflector, float spotAngle, float aspectRatio) { }

	[Address(RVA = "0x1952F1C", Offset = "0x1952F1C", Length = "0xC")]
	[Token(Token = "0x6000D89")]
	public static float GetSolidAngleFromPointLight() { }

	[Address(RVA = "0x1952FC0", Offset = "0x1952FC0", Length = "0xDC")]
	[Token(Token = "0x6000D8B")]
	public static float GetSolidAngleFromPyramidLight(float spotAngle, float aspectRatio) { }

	[Address(RVA = "0x1952F28", Offset = "0x1952F28", Length = "0x98")]
	[Token(Token = "0x6000D8A")]
	public static float GetSolidAngleFromSpotLight(float spotAngle) { }

	[Address(RVA = "0x1952EC0", Offset = "0x1952EC0", Length = "0x5C")]
	[Token(Token = "0x6000D88")]
	public static bool IsLightUnitSupported(LightType lightType, LightUnit lightUnit) { }

	[Address(RVA = "0x19531C0", Offset = "0x19531C0", Length = "0x8")]
	[Token(Token = "0x6000D91")]
	public static float LumenToCandela(float lumen, float solidAngle) { }

	[Address(RVA = "0x19531D0", Offset = "0x19531D0", Length = "0x8")]
	[Token(Token = "0x6000D93")]
	public static float LumenToNits(float lumen, float area) { }

	[Address(RVA = "0x19531E0", Offset = "0x19531E0", Length = "0xC")]
	[Token(Token = "0x6000D95")]
	public static float LuxToCandela(float lux, float distance) { }

	[Address(RVA = "0x1953218", Offset = "0x1953218", Length = "0x6C")]
	[Token(Token = "0x6000D98")]
	public static float NitsToEv100(float nits) { }

	[Address(RVA = "0x19531D8", Offset = "0x19531D8", Length = "0x8")]
	[Token(Token = "0x6000D94")]
	public static float NitsToLumen(float nits, float area) { }

}

