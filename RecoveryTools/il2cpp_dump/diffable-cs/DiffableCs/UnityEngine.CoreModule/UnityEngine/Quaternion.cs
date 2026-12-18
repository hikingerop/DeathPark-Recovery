namespace UnityEngine;

[DefaultMember("Item")]
[Il2CppEagerStaticClassConstruction]
[NativeHeader("Runtime/Math/MathScripting.h")]
[NativeType(Header = "Runtime/Math/Quaternion.h")]
[Token(Token = "0x2000129")]
[UsedByNativeCode]
public struct Quaternion : IEquatable<Quaternion>, IFormattable
{
	[Token(Token = "0x400052C")]
	private static readonly Quaternion identityQuaternion; //Field offset: 0x0
	[Token(Token = "0x400052D")]
	public const float kEpsilon = 1E-06; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000528")]
	public float x; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000529")]
	public float y; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400052A")]
	public float z; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400052B")]
	public float w; //Field offset: 0xC

	[Token(Token = "0x1700017F")]
	public Vector3 eulerAngles
	{
		[Address(RVA = "0x1A24398", Offset = "0x1A24398", Length = "0x2C")]
		[Token(Token = "0x600084B")]
		 get { } //Length: 44
	}

	[Token(Token = "0x1700017E")]
	public static Quaternion identity
	{
		[Address(RVA = "0x1A24118", Offset = "0x1A24118", Length = "0x4C")]
		[Token(Token = "0x6000843")]
		 get { } //Length: 76
	}

	[Address(RVA = "0x1A247F8", Offset = "0x1A247F8", Length = "0x50")]
	[Token(Token = "0x6000854")]
	private static Quaternion() { }

	[Address(RVA = "0x1A2410C", Offset = "0x1A2410C", Length = "0xC")]
	[Token(Token = "0x6000842")]
	public Quaternion(float x, float y, float z, float w) { }

	[Address(RVA = "0x1A23F34", Offset = "0x1A23F34", Length = "0x64")]
	[FreeFunction("QuaternionScripting::AngleAxis", IsThreadSafe = True)]
	[Token(Token = "0x600083F")]
	public static Quaternion AngleAxis(float angle, Vector3 axis) { }

	[Address(RVA = "0x1A23F98", Offset = "0x1A23F98", Length = "0x54")]
	[Token(Token = "0x600085B")]
	private static void AngleAxis_Injected(float angle, in Vector3 axis, out Quaternion ret) { }

	[Address(RVA = "0x1A242F0", Offset = "0x1A242F0", Length = "0x20")]
	[Token(Token = "0x6000849")]
	public static float Dot(Quaternion a, Quaternion b) { }

	[Address(RVA = "0x1A2448C", Offset = "0x1A2448C", Length = "0xD4")]
	[Token(Token = "0x6000850")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x1A24560", Offset = "0x1A24560", Length = "0x80")]
	[Token(Token = "0x6000851")]
	public override bool Equals(Quaternion other) { }

	[Address(RVA = "0x1A243C4", Offset = "0x1A243C4", Length = "0x18")]
	[Token(Token = "0x600084C")]
	public static Quaternion Euler(float x, float y, float z) { }

	[Address(RVA = "0x1A243DC", Offset = "0x1A243DC", Length = "0x18")]
	[Token(Token = "0x600084D")]
	public static Quaternion Euler(Vector3 euler) { }

	[Address(RVA = "0x1A24398", Offset = "0x1A24398", Length = "0x2C")]
	[Token(Token = "0x600084B")]
	public Vector3 get_eulerAngles() { }

	[Address(RVA = "0x1A24118", Offset = "0x1A24118", Length = "0x4C")]
	[Token(Token = "0x6000843")]
	public static Quaternion get_identity() { }

	[Address(RVA = "0x1A24428", Offset = "0x1A24428", Length = "0x64")]
	[Token(Token = "0x600084F")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A23D50", Offset = "0x1A23D50", Length = "0x54")]
	[FreeFunction("EulerToQuaternion", IsThreadSafe = True)]
	[Token(Token = "0x600083C")]
	private static Quaternion Internal_FromEulerRad(Vector3 euler) { }

	[Address(RVA = "0x1A23DA4", Offset = "0x1A23DA4", Length = "0x44")]
	[Token(Token = "0x6000858")]
	private static void Internal_FromEulerRad_Injected(in Vector3 euler, out Quaternion ret) { }

	[Address(RVA = "0x1A24310", Offset = "0x1A24310", Length = "0x88")]
	[Token(Token = "0x600084A")]
	private static Vector3 Internal_MakePositive(Vector3 euler) { }

	[Address(RVA = "0x1A23E84", Offset = "0x1A23E84", Length = "0x5C")]
	[FreeFunction("QuaternionScripting::ToAxisAngle", IsThreadSafe = True)]
	[Token(Token = "0x600083E")]
	private static void Internal_ToAxisAngleRad(Quaternion q, out Vector3 axis, out float angle) { }

	[Address(RVA = "0x1A23EE0", Offset = "0x1A23EE0", Length = "0x54")]
	[Token(Token = "0x600085A")]
	private static void Internal_ToAxisAngleRad_Injected(in Quaternion q, out Vector3 axis, out float angle) { }

	[Address(RVA = "0x1A23DE8", Offset = "0x1A23DE8", Length = "0x58")]
	[FreeFunction("QuaternionScripting::ToEuler", IsThreadSafe = True)]
	[Token(Token = "0x600083D")]
	private static Vector3 Internal_ToEulerRad(Quaternion rotation) { }

	[Address(RVA = "0x1A23E40", Offset = "0x1A23E40", Length = "0x44")]
	[Token(Token = "0x6000859")]
	private static void Internal_ToEulerRad_Injected(in Quaternion rotation, out Vector3 ret) { }

	[Address(RVA = "0x1A23B08", Offset = "0x1A23B08", Length = "0x54")]
	[FreeFunction(IsThreadSafe = True)]
	[Token(Token = "0x6000839")]
	public static Quaternion Inverse(Quaternion rotation) { }

	[Address(RVA = "0x1A23B5C", Offset = "0x1A23B5C", Length = "0x44")]
	[Token(Token = "0x6000855")]
	private static void Inverse_Injected(in Quaternion rotation, out Quaternion ret) { }

	[Address(RVA = "0x1A2427C", Offset = "0x1A2427C", Length = "0x14")]
	[Token(Token = "0x6000846")]
	private static bool IsEqualUsingDot(float dot) { }

	[Address(RVA = "0x1A23C78", Offset = "0x1A23C78", Length = "0x74")]
	[FreeFunction("QuaternionScripting::Lerp", IsThreadSafe = True)]
	[Token(Token = "0x600083B")]
	public static Quaternion Lerp(Quaternion a, Quaternion b, float t) { }

	[Address(RVA = "0x1A23CEC", Offset = "0x1A23CEC", Length = "0x64")]
	[Token(Token = "0x6000857")]
	private static void Lerp_Injected(in Quaternion a, in Quaternion b, float t, out Quaternion ret) { }

	[Address(RVA = "0x1A240A0", Offset = "0x1A240A0", Length = "0x6C")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000841")]
	public static Quaternion LookRotation(Vector3 forward) { }

	[Address(RVA = "0x1A23FEC", Offset = "0x1A23FEC", Length = "0x60")]
	[FreeFunction("QuaternionScripting::LookRotation", IsThreadSafe = True)]
	[Token(Token = "0x6000840")]
	public static Quaternion LookRotation(Vector3 forward, Vector3 upwards) { }

	[Address(RVA = "0x1A2404C", Offset = "0x1A2404C", Length = "0x54")]
	[Token(Token = "0x600085C")]
	private static void LookRotation_Injected(in Vector3 forward, in Vector3 upwards, out Quaternion ret) { }

	[Address(RVA = "0x1A24290", Offset = "0x1A24290", Length = "0x30")]
	[Token(Token = "0x6000847")]
	public static bool op_Equality(Quaternion lhs, Quaternion rhs) { }

	[Address(RVA = "0x1A242C0", Offset = "0x1A242C0", Length = "0x30")]
	[Token(Token = "0x6000848")]
	public static bool op_Inequality(Quaternion lhs, Quaternion rhs) { }

	[Address(RVA = "0x1A241D8", Offset = "0x1A241D8", Length = "0xA4")]
	[Token(Token = "0x6000845")]
	public static Vector3 op_Multiply(Quaternion rotation, Vector3 point) { }

	[Address(RVA = "0x1A24164", Offset = "0x1A24164", Length = "0x74")]
	[Token(Token = "0x6000844")]
	public static Quaternion op_Multiply(Quaternion lhs, Quaternion rhs) { }

	[Address(RVA = "0x1A23BA0", Offset = "0x1A23BA0", Length = "0x74")]
	[FreeFunction("QuaternionScripting::Slerp", IsThreadSafe = True)]
	[Token(Token = "0x600083A")]
	public static Quaternion Slerp(Quaternion a, Quaternion b, float t) { }

	[Address(RVA = "0x1A23C14", Offset = "0x1A23C14", Length = "0x64")]
	[Token(Token = "0x6000856")]
	private static void Slerp_Injected(in Quaternion a, in Quaternion b, float t, out Quaternion ret) { }

	[Address(RVA = "0x1A243F4", Offset = "0x1A243F4", Length = "0x34")]
	[Token(Token = "0x600084E")]
	public void ToAngleAxis(out float angle, out Vector3 axis) { }

	[Address(RVA = "0x1A245E0", Offset = "0x1A245E0", Length = "0x10")]
	[Token(Token = "0x6000852")]
	public virtual string ToString() { }

	[Address(RVA = "0x1A245F0", Offset = "0x1A245F0", Length = "0x208")]
	[Token(Token = "0x6000853")]
	public override string ToString(string format, IFormatProvider formatProvider) { }

}

