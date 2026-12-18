namespace UnityEngine;

[NativeHeader("Modules/IMGUI/Event.bindings.h")]
[StaticAccessor("GUIEvent", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x2000002")]
public sealed class Event
{
	[Token(Token = "0x2000003")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x1A7D99C", Offset = "0x1A7D99C", Length = "0x14")]
		[Token(Token = "0x6000059")]
		public static IntPtr ConvertToNative(Event e) { }

	}

	[Token(Token = "0x4000002")]
	internal const float scrollWheelDeltaPerTick = 3; //Field offset: 0x0
	[Token(Token = "0x4000003")]
	internal static bool ignoreGuiDepth; //Field offset: 0x0
	[Token(Token = "0x4000004")]
	private static Event s_Current; //Field offset: 0x8
	[Token(Token = "0x4000005")]
	private static Event s_MasterEvent; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000001")]
	internal IntPtr m_Ptr; //Field offset: 0x10

	[Token(Token = "0x17000014")]
	public bool alt
	{
		[Address(RVA = "0x1A7B9A0", Offset = "0x1A7B9A0", Length = "0x14")]
		[Token(Token = "0x600002C")]
		 get { } //Length: 20
	}

	[NativeProperty("button", False, TargetType::Field (1))]
	[Token(Token = "0x17000005")]
	public int button
	{
		[Address(RVA = "0x1A7A5A0", Offset = "0x1A7A5A0", Length = "0x50")]
		[Token(Token = "0x6000007")]
		 get { } //Length: 80
	}

	[Token(Token = "0x17000016")]
	public bool capsLock
	{
		[Address(RVA = "0x1A7B9C8", Offset = "0x1A7B9C8", Length = "0x14")]
		[Token(Token = "0x600002E")]
		 get { } //Length: 20
	}

	[NativeProperty("character", False, TargetType::Field (1))]
	[Token(Token = "0x1700000C")]
	public char character
	{
		[Address(RVA = "0x1A7AA28", Offset = "0x1A7AA28", Length = "0x50")]
		[Token(Token = "0x600000F")]
		 get { } //Length: 80
		[Address(RVA = "0x1A7AAB4", Offset = "0x1A7AAB4", Length = "0x58")]
		[Token(Token = "0x6000010")]
		 set { } //Length: 88
	}

	[NativeProperty("clickCount", False, TargetType::Field (1))]
	[Token(Token = "0x1700000B")]
	public int clickCount
	{
		[Address(RVA = "0x1A7A99C", Offset = "0x1A7A99C", Length = "0x50")]
		[Token(Token = "0x600000E")]
		 get { } //Length: 80
	}

	[Token(Token = "0x17000015")]
	public bool command
	{
		[Address(RVA = "0x1A7B9B4", Offset = "0x1A7B9B4", Length = "0x14")]
		[Token(Token = "0x600002D")]
		 get { } //Length: 20
	}

	[Token(Token = "0x17000011")]
	public string commandName
	{
		[Address(RVA = "0x1A7AFA0", Offset = "0x1A7AFA0", Length = "0x100")]
		[FreeFunction("GUIEvent::GetCommandName", HasExplicitThis = True)]
		[Token(Token = "0x6000019")]
		 get { } //Length: 256
		[Address(RVA = "0x1A7B0E4", Offset = "0x1A7B0E4", Length = "0x190")]
		[FreeFunction("GUIEvent::SetCommandName", HasExplicitThis = True)]
		[Token(Token = "0x600001A")]
		 set { } //Length: 400
	}

	[Token(Token = "0x17000013")]
	public bool control
	{
		[Address(RVA = "0x1A7B98C", Offset = "0x1A7B98C", Length = "0x14")]
		[Token(Token = "0x600002B")]
		 get { } //Length: 20
	}

	[Token(Token = "0x17000019")]
	public static Event current
	{
		[Address(RVA = "0x1A7BA04", Offset = "0x1A7BA04", Length = "0x48")]
		[Token(Token = "0x6000031")]
		 get { } //Length: 72
		[Address(RVA = "0x1A7BA4C", Offset = "0x1A7BA4C", Length = "0x8C")]
		[Token(Token = "0x6000032")]
		 set { } //Length: 140
	}

	[NativeProperty("delta", False, TargetType::Field (1))]
	[Token(Token = "0x17000003")]
	public Vector2 delta
	{
		[Address(RVA = "0x1A7A3D0", Offset = "0x1A7A3D0", Length = "0x60")]
		[Token(Token = "0x6000004")]
		 get { } //Length: 96
		[Address(RVA = "0x1A7A474", Offset = "0x1A7A474", Length = "0x5C")]
		[Token(Token = "0x6000005")]
		 set { } //Length: 92
	}

	[NativeProperty("displayIndex", False, TargetType::Field (1))]
	[Token(Token = "0x1700000F")]
	public int displayIndex
	{
		[Address(RVA = "0x1A7AD50", Offset = "0x1A7AD50", Length = "0x50")]
		[Token(Token = "0x6000015")]
		 get { } //Length: 80
		[Address(RVA = "0x1A7ADDC", Offset = "0x1A7ADDC", Length = "0x58")]
		[Token(Token = "0x6000016")]
		 set { } //Length: 88
	}

	[Token(Token = "0x17000018")]
	public bool functionKey
	{
		[Address(RVA = "0x1A7B9F0", Offset = "0x1A7B9F0", Length = "0x14")]
		[Token(Token = "0x6000030")]
		 get { } //Length: 20
	}

	[NativeProperty("keycode", False, TargetType::Field (1))]
	[Token(Token = "0x1700000D")]
	private KeyCode Internal_keyCode
	{
		[Address(RVA = "0x1A7AB50", Offset = "0x1A7AB50", Length = "0x50")]
		[Token(Token = "0x6000011")]
		private get { } //Length: 80
		[Address(RVA = "0x1A7ABDC", Offset = "0x1A7ABDC", Length = "0x58")]
		[Token(Token = "0x6000012")]
		private set { } //Length: 88
	}

	[Token(Token = "0x1700001D")]
	internal bool isDirectManipulationDevice
	{
		[Address(RVA = "0x1A7BAF4", Offset = "0x1A7BAF4", Length = "0x34")]
		[Token(Token = "0x6000036")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
		internal get { } //Length: 52
	}

	[Token(Token = "0x1700001A")]
	public bool isKey
	{
		[Address(RVA = "0x1A7BAD8", Offset = "0x1A7BAD8", Length = "0x1C")]
		[Token(Token = "0x6000033")]
		 get { } //Length: 28
	}

	[Token(Token = "0x1700001B")]
	public bool isMouse
	{
		[Address(RVA = "0x1A7ACF8", Offset = "0x1A7ACF8", Length = "0x3C")]
		[Token(Token = "0x6000034")]
		 get { } //Length: 60
	}

	[Token(Token = "0x1700001C")]
	public bool isScrollWheel
	{
		[Address(RVA = "0x1A7AD34", Offset = "0x1A7AD34", Length = "0x18")]
		[Token(Token = "0x6000035")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700000E")]
	public KeyCode keyCode
	{
		[Address(RVA = "0x1A7AC78", Offset = "0x1A7AC78", Length = "0x80")]
		[Token(Token = "0x6000013")]
		 get { } //Length: 128
		[Address(RVA = "0x1A7AD4C", Offset = "0x1A7AD4C", Length = "0x4")]
		[Token(Token = "0x6000014")]
		 set { } //Length: 4
	}

	[NativeProperty("modifiers", False, TargetType::Field (1))]
	[Token(Token = "0x17000006")]
	public EventModifiers modifiers
	{
		[Address(RVA = "0x1A7A62C", Offset = "0x1A7A62C", Length = "0x50")]
		[Token(Token = "0x6000008")]
		 get { } //Length: 80
		[Address(RVA = "0x1A7A6B8", Offset = "0x1A7A6B8", Length = "0x58")]
		[Token(Token = "0x6000009")]
		 set { } //Length: 88
	}

	[NativeProperty("mousePosition", False, TargetType::Field (1))]
	[Token(Token = "0x17000002")]
	public Vector2 mousePosition
	{
		[Address(RVA = "0x1A7A28C", Offset = "0x1A7A28C", Length = "0x60")]
		[Token(Token = "0x6000002")]
		 get { } //Length: 96
		[Address(RVA = "0x1A7A330", Offset = "0x1A7A330", Length = "0x5C")]
		[Token(Token = "0x6000003")]
		 set { } //Length: 92
	}

	[Token(Token = "0x17000017")]
	public bool numeric
	{
		[Address(RVA = "0x1A7B9DC", Offset = "0x1A7B9DC", Length = "0x14")]
		[Token(Token = "0x600002F")]
		 get { } //Length: 20
	}

	[NativeProperty("penStatus", False, TargetType::Field (1))]
	[Token(Token = "0x1700000A")]
	public PenStatus penStatus
	{
		[Address(RVA = "0x1A7A910", Offset = "0x1A7A910", Length = "0x50")]
		[Token(Token = "0x600000D")]
		 get { } //Length: 80
	}

	[NativeProperty("pointerType", False, TargetType::Field (1))]
	[Token(Token = "0x17000004")]
	public PointerType pointerType
	{
		[Address(RVA = "0x1A7A514", Offset = "0x1A7A514", Length = "0x50")]
		[Token(Token = "0x6000006")]
		 get { } //Length: 80
	}

	[NativeProperty("pressure", False, TargetType::Field (1))]
	[Token(Token = "0x17000007")]
	public float pressure
	{
		[Address(RVA = "0x1A7A754", Offset = "0x1A7A754", Length = "0x50")]
		[Token(Token = "0x600000A")]
		 get { } //Length: 80
	}

	[NativeProperty("type", False, TargetType::Field (1))]
	[Token(Token = "0x17000001")]
	public EventType rawType
	{
		[Address(RVA = "0x1A7A200", Offset = "0x1A7A200", Length = "0x50")]
		[Token(Token = "0x6000001")]
		 get { } //Length: 80
	}

	[Token(Token = "0x17000012")]
	public bool shift
	{
		[Address(RVA = "0x1A7B978", Offset = "0x1A7B978", Length = "0x14")]
		[Token(Token = "0x600002A")]
		 get { } //Length: 20
	}

	[NativeProperty("tilt", False, TargetType::Field (1))]
	[Token(Token = "0x17000009")]
	public Vector2 tilt
	{
		[Address(RVA = "0x1A7A86C", Offset = "0x1A7A86C", Length = "0x60")]
		[Token(Token = "0x600000C")]
		 get { } //Length: 96
	}

	[NativeProperty("twist", False, TargetType::Field (1))]
	[Token(Token = "0x17000008")]
	public float twist
	{
		[Address(RVA = "0x1A7A7E0", Offset = "0x1A7A7E0", Length = "0x50")]
		[Token(Token = "0x600000B")]
		 get { } //Length: 80
	}

	[Token(Token = "0x17000010")]
	public EventType type
	{
		[Address(RVA = "0x1A7AE78", Offset = "0x1A7AE78", Length = "0x50")]
		[FreeFunction("GUIEvent::GetType", HasExplicitThis = True)]
		[Token(Token = "0x6000017")]
		 get { } //Length: 80
		[Address(RVA = "0x1A7AF04", Offset = "0x1A7AF04", Length = "0x58")]
		[FreeFunction("GUIEvent::SetType", HasExplicitThis = True)]
		[Token(Token = "0x6000018")]
		 set { } //Length: 88
	}

	[Address(RVA = "0x1A7B7D4", Offset = "0x1A7B7D4", Length = "0x50")]
	[Token(Token = "0x6000027")]
	public Event(int displayIndex) { }

	[Address(RVA = "0x1A7B84C", Offset = "0x1A7B84C", Length = "0x4C")]
	[Token(Token = "0x6000026")]
	public Event() { }

	[Address(RVA = "0x1A7B954", Offset = "0x1A7B954", Length = "0x24")]
	[Token(Token = "0x6000029")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal void CopyFrom(Event e) { }

	[Address(RVA = "0x1A7B458", Offset = "0x1A7B458", Length = "0x58")]
	[FreeFunction("GUIEvent::CopyFromPtr", IsThreadSafe = True, HasExplicitThis = True)]
	[Token(Token = "0x600001F")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal void CopyFromPtr(IntPtr ptr) { }

	[Address(RVA = "0x1A7B4B0", Offset = "0x1A7B4B0", Length = "0x44")]
	[Token(Token = "0x6000056")]
	private static void CopyFromPtr_Injected(IntPtr _unity_self, IntPtr ptr) { }

	[Address(RVA = "0x1A7D0CC", Offset = "0x1A7D0CC", Length = "0x1A8")]
	[Token(Token = "0x6000039")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A7B898", Offset = "0x1A7B898", Length = "0xBC")]
	[Token(Token = "0x6000028")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1A7B9A0", Offset = "0x1A7B9A0", Length = "0x14")]
	[Token(Token = "0x600002C")]
	public bool get_alt() { }

	[Address(RVA = "0x1A7A5A0", Offset = "0x1A7A5A0", Length = "0x50")]
	[Token(Token = "0x6000007")]
	public int get_button() { }

	[Address(RVA = "0x1A7A5F0", Offset = "0x1A7A5F0", Length = "0x3C")]
	[Token(Token = "0x6000042")]
	private static int get_button_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A7B9C8", Offset = "0x1A7B9C8", Length = "0x14")]
	[Token(Token = "0x600002E")]
	public bool get_capsLock() { }

	[Address(RVA = "0x1A7AA28", Offset = "0x1A7AA28", Length = "0x50")]
	[Token(Token = "0x600000F")]
	public char get_character() { }

	[Address(RVA = "0x1A7AA78", Offset = "0x1A7AA78", Length = "0x3C")]
	[Token(Token = "0x600004A")]
	private static char get_character_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A7A99C", Offset = "0x1A7A99C", Length = "0x50")]
	[Token(Token = "0x600000E")]
	public int get_clickCount() { }

	[Address(RVA = "0x1A7A9EC", Offset = "0x1A7A9EC", Length = "0x3C")]
	[Token(Token = "0x6000049")]
	private static int get_clickCount_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A7B9B4", Offset = "0x1A7B9B4", Length = "0x14")]
	[Token(Token = "0x600002D")]
	public bool get_command() { }

	[Address(RVA = "0x1A7AFA0", Offset = "0x1A7AFA0", Length = "0x100")]
	[FreeFunction("GUIEvent::GetCommandName", HasExplicitThis = True)]
	[Token(Token = "0x6000019")]
	public string get_commandName() { }

	[Address(RVA = "0x1A7B0A0", Offset = "0x1A7B0A0", Length = "0x44")]
	[Token(Token = "0x6000052")]
	private static void get_commandName_Injected(IntPtr _unity_self, out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x1A7B98C", Offset = "0x1A7B98C", Length = "0x14")]
	[Token(Token = "0x600002B")]
	public bool get_control() { }

	[Address(RVA = "0x1A7BA04", Offset = "0x1A7BA04", Length = "0x48")]
	[Token(Token = "0x6000031")]
	public static Event get_current() { }

	[Address(RVA = "0x1A7A3D0", Offset = "0x1A7A3D0", Length = "0x60")]
	[Token(Token = "0x6000004")]
	public Vector2 get_delta() { }

	[Address(RVA = "0x1A7A430", Offset = "0x1A7A430", Length = "0x44")]
	[Token(Token = "0x600003F")]
	private static void get_delta_Injected(IntPtr _unity_self, out Vector2 ret) { }

	[Address(RVA = "0x1A7AD50", Offset = "0x1A7AD50", Length = "0x50")]
	[Token(Token = "0x6000015")]
	public int get_displayIndex() { }

	[Address(RVA = "0x1A7ADA0", Offset = "0x1A7ADA0", Length = "0x3C")]
	[Token(Token = "0x600004E")]
	private static int get_displayIndex_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A7B9F0", Offset = "0x1A7B9F0", Length = "0x14")]
	[Token(Token = "0x6000030")]
	public bool get_functionKey() { }

	[Address(RVA = "0x1A7AB50", Offset = "0x1A7AB50", Length = "0x50")]
	[Token(Token = "0x6000011")]
	private KeyCode get_Internal_keyCode() { }

	[Address(RVA = "0x1A7ABA0", Offset = "0x1A7ABA0", Length = "0x3C")]
	[Token(Token = "0x600004C")]
	private static KeyCode get_Internal_keyCode_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A7BAF4", Offset = "0x1A7BAF4", Length = "0x34")]
	[Token(Token = "0x6000036")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal bool get_isDirectManipulationDevice() { }

	[Address(RVA = "0x1A7BAD8", Offset = "0x1A7BAD8", Length = "0x1C")]
	[Token(Token = "0x6000033")]
	public bool get_isKey() { }

	[Address(RVA = "0x1A7ACF8", Offset = "0x1A7ACF8", Length = "0x3C")]
	[Token(Token = "0x6000034")]
	public bool get_isMouse() { }

	[Address(RVA = "0x1A7AD34", Offset = "0x1A7AD34", Length = "0x18")]
	[Token(Token = "0x6000035")]
	public bool get_isScrollWheel() { }

	[Address(RVA = "0x1A7AC78", Offset = "0x1A7AC78", Length = "0x80")]
	[Token(Token = "0x6000013")]
	public KeyCode get_keyCode() { }

	[Address(RVA = "0x1A7A62C", Offset = "0x1A7A62C", Length = "0x50")]
	[Token(Token = "0x6000008")]
	public EventModifiers get_modifiers() { }

	[Address(RVA = "0x1A7A67C", Offset = "0x1A7A67C", Length = "0x3C")]
	[Token(Token = "0x6000043")]
	private static EventModifiers get_modifiers_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A7A28C", Offset = "0x1A7A28C", Length = "0x60")]
	[Token(Token = "0x6000002")]
	public Vector2 get_mousePosition() { }

	[Address(RVA = "0x1A7A2EC", Offset = "0x1A7A2EC", Length = "0x44")]
	[Token(Token = "0x600003D")]
	private static void get_mousePosition_Injected(IntPtr _unity_self, out Vector2 ret) { }

	[Address(RVA = "0x1A7B9DC", Offset = "0x1A7B9DC", Length = "0x14")]
	[Token(Token = "0x600002F")]
	public bool get_numeric() { }

	[Address(RVA = "0x1A7A910", Offset = "0x1A7A910", Length = "0x50")]
	[Token(Token = "0x600000D")]
	public PenStatus get_penStatus() { }

	[Address(RVA = "0x1A7A960", Offset = "0x1A7A960", Length = "0x3C")]
	[Token(Token = "0x6000048")]
	private static PenStatus get_penStatus_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A7A514", Offset = "0x1A7A514", Length = "0x50")]
	[Token(Token = "0x6000006")]
	public PointerType get_pointerType() { }

	[Address(RVA = "0x1A7A564", Offset = "0x1A7A564", Length = "0x3C")]
	[Token(Token = "0x6000041")]
	private static PointerType get_pointerType_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A7A754", Offset = "0x1A7A754", Length = "0x50")]
	[Token(Token = "0x600000A")]
	public float get_pressure() { }

	[Address(RVA = "0x1A7A7A4", Offset = "0x1A7A7A4", Length = "0x3C")]
	[Token(Token = "0x6000045")]
	private static float get_pressure_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A7A200", Offset = "0x1A7A200", Length = "0x50")]
	[Token(Token = "0x6000001")]
	public EventType get_rawType() { }

	[Address(RVA = "0x1A7A250", Offset = "0x1A7A250", Length = "0x3C")]
	[Token(Token = "0x600003C")]
	private static EventType get_rawType_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A7B978", Offset = "0x1A7B978", Length = "0x14")]
	[Token(Token = "0x600002A")]
	public bool get_shift() { }

	[Address(RVA = "0x1A7A86C", Offset = "0x1A7A86C", Length = "0x60")]
	[Token(Token = "0x600000C")]
	public Vector2 get_tilt() { }

	[Address(RVA = "0x1A7A8CC", Offset = "0x1A7A8CC", Length = "0x44")]
	[Token(Token = "0x6000047")]
	private static void get_tilt_Injected(IntPtr _unity_self, out Vector2 ret) { }

	[Address(RVA = "0x1A7A7E0", Offset = "0x1A7A7E0", Length = "0x50")]
	[Token(Token = "0x600000B")]
	public float get_twist() { }

	[Address(RVA = "0x1A7A830", Offset = "0x1A7A830", Length = "0x3C")]
	[Token(Token = "0x6000046")]
	private static float get_twist_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A7AE78", Offset = "0x1A7AE78", Length = "0x50")]
	[FreeFunction("GUIEvent::GetType", HasExplicitThis = True)]
	[Token(Token = "0x6000017")]
	public EventType get_type() { }

	[Address(RVA = "0x1A7AEC8", Offset = "0x1A7AEC8", Length = "0x3C")]
	[Token(Token = "0x6000050")]
	private static EventType get_type_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A7B824", Offset = "0x1A7B824", Length = "0x28")]
	[Token(Token = "0x6000025")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEngine.InputForUIModule"})]
	internal static int GetDoubleClickTime() { }

	[Address(RVA = "0x1A7B5CC", Offset = "0x1A7B5CC", Length = "0xA4")]
	[Token(Token = "0x6000021")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.InputForUIModule"})]
	internal static void GetEventAtIndex(int index, Event outEvent) { }

	[Address(RVA = "0x1A7B670", Offset = "0x1A7B670", Length = "0x44")]
	[Token(Token = "0x6000058")]
	private static void GetEventAtIndex_Injected(int index, IntPtr outEvent) { }

	[Address(RVA = "0x1A7B6B4", Offset = "0x1A7B6B4", Length = "0x28")]
	[Token(Token = "0x6000022")]
	public static int GetEventCount() { }

	[Address(RVA = "0x1A7D01C", Offset = "0x1A7D01C", Length = "0xB0")]
	[Token(Token = "0x6000038")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A7B3BC", Offset = "0x1A7B3BC", Length = "0x58")]
	[FreeFunction("GUIEvent::GetTypeForControl", HasExplicitThis = True)]
	[Token(Token = "0x600001E")]
	public EventType GetTypeForControl(int controlID) { }

	[Address(RVA = "0x1A7B414", Offset = "0x1A7B414", Length = "0x44")]
	[Token(Token = "0x6000055")]
	private static EventType GetTypeForControl_Injected(IntPtr _unity_self, int controlID) { }

	[Address(RVA = "0x1A7B344", Offset = "0x1A7B344", Length = "0x3C")]
	[FreeFunction("GUIEvent::Internal_Create", IsThreadSafe = True)]
	[Token(Token = "0x600001C")]
	private static IntPtr Internal_Create(int displayIndex) { }

	[Address(RVA = "0x1A7B380", Offset = "0x1A7B380", Length = "0x3C")]
	[FreeFunction("GUIEvent::Internal_Destroy", IsThreadSafe = True)]
	[Token(Token = "0x600001D")]
	private static void Internal_Destroy(IntPtr ptr) { }

	[Address(RVA = "0x1A7B718", Offset = "0x1A7B718", Length = "0xBC")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000024")]
	internal static void Internal_MakeMasterEventCurrent(int displayIndex) { }

	[Address(RVA = "0x1A7B6DC", Offset = "0x1A7B6DC", Length = "0x3C")]
	[Token(Token = "0x6000023")]
	private static void Internal_SetNativeEvent(IntPtr ptr) { }

	[Address(RVA = "0x1A7B2B8", Offset = "0x1A7B2B8", Length = "0x50")]
	[NativeMethod("Use")]
	[Token(Token = "0x600001B")]
	private void Internal_Use() { }

	[Address(RVA = "0x1A7B308", Offset = "0x1A7B308", Length = "0x3C")]
	[Token(Token = "0x6000054")]
	private static void Internal_Use_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A7BB28", Offset = "0x1A7BB28", Length = "0x14F4")]
	[Token(Token = "0x6000037")]
	public static Event KeyboardEvent(string key) { }

	[Address(RVA = "0x1A7B4F4", Offset = "0x1A7B4F4", Length = "0x9C")]
	[Token(Token = "0x6000020")]
	public static bool PopEvent(Event outEvent) { }

	[Address(RVA = "0x1A7B590", Offset = "0x1A7B590", Length = "0x3C")]
	[Token(Token = "0x6000057")]
	private static bool PopEvent_Injected(IntPtr outEvent) { }

	[Address(RVA = "0x1A7AAB4", Offset = "0x1A7AAB4", Length = "0x58")]
	[Token(Token = "0x6000010")]
	public void set_character(char value) { }

	[Address(RVA = "0x1A7AB0C", Offset = "0x1A7AB0C", Length = "0x44")]
	[Token(Token = "0x600004B")]
	private static void set_character_Injected(IntPtr _unity_self, char value) { }

	[Address(RVA = "0x1A7B0E4", Offset = "0x1A7B0E4", Length = "0x190")]
	[FreeFunction("GUIEvent::SetCommandName", HasExplicitThis = True)]
	[Token(Token = "0x600001A")]
	public void set_commandName(string value) { }

	[Address(RVA = "0x1A7B274", Offset = "0x1A7B274", Length = "0x44")]
	[Token(Token = "0x6000053")]
	private static void set_commandName_Injected(IntPtr _unity_self, ref ManagedSpanWrapper value) { }

	[Address(RVA = "0x1A7BA4C", Offset = "0x1A7BA4C", Length = "0x8C")]
	[Token(Token = "0x6000032")]
	public static void set_current(Event value) { }

	[Address(RVA = "0x1A7A474", Offset = "0x1A7A474", Length = "0x5C")]
	[Token(Token = "0x6000005")]
	public void set_delta(Vector2 value) { }

	[Address(RVA = "0x1A7A4D0", Offset = "0x1A7A4D0", Length = "0x44")]
	[Token(Token = "0x6000040")]
	private static void set_delta_Injected(IntPtr _unity_self, in Vector2 value) { }

	[Address(RVA = "0x1A7ADDC", Offset = "0x1A7ADDC", Length = "0x58")]
	[Token(Token = "0x6000016")]
	public void set_displayIndex(int value) { }

	[Address(RVA = "0x1A7AE34", Offset = "0x1A7AE34", Length = "0x44")]
	[Token(Token = "0x600004F")]
	private static void set_displayIndex_Injected(IntPtr _unity_self, int value) { }

	[Address(RVA = "0x1A7ABDC", Offset = "0x1A7ABDC", Length = "0x58")]
	[Token(Token = "0x6000012")]
	private void set_Internal_keyCode(KeyCode value) { }

	[Address(RVA = "0x1A7AC34", Offset = "0x1A7AC34", Length = "0x44")]
	[Token(Token = "0x600004D")]
	private static void set_Internal_keyCode_Injected(IntPtr _unity_self, KeyCode value) { }

	[Address(RVA = "0x1A7AD4C", Offset = "0x1A7AD4C", Length = "0x4")]
	[Token(Token = "0x6000014")]
	public void set_keyCode(KeyCode value) { }

	[Address(RVA = "0x1A7A6B8", Offset = "0x1A7A6B8", Length = "0x58")]
	[Token(Token = "0x6000009")]
	public void set_modifiers(EventModifiers value) { }

	[Address(RVA = "0x1A7A710", Offset = "0x1A7A710", Length = "0x44")]
	[Token(Token = "0x6000044")]
	private static void set_modifiers_Injected(IntPtr _unity_self, EventModifiers value) { }

	[Address(RVA = "0x1A7A330", Offset = "0x1A7A330", Length = "0x5C")]
	[Token(Token = "0x6000003")]
	public void set_mousePosition(Vector2 value) { }

	[Address(RVA = "0x1A7A38C", Offset = "0x1A7A38C", Length = "0x44")]
	[Token(Token = "0x600003E")]
	private static void set_mousePosition_Injected(IntPtr _unity_self, in Vector2 value) { }

	[Address(RVA = "0x1A7AF04", Offset = "0x1A7AF04", Length = "0x58")]
	[FreeFunction("GUIEvent::SetType", HasExplicitThis = True)]
	[Token(Token = "0x6000018")]
	public void set_type(EventType value) { }

	[Address(RVA = "0x1A7AF5C", Offset = "0x1A7AF5C", Length = "0x44")]
	[Token(Token = "0x6000051")]
	private static void set_type_Injected(IntPtr _unity_self, EventType value) { }

	[Address(RVA = "0x1A7D274", Offset = "0x1A7D274", Length = "0x5DC")]
	[Token(Token = "0x600003A")]
	public virtual string ToString() { }

	[Address(RVA = "0x1A7D850", Offset = "0x1A7D850", Length = "0x14C")]
	[Token(Token = "0x600003B")]
	public void Use() { }

}

