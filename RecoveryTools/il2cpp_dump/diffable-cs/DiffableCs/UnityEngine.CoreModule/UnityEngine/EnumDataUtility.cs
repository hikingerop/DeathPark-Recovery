namespace UnityEngine;

[Token(Token = "0x2000171")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal static class EnumDataUtility
{
	[CompilerGenerated]
	[Token(Token = "0x2000173")]
	private sealed class <>c
	{
		[Token(Token = "0x40005CF")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40005D0")]
		public static Func<FieldInfo, Int32> <>9__2_5; //Field offset: 0x8
		[Token(Token = "0x40005D1")]
		public static Func<FieldInfo, String> <>9__2_1; //Field offset: 0x10
		[Token(Token = "0x40005D2")]
		public static Func<FieldInfo, Enum> <>9__2_2; //Field offset: 0x18
		[Token(Token = "0x40005D3")]
		public static Func<Enum, Int32> <>9__2_3; //Field offset: 0x20
		[Token(Token = "0x40005D4")]
		public static Func<Enum, Int32> <>9__2_4; //Field offset: 0x28

		[Address(RVA = "0x1A31230", Offset = "0x1A31230", Length = "0x5C")]
		[Token(Token = "0x6000A26")]
		private static <>c() { }

		[Address(RVA = "0x1A3128C", Offset = "0x1A3128C", Length = "0x8")]
		[Token(Token = "0x6000A27")]
		public <>c() { }

		[Address(RVA = "0x1A312B8", Offset = "0x1A312B8", Length = "0x54")]
		[Token(Token = "0x6000A29")]
		internal string <GetCachedEnumData>b__2_1(FieldInfo f) { }

		[Address(RVA = "0x1A3130C", Offset = "0x1A3130C", Length = "0x68")]
		[Token(Token = "0x6000A2A")]
		internal Enum <GetCachedEnumData>b__2_2(FieldInfo f) { }

		[Address(RVA = "0x1A31374", Offset = "0x1A31374", Length = "0x5C")]
		[Token(Token = "0x6000A2B")]
		internal int <GetCachedEnumData>b__2_3(Enum v) { }

		[Address(RVA = "0x1A313D0", Offset = "0x1A313D0", Length = "0x5C")]
		[Token(Token = "0x6000A2C")]
		internal int <GetCachedEnumData>b__2_4(Enum v) { }

		[Address(RVA = "0x1A31294", Offset = "0x1A31294", Length = "0x24")]
		[Token(Token = "0x6000A28")]
		internal int <GetCachedEnumData>b__2_5(FieldInfo f) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000174")]
	private sealed class <>c__DisplayClass2_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40005D5")]
		public Func<String, String> nicifyName; //Field offset: 0x10

		[Address(RVA = "0x1A3088C", Offset = "0x1A3088C", Length = "0x8")]
		[Token(Token = "0x6000A2D")]
		public <>c__DisplayClass2_0() { }

		[Address(RVA = "0x1A3142C", Offset = "0x1A3142C", Length = "0x68")]
		[Token(Token = "0x6000A2E")]
		internal string <GetCachedEnumData>b__0(FieldInfo f) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000175")]
	private struct <>c__DisplayClass8_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005D6")]
		public Func<String, String> nicifyName; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40005D7")]
		public FieldInfo field; //Field offset: 0x8

	}

	[Token(Token = "0x2000172")]
	internal enum CachedType
	{
		ExcludeObsolete = 0,
		IncludeObsoleteExceptErrors = 1,
		IncludeAllObsolete = 2,
	}

	[Token(Token = "0x40005CA")]
	private static readonly Dictionary<ValueTuple`2<CachedType, Type>, EnumData> s_EnumData; //Field offset: 0x0

	[Address(RVA = "0x1A311A4", Offset = "0x1A311A4", Length = "0x8C")]
	[Token(Token = "0x6000A24")]
	private static EnumDataUtility() { }

	[Address(RVA = "0x1A3113C", Offset = "0x1A3113C", Length = "0x68")]
	[CompilerGenerated]
	[Token(Token = "0x6000A25")]
	internal static string <EnumNameFromEnumField>g__NicifyName|8_0(ref <>c__DisplayClass8_0 unnamed_param_0) { }

	[Address(RVA = "0x1A30894", Offset = "0x1A30894", Length = "0x11C")]
	[Token(Token = "0x6000A21")]
	private static bool CheckObsoleteAddition(FieldInfo field, CachedType cachedType) { }

	[Address(RVA = "0x1A30F58", Offset = "0x1A30F58", Length = "0x1E4")]
	[Token(Token = "0x6000A23")]
	private static string EnumNameFromEnumField(FieldInfo field, Func<String, String> nicifyName) { }

	[Address(RVA = "0x1A30E38", Offset = "0x1A30E38", Length = "0x120")]
	[Token(Token = "0x6000A22")]
	private static string EnumTooltipFromEnumField(FieldInfo field) { }

	[Address(RVA = "0x1A2FACC", Offset = "0x1A2FACC", Length = "0xDC0")]
	[Token(Token = "0x6000A1F")]
	public static EnumData GetCachedEnumData(Type enumType, CachedType cachedType = 1, Func<String, String> nicifyName = null) { }

	[Address(RVA = "0x1A309B0", Offset = "0x1A309B0", Length = "0x488")]
	[Token(Token = "0x6000A20")]
	public static void HandleInspectorOrderAttribute(Type enumType, ref EnumData enumData) { }

}

