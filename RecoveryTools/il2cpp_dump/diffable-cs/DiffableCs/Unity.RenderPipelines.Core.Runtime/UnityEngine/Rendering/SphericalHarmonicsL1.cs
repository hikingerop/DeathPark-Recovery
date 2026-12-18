namespace UnityEngine.Rendering;

[Token(Token = "0x2000143")]
public struct SphericalHarmonicsL1
{
	[Token(Token = "0x4000618")]
	public static readonly SphericalHarmonicsL1 zero; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000615")]
	public Vector4 shAr; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000616")]
	public Vector4 shAg; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000617")]
	public Vector4 shAb; //Field offset: 0x20

	[Address(RVA = "0x1925A2C", Offset = "0x1925A2C", Length = "0x94")]
	[Token(Token = "0x6000A2A")]
	private static SphericalHarmonicsL1() { }

	[Address(RVA = "0x192584C", Offset = "0x192584C", Length = "0xD0")]
	[Token(Token = "0x6000A28")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x192591C", Offset = "0x192591C", Length = "0x110")]
	[Token(Token = "0x6000A29")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1925670", Offset = "0x1925670", Length = "0x28")]
	[Token(Token = "0x6000A22")]
	public static SphericalHarmonicsL1 op_Addition(SphericalHarmonicsL1 lhs, SphericalHarmonicsL1 rhs) { }

	[Address(RVA = "0x19256E0", Offset = "0x19256E0", Length = "0x24")]
	[Token(Token = "0x6000A25")]
	public static SphericalHarmonicsL1 op_Division(SphericalHarmonicsL1 lhs, float rhs) { }

	[Address(RVA = "0x1925704", Offset = "0x1925704", Length = "0xB0")]
	[Token(Token = "0x6000A26")]
	public static bool op_Equality(SphericalHarmonicsL1 lhs, SphericalHarmonicsL1 rhs) { }

	[Address(RVA = "0x19257B4", Offset = "0x19257B4", Length = "0x98")]
	[Token(Token = "0x6000A27")]
	public static bool op_Inequality(SphericalHarmonicsL1 lhs, SphericalHarmonicsL1 rhs) { }

	[Address(RVA = "0x19256C0", Offset = "0x19256C0", Length = "0x20")]
	[Token(Token = "0x6000A24")]
	public static SphericalHarmonicsL1 op_Multiply(SphericalHarmonicsL1 lhs, float rhs) { }

	[Address(RVA = "0x1925698", Offset = "0x1925698", Length = "0x28")]
	[Token(Token = "0x6000A23")]
	public static SphericalHarmonicsL1 op_Subtraction(SphericalHarmonicsL1 lhs, SphericalHarmonicsL1 rhs) { }

}

