namespace System;

[Token(Token = "0x2000075")]
internal static class SecurityUtils
{

	[Address(RVA = "0x16D88B8", Offset = "0x16D88B8", Length = "0x4")]
	[Token(Token = "0x60001A9")]
	private static void DemandGrantSet(Assembly assembly) { }

	[Address(RVA = "0x16D88B4", Offset = "0x16D88B4", Length = "0x4")]
	[Token(Token = "0x60001A8")]
	private static void DemandReflectionAccess(Type type) { }

	[Address(RVA = "0x16D8B18", Offset = "0x16D8B18", Length = "0xA0")]
	[Token(Token = "0x60001B0")]
	private static bool GenericArgumentsAreVisible(MethodInfo method) { }

	[Address(RVA = "0x16D88BC", Offset = "0x16D88BC", Length = "0x8")]
	[Token(Token = "0x60001AA")]
	private static bool HasReflectionPermission(Type type) { }

	[Address(RVA = "0x16D8BB8", Offset = "0x16D8BB8", Length = "0xEC")]
	[Token(Token = "0x60001B1")]
	internal static object MethodInfoInvoke(MethodInfo method, object target, Object[] args) { }

	[Address(RVA = "0x16D89A8", Offset = "0x16D89A8", Length = "0x8")]
	[Token(Token = "0x60001AE")]
	internal static object SecureConstructorInvoke(Type type, Type[] argTypes, Object[] args, bool allowNonPublic) { }

	[Address(RVA = "0x16D89B0", Offset = "0x16D89B0", Length = "0x168")]
	[Token(Token = "0x60001AF")]
	internal static object SecureConstructorInvoke(Type type, Type[] argTypes, Object[] args, bool allowNonPublic, BindingFlags extraFlags) { }

	[Address(RVA = "0x16D88C4", Offset = "0x16D88C4", Length = "0xC")]
	[Token(Token = "0x60001AB")]
	internal static object SecureCreateInstance(Type type) { }

	[Address(RVA = "0x16D88D0", Offset = "0x16D88D0", Length = "0xD0")]
	[Token(Token = "0x60001AC")]
	internal static object SecureCreateInstance(Type type, Object[] args, bool allowNonPublic) { }

	[Address(RVA = "0x16D89A0", Offset = "0x16D89A0", Length = "0x8")]
	[Token(Token = "0x60001AD")]
	internal static object SecureCreateInstance(Type type, Object[] args) { }

}

