namespace UnityEngine.Rendering;

[Token(Token = "0x2000144")]
public class SphericalHarmonicsL2Utils
{

	[Address(RVA = "0x192603C", Offset = "0x192603C", Length = "0x8")]
	[Token(Token = "0x6000A34")]
	public SphericalHarmonicsL2Utils() { }

	[Address(RVA = "0x1925FCC", Offset = "0x1925FCC", Length = "0x70")]
	[Token(Token = "0x6000A33")]
	public static Vector3 GetCoefficient(SphericalHarmonicsL2 sh, int index) { }

	[Address(RVA = "0x1925AC0", Offset = "0x1925AC0", Length = "0x114")]
	[Token(Token = "0x6000A2B")]
	public static void GetL1(SphericalHarmonicsL2 sh, out Vector3 L1_R, out Vector3 L1_G, out Vector3 L1_B) { }

	[Address(RVA = "0x1925BD4", Offset = "0x1925BD4", Length = "0x1BC")]
	[Token(Token = "0x6000A2C")]
	public static void GetL2(SphericalHarmonicsL2 sh, out Vector3 L2_0, out Vector3 L2_1, out Vector3 L2_2, out Vector3 L2_3, out Vector3 L2_4) { }

	[Address(RVA = "0x1925F64", Offset = "0x1925F64", Length = "0x68")]
	[Token(Token = "0x6000A32")]
	public static void SetCoefficient(ref SphericalHarmonicsL2 sh, int index, Vector3 coefficient) { }

	[Address(RVA = "0x1925D90", Offset = "0x1925D90", Length = "0x5C")]
	[Token(Token = "0x6000A2D")]
	public static void SetL0(ref SphericalHarmonicsL2 sh, Vector3 L0) { }

	[Address(RVA = "0x1925F00", Offset = "0x1925F00", Length = "0x64")]
	[Token(Token = "0x6000A31")]
	public static void SetL1(ref SphericalHarmonicsL2 sh, Vector3 L1_R, Vector3 L1_G, Vector3 L1_B) { }

	[Address(RVA = "0x1925EA4", Offset = "0x1925EA4", Length = "0x5C")]
	[Token(Token = "0x6000A30")]
	public static void SetL1B(ref SphericalHarmonicsL2 sh, Vector3 L1_B) { }

	[Address(RVA = "0x1925E48", Offset = "0x1925E48", Length = "0x5C")]
	[Token(Token = "0x6000A2F")]
	public static void SetL1G(ref SphericalHarmonicsL2 sh, Vector3 L1_G) { }

	[Address(RVA = "0x1925DEC", Offset = "0x1925DEC", Length = "0x5C")]
	[Token(Token = "0x6000A2E")]
	public static void SetL1R(ref SphericalHarmonicsL2 sh, Vector3 L1_R) { }

}

