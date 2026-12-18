namespace UnityEngine;

[Token(Token = "0x200000F")]
internal class AndroidReflection
{
	[Token(Token = "0x400001C")]
	private static readonly GlobalJavaObjectRef s_ReflectionHelperClass; //Field offset: 0x0
	[Token(Token = "0x400001D")]
	private static readonly IntPtr s_ReflectionHelperGetConstructorID; //Field offset: 0x8
	[Token(Token = "0x400001E")]
	private static readonly IntPtr s_ReflectionHelperGetMethodID; //Field offset: 0x10
	[Token(Token = "0x400001F")]
	private static readonly IntPtr s_ReflectionHelperGetFieldID; //Field offset: 0x18
	[Token(Token = "0x4000020")]
	private static readonly IntPtr s_ReflectionHelperGetFieldSignature; //Field offset: 0x20
	[Token(Token = "0x4000021")]
	private static readonly IntPtr s_ReflectionHelperNewProxyInstance; //Field offset: 0x28
	[Token(Token = "0x4000022")]
	private static readonly IntPtr s_ReflectionHelperCeateInvocationError; //Field offset: 0x30
	[Token(Token = "0x4000023")]
	private static readonly IntPtr s_FieldGetDeclaringClass; //Field offset: 0x38

	[Address(RVA = "0x19E0CA4", Offset = "0x19E0CA4", Length = "0x2BC")]
	[Token(Token = "0x6000206")]
	private static AndroidReflection() { }

	[Address(RVA = "0x19DDA84", Offset = "0x19DDA84", Length = "0xF0")]
	[Token(Token = "0x6000205")]
	internal static IntPtr CreateInvocationError(Exception ex, bool methodNotFound) { }

	[Address(RVA = "0x19E0590", Offset = "0x19E0590", Length = "0x1AC")]
	[Token(Token = "0x60001FF")]
	public static IntPtr GetConstructorMember(IntPtr jclass, string signature) { }

	[Address(RVA = "0x19E0AB4", Offset = "0x19E0AB4", Length = "0x64")]
	[Token(Token = "0x6000202")]
	public static IntPtr GetFieldClass(IntPtr field) { }

	[Address(RVA = "0x19E08F8", Offset = "0x19E08F8", Length = "0x1BC")]
	[Token(Token = "0x6000201")]
	public static IntPtr GetFieldMember(IntPtr jclass, string fieldName, string signature, bool isStatic) { }

	[Address(RVA = "0x19E0B18", Offset = "0x19E0B18", Length = "0xA8")]
	[Token(Token = "0x6000203")]
	public static string GetFieldSignature(IntPtr field) { }

	[Address(RVA = "0x19E04BC", Offset = "0x19E04BC", Length = "0xD4")]
	[Token(Token = "0x60001FE")]
	private static IntPtr GetMethodID(string clazz, string methodName, string signature) { }

	[Address(RVA = "0x19E073C", Offset = "0x19E073C", Length = "0x1BC")]
	[Token(Token = "0x6000200")]
	public static IntPtr GetMethodMember(IntPtr jclass, string methodName, string signature, bool isStatic) { }

	[Address(RVA = "0x19E03E8", Offset = "0x19E03E8", Length = "0xD4")]
	[Token(Token = "0x60001FD")]
	private static IntPtr GetStaticMethodID(string clazz, string methodName, string signature) { }

	[Address(RVA = "0x19E03CC", Offset = "0x19E03CC", Length = "0x1C")]
	[Token(Token = "0x60001FC")]
	public static bool IsAssignableFrom(Type t, Type from) { }

	[Address(RVA = "0x19E03B8", Offset = "0x19E03B8", Length = "0x14")]
	[Token(Token = "0x60001FB")]
	public static bool IsPrimitive(Type t) { }

	[Address(RVA = "0x19E0BC0", Offset = "0x19E0BC0", Length = "0xE4")]
	[Token(Token = "0x6000204")]
	public static IntPtr NewProxyInstance(IntPtr player, IntPtr delegateHandle, IntPtr interfaze) { }

}

