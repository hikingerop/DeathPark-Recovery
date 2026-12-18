namespace UnityEngine.UIElements;

[Extension]
[Token(Token = "0x2000264")]
internal static class GroupBoxUtility
{
	[Token(Token = "0x4000977")]
	private static Dictionary<IGroupBox, IGroupManager> s_GroupManagers; //Field offset: 0x0
	[Token(Token = "0x4000978")]
	private static Dictionary<IGroupBoxOption, IGroupManager> s_GroupOptionManagerCache; //Field offset: 0x8
	[Token(Token = "0x4000979")]
	private static readonly Type k_GenericGroupBoxType; //Field offset: 0x10

	[Address(RVA = "0x1C9DE00", Offset = "0x1C9DE00", Length = "0x124")]
	[Token(Token = "0x60010E1")]
	private static GroupBoxUtility() { }

	[Address(RVA = "0x1C9D640", Offset = "0x1C9D640", Length = "0x45C")]
	[Token(Token = "0x60010DE")]
	private static IGroupManager FindOrCreateGroupManager(IGroupBox groupBox) { }

	[Address(RVA = "0x1C9DBC8", Offset = "0x1C9DBC8", Length = "0xB4")]
	[Token(Token = "0x60010DF")]
	private static void OnGroupBoxDetachedFromPanel(DetachFromPanelEvent evt) { }

	[Address(RVA = "0xF27358", Offset = "0xF27358", Length = "0x150")]
	[Extension]
	[Token(Token = "0x60010DD")]
	public static void OnOptionSelected(T selectedOption) { }

	[Address(RVA = "0x1C9DC7C", Offset = "0x1C9DC7C", Length = "0xD4")]
	[Token(Token = "0x60010E0")]
	private static void OnPanelDestroyed(BaseVisualElementPanel panel) { }

	[Address(RVA = "0xF274A8", Offset = "0xF274A8", Length = "0x190")]
	[Extension]
	[Token(Token = "0x60010DB")]
	public static void RegisterGroupBoxOption(T option) { }

	[Address(RVA = "0xF27638", Offset = "0xF27638", Length = "0x180")]
	[Extension]
	[Token(Token = "0x60010DC")]
	public static void UnregisterGroupBoxOption(T option) { }

}

