namespace UnityEngine;

[NativeHeader("Modules/IMGUI/GUILayoutUtility.bindings.h")]
[Token(Token = "0x2000012")]
public class GUILayoutUtility
{
	[DebuggerDisplay("id={id}, groups={layoutGroups.Count}")]
	[Token(Token = "0x2000013")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	public sealed class LayoutCache
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000075")]
		private int <id>k__BackingField; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000076")]
		public GUILayoutGroup topLevel; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000077")]
		internal GenericStack layoutGroups; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000078")]
		internal GUILayoutGroup windows; //Field offset: 0x28

		[Token(Token = "0x17000036")]
		private int id
		{
			[Address(RVA = "0x1A873F4", Offset = "0x1A873F4", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x60000F1")]
			private set { } //Length: 8
		}

		[Address(RVA = "0x1A8603C", Offset = "0x1A8603C", Length = "0xD4")]
		[Token(Token = "0x60000F2")]
		public LayoutCache(int instanceID = -1) { }

		[Address(RVA = "0x1A873FC", Offset = "0x1A873FC", Length = "0x2C0")]
		[Token(Token = "0x60000F3")]
		public void ResetCursor() { }

		[Address(RVA = "0x1A873F4", Offset = "0x1A873F4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000F1")]
		private void set_id(int value) { }

	}

	[Token(Token = "0x4000070")]
	private static readonly Dictionary<Int32, LayoutCache> s_StoredLayouts; //Field offset: 0x0
	[Token(Token = "0x4000071")]
	private static readonly Dictionary<Int32, LayoutCache> s_StoredWindows; //Field offset: 0x8
	[Token(Token = "0x4000072")]
	internal static LayoutCache current; //Field offset: 0x10
	[Token(Token = "0x4000073")]
	internal static readonly Rect kDummyRect; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000074")]
	private static int <unbalancedgroupscount>k__BackingField; //Field offset: 0x28

	[Token(Token = "0x17000035")]
	internal static int unbalancedgroupscount
	{
		[Address(RVA = "0x1A85EC8", Offset = "0x1A85EC8", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x60000DC")]
		internal get { } //Length: 88
		[Address(RVA = "0x1A85F20", Offset = "0x1A85F20", Length = "0x5C")]
		[CompilerGenerated]
		[Token(Token = "0x60000DD")]
		internal set { } //Length: 92
	}

	[Address(RVA = "0x1A87308", Offset = "0x1A87308", Length = "0xEC")]
	[Token(Token = "0x60000EE")]
	private static GUILayoutUtility() { }

	[Address(RVA = "0x1A861F0", Offset = "0x1A861F0", Length = "0x1B4")]
	[Token(Token = "0x60000E1")]
	internal static void Begin(int instanceID) { }

	[Address(RVA = "0x1A863A4", Offset = "0x1A863A4", Length = "0x138")]
	[Token(Token = "0x60000E2")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void BeginContainer(LayoutCache cache) { }

	[Address(RVA = "0x1A856C8", Offset = "0x1A856C8", Length = "0x324")]
	[Token(Token = "0x60000EA")]
	internal static GUILayoutGroup BeginLayoutGroup(GUIStyle style, GUILayoutOption[] options, Type layoutType) { }

	[Address(RVA = "0x1A84280", Offset = "0x1A84280", Length = "0x260")]
	[Token(Token = "0x60000E3")]
	internal static void BeginWindow(int windowID, GUIStyle style, GUILayoutOption[] options) { }

	[Address(RVA = "0x1A86C4C", Offset = "0x1A86C4C", Length = "0x138")]
	[Token(Token = "0x60000E9")]
	private static GUILayoutGroup CreateGUILayoutGroupInstanceOfType(Type LayoutType) { }

	[Address(RVA = "0x1A86E54", Offset = "0x1A86E54", Length = "0x360")]
	[Token(Token = "0x60000ED")]
	private static Rect DoGetRect(GUIContent content, GUIStyle style, GUILayoutOption[] options) { }

	[Address(RVA = "0x1A85A70", Offset = "0x1A85A70", Length = "0x284")]
	[Token(Token = "0x60000EB")]
	internal static void EndLayoutGroup() { }

	[Address(RVA = "0x1A85EC8", Offset = "0x1A85EC8", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x60000DC")]
	internal static int get_unbalancedgroupscount() { }

	[Address(RVA = "0x1A85F7C", Offset = "0x1A85F7C", Length = "0xC0")]
	[Token(Token = "0x60000DE")]
	internal static LayoutCache GetLayoutCache(int instanceID, bool isWindow) { }

	[Address(RVA = "0x1A8528C", Offset = "0x1A8528C", Length = "0x6C")]
	[Token(Token = "0x60000EC")]
	public static Rect GetRect(GUIContent content, GUIStyle style, GUILayoutOption[] options) { }

	[Address(RVA = "0x1A85D24", Offset = "0x1A85D24", Length = "0x90")]
	[Token(Token = "0x60000DA")]
	private static Rect Internal_GetWindowRect(int windowID) { }

	[Address(RVA = "0x1A85DB4", Offset = "0x1A85DB4", Length = "0x44")]
	[Token(Token = "0x60000EF")]
	private static void Internal_GetWindowRect_Injected(int windowID, out Rect ret) { }

	[Address(RVA = "0x1A85DF8", Offset = "0x1A85DF8", Length = "0x8C")]
	[Token(Token = "0x60000DB")]
	private static void Internal_MoveWindow(int windowID, Rect r) { }

	[Address(RVA = "0x1A85E84", Offset = "0x1A85E84", Length = "0x44")]
	[Token(Token = "0x60000F0")]
	private static void Internal_MoveWindow_Injected(int windowID, in Rect r) { }

	[Address(RVA = "0x1A844E0", Offset = "0x1A844E0", Length = "0x238")]
	[Token(Token = "0x60000E4")]
	internal static void Layout() { }

	[Address(RVA = "0x1A86514", Offset = "0x1A86514", Length = "0x228")]
	[Token(Token = "0x60000E7")]
	internal static void LayoutFreeGroup(GUILayoutGroup toplevel) { }

	[Address(RVA = "0x1A86AC4", Offset = "0x1A86AC4", Length = "0x188")]
	[Token(Token = "0x60000E6")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void LayoutFromContainer(float w, float h) { }

	[Address(RVA = "0x1A868B4", Offset = "0x1A868B4", Length = "0x210")]
	[Token(Token = "0x60000E5")]
	internal static void LayoutFromEditorWindow() { }

	[Address(RVA = "0x1A8673C", Offset = "0x1A8673C", Length = "0x178")]
	[Token(Token = "0x60000E8")]
	private static void LayoutSingleGroup(GUILayoutGroup i) { }

	[Address(RVA = "0x1A86110", Offset = "0x1A86110", Length = "0xE0")]
	[Token(Token = "0x60000E0")]
	internal static void RemoveSelectedIdList(int instanceID, bool isWindow) { }

	[Address(RVA = "0x1A84024", Offset = "0x1A84024", Length = "0x138")]
	[Token(Token = "0x60000DF")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static LayoutCache SelectIDList(int instanceID, bool isWindow) { }

	[Address(RVA = "0x1A85F20", Offset = "0x1A85F20", Length = "0x5C")]
	[CompilerGenerated]
	[Token(Token = "0x60000DD")]
	internal static void set_unbalancedgroupscount(int value) { }

}

