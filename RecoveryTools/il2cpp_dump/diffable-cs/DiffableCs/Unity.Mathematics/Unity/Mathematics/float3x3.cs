namespace Unity.Mathematics;

[DefaultMember("Item")]
[Il2CppEagerStaticClassConstruction]
[Token(Token = "0x2000007")]
public struct float3x3 : IEquatable<float3x3>, IFormattable
{
	[Token(Token = "0x4000009")]
	public static readonly float3x3 identity; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000006")]
	public float3 c0; //Field offset: 0x0
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000007")]
	public float3 c1; //Field offset: 0xC
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000008")]
	public float3 c2; //Field offset: 0x18

	[Address(RVA = "0x17AB5AC", Offset = "0x17AB5AC", Length = "0x58")]
	[Token(Token = "0x6000022")]
	private static float3x3() { }

	[Address(RVA = "0x17AADC4", Offset = "0x17AADC4", Length = "0x1C")]
	[Token(Token = "0x600001C")]
	public float3x3(float m00, float m01, float m02, float m10, float m11, float m12, float m20, float m21, float m22) { }

	[Address(RVA = "0x17AADE0", Offset = "0x17AADE0", Length = "0x9C")]
	[Token(Token = "0x600001D")]
	public override bool Equals(float3x3 rhs) { }

	[Address(RVA = "0x17AAE7C", Offset = "0x17AAE7C", Length = "0xF8")]
	[Token(Token = "0x600001E")]
	public virtual bool Equals(object o) { }

	[Address(RVA = "0x17AAF74", Offset = "0x17AAF74", Length = "0x84")]
	[Token(Token = "0x600001F")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x17AAFF8", Offset = "0x17AAFF8", Length = "0x2E0")]
	[Token(Token = "0x6000020")]
	public virtual string ToString() { }

	[Address(RVA = "0x17AB2D8", Offset = "0x17AB2D8", Length = "0x2D4")]
	[Token(Token = "0x6000021")]
	public override string ToString(string format, IFormatProvider formatProvider) { }

}

