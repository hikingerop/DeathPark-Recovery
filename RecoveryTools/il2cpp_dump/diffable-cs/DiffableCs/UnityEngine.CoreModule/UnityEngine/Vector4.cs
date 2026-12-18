namespace UnityEngine;

[DefaultMember("Item")]
[Il2CppEagerStaticClassConstruction]
[NativeClass("Vector4f")]
[NativeHeader("Runtime/Math/Vector4.h")]
[RequiredByNativeCode(Optional = True, GenerateProxy = True)]
[Token(Token = "0x200012E")]
public struct Vector4 : IEquatable<Vector4>, IFormattable
{
	[Token(Token = "0x400054E")]
	public const float kEpsilon = 1E-05; //Field offset: 0x0
	[Token(Token = "0x4000553")]
	private static readonly Vector4 zeroVector; //Field offset: 0x0
	[Token(Token = "0x4000554")]
	private static readonly Vector4 oneVector; //Field offset: 0x10
	[Token(Token = "0x4000555")]
	private static readonly Vector4 positiveInfinityVector; //Field offset: 0x20
	[Token(Token = "0x4000556")]
	private static readonly Vector4 negativeInfinityVector; //Field offset: 0x30
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400054F")]
	public float x; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000550")]
	public float y; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000551")]
	public float z; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000552")]
	public float w; //Field offset: 0xC

	[Token(Token = "0x17000195")]
	public float Item
	{
		[Address(RVA = "0x1A27118", Offset = "0x1A27118", Length = "0x8C")]
		[Token(Token = "0x60008E8")]
		 get { } //Length: 140
		[Address(RVA = "0x1A271A4", Offset = "0x1A271A4", Length = "0x8C")]
		[Token(Token = "0x60008E9")]
		 set { } //Length: 140
	}

	[Token(Token = "0x17000196")]
	public Vector4 normalized
	{
		[Address(RVA = "0x1A2756C", Offset = "0x1A2756C", Length = "0xD8")]
		[Token(Token = "0x60008F3")]
		 get { } //Length: 216
	}

	[Token(Token = "0x17000199")]
	public static Vector4 one
	{
		[Address(RVA = "0x1A27760", Offset = "0x1A27760", Length = "0x4C")]
		[Token(Token = "0x60008F8")]
		 get { } //Length: 76
	}

	[Token(Token = "0x17000197")]
	public float sqrMagnitude
	{
		[Address(RVA = "0x1A276F0", Offset = "0x1A276F0", Length = "0x24")]
		[Token(Token = "0x60008F6")]
		 get { } //Length: 36
	}

	[Token(Token = "0x17000198")]
	public static Vector4 zero
	{
		[Address(RVA = "0x1A27714", Offset = "0x1A27714", Length = "0x4C")]
		[Token(Token = "0x60008F7")]
		 get { } //Length: 76
	}

	[Address(RVA = "0x1A27AD0", Offset = "0x1A27AD0", Length = "0x74")]
	[Token(Token = "0x6000907")]
	private static Vector4() { }

	[Address(RVA = "0x1A27230", Offset = "0x1A27230", Length = "0xC")]
	[Token(Token = "0x60008EA")]
	public Vector4(float x, float y, float z, float w) { }

	[Address(RVA = "0x1A2723C", Offset = "0x1A2723C", Length = "0xC")]
	[Token(Token = "0x60008EB")]
	public Vector4(float x, float y) { }

	[Address(RVA = "0x1A27644", Offset = "0x1A27644", Length = "0x20")]
	[Token(Token = "0x60008F4")]
	public static float Dot(Vector4 a, Vector4 b) { }

	[Address(RVA = "0x1A2737C", Offset = "0x1A2737C", Length = "0x3C")]
	[Token(Token = "0x60008F0")]
	public override bool Equals(Vector4 other) { }

	[Address(RVA = "0x1A272D4", Offset = "0x1A272D4", Length = "0xA8")]
	[Token(Token = "0x60008EF")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x1A27118", Offset = "0x1A27118", Length = "0x8C")]
	[Token(Token = "0x60008E8")]
	public float get_Item(int index) { }

	[Address(RVA = "0x1A2756C", Offset = "0x1A2756C", Length = "0xD8")]
	[Token(Token = "0x60008F3")]
	public Vector4 get_normalized() { }

	[Address(RVA = "0x1A27760", Offset = "0x1A27760", Length = "0x4C")]
	[Token(Token = "0x60008F8")]
	public static Vector4 get_one() { }

	[Address(RVA = "0x1A276F0", Offset = "0x1A276F0", Length = "0x24")]
	[Token(Token = "0x60008F6")]
	public float get_sqrMagnitude() { }

	[Address(RVA = "0x1A27714", Offset = "0x1A27714", Length = "0x4C")]
	[Token(Token = "0x60008F7")]
	public static Vector4 get_zero() { }

	[Address(RVA = "0x1A27270", Offset = "0x1A27270", Length = "0x64")]
	[Token(Token = "0x60008EE")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A27664", Offset = "0x1A27664", Length = "0x8C")]
	[Token(Token = "0x60008F5")]
	public static float Magnitude(Vector4 a) { }

	[Address(RVA = "0x1A273B8", Offset = "0x1A273B8", Length = "0xE0")]
	[Token(Token = "0x60008F1")]
	public static Vector4 Normalize(Vector4 a) { }

	[Address(RVA = "0x1A27498", Offset = "0x1A27498", Length = "0xD4")]
	[Token(Token = "0x60008F2")]
	public void Normalize() { }

	[Address(RVA = "0x1A277AC", Offset = "0x1A277AC", Length = "0x14")]
	[Token(Token = "0x60008F9")]
	public static Vector4 op_Addition(Vector4 a, Vector4 b) { }

	[Address(RVA = "0x1A277FC", Offset = "0x1A277FC", Length = "0x14")]
	[Token(Token = "0x60008FD")]
	public static Vector4 op_Division(Vector4 a, float d) { }

	[Address(RVA = "0x1A27810", Offset = "0x1A27810", Length = "0x40")]
	[Token(Token = "0x60008FE")]
	public static bool op_Equality(Vector4 lhs, Vector4 rhs) { }

	[Address(RVA = "0x1A27898", Offset = "0x1A27898", Length = "0x4")]
	[Token(Token = "0x6000901")]
	public static Vector3 op_Implicit(Vector4 v) { }

	[Address(RVA = "0x1A2789C", Offset = "0x1A2789C", Length = "0xC")]
	[Token(Token = "0x6000902")]
	public static Vector4 op_Implicit(Vector2 v) { }

	[Address(RVA = "0x1A278A8", Offset = "0x1A278A8", Length = "0x4")]
	[Token(Token = "0x6000903")]
	public static Vector2 op_Implicit(Vector4 v) { }

	[Address(RVA = "0x1A27890", Offset = "0x1A27890", Length = "0x8")]
	[Token(Token = "0x6000900")]
	public static Vector4 op_Implicit(Vector3 v) { }

	[Address(RVA = "0x1A27850", Offset = "0x1A27850", Length = "0x40")]
	[Token(Token = "0x60008FF")]
	public static bool op_Inequality(Vector4 lhs, Vector4 rhs) { }

	[Address(RVA = "0x1A277E8", Offset = "0x1A277E8", Length = "0x14")]
	[Token(Token = "0x60008FC")]
	public static Vector4 op_Multiply(Vector4 a, float d) { }

	[Address(RVA = "0x1A277C0", Offset = "0x1A277C0", Length = "0x14")]
	[Token(Token = "0x60008FA")]
	public static Vector4 op_Subtraction(Vector4 a, Vector4 b) { }

	[Address(RVA = "0x1A277D4", Offset = "0x1A277D4", Length = "0x14")]
	[Token(Token = "0x60008FB")]
	public static Vector4 op_UnaryNegation(Vector4 a) { }

	[Address(RVA = "0x1A27254", Offset = "0x1A27254", Length = "0x1C")]
	[Token(Token = "0x60008ED")]
	public void Scale(Vector4 scale) { }

	[Address(RVA = "0x1A27248", Offset = "0x1A27248", Length = "0xC")]
	[Token(Token = "0x60008EC")]
	public void Set(float newX, float newY, float newZ, float newW) { }

	[Address(RVA = "0x1A271A4", Offset = "0x1A271A4", Length = "0x8C")]
	[Token(Token = "0x60008E9")]
	public void set_Item(int index, float value) { }

	[Address(RVA = "0x1A278AC", Offset = "0x1A278AC", Length = "0x10")]
	[Token(Token = "0x6000904")]
	public virtual string ToString() { }

	[Address(RVA = "0x1A278BC", Offset = "0x1A278BC", Length = "0xC")]
	[Token(Token = "0x6000905")]
	public string ToString(string format) { }

	[Address(RVA = "0x1A278C8", Offset = "0x1A278C8", Length = "0x208")]
	[Token(Token = "0x6000906")]
	public override string ToString(string format, IFormatProvider formatProvider) { }

}

