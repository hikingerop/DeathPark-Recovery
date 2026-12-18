namespace UnityEngine.Experimental.GlobalIllumination;

[Token(Token = "0x200037A")]
public static class LightmapperUtils
{

	[Address(RVA = "0x1A6E624", Offset = "0x1A6E624", Length = "0x48")]
	[Token(Token = "0x60012C9")]
	private static void ApplyColorTemperature(Color cct, ref LinearColor lightColor) { }

	[Address(RVA = "0x1A6E488", Offset = "0x1A6E488", Length = "0x18")]
	[Token(Token = "0x60012C5")]
	public static LightMode Extract(LightmapBakeType baketype) { }

	[Address(RVA = "0x1A6E66C", Offset = "0x1A6E66C", Length = "0x194")]
	[Token(Token = "0x60012CA")]
	public static void Extract(Light l, ref DirectionalLight dir) { }

	[Address(RVA = "0x1A6E800", Offset = "0x1A6E800", Length = "0x1AC")]
	[Token(Token = "0x60012CB")]
	public static void Extract(Light l, ref PointLight point) { }

	[Address(RVA = "0x1A6E9AC", Offset = "0x1A6E9AC", Length = "0x1D4")]
	[Token(Token = "0x60012CC")]
	public static void Extract(Light l, ref SpotLight spot) { }

	[Address(RVA = "0x1A6EB80", Offset = "0x1A6EB80", Length = "0x1AC")]
	[Token(Token = "0x60012CD")]
	public static void Extract(Light l, ref RectangleLight rect) { }

	[Address(RVA = "0x1A6ED2C", Offset = "0x1A6ED2C", Length = "0x1AC")]
	[Token(Token = "0x60012CE")]
	public static void Extract(Light l, ref DiscLight disc) { }

	[Address(RVA = "0x1A6EED8", Offset = "0x1A6EED8", Length = "0x144")]
	[Token(Token = "0x60012CF")]
	public static void Extract(Light l, out Cookie cookie) { }

	[Address(RVA = "0x1A6E56C", Offset = "0x1A6E56C", Length = "0xB8")]
	[Token(Token = "0x60012C8")]
	private static Color ExtractColorTemperature(Light l) { }

	[Address(RVA = "0x1A6E4A0", Offset = "0x1A6E4A0", Length = "0x78")]
	[Token(Token = "0x60012C6")]
	public static LinearColor ExtractIndirect(Light l) { }

	[Address(RVA = "0x1A6E518", Offset = "0x1A6E518", Length = "0x54")]
	[Token(Token = "0x60012C7")]
	public static float ExtractInnerCone(Light l) { }

}

