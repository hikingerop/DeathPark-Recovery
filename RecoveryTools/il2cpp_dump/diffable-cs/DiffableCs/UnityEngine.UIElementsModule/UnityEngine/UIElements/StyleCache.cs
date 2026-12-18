namespace UnityEngine.UIElements;

[Token(Token = "0x20004FF")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal static class StyleCache
{
	[Token(Token = "0x4001063")]
	private static Dictionary<Int64, ComputedStyle> s_ComputedStyleCache; //Field offset: 0x0
	[Token(Token = "0x4001064")]
	private static Dictionary<Int32, StyleVariableContext> s_StyleVariableContextCache; //Field offset: 0x8
	[Token(Token = "0x4001065")]
	private static Dictionary<Int32, ComputedTransitionProperty[]> s_ComputedTransitionsCache; //Field offset: 0x10

	[Address(RVA = "0x1BBF324", Offset = "0x1BBF324", Length = "0x12C")]
	[Token(Token = "0x60023F6")]
	private static StyleCache() { }

	[Address(RVA = "0x1BBF008", Offset = "0x1BBF008", Length = "0xB4")]
	[Token(Token = "0x60023F1")]
	public static void SetValue(long hash, ref ComputedStyle data) { }

	[Address(RVA = "0x1BBF158", Offset = "0x1BBF158", Length = "0x98")]
	[Token(Token = "0x60023F3")]
	public static void SetValue(int hash, StyleVariableContext data) { }

	[Address(RVA = "0x1BBF28C", Offset = "0x1BBF28C", Length = "0x98")]
	[Token(Token = "0x60023F5")]
	public static void SetValue(int hash, ComputedTransitionProperty[] data) { }

	[Address(RVA = "0x1BBEF6C", Offset = "0x1BBEF6C", Length = "0x9C")]
	[Token(Token = "0x60023F0")]
	public static bool TryGetValue(long hash, out ComputedStyle data) { }

	[Address(RVA = "0x1BBF0BC", Offset = "0x1BBF0BC", Length = "0x9C")]
	[Token(Token = "0x60023F2")]
	public static bool TryGetValue(int hash, out StyleVariableContext data) { }

	[Address(RVA = "0x1BBF1F0", Offset = "0x1BBF1F0", Length = "0x9C")]
	[Token(Token = "0x60023F4")]
	public static bool TryGetValue(int hash, out ComputedTransitionProperty[] data) { }

}

