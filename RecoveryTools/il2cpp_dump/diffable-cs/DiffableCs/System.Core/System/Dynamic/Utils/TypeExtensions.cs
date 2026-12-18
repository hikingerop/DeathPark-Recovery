namespace System.Dynamic.Utils;

[Extension]
[Token(Token = "0x2000281")]
internal static class TypeExtensions
{
	[Token(Token = "0x4000487")]
	private static readonly CacheDict<MethodBase, ParameterInfo[]> s_paramInfoCache; //Field offset: 0x0

	[Address(RVA = "0x141EDC4", Offset = "0x141EDC4", Length = "0x90")]
	[Token(Token = "0x6000C84")]
	private static TypeExtensions() { }

	[Address(RVA = "0x141EAF4", Offset = "0x141EAF4", Length = "0xA4")]
	[Extension]
	[Token(Token = "0x6000C7F")]
	public static MethodInfo GetAnyStaticMethodValidated(Type type, string name, Type[] types) { }

	[Address(RVA = "0x141E228", Offset = "0x141E228", Length = "0x10C")]
	[Extension]
	[Token(Token = "0x6000C83")]
	internal static ParameterInfo[] GetParametersCached(MethodBase method) { }

	[Address(RVA = "0x141ECE0", Offset = "0x141ECE0", Length = "0xB0")]
	[Extension]
	[Token(Token = "0x6000C81")]
	public static Type GetReturnType(MethodBase mi) { }

	[Address(RVA = "0x141ED90", Offset = "0x141ED90", Length = "0x34")]
	[Extension]
	[Token(Token = "0x6000C82")]
	public static TypeCode GetTypeCode(Type type) { }

	[Address(RVA = "0x141EB98", Offset = "0x141EB98", Length = "0x148")]
	[Extension]
	[Token(Token = "0x6000C80")]
	private static bool MatchesArgumentTypes(MethodInfo mi, Type[] argTypes) { }

}

