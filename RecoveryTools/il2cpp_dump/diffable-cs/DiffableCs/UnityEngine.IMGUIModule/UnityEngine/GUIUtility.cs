namespace UnityEngine;

[NativeHeader("Runtime/Utilities/CopyPaste.h")]
[NativeHeader("Runtime/Camera/RenderLayers/GUITexture.h")]
[NativeHeader("Runtime/Input/InputManager.h")]
[NativeHeader("Modules/IMGUI/GUIUtility.h")]
[NativeHeader("Modules/IMGUI/GUIManager.h")]
[NativeHeader("Runtime/Input/InputBindings.h")]
[Token(Token = "0x200001F")]
public class GUIUtility
{
	[Token(Token = "0x40000B9")]
	internal static int s_ControlCount; //Field offset: 0x0
	[Token(Token = "0x40000BA")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static int s_SkinMode; //Field offset: 0x4
	[Token(Token = "0x40000BB")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static int s_OriginalID; //Field offset: 0x8
	[Token(Token = "0x40000BC")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static Action takeCapture; //Field offset: 0x10
	[Token(Token = "0x40000BD")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static Action releaseCapture; //Field offset: 0x18
	[Token(Token = "0x40000BE")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static Func<Int32, IntPtr, Boolean> processEvent; //Field offset: 0x20
	[Token(Token = "0x40000BF")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static Action cleanupRoots; //Field offset: 0x28
	[Token(Token = "0x40000C0")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static Func<Exception, Boolean> endContainerGUIFromException; //Field offset: 0x30
	[Token(Token = "0x40000C1")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static Action guiChanged; //Field offset: 0x38
	[Token(Token = "0x40000C2")]
	internal static Action<EventType, KeyCode, EventModifiers> beforeEventProcessed; //Field offset: 0x40
	[Token(Token = "0x40000C3")]
	private static Event m_Event; //Field offset: 0x48
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x40000C4")]
	private static bool <guiIsExiting>k__BackingField; //Field offset: 0x50
	[Token(Token = "0x40000C5")]
	internal static Func<Boolean> s_HasCurrentWindowKeyFocusFunc; //Field offset: 0x58

	[StaticAccessor("InputBindings", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x1700006E")]
	internal static Vector2 compositionCursorPos
	{
		[Address(RVA = "0x1A8C21C", Offset = "0x1A8C21C", Length = "0x78")]
		[Token(Token = "0x60001AB")]
		internal set { } //Length: 120
	}

	[StaticAccessor("InputBindings", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x1700006C")]
	internal static string compositionString
	{
		[Address(RVA = "0x1A8C0A8", Offset = "0x1A8C0A8", Length = "0xFC")]
		[Token(Token = "0x60001A9")]
		internal get { } //Length: 252
	}

	[NativeProperty("GetGUIState().m_OnGUIDepth", True, TargetType::Field (1))]
	[Token(Token = "0x17000069")]
	internal static int guiDepth
	{
		[Address(RVA = "0x1A8B860", Offset = "0x1A8B860", Length = "0x28")]
		[Token(Token = "0x600019A")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
		internal get { } //Length: 40
	}

	[Token(Token = "0x1700006F")]
	internal static bool guiIsExiting
	{
		[Address(RVA = "0x1A8C470", Offset = "0x1A8C470", Length = "0x60")]
		[CompilerGenerated]
		[Token(Token = "0x60001B5")]
		internal set { } //Length: 96
	}

	[Token(Token = "0x17000070")]
	public static int hotControl
	{
		[Address(RVA = "0x1A80C90", Offset = "0x1A80C90", Length = "0x68")]
		[Token(Token = "0x60001B6")]
		 get { } //Length: 104
		[Address(RVA = "0x1A80C1C", Offset = "0x1A80C1C", Length = "0x74")]
		[Token(Token = "0x60001B7")]
		 set { } //Length: 116
	}

	[StaticAccessor("InputBindings", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x1700006D")]
	internal static IMECompositionMode imeCompositionMode
	{
		[Address(RVA = "0x1A8C1E0", Offset = "0x1A8C1E0", Length = "0x3C")]
		[Token(Token = "0x60001AA")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
		internal set { } //Length: 60
	}

	[Token(Token = "0x17000071")]
	public static int keyboardControl
	{
		[Address(RVA = "0x1A8113C", Offset = "0x1A8113C", Length = "0x68")]
		[Token(Token = "0x60001BA")]
		 get { } //Length: 104
		[Address(RVA = "0x1A8C5B8", Offset = "0x1A8C5B8", Length = "0x74")]
		[Token(Token = "0x60001BB")]
		 set { } //Length: 116
	}

	[NativeProperty("GetGUIState().m_PixelsPerPoint", True, TargetType::Field (1))]
	[Token(Token = "0x17000068")]
	internal static float pixelsPerPoint
	{
		[Address(RVA = "0x1A864EC", Offset = "0x1A864EC", Length = "0x28")]
		[Token(Token = "0x6000198")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
		internal get { } //Length: 40
		[Address(RVA = "0x1A8B828", Offset = "0x1A8B828", Length = "0x38")]
		[Token(Token = "0x6000199")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
		internal set { } //Length: 56
	}

	[Token(Token = "0x1700006B")]
	public static string systemCopyBuffer
	{
		[Address(RVA = "0x1A8B888", Offset = "0x1A8B888", Length = "0xFC")]
		[FreeFunction("GetCopyBuffer")]
		[Token(Token = "0x600019C")]
		 get { } //Length: 252
		[Address(RVA = "0x1A8B9C0", Offset = "0x1A8B9C0", Length = "0x18C")]
		[FreeFunction("SetCopyBuffer")]
		[Token(Token = "0x600019D")]
		 set { } //Length: 396
	}

	[StaticAccessor("GetInputManager()", StaticAccessorType::Dot (0))]
	[Token(Token = "0x1700006A")]
	internal static bool textFieldInput
	{
		[Address(RVA = "0x1A7DAFC", Offset = "0x1A7DAFC", Length = "0x28")]
		[Token(Token = "0x600019B")]
		internal get { } //Length: 40
	}

	[Address(RVA = "0x1A8D1F4", Offset = "0x1A8D1F4", Length = "0x78")]
	[Token(Token = "0x60001CF")]
	private static GUIUtility() { }

	[Address(RVA = "0x1A8D070", Offset = "0x1A8D070", Length = "0x8C")]
	[Token(Token = "0x60001CB")]
	public static Rect AlignRectToDevice(Rect rect) { }

	[Address(RVA = "0x1A8BFA0", Offset = "0x1A8BFA0", Length = "0xAC")]
	[Token(Token = "0x60001A8")]
	public static Rect AlignRectToDevice(Rect rect, out int widthInPixels, out int heightInPixels) { }

	[Address(RVA = "0x1A8C04C", Offset = "0x1A8C04C", Length = "0x5C")]
	[Token(Token = "0x60001D6")]
	private static void AlignRectToDevice_Injected(in Rect rect, out int widthInPixels, out int heightInPixels, out Rect ret) { }

	[Address(RVA = "0x1A8BD54", Offset = "0x1A8BD54", Length = "0x7C")]
	[Token(Token = "0x60001A1")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void BeginContainer(ObjectGUIState objectGUIState) { }

	[Address(RVA = "0x1A8BDD0", Offset = "0x1A8BDD0", Length = "0x3C")]
	[Token(Token = "0x60001D4")]
	private static void BeginContainer_Injected(IntPtr objectGUIState) { }

	[Address(RVA = "0x1A8BC78", Offset = "0x1A8BC78", Length = "0xA0")]
	[Token(Token = "0x60001A0")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void BeginContainerFromOwner(ScriptableObject owner) { }

	[Address(RVA = "0x1A8BD18", Offset = "0x1A8BD18", Length = "0x3C")]
	[Token(Token = "0x60001D3")]
	private static void BeginContainerFromOwner_Injected(IntPtr owner) { }

	[Address(RVA = "0x1A8C9BC", Offset = "0x1A8C9BC", Length = "0xAC")]
	[RequiredByNativeCode]
	[Token(Token = "0x60001C1")]
	internal static void BeginGUI(int skinMode, int instanceID, int useGUILayout) { }

	[Address(RVA = "0x1A8BE34", Offset = "0x1A8BE34", Length = "0x7C")]
	[Token(Token = "0x60001A3")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static int CheckForTabEvent(Event evt) { }

	[Address(RVA = "0x1A8BEB0", Offset = "0x1A8BEB0", Length = "0x3C")]
	[Token(Token = "0x60001D5")]
	private static int CheckForTabEvent_Injected(IntPtr evt) { }

	[Address(RVA = "0x1A7EA30", Offset = "0x1A7EA30", Length = "0xBC")]
	[Token(Token = "0x60001C9")]
	internal static void CheckOnGUI() { }

	[Address(RVA = "0x1A8CB94", Offset = "0x1A8CB94", Length = "0x58")]
	[RequiredByNativeCode]
	[Token(Token = "0x60001C2")]
	internal static void DestroyGUI(int instanceID) { }

	[Address(RVA = "0x1A8C934", Offset = "0x1A8C934", Length = "0x88")]
	[Token(Token = "0x60001C0")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void EndContainer() { }

	[Address(RVA = "0x1A8CE88", Offset = "0x1A8CE88", Length = "0xB4")]
	[RequiredByNativeCode]
	[Token(Token = "0x60001C5")]
	internal static bool EndContainerGUIFromException(Exception exception) { }

	[Address(RVA = "0x1A8CBEC", Offset = "0x1A8CBEC", Length = "0x1D4")]
	[RequiredByNativeCode]
	[Token(Token = "0x60001C3")]
	internal static void EndGUI(int layoutType) { }

	[Address(RVA = "0x1A8CDC0", Offset = "0x1A8CDC0", Length = "0x74")]
	[RequiredByNativeCode]
	[Token(Token = "0x60001C4")]
	internal static bool EndGUIFromException(Exception exception) { }

	[Address(RVA = "0x1A8C62C", Offset = "0x1A8C62C", Length = "0x34")]
	[Token(Token = "0x60001BD")]
	public static void ExitGUI() { }

	[Address(RVA = "0x1A8C0A8", Offset = "0x1A8C0A8", Length = "0xFC")]
	[Token(Token = "0x60001A9")]
	internal static string get_compositionString() { }

	[Address(RVA = "0x1A8C1A4", Offset = "0x1A8C1A4", Length = "0x3C")]
	[Token(Token = "0x60001D7")]
	private static void get_compositionString_Injected(out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x1A8B860", Offset = "0x1A8B860", Length = "0x28")]
	[Token(Token = "0x600019A")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static int get_guiDepth() { }

	[Address(RVA = "0x1A80C90", Offset = "0x1A80C90", Length = "0x68")]
	[Token(Token = "0x60001B6")]
	public static int get_hotControl() { }

	[Address(RVA = "0x1A8113C", Offset = "0x1A8113C", Length = "0x68")]
	[Token(Token = "0x60001BA")]
	public static int get_keyboardControl() { }

	[Address(RVA = "0x1A864EC", Offset = "0x1A864EC", Length = "0x28")]
	[Token(Token = "0x6000198")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static float get_pixelsPerPoint() { }

	[Address(RVA = "0x1A8B888", Offset = "0x1A8B888", Length = "0xFC")]
	[FreeFunction("GetCopyBuffer")]
	[Token(Token = "0x600019C")]
	public static string get_systemCopyBuffer() { }

	[Address(RVA = "0x1A8B984", Offset = "0x1A8B984", Length = "0x3C")]
	[Token(Token = "0x60001D0")]
	private static void get_systemCopyBuffer_Injected(out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x1A7DAFC", Offset = "0x1A7DAFC", Length = "0x28")]
	[Token(Token = "0x600019B")]
	internal static bool get_textFieldInput() { }

	[Address(RVA = "0x1A803C4", Offset = "0x1A803C4", Length = "0x9C")]
	[Token(Token = "0x60001B3")]
	public static int GetControlID(int hint, FocusType focus) { }

	[Address(RVA = "0x1A80614", Offset = "0x1A80614", Length = "0xA8")]
	[Token(Token = "0x600019F")]
	public static int GetControlID(int hint, FocusType focusType, Rect rect) { }

	[Address(RVA = "0x1A7EC34", Offset = "0x1A7EC34", Length = "0xA8")]
	[Token(Token = "0x60001BE")]
	internal static GUISkin GetDefaultSkin() { }

	[Address(RVA = "0x1A82E0C", Offset = "0x1A82E0C", Length = "0x64")]
	[Token(Token = "0x60001B4")]
	public static object GetStateObject(Type t, int controlID) { }

	[Address(RVA = "0x1A8BF3C", Offset = "0x1A8BF3C", Length = "0x28")]
	[Token(Token = "0x60001A6")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static bool HasFocusableControls() { }

	[Address(RVA = "0x1A8AB98", Offset = "0x1A8AB98", Length = "0xD4")]
	[Token(Token = "0x60001BC")]
	internal static bool HasKeyFocus(int controlID) { }

	[Address(RVA = "0x1A8D140", Offset = "0x1A8D140", Length = "0xB4")]
	[Token(Token = "0x60001CD")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static bool HitTest(Rect rect, Vector2 point, bool isDirectManipulationDevice) { }

	[Address(RVA = "0x1A81088", Offset = "0x1A81088", Length = "0xB4")]
	[Token(Token = "0x60001CE")]
	internal static bool HitTest(Rect rect, Event evt) { }

	[Address(RVA = "0x1A8D0FC", Offset = "0x1A8D0FC", Length = "0x44")]
	[Token(Token = "0x60001CC")]
	internal static bool HitTest(Rect rect, Vector2 point, int offset) { }

	[Address(RVA = "0x1A8BE0C", Offset = "0x1A8BE0C", Length = "0x28")]
	[NativeMethod("EndContainer")]
	[Token(Token = "0x60001A2")]
	internal static void Internal_EndContainer() { }

	[Address(RVA = "0x1A8C3D4", Offset = "0x1A8C3D4", Length = "0x28")]
	[Token(Token = "0x60001B1")]
	private static void Internal_ExitGUI() { }

	[Address(RVA = "0x1A8BB88", Offset = "0x1A8BB88", Length = "0x9C")]
	[FreeFunction("GetGUIState().GetControlID")]
	[Token(Token = "0x600019E")]
	private static int Internal_GetControlID(int hint, FocusType focusType, Rect rect) { }

	[Address(RVA = "0x1A8BC24", Offset = "0x1A8BC24", Length = "0x54")]
	[Token(Token = "0x60001D2")]
	private static int Internal_GetControlID_Injected(int hint, FocusType focusType, in Rect rect) { }

	[Address(RVA = "0x1A8C398", Offset = "0x1A8C398", Length = "0x3C")]
	[Token(Token = "0x60001B0")]
	private static object Internal_GetDefaultSkin(int skinMode) { }

	[Address(RVA = "0x1A8C2D0", Offset = "0x1A8C2D0", Length = "0x28")]
	[Token(Token = "0x60001AC")]
	private static int Internal_GetHotControl() { }

	[Address(RVA = "0x1A8C2F8", Offset = "0x1A8C2F8", Length = "0x28")]
	[Token(Token = "0x60001AD")]
	private static int Internal_GetKeyboardControl() { }

	[Address(RVA = "0x1A8C320", Offset = "0x1A8C320", Length = "0x3C")]
	[Token(Token = "0x60001AE")]
	private static void Internal_SetHotControl(int value) { }

	[Address(RVA = "0x1A8C35C", Offset = "0x1A8C35C", Length = "0x3C")]
	[Token(Token = "0x60001AF")]
	private static void Internal_SetKeyboardControl(int value) { }

	[Address(RVA = "0x1A8CF3C", Offset = "0x1A8CF3C", Length = "0x84")]
	[Token(Token = "0x60001C7")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static bool IsExitGUIException(Exception exception) { }

	[Address(RVA = "0x1A8C3FC", Offset = "0x1A8C3FC", Length = "0x74")]
	[RequiredByNativeCode]
	[Token(Token = "0x60001B2")]
	private static void MarkGUIChanged() { }

	[Address(RVA = "0x1A8BF64", Offset = "0x1A8BF64", Length = "0x3C")]
	[Token(Token = "0x60001A7")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static bool OwnsId(int id) { }

	[Address(RVA = "0x1A8C720", Offset = "0x1A8C720", Length = "0x214")]
	[RequiredByNativeCode]
	[Token(Token = "0x60001BF")]
	internal static void ProcessEvent(int instanceID, IntPtr nativeEventPtr, out bool result) { }

	[Address(RVA = "0x1A8C544", Offset = "0x1A8C544", Length = "0x74")]
	[RequiredByNativeCode]
	[Token(Token = "0x60001B9")]
	internal static void RemoveCapture() { }

	[Address(RVA = "0x1A8CA68", Offset = "0x1A8CA68", Length = "0x12C")]
	[Token(Token = "0x60001C6")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void ResetGlobalState() { }

	[Address(RVA = "0x1A8CFC0", Offset = "0x1A8CFC0", Length = "0xB0")]
	[Token(Token = "0x60001CA")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static float RoundToPixelGrid(float v) { }

	[Address(RVA = "0x1A8C21C", Offset = "0x1A8C21C", Length = "0x78")]
	[Token(Token = "0x60001AB")]
	internal static void set_compositionCursorPos(Vector2 value) { }

	[Address(RVA = "0x1A8C294", Offset = "0x1A8C294", Length = "0x3C")]
	[Token(Token = "0x60001D8")]
	private static void set_compositionCursorPos_Injected(in Vector2 value) { }

	[Address(RVA = "0x1A8C470", Offset = "0x1A8C470", Length = "0x60")]
	[CompilerGenerated]
	[Token(Token = "0x60001B5")]
	internal static void set_guiIsExiting(bool value) { }

	[Address(RVA = "0x1A80C1C", Offset = "0x1A80C1C", Length = "0x74")]
	[Token(Token = "0x60001B7")]
	public static void set_hotControl(int value) { }

	[Address(RVA = "0x1A8C1E0", Offset = "0x1A8C1E0", Length = "0x3C")]
	[Token(Token = "0x60001AA")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void set_imeCompositionMode(IMECompositionMode value) { }

	[Address(RVA = "0x1A8C5B8", Offset = "0x1A8C5B8", Length = "0x74")]
	[Token(Token = "0x60001BB")]
	public static void set_keyboardControl(int value) { }

	[Address(RVA = "0x1A8B828", Offset = "0x1A8B828", Length = "0x38")]
	[Token(Token = "0x6000199")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void set_pixelsPerPoint(float value) { }

	[Address(RVA = "0x1A8B9C0", Offset = "0x1A8B9C0", Length = "0x18C")]
	[FreeFunction("SetCopyBuffer")]
	[Token(Token = "0x600019D")]
	public static void set_systemCopyBuffer(string value) { }

	[Address(RVA = "0x1A8BB4C", Offset = "0x1A8BB4C", Length = "0x3C")]
	[Token(Token = "0x60001D1")]
	private static void set_systemCopyBuffer_Injected(ref ManagedSpanWrapper value) { }

	[Address(RVA = "0x1A8BEEC", Offset = "0x1A8BEEC", Length = "0x28")]
	[Token(Token = "0x60001A4")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void SetKeyboardControlToFirstControlId() { }

	[Address(RVA = "0x1A8BF14", Offset = "0x1A8BF14", Length = "0x28")]
	[Token(Token = "0x60001A5")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void SetKeyboardControlToLastControlId() { }

	[Address(RVA = "0x1A8CE34", Offset = "0x1A8CE34", Length = "0x54")]
	[Token(Token = "0x60001C8")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static bool ShouldRethrowException(Exception exception) { }

	[Address(RVA = "0x1A8C4D0", Offset = "0x1A8C4D0", Length = "0x74")]
	[RequiredByNativeCode]
	[Token(Token = "0x60001B8")]
	internal static void TakeCapture() { }

}

