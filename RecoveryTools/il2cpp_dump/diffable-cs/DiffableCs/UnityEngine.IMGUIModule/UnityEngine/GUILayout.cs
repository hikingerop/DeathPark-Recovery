namespace UnityEngine;

[Token(Token = "0x200000F")]
public class GUILayout
{

	[Address(RVA = "0x1A85474", Offset = "0x1A85474", Length = "0x254")]
	[Token(Token = "0x60000D4")]
	public static Vector2 BeginScrollView(Vector2 scrollPosition, bool alwaysShowHorizontal, bool alwaysShowVertical, GUIStyle horizontalScrollbar, GUIStyle verticalScrollbar, GUIStyle background, GUILayoutOption[] options) { }

	[Address(RVA = "0x1A852F8", Offset = "0x1A852F8", Length = "0xA8")]
	[Token(Token = "0x60000D2")]
	public static bool Button(string text, GUILayoutOption[] options) { }

	[Address(RVA = "0x1A853A8", Offset = "0x1A853A8", Length = "0xCC")]
	[Token(Token = "0x60000D3")]
	private static bool DoButton(GUIContent content, GUIStyle style, GUILayoutOption[] options) { }

	[Address(RVA = "0x1A851C0", Offset = "0x1A851C0", Length = "0xCC")]
	[Token(Token = "0x60000D1")]
	private static void DoLabel(GUIContent content, GUIStyle style, GUILayoutOption[] options) { }

	[Address(RVA = "0x1A859EC", Offset = "0x1A859EC", Length = "0x8")]
	[Token(Token = "0x60000D5")]
	public static void EndScrollView() { }

	[Address(RVA = "0x1A859F4", Offset = "0x1A859F4", Length = "0x7C")]
	[Token(Token = "0x60000D6")]
	internal static void EndScrollView(bool handleScrollWheel) { }

	[Address(RVA = "0x1A841EC", Offset = "0x1A841EC", Length = "0x94")]
	[Token(Token = "0x60000D8")]
	public static GUILayoutOption Height(float height) { }

	[Address(RVA = "0x1A85118", Offset = "0x1A85118", Length = "0xA8")]
	[Token(Token = "0x60000D0")]
	public static void Label(string text, GUILayoutOption[] options) { }

	[Address(RVA = "0x1A8415C", Offset = "0x1A8415C", Length = "0x90")]
	[Token(Token = "0x60000D7")]
	public static GUILayoutOption Width(float width) { }

}

