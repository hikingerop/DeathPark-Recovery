namespace UnityEngine.UIElements;

[Extension]
[Token(Token = "0x20004F7")]
internal static class VisualElementUtils
{
	[CompilerGenerated]
	[Token(Token = "0x20004F8")]
	private sealed class <>c
	{
		[Token(Token = "0x4001047")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4001048")]
		public static Predicate<VisualElement> <>9__5_0; //Field offset: 0x8

		[Address(RVA = "0x1BBDB44", Offset = "0x1BBDB44", Length = "0x5C")]
		[Token(Token = "0x60023CF")]
		private static <>c() { }

		[Address(RVA = "0x1BBDBA0", Offset = "0x1BBDBA0", Length = "0x8")]
		[Token(Token = "0x60023D0")]
		public <>c() { }

		[Address(RVA = "0x1BBDBA8", Offset = "0x1BBDBA8", Length = "0x6C")]
		[Token(Token = "0x60023D1")]
		internal bool <AssignInspectorStyleIfNecessary>b__5_0(VisualElement i) { }

	}

	[Token(Token = "0x4001044")]
	private static readonly HashSet<String> s_usedNames; //Field offset: 0x0
	[Token(Token = "0x4001045")]
	private static readonly Type s_FoldoutType; //Field offset: 0x8
	[Token(Token = "0x4001046")]
	private static readonly string s_InspectorElementUssClassName; //Field offset: 0x10

	[Address(RVA = "0x1BBDA58", Offset = "0x1BBDA58", Length = "0xEC")]
	[Token(Token = "0x60023CE")]
	private static VisualElementUtils() { }

	[Address(RVA = "0x1BBD954", Offset = "0x1BBD954", Length = "0x104")]
	[Extension]
	[Token(Token = "0x60023CD")]
	internal static void AssignInspectorStyleIfNecessary(VisualElement element, string classNameToEnable) { }

	[Address(RVA = "0x1BBD870", Offset = "0x1BBD870", Length = "0xE4")]
	[Extension]
	[Token(Token = "0x60023CC")]
	internal static int GetFoldoutDepth(VisualElement element) { }

	[Address(RVA = "0x1BBD75C", Offset = "0x1BBD75C", Length = "0x114")]
	[Token(Token = "0x60023CB")]
	public static string GetUniqueName(string nameBase) { }

}

