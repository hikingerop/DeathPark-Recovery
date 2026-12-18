namespace UnityEngine;

[Il2CppEagerStaticClassConstruction]
[NativeHeader("Runtime/Math/PerlinNoise.h")]
[NativeHeader("Runtime/Math/ColorSpaceConversion.h")]
[NativeHeader("Runtime/Math/FloatConversion.h")]
[Token(Token = "0x200012A")]
public struct Mathf
{
	[Token(Token = "0x400052E")]
	public static readonly float Epsilon; //Field offset: 0x0

	[Address(RVA = "0x1A25994", Offset = "0x1A25994", Length = "0xB8")]
	[Token(Token = "0x6000890")]
	private static Mathf() { }

	[Address(RVA = "0x1A24D50", Offset = "0x1A24D50", Length = "0x58")]
	[Token(Token = "0x600086B")]
	public static int Abs(int value) { }

	[Address(RVA = "0x1A24CF4", Offset = "0x1A24CF4", Length = "0x5C")]
	[Token(Token = "0x600086A")]
	public static float Abs(float f) { }

	[Address(RVA = "0x1A24B64", Offset = "0x1A24B64", Length = "0x64")]
	[Token(Token = "0x6000866")]
	public static float Acos(float f) { }

	[Address(RVA = "0x1A25458", Offset = "0x1A25458", Length = "0x90")]
	[Token(Token = "0x6000883")]
	public static bool Approximately(float a, float b) { }

	[Address(RVA = "0x1A24B00", Offset = "0x1A24B00", Length = "0x64")]
	[Token(Token = "0x6000865")]
	public static float Asin(float f) { }

	[Address(RVA = "0x1A24BC8", Offset = "0x1A24BC8", Length = "0x64")]
	[Token(Token = "0x6000867")]
	public static float Atan(float f) { }

	[Address(RVA = "0x1A24C2C", Offset = "0x1A24C2C", Length = "0x6C")]
	[Token(Token = "0x6000868")]
	public static float Atan2(float y, float x) { }

	[Address(RVA = "0x1A25084", Offset = "0x1A25084", Length = "0x5C")]
	[Token(Token = "0x6000877")]
	public static float Ceil(float f) { }

	[Address(RVA = "0x1A25204", Offset = "0x1A25204", Length = "0x74")]
	[Token(Token = "0x600087A")]
	public static int CeilToInt(float f) { }

	[Address(RVA = "0x1A253F0", Offset = "0x1A253F0", Length = "0x14")]
	[Token(Token = "0x600087F")]
	public static int Clamp(int value, int min, int max) { }

	[Address(RVA = "0x1A253DC", Offset = "0x1A253DC", Length = "0x14")]
	[Token(Token = "0x600087E")]
	public static float Clamp(float value, float min, float max) { }

	[Address(RVA = "0x1A25404", Offset = "0x1A25404", Length = "0x1C")]
	[Token(Token = "0x6000880")]
	public static float Clamp01(float value) { }

	[Address(RVA = "0x1A25618", Offset = "0x1A25618", Length = "0x6C")]
	[Token(Token = "0x6000887")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static float ClampToFloat(double value) { }

	[Address(RVA = "0x1A25684", Offset = "0x1A25684", Length = "0x1C")]
	[Token(Token = "0x6000888")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEditor.UIBuilderModule"})]
	internal static int ClampToInt(long value) { }

	[Address(RVA = "0x1A256A0", Offset = "0x1A256A0", Length = "0x18")]
	[Token(Token = "0x6000889")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static uint ClampToUInt(long value) { }

	[Address(RVA = "0x1A25950", Offset = "0x1A25950", Length = "0x34")]
	[Token(Token = "0x600088E")]
	public static int ClosestPowerOfTwo(int value) { }

	[Address(RVA = "0x1A248B8", Offset = "0x1A248B8", Length = "0x58")]
	[FreeFunction(IsThreadSafe = True)]
	[Token(Token = "0x600085F")]
	public static Color CorrelatedColorTemperatureToRGB(float kelvin) { }

	[Address(RVA = "0x1A24910", Offset = "0x1A24910", Length = "0x4C")]
	[Token(Token = "0x6000891")]
	private static void CorrelatedColorTemperatureToRGB_Injected(float kelvin, out Color ret) { }

	[Address(RVA = "0x1A24A38", Offset = "0x1A24A38", Length = "0x64")]
	[Token(Token = "0x6000863")]
	public static float Cos(float f) { }

	[Address(RVA = "0x1A257D0", Offset = "0x1A257D0", Length = "0x160")]
	[Token(Token = "0x600088C")]
	internal static double DiscardLeastSignificantDecimal(double v) { }

	[Address(RVA = "0x1A24EE8", Offset = "0x1A24EE8", Length = "0x64")]
	[Token(Token = "0x6000873")]
	public static float Exp(float power) { }

	[Address(RVA = "0x1A2495C", Offset = "0x1A2495C", Length = "0x38")]
	[FreeFunction(IsThreadSafe = True)]
	[Token(Token = "0x6000860")]
	public static ushort FloatToHalf(float val) { }

	[Address(RVA = "0x1A250E0", Offset = "0x1A250E0", Length = "0x5C")]
	[Token(Token = "0x6000878")]
	public static float Floor(float f) { }

	[Address(RVA = "0x1A25278", Offset = "0x1A25278", Length = "0x74")]
	[Token(Token = "0x600087B")]
	public static int FloorToInt(float f) { }

	[Address(RVA = "0x1A24848", Offset = "0x1A24848", Length = "0x38")]
	[FreeFunction(IsThreadSafe = True)]
	[Token(Token = "0x600085D")]
	public static float GammaToLinearSpace(float value) { }

	[Address(RVA = "0x1A256B8", Offset = "0x1A256B8", Length = "0x8C")]
	[Token(Token = "0x600088A")]
	internal static int GetNumberOfDecimalsForMinimumDifference(double minDifference) { }

	[Address(RVA = "0x1A255E0", Offset = "0x1A255E0", Length = "0x38")]
	[Token(Token = "0x6000886")]
	public static float InverseLerp(float a, float b, float value) { }

	[Address(RVA = "0x1A25984", Offset = "0x1A25984", Length = "0x10")]
	[Token(Token = "0x600088F")]
	public static bool IsPowerOfTwo(int value) { }

	[Address(RVA = "0x1A25420", Offset = "0x1A25420", Length = "0x28")]
	[Token(Token = "0x6000881")]
	public static float Lerp(float a, float b, float t) { }

	[Address(RVA = "0x1A25448", Offset = "0x1A25448", Length = "0x10")]
	[Token(Token = "0x6000882")]
	public static float LerpUnclamped(float a, float b, float t) { }

	[Address(RVA = "0x1A24880", Offset = "0x1A24880", Length = "0x38")]
	[FreeFunction(IsThreadSafe = True)]
	[Token(Token = "0x600085E")]
	public static float LinearToGammaSpace(float value) { }

	[Address(RVA = "0x1A24F4C", Offset = "0x1A24F4C", Length = "0x70")]
	[Token(Token = "0x6000874")]
	public static float Log(float f, float p) { }

	[Address(RVA = "0x1A24FBC", Offset = "0x1A24FBC", Length = "0x64")]
	[Token(Token = "0x6000875")]
	public static float Log(float f) { }

	[Address(RVA = "0x1A25020", Offset = "0x1A25020", Length = "0x64")]
	[Token(Token = "0x6000876")]
	public static float Log10(float f) { }

	[Address(RVA = "0x1A24E1C", Offset = "0x1A24E1C", Length = "0x50")]
	[Token(Token = "0x6000870")]
	public static float Max(Single[] values) { }

	[Address(RVA = "0x1A24E10", Offset = "0x1A24E10", Length = "0xC")]
	[Token(Token = "0x600086F")]
	public static float Max(float a, float b) { }

	[Address(RVA = "0x1A24E6C", Offset = "0x1A24E6C", Length = "0xC")]
	[Token(Token = "0x6000871")]
	public static int Max(int a, int b) { }

	[Address(RVA = "0x1A24DB4", Offset = "0x1A24DB4", Length = "0x50")]
	[Token(Token = "0x600086D")]
	public static float Min(Single[] values) { }

	[Address(RVA = "0x1A24DA8", Offset = "0x1A24DA8", Length = "0xC")]
	[Token(Token = "0x600086C")]
	public static float Min(float a, float b) { }

	[Address(RVA = "0x1A24E04", Offset = "0x1A24E04", Length = "0xC")]
	[Token(Token = "0x600086E")]
	public static int Min(int a, int b) { }

	[Address(RVA = "0x1A25930", Offset = "0x1A25930", Length = "0x20")]
	[Token(Token = "0x600088D")]
	public static int NextPowerOfTwo(int value) { }

	[Address(RVA = "0x1A24994", Offset = "0x1A24994", Length = "0x40")]
	[FreeFunction("PerlinNoise::NoiseNormalized", IsThreadSafe = True)]
	[Token(Token = "0x6000861")]
	public static float PerlinNoise(float x, float y) { }

	[Address(RVA = "0x1A24E78", Offset = "0x1A24E78", Length = "0x70")]
	[Token(Token = "0x6000872")]
	public static float Pow(float f, float p) { }

	[Address(RVA = "0x1A255B8", Offset = "0x1A255B8", Length = "0x28")]
	[Token(Token = "0x6000885")]
	public static float Repeat(float t, float length) { }

	[Address(RVA = "0x1A2513C", Offset = "0x1A2513C", Length = "0xC8")]
	[Token(Token = "0x6000879")]
	public static float Round(float f) { }

	[Address(RVA = "0x1A25744", Offset = "0x1A25744", Length = "0x8C")]
	[Token(Token = "0x600088B")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static double RoundBasedOnMinimumDifference(double valueToRound, double minDifference) { }

	[Address(RVA = "0x1A252EC", Offset = "0x1A252EC", Length = "0xDC")]
	[Token(Token = "0x600087C")]
	public static int RoundToInt(float f) { }

	[Address(RVA = "0x1A253C8", Offset = "0x1A253C8", Length = "0x14")]
	[Token(Token = "0x600087D")]
	public static float Sign(float f) { }

	[Address(RVA = "0x1A249D4", Offset = "0x1A249D4", Length = "0x64")]
	[Token(Token = "0x6000862")]
	public static float Sin(float f) { }

	[Address(RVA = "0x1A254E8", Offset = "0x1A254E8", Length = "0xD0")]
	[Token(Token = "0x6000884")]
	public static float SmoothDamp(float current, float target, ref float currentVelocity, float smoothTime, float maxSpeed, float deltaTime) { }

	[Address(RVA = "0x1A24C98", Offset = "0x1A24C98", Length = "0x5C")]
	[Token(Token = "0x6000869")]
	public static float Sqrt(float f) { }

	[Address(RVA = "0x1A24A9C", Offset = "0x1A24A9C", Length = "0x64")]
	[Token(Token = "0x6000864")]
	public static float Tan(float f) { }

}

