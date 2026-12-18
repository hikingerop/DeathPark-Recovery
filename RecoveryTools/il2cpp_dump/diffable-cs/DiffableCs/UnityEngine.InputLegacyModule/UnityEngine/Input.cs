namespace UnityEngine;

[NativeHeader("Runtime/Input/InputBindings.h")]
[Token(Token = "0x200000A")]
public class Input
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x400002E")]
	private static bool <simulateTouchEnabled>k__BackingField; //Field offset: 0x0

	[NativeThrows]
	[Token(Token = "0x1700000F")]
	public static bool anyKey
	{
		[Address(RVA = "0x1AA2920", Offset = "0x1AA2920", Length = "0x28")]
		[Token(Token = "0x6000027")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000014")]
	public static Vector2 compositionCursorPos
	{
		[Address(RVA = "0x1AA2BB4", Offset = "0x1AA2BB4", Length = "0x44")]
		[Token(Token = "0x600002D")]
		 get { } //Length: 68
		[Address(RVA = "0x1AA2C34", Offset = "0x1AA2C34", Length = "0x40")]
		[Token(Token = "0x600002E")]
		 set { } //Length: 64
	}

	[Token(Token = "0x17000013")]
	public static string compositionString
	{
		[Address(RVA = "0x1AA2AB4", Offset = "0x1AA2AB4", Length = "0xC4")]
		[Token(Token = "0x600002C")]
		 get { } //Length: 196
	}

	[Token(Token = "0x17000012")]
	public static IMECompositionMode imeCompositionMode
	{
		[Address(RVA = "0x1AA2A50", Offset = "0x1AA2A50", Length = "0x28")]
		[Token(Token = "0x600002A")]
		 get { } //Length: 40
		[Address(RVA = "0x1AA2A78", Offset = "0x1AA2A78", Length = "0x3C")]
		[Token(Token = "0x600002B")]
		 set { } //Length: 60
	}

	[NativeThrows]
	[Token(Token = "0x17000010")]
	public static Vector3 mousePosition
	{
		[Address(RVA = "0x1AA2948", Offset = "0x1AA2948", Length = "0x4C")]
		[Token(Token = "0x6000028")]
		 get { } //Length: 76
	}

	[Token(Token = "0x17000016")]
	public static bool mousePresent
	{
		[Address(RVA = "0x1AA2D48", Offset = "0x1AA2D48", Length = "0x6C")]
		[Token(Token = "0x6000032")]
		 get { } //Length: 108
	}

	[NativeThrows]
	[Token(Token = "0x17000011")]
	public static Vector2 mouseScrollDelta
	{
		[Address(RVA = "0x1AA29D0", Offset = "0x1AA29D0", Length = "0x44")]
		[Token(Token = "0x6000029")]
		 get { } //Length: 68
	}

	[Token(Token = "0x17000015")]
	internal static bool simulateTouchEnabled
	{
		[Address(RVA = "0x1AA2CB0", Offset = "0x1AA2CB0", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x600002F")]
		internal get { } //Length: 72
	}

	[Token(Token = "0x17000018")]
	public static int touchCount
	{
		[Address(RVA = "0x1AA2E20", Offset = "0x1AA2E20", Length = "0x28")]
		[FreeFunction("GetTouchCount")]
		[Token(Token = "0x6000034")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000019")]
	public static Touch[] touches
	{
		[Address(RVA = "0x1AA2E48", Offset = "0x1AA2E48", Length = "0x12C")]
		[Token(Token = "0x6000035")]
		 get { } //Length: 300
	}

	[Token(Token = "0x17000017")]
	public static bool touchSupported
	{
		[Address(RVA = "0x1AA2DB4", Offset = "0x1AA2DB4", Length = "0x6C")]
		[Token(Token = "0x6000033")]
		 get { } //Length: 108
	}

	[Address(RVA = "0x1AA2F74", Offset = "0x1AA2F74", Length = "0x28")]
	[Token(Token = "0x6000036")]
	internal static bool CheckDisabled() { }

	[Address(RVA = "0x1AA2844", Offset = "0x1AA2844", Length = "0x28")]
	[NativeThrows]
	[Token(Token = "0x6000023")]
	public static void ClearLastPenContactEvent() { }

	[Address(RVA = "0x1AA2920", Offset = "0x1AA2920", Length = "0x28")]
	[Token(Token = "0x6000027")]
	public static bool get_anyKey() { }

	[Address(RVA = "0x1AA2BB4", Offset = "0x1AA2BB4", Length = "0x44")]
	[Token(Token = "0x600002D")]
	public static Vector2 get_compositionCursorPos() { }

	[Address(RVA = "0x1AA2BF8", Offset = "0x1AA2BF8", Length = "0x3C")]
	[Token(Token = "0x600003C")]
	private static void get_compositionCursorPos_Injected(out Vector2 ret) { }

	[Address(RVA = "0x1AA2AB4", Offset = "0x1AA2AB4", Length = "0xC4")]
	[Token(Token = "0x600002C")]
	public static string get_compositionString() { }

	[Address(RVA = "0x1AA2B78", Offset = "0x1AA2B78", Length = "0x3C")]
	[Token(Token = "0x600003B")]
	private static void get_compositionString_Injected(out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x1AA2A50", Offset = "0x1AA2A50", Length = "0x28")]
	[Token(Token = "0x600002A")]
	public static IMECompositionMode get_imeCompositionMode() { }

	[Address(RVA = "0x1AA2948", Offset = "0x1AA2948", Length = "0x4C")]
	[Token(Token = "0x6000028")]
	public static Vector3 get_mousePosition() { }

	[Address(RVA = "0x1AA2994", Offset = "0x1AA2994", Length = "0x3C")]
	[Token(Token = "0x6000039")]
	private static void get_mousePosition_Injected(out Vector3 ret) { }

	[Address(RVA = "0x1AA2D48", Offset = "0x1AA2D48", Length = "0x6C")]
	[Token(Token = "0x6000032")]
	public static bool get_mousePresent() { }

	[Address(RVA = "0x1AA29D0", Offset = "0x1AA29D0", Length = "0x44")]
	[Token(Token = "0x6000029")]
	public static Vector2 get_mouseScrollDelta() { }

	[Address(RVA = "0x1AA2A14", Offset = "0x1AA2A14", Length = "0x3C")]
	[Token(Token = "0x600003A")]
	private static void get_mouseScrollDelta_Injected(out Vector2 ret) { }

	[Address(RVA = "0x1AA2CB0", Offset = "0x1AA2CB0", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x600002F")]
	internal static bool get_simulateTouchEnabled() { }

	[Address(RVA = "0x1AA2E20", Offset = "0x1AA2E20", Length = "0x28")]
	[FreeFunction("GetTouchCount")]
	[Token(Token = "0x6000034")]
	public static int get_touchCount() { }

	[Address(RVA = "0x1AA2E48", Offset = "0x1AA2E48", Length = "0x12C")]
	[Token(Token = "0x6000035")]
	public static Touch[] get_touches() { }

	[Address(RVA = "0x1AA2DB4", Offset = "0x1AA2DB4", Length = "0x6C")]
	[Token(Token = "0x6000033")]
	public static bool get_touchSupported() { }

	[Address(RVA = "0x1AA1E40", Offset = "0x1AA1E40", Length = "0x4")]
	[Token(Token = "0x6000016")]
	public static float GetAxis(string axisName) { }

	[Address(RVA = "0x1AA1FB0", Offset = "0x1AA1FB0", Length = "0x4")]
	[Token(Token = "0x6000017")]
	public static float GetAxisRaw(string axisName) { }

	[Address(RVA = "0x1AA2120", Offset = "0x1AA2120", Length = "0x4")]
	[Token(Token = "0x6000018")]
	public static bool GetButton(string buttonName) { }

	[Address(RVA = "0x1AA2298", Offset = "0x1AA2298", Length = "0x4")]
	[Token(Token = "0x6000019")]
	public static bool GetButtonDown(string buttonName) { }

	[Address(RVA = "0x1AA2410", Offset = "0x1AA2410", Length = "0x4")]
	[Token(Token = "0x600001A")]
	public static bool GetButtonUp(string buttonName) { }

	[Address(RVA = "0x1AA286C", Offset = "0x1AA286C", Length = "0x3C")]
	[Token(Token = "0x6000024")]
	public static bool GetKey(KeyCode key) { }

	[Address(RVA = "0x1AA28E4", Offset = "0x1AA28E4", Length = "0x3C")]
	[Token(Token = "0x6000026")]
	public static bool GetKeyDown(KeyCode key) { }

	[Address(RVA = "0x1AA2600", Offset = "0x1AA2600", Length = "0x3C")]
	[NativeThrows]
	[Token(Token = "0x600001D")]
	private static bool GetKeyDownInt(KeyCode key) { }

	[Address(RVA = "0x1AA2588", Offset = "0x1AA2588", Length = "0x3C")]
	[NativeThrows]
	[Token(Token = "0x600001B")]
	private static bool GetKeyInt(KeyCode key) { }

	[Address(RVA = "0x1AA28A8", Offset = "0x1AA28A8", Length = "0x3C")]
	[Token(Token = "0x6000025")]
	public static bool GetKeyUp(KeyCode key) { }

	[Address(RVA = "0x1AA25C4", Offset = "0x1AA25C4", Length = "0x3C")]
	[NativeThrows]
	[Token(Token = "0x600001C")]
	private static bool GetKeyUpInt(KeyCode key) { }

	[Address(RVA = "0x1AA27A4", Offset = "0x1AA27A4", Length = "0x64")]
	[NativeThrows]
	[Token(Token = "0x6000022")]
	public static PenData GetLastPenContactEvent() { }

	[Address(RVA = "0x1AA2808", Offset = "0x1AA2808", Length = "0x3C")]
	[Token(Token = "0x6000038")]
	private static void GetLastPenContactEvent_Injected(out PenData ret) { }

	[Address(RVA = "0x1AA263C", Offset = "0x1AA263C", Length = "0x3C")]
	[NativeThrows]
	[Token(Token = "0x600001E")]
	public static bool GetMouseButton(int button) { }

	[Address(RVA = "0x1AA2678", Offset = "0x1AA2678", Length = "0x3C")]
	[NativeThrows]
	[Token(Token = "0x600001F")]
	public static bool GetMouseButtonDown(int button) { }

	[Address(RVA = "0x1AA26B4", Offset = "0x1AA26B4", Length = "0x3C")]
	[NativeThrows]
	[Token(Token = "0x6000020")]
	public static bool GetMouseButtonUp(int button) { }

	[Address(RVA = "0x1AA2CF8", Offset = "0x1AA2CF8", Length = "0x28")]
	[FreeFunction("GetMousePresent")]
	[Token(Token = "0x6000030")]
	private static bool GetMousePresentInternal() { }

	[Address(RVA = "0x1AA26F0", Offset = "0x1AA26F0", Length = "0x70")]
	[NativeThrows]
	[Token(Token = "0x6000021")]
	public static Touch GetTouch(int index) { }

	[Address(RVA = "0x1AA2760", Offset = "0x1AA2760", Length = "0x44")]
	[Token(Token = "0x6000037")]
	private static void GetTouch_Injected(int index, out Touch ret) { }

	[Address(RVA = "0x1AA2D20", Offset = "0x1AA2D20", Length = "0x28")]
	[FreeFunction("IsTouchSupported")]
	[Token(Token = "0x6000031")]
	private static bool GetTouchSupportedInternal() { }

	[Address(RVA = "0x1AA2C34", Offset = "0x1AA2C34", Length = "0x40")]
	[Token(Token = "0x600002E")]
	public static void set_compositionCursorPos(Vector2 value) { }

	[Address(RVA = "0x1AA2C74", Offset = "0x1AA2C74", Length = "0x3C")]
	[Token(Token = "0x600003D")]
	private static void set_compositionCursorPos_Injected(in Vector2 value) { }

	[Address(RVA = "0x1AA2A78", Offset = "0x1AA2A78", Length = "0x3C")]
	[Token(Token = "0x600002B")]
	public static void set_imeCompositionMode(IMECompositionMode value) { }

}

