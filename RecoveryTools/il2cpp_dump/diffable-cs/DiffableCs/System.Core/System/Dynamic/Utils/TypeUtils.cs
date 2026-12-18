namespace System.Dynamic.Utils;

[Extension]
[Token(Token = "0x2000282")]
internal static class TypeUtils
{
	[CompilerGenerated]
	[Token(Token = "0x2000283")]
	private sealed class <>c
	{
		[Token(Token = "0x4000489")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1421D5C", Offset = "0x1421D5C", Length = "0x5C")]
		[Token(Token = "0x6000CB0")]
		private static <>c() { }

		[Address(RVA = "0x1421DB8", Offset = "0x1421DB8", Length = "0x8")]
		[Token(Token = "0x6000CB1")]
		public <>c() { }

		[Address(RVA = "0x1421DC0", Offset = "0x1421DC0", Length = "0x24")]
		[Token(Token = "0x6000CB2")]
		internal bool <.cctor>b__44_0(Type i) { }

		[Address(RVA = "0x1421DE4", Offset = "0x1421DE4", Length = "0x24")]
		[Token(Token = "0x6000CB3")]
		internal Type <.cctor>b__44_1(Type i) { }

	}

	[Token(Token = "0x4000488")]
	private static readonly Type[] s_arrayAssignableInterfaces; //Field offset: 0x0

	[Address(RVA = "0x1421B68", Offset = "0x1421B68", Length = "0x1F4")]
	[Token(Token = "0x6000CAF")]
	private static TypeUtils() { }

	[Address(RVA = "0x141C508", Offset = "0x141C508", Length = "0x78")]
	[Token(Token = "0x6000CA8")]
	public static bool AreEquivalent(Type t1, Type t2) { }

	[Address(RVA = "0x141DFA0", Offset = "0x141DFA0", Length = "0xC8")]
	[Token(Token = "0x6000CA9")]
	public static bool AreReferenceAssignable(Type dest, Type src) { }

	[Address(RVA = "0x14211E8", Offset = "0x14211E8", Length = "0x1CC")]
	[Token(Token = "0x6000CA0")]
	private static MethodInfo FindConversionOperator(MethodInfo[] methods, Type typeFrom, Type typeTo) { }

	[Address(RVA = "0x14213B4", Offset = "0x14213B4", Length = "0x454")]
	[Token(Token = "0x6000CA5")]
	public static Type FindGenericType(Type definition, Type type) { }

	[Address(RVA = "0x1421808", Offset = "0x1421808", Length = "0x168")]
	[Token(Token = "0x6000CA6")]
	public static MethodInfo GetBooleanOperator(Type type, string name) { }

	[Address(RVA = "0x1421B10", Offset = "0x1421B10", Length = "0x58")]
	[Extension]
	[Token(Token = "0x6000CAE")]
	public static MethodInfo GetInvokeMethod(Type delegateType) { }

	[Address(RVA = "0x141EE54", Offset = "0x141EE54", Length = "0x90")]
	[Extension]
	[Token(Token = "0x6000C85")]
	public static Type GetNonNullableType(Type type) { }

	[Address(RVA = "0x1421970", Offset = "0x1421970", Length = "0x40")]
	[Extension]
	[Token(Token = "0x6000CA7")]
	public static Type GetNonRefType(Type type) { }

	[Address(RVA = "0x141EFA4", Offset = "0x141EFA4", Length = "0x138")]
	[Extension]
	[Token(Token = "0x6000C86")]
	public static Type GetNullableType(Type type) { }

	[Address(RVA = "0x1420FD0", Offset = "0x1420FD0", Length = "0x218")]
	[Token(Token = "0x6000C9F")]
	public static MethodInfo GetUserDefinedCoercionMethod(Type convertFrom, Type convertToType) { }

	[Address(RVA = "0x142044C", Offset = "0x142044C", Length = "0x1C0")]
	[Token(Token = "0x6000C94")]
	private static bool HasArrayToInterfaceConversion(Type source, Type dest) { }

	[Address(RVA = "0x14209D8", Offset = "0x14209D8", Length = "0x1C4")]
	[Token(Token = "0x6000C9D")]
	public static bool HasBuiltInEqualityOperator(Type left, Type right) { }

	[Address(RVA = "0x141F9F0", Offset = "0x141F9F0", Length = "0x20C")]
	[Extension]
	[Token(Token = "0x6000C91")]
	public static bool HasIdentityPrimitiveOrNullableConversionTo(Type source, Type dest) { }

	[Address(RVA = "0x142060C", Offset = "0x142060C", Length = "0x1C4")]
	[Token(Token = "0x6000C95")]
	private static bool HasInterfaceToArrayConversion(Type source, Type dest) { }

	[Address(RVA = "0x141FCB4", Offset = "0x141FCB4", Length = "0x1C8")]
	[Extension]
	[Token(Token = "0x6000C92")]
	public static bool HasReferenceConversionTo(Type source, Type dest) { }

	[Address(RVA = "0x14208F8", Offset = "0x14208F8", Length = "0xE0")]
	[Token(Token = "0x6000C9C")]
	public static bool HasReferenceEquality(Type left, Type right) { }

	[Address(RVA = "0x141F364", Offset = "0x141F364", Length = "0xBC")]
	[Extension]
	[Token(Token = "0x6000C8C")]
	public static bool IsArithmetic(Type type) { }

	[Address(RVA = "0x141F158", Offset = "0x141F158", Length = "0x94")]
	[Extension]
	[Token(Token = "0x6000C89")]
	public static bool IsBool(Type type) { }

	[Address(RVA = "0x1420820", Offset = "0x1420820", Length = "0x28")]
	[Token(Token = "0x6000C97")]
	private static bool IsContravariant(Type t) { }

	[Address(RVA = "0x141FBFC", Offset = "0x141FBFC", Length = "0xB8")]
	[Extension]
	[Token(Token = "0x6000C9B")]
	public static bool IsConvertible(Type type) { }

	[Address(RVA = "0x14207F8", Offset = "0x14207F8", Length = "0x28")]
	[Token(Token = "0x6000C96")]
	private static bool IsCovariant(Type t) { }

	[Address(RVA = "0x1420874", Offset = "0x1420874", Length = "0x84")]
	[Token(Token = "0x6000C99")]
	private static bool IsDelegate(Type t) { }

	[Address(RVA = "0x1420E18", Offset = "0x1420E18", Length = "0x110")]
	[Token(Token = "0x6000CA3")]
	private static bool IsImplicitBoxingConversion(Type source, Type destination) { }

	[Address(RVA = "0x1420B9C", Offset = "0x1420B9C", Length = "0x10C")]
	[Extension]
	[Token(Token = "0x6000C9E")]
	public static bool IsImplicitlyConvertibleTo(Type source, Type destination) { }

	[Address(RVA = "0x1420F28", Offset = "0x1420F28", Length = "0xA8")]
	[Token(Token = "0x6000CA4")]
	private static bool IsImplicitNullableConversion(Type source, Type destination) { }

	[Address(RVA = "0x1420CA8", Offset = "0x1420CA8", Length = "0x170")]
	[Token(Token = "0x6000CA1")]
	private static bool IsImplicitNumericConversion(Type source, Type destination) { }

	[Address(RVA = "0x14207D0", Offset = "0x14207D0", Length = "0x28")]
	[Token(Token = "0x6000CA2")]
	private static bool IsImplicitReferenceConversion(Type source, Type destination) { }

	[Address(RVA = "0x141F2A8", Offset = "0x141F2A8", Length = "0xBC")]
	[Extension]
	[Token(Token = "0x6000C8B")]
	public static bool IsInteger(Type type) { }

	[Address(RVA = "0x141F4E0", Offset = "0x141F4E0", Length = "0xC0")]
	[Extension]
	[Token(Token = "0x6000C8E")]
	public static bool IsIntegerOrBool(Type type) { }

	[Address(RVA = "0x1420848", Offset = "0x1420848", Length = "0x2C")]
	[Token(Token = "0x6000C98")]
	private static bool IsInvariant(Type t) { }

	[Address(RVA = "0x141FE7C", Offset = "0x141FE7C", Length = "0x2EC")]
	[Token(Token = "0x6000C9A")]
	public static bool IsLegalExplicitVariantDelegateConversion(Type source, Type dest) { }

	[Address(RVA = "0x141F0DC", Offset = "0x141F0DC", Length = "0x7C")]
	[Extension]
	[Token(Token = "0x6000C88")]
	public static bool IsNullableOrReferenceType(Type type) { }

	[Address(RVA = "0x141EEE4", Offset = "0x141EEE4", Length = "0xC0")]
	[Extension]
	[Token(Token = "0x6000C87")]
	public static bool IsNullableType(Type type) { }

	[Address(RVA = "0x141F1EC", Offset = "0x141F1EC", Length = "0xBC")]
	[Extension]
	[Token(Token = "0x6000C8A")]
	public static bool IsNumeric(Type type) { }

	[Address(RVA = "0x141F5A0", Offset = "0x141F5A0", Length = "0x80")]
	[Extension]
	[Token(Token = "0x6000C8F")]
	public static bool IsNumericOrBool(Type type) { }

	[Address(RVA = "0x141E18C", Offset = "0x141E18C", Length = "0x9C")]
	[Token(Token = "0x6000CAA")]
	public static bool IsSameOrSubclass(Type type, Type subType) { }

	[Address(RVA = "0x141F420", Offset = "0x141F420", Length = "0xC0")]
	[Extension]
	[Token(Token = "0x6000C8D")]
	public static bool IsUnsignedInt(Type type) { }

	[Address(RVA = "0x141F620", Offset = "0x141F620", Length = "0x3D0")]
	[Token(Token = "0x6000C90")]
	public static bool IsValidInstanceType(MemberInfo member, Type instanceType) { }

	[Address(RVA = "0x1420168", Offset = "0x1420168", Length = "0x2E4")]
	[Extension]
	[Token(Token = "0x6000C93")]
	private static bool StrictHasReferenceConversionTo(Type source, Type dest, bool skipNonArray) { }

	[Address(RVA = "0x14219B0", Offset = "0x14219B0", Length = "0x6C")]
	[Token(Token = "0x6000CAB")]
	public static void ValidateType(Type type, string paramName) { }

	[Address(RVA = "0x141DEB4", Offset = "0x141DEB4", Length = "0xEC")]
	[Token(Token = "0x6000CAC")]
	public static void ValidateType(Type type, string paramName, bool allowByRef, bool allowPointer) { }

	[Address(RVA = "0x1421A1C", Offset = "0x1421A1C", Length = "0xF4")]
	[Token(Token = "0x6000CAD")]
	public static bool ValidateType(Type type, string paramName, int index) { }

}

