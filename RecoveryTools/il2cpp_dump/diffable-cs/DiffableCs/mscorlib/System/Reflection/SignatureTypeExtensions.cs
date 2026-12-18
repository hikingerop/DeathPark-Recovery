namespace System.Reflection;

[Extension]
[Token(Token = "0x20004D2")]
internal static class SignatureTypeExtensions
{

	[Address(RVA = "0x11E8F78", Offset = "0x11E8F78", Length = "0x3A4")]
	[Extension]
	[Token(Token = "0x6002299")]
	internal static bool MatchesExactly(SignatureType pattern, Type actual) { }

	[Address(RVA = "0x11E8EBC", Offset = "0x11E8EBC", Length = "0xBC")]
	[Extension]
	[Token(Token = "0x6002298")]
	public static bool MatchesParameterTypeExactly(Type pattern, ParameterInfo parameter) { }

	[Address(RVA = "0x11E970C", Offset = "0x11E970C", Length = "0x9C")]
	[Extension]
	[Token(Token = "0x600229C")]
	private static Type TryMakeArrayType(Type type) { }

	[Address(RVA = "0x11E97A8", Offset = "0x11E97A8", Length = "0x9C")]
	[Extension]
	[Token(Token = "0x600229D")]
	private static Type TryMakeArrayType(Type type, int rank) { }

	[Address(RVA = "0x11E9844", Offset = "0x11E9844", Length = "0x9C")]
	[Extension]
	[Token(Token = "0x600229E")]
	private static Type TryMakeByRefType(Type type) { }

	[Address(RVA = "0x11E997C", Offset = "0x11E997C", Length = "0x9C")]
	[Extension]
	[Token(Token = "0x60022A0")]
	private static Type TryMakeGenericType(Type type, Type[] instantiation) { }

	[Address(RVA = "0x11E98E0", Offset = "0x11E98E0", Length = "0x9C")]
	[Extension]
	[Token(Token = "0x600229F")]
	private static Type TryMakePointerType(Type type) { }

	[Address(RVA = "0x11E9354", Offset = "0x11E9354", Length = "0x3B8")]
	[Extension]
	[Token(Token = "0x600229B")]
	private static Type TryResolve(SignatureType signatureType, Type[] genericMethodParameters) { }

	[Address(RVA = "0x11E931C", Offset = "0x11E931C", Length = "0x38")]
	[Extension]
	[Token(Token = "0x600229A")]
	internal static Type TryResolveAgainstGenericMethod(SignatureType signatureType, MethodInfo genericMethod) { }

}

