namespace Newtonsoft.Json.Utilities;

[Extension]
[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000063")]
internal static class DynamicUtils
{
	[Nullable(0)]
	[Token(Token = "0x2000064")]
	public static class BinderWrapper
	{
		[Nullable(2)]
		[Token(Token = "0x40001F2")]
		private static object _getCSharpArgumentInfoArray; //Field offset: 0x0
		[Nullable(2)]
		[Token(Token = "0x40001F3")]
		private static object _setCSharpArgumentInfoArray; //Field offset: 0x8
		[Nullable(2)]
		[Token(Token = "0x40001F4")]
		private static MethodCall<Object, Object> _getMemberCall; //Field offset: 0x10
		[Nullable(2)]
		[Token(Token = "0x40001F5")]
		private static MethodCall<Object, Object> _setMemberCall; //Field offset: 0x18
		[Token(Token = "0x40001F6")]
		private static bool _init; //Field offset: 0x20

		[Address(RVA = "0x133E038", Offset = "0x133E038", Length = "0x4AC")]
		[Token(Token = "0x60002C4")]
		private static void CreateMemberCalls() { }

		[Address(RVA = "0x133DD9C", Offset = "0x133DD9C", Length = "0x29C")]
		[Token(Token = "0x60002C3")]
		private static object CreateSharpArgumentInfoArray(Int32[] values) { }

		[Address(RVA = "0x133E4E4", Offset = "0x133E4E4", Length = "0x1D8")]
		[Token(Token = "0x60002C5")]
		public static CallSiteBinder GetMember(string name, Type context) { }

		[Address(RVA = "0x133DBD4", Offset = "0x133DBD4", Length = "0x1C8")]
		[Token(Token = "0x60002C2")]
		private static void Init() { }

		[Address(RVA = "0x133E6BC", Offset = "0x133E6BC", Length = "0x1D8")]
		[Token(Token = "0x60002C6")]
		public static CallSiteBinder SetMember(string name, Type context) { }

	}


	[Address(RVA = "0x133DAEC", Offset = "0x133DAEC", Length = "0xE8")]
	[Extension]
	[Token(Token = "0x60002C1")]
	public static IEnumerable<String> GetDynamicMemberNames(IDynamicMetaObjectProvider dynamicProvider) { }

}

