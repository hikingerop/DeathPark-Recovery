namespace UnityEngine.Rendering;

[Token(Token = "0x20001A1")]
public struct SHCoefficients : IEquatable<SHCoefficients>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400081E")]
	public Vector4 SHAr; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400081F")]
	public Vector4 SHAg; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000820")]
	public Vector4 SHAb; //Field offset: 0x20
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000821")]
	public Vector4 SHBr; //Field offset: 0x30
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000822")]
	public Vector4 SHBg; //Field offset: 0x40
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000823")]
	public Vector4 SHBb; //Field offset: 0x50
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000824")]
	public Vector4 SHC; //Field offset: 0x60
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000825")]
	public Vector4 ProbesOcclusion; //Field offset: 0x70

	[Address(RVA = "0x1941440", Offset = "0x1941440", Length = "0x158")]
	[Token(Token = "0x6000BE8")]
	public SHCoefficients(SphericalHarmonicsL2 sh) { }

	[Address(RVA = "0x194173C", Offset = "0x194173C", Length = "0x58")]
	[Token(Token = "0x6000BE9")]
	public SHCoefficients(SphericalHarmonicsL2 sh, Vector4 probesOcclusion) { }

	[Address(RVA = "0x1941794", Offset = "0x1941794", Length = "0x20C")]
	[Token(Token = "0x6000BED")]
	public override bool Equals(SHCoefficients other) { }

	[Address(RVA = "0x19419A0", Offset = "0x19419A0", Length = "0x90")]
	[Token(Token = "0x6000BEE")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1941A30", Offset = "0x1941A30", Length = "0xE0")]
	[Token(Token = "0x6000BEF")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1941598", Offset = "0x1941598", Length = "0xA8")]
	[Token(Token = "0x6000BEA")]
	private static Vector4 GetSHA(SphericalHarmonicsL2 sh, int i) { }

	[Address(RVA = "0x1941640", Offset = "0x1941640", Length = "0x94")]
	[Token(Token = "0x6000BEB")]
	private static Vector4 GetSHB(SphericalHarmonicsL2 sh, int i) { }

	[Address(RVA = "0x19416D4", Offset = "0x19416D4", Length = "0x68")]
	[Token(Token = "0x6000BEC")]
	private static Vector4 GetSHC(SphericalHarmonicsL2 sh) { }

	[Address(RVA = "0x1941B10", Offset = "0x1941B10", Length = "0x34")]
	[Token(Token = "0x6000BF0")]
	public static bool op_Equality(SHCoefficients left, SHCoefficients right) { }

	[Address(RVA = "0x1941B44", Offset = "0x1941B44", Length = "0x38")]
	[Token(Token = "0x6000BF1")]
	public static bool op_Inequality(SHCoefficients left, SHCoefficients right) { }

}

