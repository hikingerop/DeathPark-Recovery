namespace Newtonsoft.Json.Utilities;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000069")]
internal static class EnumUtils
{
	[CompilerGenerated]
	[Token(Token = "0x200006A")]
	private sealed class <>c
	{
		[Nullable(0)]
		[Token(Token = "0x4000200")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		[Token(Token = "0x4000201")]
		public static Func<EnumMemberAttribute, String> <>9__3_0; //Field offset: 0x8

		[Address(RVA = "0x1340490", Offset = "0x1340490", Length = "0x5C")]
		[Token(Token = "0x60002D8")]
		private static <>c() { }

		[Address(RVA = "0x13404EC", Offset = "0x13404EC", Length = "0x8")]
		[Token(Token = "0x60002D9")]
		public <>c() { }

		[Address(RVA = "0x13404F4", Offset = "0x13404F4", Length = "0x14")]
		[NullableContext(0)]
		[Token(Token = "0x60002DA")]
		internal string <InitializeValuesAndNames>b__3_0(EnumMemberAttribute a) { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 2, 1})]
	[Token(Token = "0x40001FE")]
	private static readonly ThreadSafeStore<StructMultiKey`2<Type, NamingStrategy>, EnumInfo> ValuesAndNamesPerEnum; //Field offset: 0x0
	[Token(Token = "0x40001FF")]
	private static CamelCaseNamingStrategy _camelCaseNamingStrategy; //Field offset: 0x8

	[Address(RVA = "0x1340378", Offset = "0x1340378", Length = "0x110")]
	[Token(Token = "0x60002D7")]
	private static EnumUtils() { }

	[Address(RVA = "0x1340160", Offset = "0x1340160", Length = "0xFC")]
	[Token(Token = "0x60002D6")]
	private static Nullable<Int32> FindIndexByName(String[] enumNames, string value, int valueIndex, int valueSubstringLength, StringComparison comparison) { }

	[Address(RVA = "0x133F844", Offset = "0x133F844", Length = "0xCC")]
	[Token(Token = "0x60002D2")]
	public static EnumInfo GetEnumValuesAndNames(Type enumType) { }

	[Address(RVA = "0x133ED44", Offset = "0x133ED44", Length = "0x4D0")]
	[Token(Token = "0x60002CF")]
	private static EnumInfo InitializeValuesAndNames(StructMultiKey<Type, NamingStrategy> key) { }

	[Address(RVA = "0x133F6A0", Offset = "0x133F6A0", Length = "0x1A4")]
	[Token(Token = "0x60002D1")]
	private static string InternalFlagsFormat(EnumInfo entry, ulong result) { }

	[Address(RVA = "0x134025C", Offset = "0x134025C", Length = "0x11C")]
	[Token(Token = "0x60002D5")]
	private static Nullable<Int32> MatchName(string value, String[] enumNames, String[] resolvedNames, int valueIndex, int valueSubstringLength, StringComparison comparison) { }

	[Address(RVA = "0x133F910", Offset = "0x133F910", Length = "0x850")]
	[Token(Token = "0x60002D4")]
	public static object ParseEnum(Type enumType, NamingStrategy namingStrategy, string value, bool disallowNumber) { }

	[Address(RVA = "0x133F214", Offset = "0x133F214", Length = "0x300")]
	[Token(Token = "0x60002D3")]
	private static ulong ToUInt64(object value) { }

	[Address(RVA = "0x133F514", Offset = "0x133F514", Length = "0x18C")]
	[Token(Token = "0x60002D0")]
	public static bool TryToString(Type enumType, object value, NamingStrategy namingStrategy, out string name) { }

}

