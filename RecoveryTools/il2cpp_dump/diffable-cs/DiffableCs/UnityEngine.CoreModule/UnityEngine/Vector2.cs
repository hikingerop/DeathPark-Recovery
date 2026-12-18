namespace UnityEngine;

[DefaultMember("Item")]
[Il2CppEagerStaticClassConstruction]
[NativeClass("Vector2f")]
[RequiredByNativeCode(Optional = True, GenerateProxy = True)]
[Token(Token = "0x200012B")]
public struct Vector2 : IEquatable<Vector2>, IFormattable
{
	[Token(Token = "0x4000531")]
	private static readonly Vector2 zeroVector; //Field offset: 0x0
	[Token(Token = "0x4000539")]
	public const float kEpsilon = 1E-05; //Field offset: 0x0
	[Token(Token = "0x400053A")]
	public const float kEpsilonNormalSqrt = 1E-15; //Field offset: 0x0
	[Token(Token = "0x4000532")]
	private static readonly Vector2 oneVector; //Field offset: 0x8
	[Token(Token = "0x4000533")]
	private static readonly Vector2 upVector; //Field offset: 0x10
	[Token(Token = "0x4000534")]
	private static readonly Vector2 downVector; //Field offset: 0x18
	[Token(Token = "0x4000535")]
	private static readonly Vector2 leftVector; //Field offset: 0x20
	[Token(Token = "0x4000536")]
	private static readonly Vector2 rightVector; //Field offset: 0x28
	[Token(Token = "0x4000537")]
	private static readonly Vector2 positiveInfinityVector; //Field offset: 0x30
	[Token(Token = "0x4000538")]
	private static readonly Vector2 negativeInfinityVector; //Field offset: 0x38
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400052F")]
	public float x; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000530")]
	public float y; //Field offset: 0x4

	[Token(Token = "0x17000187")]
	public static Vector2 down
	{
		[Address(RVA = "0x1A264E0", Offset = "0x1A264E0", Length = "0x48")]
		[Token(Token = "0x60008B9")]
		 get { } //Length: 72
	}

	[Token(Token = "0x17000180")]
	public float Item
	{
		[Address(RVA = "0x1A25A4C", Offset = "0x1A25A4C", Length = "0x64")]
		[Token(Token = "0x6000892")]
		 get { } //Length: 100
		[Address(RVA = "0x1A25AB0", Offset = "0x1A25AB0", Length = "0x64")]
		[Token(Token = "0x6000893")]
		 set { } //Length: 100
	}

	[Token(Token = "0x17000188")]
	public static Vector2 left
	{
		[Address(RVA = "0x1A26528", Offset = "0x1A26528", Length = "0x48")]
		[Token(Token = "0x60008BA")]
		 get { } //Length: 72
	}

	[Token(Token = "0x17000182")]
	public float magnitude
	{
		[Address(RVA = "0x1A25F90", Offset = "0x1A25F90", Length = "0x68")]
		[Token(Token = "0x60008A2")]
		 get { } //Length: 104
	}

	[Token(Token = "0x1700018A")]
	public static Vector2 negativeInfinity
	{
		[Address(RVA = "0x1A265B8", Offset = "0x1A265B8", Length = "0x48")]
		[Token(Token = "0x60008BC")]
		 get { } //Length: 72
	}

	[Token(Token = "0x17000181")]
	public Vector2 normalized
	{
		[Address(RVA = "0x1A25C38", Offset = "0x1A25C38", Length = "0xB0")]
		[Token(Token = "0x6000899")]
		 get { } //Length: 176
	}

	[Token(Token = "0x17000185")]
	public static Vector2 one
	{
		[Address(RVA = "0x1A26450", Offset = "0x1A26450", Length = "0x48")]
		[Token(Token = "0x60008B7")]
		 get { } //Length: 72
	}

	[Token(Token = "0x17000189")]
	public static Vector2 right
	{
		[Address(RVA = "0x1A26570", Offset = "0x1A26570", Length = "0x48")]
		[Token(Token = "0x60008BB")]
		 get { } //Length: 72
	}

	[Token(Token = "0x17000183")]
	public float sqrMagnitude
	{
		[Address(RVA = "0x1A25FF8", Offset = "0x1A25FF8", Length = "0x10")]
		[Token(Token = "0x60008A3")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000186")]
	public static Vector2 up
	{
		[Address(RVA = "0x1A26498", Offset = "0x1A26498", Length = "0x48")]
		[Token(Token = "0x60008B8")]
		 get { } //Length: 72
	}

	[Token(Token = "0x17000184")]
	public static Vector2 zero
	{
		[Address(RVA = "0x1A26408", Offset = "0x1A26408", Length = "0x48")]
		[Token(Token = "0x60008B6")]
		 get { } //Length: 72
	}

	[Address(RVA = "0x1A26600", Offset = "0x1A26600", Length = "0xB4")]
	[Token(Token = "0x60008BD")]
	private static Vector2() { }

	[Address(RVA = "0x1A25B14", Offset = "0x1A25B14", Length = "0x8")]
	[Token(Token = "0x6000894")]
	public Vector2(float x, float y) { }

	[Address(RVA = "0x1A26008", Offset = "0x1A26008", Length = "0xF8")]
	[Token(Token = "0x60008A4")]
	public static float Angle(Vector2 from, Vector2 to) { }

	[Address(RVA = "0x1A2628C", Offset = "0x1A2628C", Length = "0x94")]
	[Token(Token = "0x60008A7")]
	public static Vector2 ClampMagnitude(Vector2 vector, float maxLength) { }

	[Address(RVA = "0x1A26208", Offset = "0x1A26208", Length = "0x84")]
	[Token(Token = "0x60008A6")]
	public static float Distance(Vector2 a, Vector2 b) { }

	[Address(RVA = "0x1A25F80", Offset = "0x1A25F80", Length = "0x10")]
	[Token(Token = "0x60008A1")]
	public static float Dot(Vector2 lhs, Vector2 rhs) { }

	[Address(RVA = "0x1A25F48", Offset = "0x1A25F48", Length = "0x24")]
	[Token(Token = "0x600089F")]
	public override bool Equals(Vector2 other) { }

	[Address(RVA = "0x1A25EC0", Offset = "0x1A25EC0", Length = "0x88")]
	[Token(Token = "0x600089E")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x1A264E0", Offset = "0x1A264E0", Length = "0x48")]
	[Token(Token = "0x60008B9")]
	public static Vector2 get_down() { }

	[Address(RVA = "0x1A25A4C", Offset = "0x1A25A4C", Length = "0x64")]
	[Token(Token = "0x6000892")]
	public float get_Item(int index) { }

	[Address(RVA = "0x1A26528", Offset = "0x1A26528", Length = "0x48")]
	[Token(Token = "0x60008BA")]
	public static Vector2 get_left() { }

	[Address(RVA = "0x1A25F90", Offset = "0x1A25F90", Length = "0x68")]
	[Token(Token = "0x60008A2")]
	public float get_magnitude() { }

	[Address(RVA = "0x1A265B8", Offset = "0x1A265B8", Length = "0x48")]
	[Token(Token = "0x60008BC")]
	public static Vector2 get_negativeInfinity() { }

	[Address(RVA = "0x1A25C38", Offset = "0x1A25C38", Length = "0xB0")]
	[Token(Token = "0x6000899")]
	public Vector2 get_normalized() { }

	[Address(RVA = "0x1A26450", Offset = "0x1A26450", Length = "0x48")]
	[Token(Token = "0x60008B7")]
	public static Vector2 get_one() { }

	[Address(RVA = "0x1A26570", Offset = "0x1A26570", Length = "0x48")]
	[Token(Token = "0x60008BB")]
	public static Vector2 get_right() { }

	[Address(RVA = "0x1A25FF8", Offset = "0x1A25FF8", Length = "0x10")]
	[Token(Token = "0x60008A3")]
	public float get_sqrMagnitude() { }

	[Address(RVA = "0x1A26498", Offset = "0x1A26498", Length = "0x48")]
	[Token(Token = "0x60008B8")]
	public static Vector2 get_up() { }

	[Address(RVA = "0x1A26408", Offset = "0x1A26408", Length = "0x48")]
	[Token(Token = "0x60008B6")]
	public static Vector2 get_zero() { }

	[Address(RVA = "0x1A25E8C", Offset = "0x1A25E8C", Length = "0x34")]
	[Token(Token = "0x600089D")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A25B1C", Offset = "0x1A25B1C", Length = "0x34")]
	[Token(Token = "0x6000895")]
	public static Vector2 Lerp(Vector2 a, Vector2 b, float t) { }

	[Address(RVA = "0x1A25B50", Offset = "0x1A25B50", Length = "0x1C")]
	[Token(Token = "0x6000896")]
	public static Vector2 LerpUnclamped(Vector2 a, Vector2 b, float t) { }

	[Address(RVA = "0x1A26334", Offset = "0x1A26334", Length = "0x14")]
	[Token(Token = "0x60008A9")]
	public static Vector2 Max(Vector2 lhs, Vector2 rhs) { }

	[Address(RVA = "0x1A26320", Offset = "0x1A26320", Length = "0x14")]
	[Token(Token = "0x60008A8")]
	public static Vector2 Min(Vector2 lhs, Vector2 rhs) { }

	[Address(RVA = "0x1A25B78", Offset = "0x1A25B78", Length = "0xC0")]
	[Token(Token = "0x6000898")]
	public void Normalize() { }

	[Address(RVA = "0x1A26348", Offset = "0x1A26348", Length = "0xC")]
	[Token(Token = "0x60008AA")]
	public static Vector2 op_Addition(Vector2 a, Vector2 b) { }

	[Address(RVA = "0x1A263A0", Offset = "0x1A263A0", Length = "0xC")]
	[Token(Token = "0x60008B1")]
	public static Vector2 op_Division(Vector2 a, float d) { }

	[Address(RVA = "0x1A2636C", Offset = "0x1A2636C", Length = "0xC")]
	[Token(Token = "0x60008AD")]
	public static Vector2 op_Division(Vector2 a, Vector2 b) { }

	[Address(RVA = "0x1A263AC", Offset = "0x1A263AC", Length = "0x28")]
	[Token(Token = "0x60008B2")]
	public static bool op_Equality(Vector2 lhs, Vector2 rhs) { }

	[Address(RVA = "0x1A263FC", Offset = "0x1A263FC", Length = "0x4")]
	[Token(Token = "0x60008B4")]
	public static Vector2 op_Implicit(Vector3 v) { }

	[Address(RVA = "0x1A26400", Offset = "0x1A26400", Length = "0x8")]
	[Token(Token = "0x60008B5")]
	public static Vector3 op_Implicit(Vector2 v) { }

	[Address(RVA = "0x1A263D4", Offset = "0x1A263D4", Length = "0x28")]
	[Token(Token = "0x60008B3")]
	public static bool op_Inequality(Vector2 lhs, Vector2 rhs) { }

	[Address(RVA = "0x1A26384", Offset = "0x1A26384", Length = "0xC")]
	[Token(Token = "0x60008AF")]
	public static Vector2 op_Multiply(Vector2 a, float d) { }

	[Address(RVA = "0x1A26390", Offset = "0x1A26390", Length = "0x10")]
	[Token(Token = "0x60008B0")]
	public static Vector2 op_Multiply(float d, Vector2 a) { }

	[Address(RVA = "0x1A26360", Offset = "0x1A26360", Length = "0xC")]
	[Token(Token = "0x60008AC")]
	public static Vector2 op_Multiply(Vector2 a, Vector2 b) { }

	[Address(RVA = "0x1A26354", Offset = "0x1A26354", Length = "0xC")]
	[Token(Token = "0x60008AB")]
	public static Vector2 op_Subtraction(Vector2 a, Vector2 b) { }

	[Address(RVA = "0x1A26378", Offset = "0x1A26378", Length = "0xC")]
	[Token(Token = "0x60008AE")]
	public static Vector2 op_UnaryNegation(Vector2 a) { }

	[Address(RVA = "0x1A25F6C", Offset = "0x1A25F6C", Length = "0x14")]
	[Token(Token = "0x60008A0")]
	public static Vector2 Perpendicular(Vector2 inDirection) { }

	[Address(RVA = "0x1A25B6C", Offset = "0x1A25B6C", Length = "0xC")]
	[Token(Token = "0x6000897")]
	public static Vector2 Scale(Vector2 a, Vector2 b) { }

	[Address(RVA = "0x1A25AB0", Offset = "0x1A25AB0", Length = "0x64")]
	[Token(Token = "0x6000893")]
	public void set_Item(int index, float value) { }

	[Address(RVA = "0x1A26100", Offset = "0x1A26100", Length = "0x108")]
	[Token(Token = "0x60008A5")]
	public static float SignedAngle(Vector2 from, Vector2 to) { }

	[Address(RVA = "0x1A25D04", Offset = "0x1A25D04", Length = "0x188")]
	[Token(Token = "0x600089C")]
	public override string ToString(string format, IFormatProvider formatProvider) { }

	[Address(RVA = "0x1A25CF8", Offset = "0x1A25CF8", Length = "0xC")]
	[Token(Token = "0x600089B")]
	public string ToString(string format) { }

	[Address(RVA = "0x1A25CE8", Offset = "0x1A25CE8", Length = "0x10")]
	[Token(Token = "0x600089A")]
	public virtual string ToString() { }

}

