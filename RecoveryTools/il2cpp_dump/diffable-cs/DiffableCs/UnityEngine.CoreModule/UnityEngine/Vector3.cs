namespace UnityEngine;

[DefaultMember("Item")]
[Il2CppEagerStaticClassConstruction]
[NativeClass("Vector3f")]
[NativeHeader("Runtime/Math/Vector3.h")]
[NativeHeader("Runtime/Math/MathScripting.h")]
[NativeType(Header = "Runtime/Math/Vector3.h")]
[RequiredByNativeCode(Optional = True, GenerateProxy = True)]
[Token(Token = "0x2000128")]
public struct Vector3 : IEquatable<Vector3>, IFormattable
{
	[Token(Token = "0x4000519")]
	public const float kEpsilon = 1E-05; //Field offset: 0x0
	[Token(Token = "0x400051A")]
	public const float kEpsilonNormalSqrt = 1E-15; //Field offset: 0x0
	[Token(Token = "0x400051E")]
	private static readonly Vector3 zeroVector; //Field offset: 0x0
	[Token(Token = "0x400051F")]
	private static readonly Vector3 oneVector; //Field offset: 0xC
	[Token(Token = "0x4000520")]
	private static readonly Vector3 upVector; //Field offset: 0x18
	[Token(Token = "0x4000521")]
	private static readonly Vector3 downVector; //Field offset: 0x24
	[Token(Token = "0x4000522")]
	private static readonly Vector3 leftVector; //Field offset: 0x30
	[Token(Token = "0x4000523")]
	private static readonly Vector3 rightVector; //Field offset: 0x3C
	[Token(Token = "0x4000524")]
	private static readonly Vector3 forwardVector; //Field offset: 0x48
	[Token(Token = "0x4000525")]
	private static readonly Vector3 backVector; //Field offset: 0x54
	[Token(Token = "0x4000526")]
	private static readonly Vector3 positiveInfinityVector; //Field offset: 0x60
	[Token(Token = "0x4000527")]
	private static readonly Vector3 negativeInfinityVector; //Field offset: 0x6C
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400051B")]
	public float x; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x400051C")]
	public float y; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400051D")]
	public float z; //Field offset: 0x8

	[Token(Token = "0x17000178")]
	public static Vector3 back
	{
		[Address(RVA = "0x1A23594", Offset = "0x1A23594", Length = "0x4C")]
		[Token(Token = "0x6000826")]
		 get { } //Length: 76
	}

	[Token(Token = "0x1700017A")]
	public static Vector3 down
	{
		[Address(RVA = "0x1A2362C", Offset = "0x1A2362C", Length = "0x4C")]
		[Token(Token = "0x6000828")]
		 get { } //Length: 76
	}

	[Token(Token = "0x17000177")]
	public static Vector3 forward
	{
		[Address(RVA = "0x1A23548", Offset = "0x1A23548", Length = "0x4C")]
		[Token(Token = "0x6000825")]
		 get { } //Length: 76
	}

	[Token(Token = "0x17000171")]
	public float Item
	{
		[Address(RVA = "0x1A22884", Offset = "0x1A22884", Length = "0x74")]
		[Token(Token = "0x6000808")]
		 get { } //Length: 116
		[Address(RVA = "0x1A228F8", Offset = "0x1A228F8", Length = "0x74")]
		[Token(Token = "0x6000809")]
		 set { } //Length: 116
	}

	[Token(Token = "0x1700017B")]
	public static Vector3 left
	{
		[Address(RVA = "0x1A23678", Offset = "0x1A23678", Length = "0x4C")]
		[Token(Token = "0x6000829")]
		 get { } //Length: 76
	}

	[Token(Token = "0x17000173")]
	public float magnitude
	{
		[Address(RVA = "0x1A233C8", Offset = "0x1A233C8", Length = "0x78")]
		[Token(Token = "0x600081E")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000172")]
	public Vector3 normalized
	{
		[Address(RVA = "0x1A22CA8", Offset = "0x1A22CA8", Length = "0xCC")]
		[Token(Token = "0x6000815")]
		 get { } //Length: 204
	}

	[Token(Token = "0x17000176")]
	public static Vector3 one
	{
		[Address(RVA = "0x1A234FC", Offset = "0x1A234FC", Length = "0x4C")]
		[Token(Token = "0x6000824")]
		 get { } //Length: 76
	}

	[Token(Token = "0x1700017D")]
	public static Vector3 positiveInfinity
	{
		[Address(RVA = "0x1A23710", Offset = "0x1A23710", Length = "0x4C")]
		[Token(Token = "0x600082B")]
		 get { } //Length: 76
	}

	[Token(Token = "0x1700017C")]
	public static Vector3 right
	{
		[Address(RVA = "0x1A236C4", Offset = "0x1A236C4", Length = "0x4C")]
		[Token(Token = "0x600082A")]
		 get { } //Length: 76
	}

	[Token(Token = "0x17000174")]
	public float sqrMagnitude
	{
		[Address(RVA = "0x1A23458", Offset = "0x1A23458", Length = "0x20")]
		[Token(Token = "0x6000820")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000179")]
	public static Vector3 up
	{
		[Address(RVA = "0x1A235E0", Offset = "0x1A235E0", Length = "0x4C")]
		[Token(Token = "0x6000827")]
		 get { } //Length: 76
	}

	[Token(Token = "0x17000175")]
	public static Vector3 zero
	{
		[Address(RVA = "0x1A234B0", Offset = "0x1A234B0", Length = "0x4C")]
		[Token(Token = "0x6000823")]
		 get { } //Length: 76
	}

	[Address(RVA = "0x1A23A0C", Offset = "0x1A23A0C", Length = "0xFC")]
	[Token(Token = "0x6000837")]
	private static Vector3() { }

	[Address(RVA = "0x1A22978", Offset = "0x1A22978", Length = "0xC")]
	[Token(Token = "0x600080B")]
	public Vector3(float x, float y) { }

	[Address(RVA = "0x1A2296C", Offset = "0x1A2296C", Length = "0xC")]
	[Token(Token = "0x600080A")]
	public Vector3(float x, float y, float z) { }

	[Address(RVA = "0x1A22F60", Offset = "0x1A22F60", Length = "0x120")]
	[Token(Token = "0x6000819")]
	public static float Angle(Vector3 from, Vector3 to) { }

	[Address(RVA = "0x1A23294", Offset = "0x1A23294", Length = "0xB4")]
	[Token(Token = "0x600081C")]
	public static Vector3 ClampMagnitude(Vector3 vector, float maxLength) { }

	[Address(RVA = "0x1A229C0", Offset = "0x1A229C0", Length = "0x28")]
	[Token(Token = "0x600080F")]
	public static Vector3 Cross(Vector3 lhs, Vector3 rhs) { }

	[Address(RVA = "0x1A231F4", Offset = "0x1A231F4", Length = "0xA0")]
	[Token(Token = "0x600081B")]
	public static float Distance(Vector3 a, Vector3 b) { }

	[Address(RVA = "0x1A22D74", Offset = "0x1A22D74", Length = "0x18")]
	[Token(Token = "0x6000816")]
	public static float Dot(Vector3 lhs, Vector3 rhs) { }

	[Address(RVA = "0x1A22AC8", Offset = "0x1A22AC8", Length = "0x30")]
	[Token(Token = "0x6000812")]
	public override bool Equals(Vector3 other) { }

	[Address(RVA = "0x1A22A30", Offset = "0x1A22A30", Length = "0x98")]
	[Token(Token = "0x6000811")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x1A23594", Offset = "0x1A23594", Length = "0x4C")]
	[Token(Token = "0x6000826")]
	public static Vector3 get_back() { }

	[Address(RVA = "0x1A2362C", Offset = "0x1A2362C", Length = "0x4C")]
	[Token(Token = "0x6000828")]
	public static Vector3 get_down() { }

	[Address(RVA = "0x1A23548", Offset = "0x1A23548", Length = "0x4C")]
	[Token(Token = "0x6000825")]
	public static Vector3 get_forward() { }

	[Address(RVA = "0x1A22884", Offset = "0x1A22884", Length = "0x74")]
	[Token(Token = "0x6000808")]
	public float get_Item(int index) { }

	[Address(RVA = "0x1A23678", Offset = "0x1A23678", Length = "0x4C")]
	[Token(Token = "0x6000829")]
	public static Vector3 get_left() { }

	[Address(RVA = "0x1A233C8", Offset = "0x1A233C8", Length = "0x78")]
	[Token(Token = "0x600081E")]
	public float get_magnitude() { }

	[Address(RVA = "0x1A22CA8", Offset = "0x1A22CA8", Length = "0xCC")]
	[Token(Token = "0x6000815")]
	public Vector3 get_normalized() { }

	[Address(RVA = "0x1A234FC", Offset = "0x1A234FC", Length = "0x4C")]
	[Token(Token = "0x6000824")]
	public static Vector3 get_one() { }

	[Address(RVA = "0x1A23710", Offset = "0x1A23710", Length = "0x4C")]
	[Token(Token = "0x600082B")]
	public static Vector3 get_positiveInfinity() { }

	[Address(RVA = "0x1A236C4", Offset = "0x1A236C4", Length = "0x4C")]
	[Token(Token = "0x600082A")]
	public static Vector3 get_right() { }

	[Address(RVA = "0x1A23458", Offset = "0x1A23458", Length = "0x20")]
	[Token(Token = "0x6000820")]
	public float get_sqrMagnitude() { }

	[Address(RVA = "0x1A235E0", Offset = "0x1A235E0", Length = "0x4C")]
	[Token(Token = "0x6000827")]
	public static Vector3 get_up() { }

	[Address(RVA = "0x1A234B0", Offset = "0x1A234B0", Length = "0x4C")]
	[Token(Token = "0x6000823")]
	public static Vector3 get_zero() { }

	[Address(RVA = "0x1A229E8", Offset = "0x1A229E8", Length = "0x48")]
	[Token(Token = "0x6000810")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A2281C", Offset = "0x1A2281C", Length = "0x40")]
	[Token(Token = "0x6000806")]
	public static Vector3 Lerp(Vector3 a, Vector3 b, float t) { }

	[Address(RVA = "0x1A2285C", Offset = "0x1A2285C", Length = "0x28")]
	[Token(Token = "0x6000807")]
	public static Vector3 LerpUnclamped(Vector3 a, Vector3 b, float t) { }

	[Address(RVA = "0x1A23348", Offset = "0x1A23348", Length = "0x80")]
	[Token(Token = "0x600081D")]
	public static float Magnitude(Vector3 vector) { }

	[Address(RVA = "0x1A23494", Offset = "0x1A23494", Length = "0x1C")]
	[Token(Token = "0x6000822")]
	public static Vector3 Max(Vector3 lhs, Vector3 rhs) { }

	[Address(RVA = "0x1A23478", Offset = "0x1A23478", Length = "0x1C")]
	[Token(Token = "0x6000821")]
	public static Vector3 Min(Vector3 lhs, Vector3 rhs) { }

	[Address(RVA = "0x1A22BC8", Offset = "0x1A22BC8", Length = "0xE0")]
	[Token(Token = "0x6000814")]
	public void Normalize() { }

	[Address(RVA = "0x1A22AF8", Offset = "0x1A22AF8", Length = "0xD0")]
	[Token(Token = "0x6000813")]
	public static Vector3 Normalize(Vector3 value) { }

	[Address(RVA = "0x1A2375C", Offset = "0x1A2375C", Length = "0x10")]
	[Token(Token = "0x600082C")]
	public static Vector3 op_Addition(Vector3 a, Vector3 b) { }

	[Address(RVA = "0x1A237B0", Offset = "0x1A237B0", Length = "0x10")]
	[Token(Token = "0x6000831")]
	public static Vector3 op_Division(Vector3 a, float d) { }

	[Address(RVA = "0x1A237C0", Offset = "0x1A237C0", Length = "0x34")]
	[Token(Token = "0x6000832")]
	public static bool op_Equality(Vector3 lhs, Vector3 rhs) { }

	[Address(RVA = "0x1A237F4", Offset = "0x1A237F4", Length = "0x34")]
	[Token(Token = "0x6000833")]
	public static bool op_Inequality(Vector3 lhs, Vector3 rhs) { }

	[Address(RVA = "0x1A2378C", Offset = "0x1A2378C", Length = "0x10")]
	[Token(Token = "0x600082F")]
	public static Vector3 op_Multiply(Vector3 a, float d) { }

	[Address(RVA = "0x1A2379C", Offset = "0x1A2379C", Length = "0x14")]
	[Token(Token = "0x6000830")]
	public static Vector3 op_Multiply(float d, Vector3 a) { }

	[Address(RVA = "0x1A2376C", Offset = "0x1A2376C", Length = "0x10")]
	[Token(Token = "0x600082D")]
	public static Vector3 op_Subtraction(Vector3 a, Vector3 b) { }

	[Address(RVA = "0x1A2377C", Offset = "0x1A2377C", Length = "0x10")]
	[Token(Token = "0x600082E")]
	public static Vector3 op_UnaryNegation(Vector3 a) { }

	[Address(RVA = "0x1A227D8", Offset = "0x1A227D8", Length = "0x44")]
	[Token(Token = "0x6000805")]
	public static void OrthoNormalize(ref Vector3 normal, ref Vector3 tangent) { }

	[Address(RVA = "0x1A22794", Offset = "0x1A22794", Length = "0x44")]
	[FreeFunction("VectorScripting::OrthoNormalize", IsThreadSafe = True)]
	[Token(Token = "0x6000804")]
	private static void OrthoNormalize2(ref Vector3 a, ref Vector3 b) { }

	[Address(RVA = "0x1A22D8C", Offset = "0x1A22D8C", Length = "0xFC")]
	[Token(Token = "0x6000817")]
	public static Vector3 Project(Vector3 vector, Vector3 onNormal) { }

	[Address(RVA = "0x1A22E88", Offset = "0x1A22E88", Length = "0xD8")]
	[Token(Token = "0x6000818")]
	public static Vector3 ProjectOnPlane(Vector3 vector, Vector3 planeNormal) { }

	[Address(RVA = "0x1A229A0", Offset = "0x1A229A0", Length = "0x20")]
	[Token(Token = "0x600080E")]
	public void Scale(Vector3 scale) { }

	[Address(RVA = "0x1A22990", Offset = "0x1A22990", Length = "0x10")]
	[Token(Token = "0x600080D")]
	public static Vector3 Scale(Vector3 a, Vector3 b) { }

	[Address(RVA = "0x1A22984", Offset = "0x1A22984", Length = "0xC")]
	[Token(Token = "0x600080C")]
	public void Set(float newX, float newY, float newZ) { }

	[Address(RVA = "0x1A228F8", Offset = "0x1A228F8", Length = "0x74")]
	[Token(Token = "0x6000809")]
	public void set_Item(int index, float value) { }

	[Address(RVA = "0x1A23080", Offset = "0x1A23080", Length = "0x174")]
	[Token(Token = "0x600081A")]
	public static float SignedAngle(Vector3 from, Vector3 to, Vector3 axis) { }

	[Address(RVA = "0x1A226BC", Offset = "0x1A226BC", Length = "0x74")]
	[FreeFunction("VectorScripting::Slerp", IsThreadSafe = True)]
	[Token(Token = "0x6000803")]
	public static Vector3 Slerp(Vector3 a, Vector3 b, float t) { }

	[Address(RVA = "0x1A22730", Offset = "0x1A22730", Length = "0x64")]
	[Token(Token = "0x6000838")]
	private static void Slerp_Injected(in Vector3 a, in Vector3 b, float t, out Vector3 ret) { }

	[Address(RVA = "0x1A23440", Offset = "0x1A23440", Length = "0x18")]
	[Token(Token = "0x600081F")]
	public static float SqrMagnitude(Vector3 vector) { }

	[Address(RVA = "0x1A23828", Offset = "0x1A23828", Length = "0x10")]
	[Token(Token = "0x6000834")]
	public virtual string ToString() { }

	[Address(RVA = "0x1A23838", Offset = "0x1A23838", Length = "0xC")]
	[Token(Token = "0x6000835")]
	public string ToString(string format) { }

	[Address(RVA = "0x1A23844", Offset = "0x1A23844", Length = "0x1C8")]
	[Token(Token = "0x6000836")]
	public override string ToString(string format, IFormatProvider formatProvider) { }

}

