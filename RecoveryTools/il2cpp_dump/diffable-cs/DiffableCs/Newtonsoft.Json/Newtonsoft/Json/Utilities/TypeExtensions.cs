namespace Newtonsoft.Json.Utilities;

[Extension]
[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000097")]
internal static class TypeExtensions
{

	[Address(RVA = "0x1341714", Offset = "0x1341714", Length = "0x1C")]
	[Extension]
	[Token(Token = "0x60003DC")]
	public static Assembly Assembly(Type type) { }

	[Address(RVA = "0x134AE74", Offset = "0x134AE74", Length = "0x150")]
	[Extension]
	[Token(Token = "0x60003E3")]
	public static bool AssignableToTypeName(Type type, string fullTypeName, bool searchInterfaces, out Type match) { }

	[Address(RVA = "0x134AFC4", Offset = "0x134AFC4", Length = "0x18")]
	[Extension]
	[Token(Token = "0x60003E4")]
	public static bool AssignableToTypeName(Type type, string fullTypeName, bool searchInterfaces) { }

	[Address(RVA = "0x1346E80", Offset = "0x1346E80", Length = "0x1C")]
	[Extension]
	[Token(Token = "0x60003DB")]
	public static Type BaseType(Type type) { }

	[Address(RVA = "0x134AE30", Offset = "0x134AE30", Length = "0x1C")]
	[Extension]
	[Token(Token = "0x60003D7")]
	public static bool ContainsGenericParameters(Type type) { }

	[Address(RVA = "0x134AFDC", Offset = "0x134AFDC", Length = "0x3B8")]
	[Extension]
	[Token(Token = "0x60003E5")]
	public static bool ImplementInterface(Type type, Type interfaceType) { }

	[Address(RVA = "0x1337668", Offset = "0x1337668", Length = "0x14")]
	[Extension]
	[Token(Token = "0x60003E0")]
	public static bool IsAbstract(Type type) { }

	[Address(RVA = "0x1346D88", Offset = "0x1346D88", Length = "0x14")]
	[Extension]
	[Token(Token = "0x60003DE")]
	public static bool IsClass(Type type) { }

	[Address(RVA = "0x13357B4", Offset = "0x13357B4", Length = "0x1C")]
	[Extension]
	[Token(Token = "0x60003DD")]
	public static bool IsEnum(Type type) { }

	[Address(RVA = "0x13416F0", Offset = "0x13416F0", Length = "0x1C")]
	[Extension]
	[Token(Token = "0x60003D9")]
	public static bool IsGenericType(Type type) { }

	[Address(RVA = "0x133764C", Offset = "0x133764C", Length = "0x1C")]
	[Extension]
	[Token(Token = "0x60003DA")]
	public static bool IsGenericTypeDefinition(Type type) { }

	[Address(RVA = "0x1337638", Offset = "0x1337638", Length = "0x14")]
	[Extension]
	[Token(Token = "0x60003D8")]
	public static bool IsInterface(Type type) { }

	[Address(RVA = "0x134AE4C", Offset = "0x134AE4C", Length = "0x14")]
	[Extension]
	[Token(Token = "0x60003DF")]
	public static bool IsSealed(Type type) { }

	[Address(RVA = "0x1346668", Offset = "0x1346668", Length = "0x14")]
	[Extension]
	[Token(Token = "0x60003E2")]
	public static bool IsValueType(Type type) { }

	[Address(RVA = "0x134AE60", Offset = "0x134AE60", Length = "0x14")]
	[Extension]
	[Token(Token = "0x60003E1")]
	public static bool IsVisible(Type type) { }

	[Address(RVA = "0x1345970", Offset = "0x1345970", Length = "0x18")]
	[Extension]
	[Token(Token = "0x60003D6")]
	public static MemberTypes MemberType(MemberInfo memberInfo) { }

}

