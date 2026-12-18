namespace System.Reflection;

[Token(Token = "0x20004ED")]
internal struct MonoMethodInfo
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40013CF")]
	private Type parent; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40013D0")]
	private Type ret; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40013D1")]
	internal MethodAttributes attrs; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40013D2")]
	internal MethodImplAttributes iattrs; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40013D3")]
	private CallingConventions callconv; //Field offset: 0x18

	[Address(RVA = "0x11F146C", Offset = "0x11F146C", Length = "0x4")]
	[Token(Token = "0x60023A9")]
	private static int get_method_attributes(IntPtr handle) { }

	[Address(RVA = "0x11F1468", Offset = "0x11F1468", Length = "0x4")]
	[Token(Token = "0x60023A8")]
	private static void get_method_info(IntPtr handle, out MonoMethodInfo info) { }

	[Address(RVA = "0x11F1544", Offset = "0x11F1544", Length = "0x4")]
	[Token(Token = "0x60023B0")]
	private static ParameterInfo[] get_parameter_info(IntPtr handle, MemberInfo member) { }

	[Address(RVA = "0x11F154C", Offset = "0x11F154C", Length = "0x4")]
	[Token(Token = "0x60023B2")]
	private static MarshalAsAttribute get_retval_marshal(IntPtr handle) { }

	[Address(RVA = "0x11F14F0", Offset = "0x11F14F0", Length = "0x4")]
	[Token(Token = "0x60023AD")]
	internal static MethodAttributes GetAttributes(IntPtr handle) { }

	[Address(RVA = "0x11F14F4", Offset = "0x11F14F4", Length = "0x28")]
	[Token(Token = "0x60023AE")]
	internal static CallingConventions GetCallingConvention(IntPtr handle) { }

	[Address(RVA = "0x11F14A0", Offset = "0x11F14A0", Length = "0x28")]
	[Token(Token = "0x60023AB")]
	internal static Type GetDeclaringType(IntPtr handle) { }

	[Address(RVA = "0x11F151C", Offset = "0x11F151C", Length = "0x28")]
	[Token(Token = "0x60023AF")]
	internal static MethodImplAttributes GetMethodImplementationFlags(IntPtr handle) { }

	[Address(RVA = "0x11F1470", Offset = "0x11F1470", Length = "0x30")]
	[Token(Token = "0x60023AA")]
	internal static MonoMethodInfo GetMethodInfo(IntPtr handle) { }

	[Address(RVA = "0x11F1548", Offset = "0x11F1548", Length = "0x4")]
	[Token(Token = "0x60023B1")]
	internal static ParameterInfo[] GetParametersInfo(IntPtr handle, MemberInfo member) { }

	[Address(RVA = "0x11F1550", Offset = "0x11F1550", Length = "0x58")]
	[Token(Token = "0x60023B3")]
	internal static ParameterInfo GetReturnParameterInfo(RuntimeMethodInfo method) { }

	[Address(RVA = "0x11F14C8", Offset = "0x11F14C8", Length = "0x28")]
	[Token(Token = "0x60023AC")]
	internal static Type GetReturnType(IntPtr handle) { }

}

