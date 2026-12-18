namespace UnityEngine.ProBuilder;

[Token(Token = "0x200001C")]
internal static class ColorUtility
{
	[Token(Token = "0x400006F")]
	private static readonly Dictionary<String, CIELabColor> ColorNameLookup; //Field offset: 0x0

	[Address(RVA = "0x17D6D34", Offset = "0x17D6D34", Length = "0x12EB4")]
	[Token(Token = "0x60000A7")]
	private static ColorUtility() { }

	[Address(RVA = "0x17F6C7C", Offset = "0x17F6C7C", Length = "0x64")]
	[Token(Token = "0x600009C")]
	private static bool approx(float lhs, float rhs) { }

	[Address(RVA = "0x17F72FC", Offset = "0x17F72FC", Length = "0x24")]
	[Token(Token = "0x60000A6")]
	private static CIELabColor CIELabFromRGB(float R, float G, float B, float Scale) { }

	[Address(RVA = "0x17F6DC0", Offset = "0x17F6DC0", Length = "0x44")]
	[Token(Token = "0x60000A1")]
	public static float DeltaE(CIELabColor lhs, CIELabColor rhs) { }

	[Address(RVA = "0x17F6CE0", Offset = "0x17F6CE0", Length = "0xE0")]
	[Token(Token = "0x600009D")]
	public static Color GetColor(Vector3 vec) { }

	[Address(RVA = "0x17F6F74", Offset = "0x17F6F74", Length = "0x388")]
	[Token(Token = "0x60000A5")]
	public static string GetColorName(Color InColor) { }

	[Address(RVA = "0x17F6E04", Offset = "0x17F6E04", Length = "0x7C")]
	[Token(Token = "0x60000A2")]
	public static Color HSVtoRGB(HSVColor hsv) { }

	[Address(RVA = "0x17F6E80", Offset = "0x17F6E80", Length = "0xF4")]
	[Token(Token = "0x60000A3")]
	public static Color HSVtoRGB(float h, float s, float v) { }

	[Address(RVA = "0x17F6258", Offset = "0x17F6258", Length = "0x1D0")]
	[Token(Token = "0x60000A4")]
	public static HSVColor RGBtoHSV(Color color) { }

	[Address(RVA = "0x17F65DC", Offset = "0x17F65DC", Length = "0x74")]
	[Token(Token = "0x600009E")]
	public static XYZColor RGBToXYZ(Color col) { }

	[Address(RVA = "0x17F66C4", Offset = "0x17F66C4", Length = "0x1B4")]
	[Token(Token = "0x600009F")]
	public static XYZColor RGBToXYZ(float r, float g, float b) { }

	[Address(RVA = "0x17F69C0", Offset = "0x17F69C0", Length = "0x178")]
	[Token(Token = "0x60000A0")]
	public static CIELabColor XYZToCIE_Lab(XYZColor xyz) { }

}

