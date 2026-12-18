namespace UnityEngine.InputForUI;

[Token(Token = "0x2000024")]
internal class InputManagerProvider : IEventProviderImpl
{
	[Token(Token = "0x2000025")]
	private struct ButtonEventsIterator : IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000C5")]
		private uint _mask; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40000C6")]
		private int _bit; //Field offset: 0x4

		[Token(Token = "0x17000032")]
		public bool Current
		{
			[Address(RVA = "0x1AA0CC4", Offset = "0x1AA0CC4", Length = "0x10")]
			[Token(Token = "0x60000AB")]
			 get { } //Length: 16
		}

		[Token(Token = "0x17000033")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1AA18BC", Offset = "0x1AA18BC", Length = "0x30")]
			[Token(Token = "0x60000AE")]
			private get { } //Length: 48
		}

		[Address(RVA = "0x1AA0CA4", Offset = "0x1AA0CA4", Length = "0x20")]
		[Token(Token = "0x60000AF")]
		public static ButtonEventsIterator FromState(bool previous, bool down, bool up, bool current) { }

		[Address(RVA = "0x1AA0CC4", Offset = "0x1AA0CC4", Length = "0x10")]
		[Token(Token = "0x60000AB")]
		public bool get_Current() { }

		[Address(RVA = "0x1AA0DAC", Offset = "0x1AA0DAC", Length = "0x34")]
		[Token(Token = "0x60000AC")]
		public override bool MoveNext() { }

		[Address(RVA = "0x1AA18B0", Offset = "0x1AA18B0", Length = "0xC")]
		[Token(Token = "0x60000AD")]
		public override void Reset() { }

		[Address(RVA = "0x1AA18BC", Offset = "0x1AA18BC", Length = "0x30")]
		[Token(Token = "0x60000AE")]
		private override object System.Collections.IEnumerator.get_Current() { }

	}

	[Token(Token = "0x2000026")]
	internal struct Configuration
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000C7")]
		public string HorizontalAxis; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000C8")]
		public string VerticalAxis; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000C9")]
		public string SubmitButton; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000CA")]
		public string CancelButton; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000CB")]
		public string NavigateNextButton; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000CC")]
		public string NavigatePreviousButton; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000CD")]
		public float InputActionsPerSecond; //Field offset: 0x30
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40000CE")]
		public float RepeatDelay; //Field offset: 0x34

		[Address(RVA = "0x1A9E4E8", Offset = "0x1A9E4E8", Length = "0xEC")]
		[Token(Token = "0x60000B0")]
		public static Configuration GetDefaultConfiguration() { }

	}

	[Token(Token = "0x2000027")]
	public interface IInput
	{

		[Token(Token = "0x17000034")]
		public string compositionString
		{
			[Token(Token = "0x60000B1")]
			 get { } //Length: 0
		}

		[Token(Token = "0x17000038")]
		public Vector3 mousePosition
		{
			[Token(Token = "0x60000BD")]
			 get { } //Length: 0
		}

		[Token(Token = "0x17000037")]
		public bool mousePresent
		{
			[Token(Token = "0x60000B9")]
			 get { } //Length: 0
		}

		[Token(Token = "0x17000039")]
		public Vector2 mouseScrollDelta
		{
			[Token(Token = "0x60000BE")]
			 get { } //Length: 0
		}

		[Token(Token = "0x17000036")]
		public int touchCount
		{
			[Token(Token = "0x60000B7")]
			 get { } //Length: 0
		}

		[Token(Token = "0x17000035")]
		public bool touchSupported
		{
			[Token(Token = "0x60000B6")]
			 get { } //Length: 0
		}

		[Token(Token = "0x60000B1")]
		public string get_compositionString() { }

		[Token(Token = "0x60000BD")]
		public Vector3 get_mousePosition() { }

		[Token(Token = "0x60000B9")]
		public bool get_mousePresent() { }

		[Token(Token = "0x60000BE")]
		public Vector2 get_mouseScrollDelta() { }

		[Token(Token = "0x60000B7")]
		public int get_touchCount() { }

		[Token(Token = "0x60000B6")]
		public bool get_touchSupported() { }

		[Token(Token = "0x60000B4")]
		public float GetAxisRaw(string axis) { }

		[Token(Token = "0x60000B3")]
		public bool GetButtonDown(string button) { }

		[Token(Token = "0x60000B2")]
		public bool GetKey(KeyCode keyCode) { }

		[Token(Token = "0x60000B5")]
		public PenData GetLastPenContactEvent() { }

		[Token(Token = "0x60000BA")]
		public bool GetMouseButton(int button) { }

		[Token(Token = "0x60000BB")]
		public bool GetMouseButtonDown(int button) { }

		[Token(Token = "0x60000BC")]
		public bool GetMouseButtonUp(int button) { }

		[Token(Token = "0x60000B8")]
		public Touch GetTouch(int index) { }

	}

	[Token(Token = "0x2000028")]
	private class Input : IInput
	{

		[Token(Token = "0x1700003A")]
		public override string compositionString
		{
			[Address(RVA = "0x1AA18EC", Offset = "0x1AA18EC", Length = "0x8")]
			[Token(Token = "0x60000BF")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700003E")]
		public override Vector3 mousePosition
		{
			[Address(RVA = "0x1AA19C4", Offset = "0x1AA19C4", Length = "0x8")]
			[Token(Token = "0x60000CB")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700003D")]
		public override bool mousePresent
		{
			[Address(RVA = "0x1AA1998", Offset = "0x1AA1998", Length = "0x8")]
			[Token(Token = "0x60000C7")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700003F")]
		public override Vector2 mouseScrollDelta
		{
			[Address(RVA = "0x1AA19CC", Offset = "0x1AA19CC", Length = "0x8")]
			[Token(Token = "0x60000CC")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700003C")]
		public override int touchCount
		{
			[Address(RVA = "0x1AA1958", Offset = "0x1AA1958", Length = "0x8")]
			[Token(Token = "0x60000C5")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700003B")]
		public override bool touchSupported
		{
			[Address(RVA = "0x1AA1950", Offset = "0x1AA1950", Length = "0x8")]
			[Token(Token = "0x60000C4")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x1A9E5D4", Offset = "0x1A9E5D4", Length = "0x8")]
		[Token(Token = "0x60000CD")]
		public Input() { }

		[Address(RVA = "0x1AA18EC", Offset = "0x1AA18EC", Length = "0x8")]
		[Token(Token = "0x60000BF")]
		public override string get_compositionString() { }

		[Address(RVA = "0x1AA19C4", Offset = "0x1AA19C4", Length = "0x8")]
		[Token(Token = "0x60000CB")]
		public override Vector3 get_mousePosition() { }

		[Address(RVA = "0x1AA1998", Offset = "0x1AA1998", Length = "0x8")]
		[Token(Token = "0x60000C7")]
		public override bool get_mousePresent() { }

		[Address(RVA = "0x1AA19CC", Offset = "0x1AA19CC", Length = "0x8")]
		[Token(Token = "0x60000CC")]
		public override Vector2 get_mouseScrollDelta() { }

		[Address(RVA = "0x1AA1958", Offset = "0x1AA1958", Length = "0x8")]
		[Token(Token = "0x60000C5")]
		public override int get_touchCount() { }

		[Address(RVA = "0x1AA1950", Offset = "0x1AA1950", Length = "0x8")]
		[Token(Token = "0x60000C4")]
		public override bool get_touchSupported() { }

		[Address(RVA = "0x1AA190C", Offset = "0x1AA190C", Length = "0xC")]
		[Token(Token = "0x60000C2")]
		public override float GetAxisRaw(string axis) { }

		[Address(RVA = "0x1AA1900", Offset = "0x1AA1900", Length = "0xC")]
		[Token(Token = "0x60000C1")]
		public override bool GetButtonDown(string button) { }

		[Address(RVA = "0x1AA18F4", Offset = "0x1AA18F4", Length = "0xC")]
		[Token(Token = "0x60000C0")]
		public override bool GetKey(KeyCode key) { }

		[Address(RVA = "0x1AA1918", Offset = "0x1AA1918", Length = "0x38")]
		[Token(Token = "0x60000C3")]
		public override PenData GetLastPenContactEvent() { }

		[Address(RVA = "0x1AA19A0", Offset = "0x1AA19A0", Length = "0xC")]
		[Token(Token = "0x60000C8")]
		public override bool GetMouseButton(int button) { }

		[Address(RVA = "0x1AA19AC", Offset = "0x1AA19AC", Length = "0xC")]
		[Token(Token = "0x60000C9")]
		public override bool GetMouseButtonDown(int button) { }

		[Address(RVA = "0x1AA19B8", Offset = "0x1AA19B8", Length = "0xC")]
		[Token(Token = "0x60000CA")]
		public override bool GetMouseButtonUp(int button) { }

		[Address(RVA = "0x1AA1960", Offset = "0x1AA1960", Length = "0x38")]
		[Token(Token = "0x60000C6")]
		public override Touch GetTouch(int index) { }

	}

	[Token(Token = "0x2000029")]
	public interface ITime
	{

		[Token(Token = "0x17000040")]
		public RationalTime timeAsRational
		{
			[Token(Token = "0x60000CE")]
			 get { } //Length: 0
		}

		[Token(Token = "0x60000CE")]
		public RationalTime get_timeAsRational() { }

	}

	[Token(Token = "0x200002A")]
	private class Time : ITime
	{

		[Token(Token = "0x17000041")]
		public override RationalTime timeAsRational
		{
			[Address(RVA = "0x1AA19D4", Offset = "0x1AA19D4", Length = "0x8")]
			[Token(Token = "0x60000CF")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x1A9E5DC", Offset = "0x1A9E5DC", Length = "0x8")]
		[Token(Token = "0x60000D0")]
		public Time() { }

		[Address(RVA = "0x1AA19D4", Offset = "0x1AA19D4", Length = "0x8")]
		[Token(Token = "0x60000CF")]
		public override RationalTime get_timeAsRational() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000B6")]
	private InputEventPartialProvider _inputEventPartialProvider; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000B7")]
	private string _compositionString; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000B8")]
	private Configuration _configuration; //Field offset: 0x20
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40000B9")]
	private IInput _input; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40000BA")]
	private ITime _time; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40000BB")]
	private NavigationEventRepeatHelper _navigationEventRepeatHelper; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40000BC")]
	private PointerState _mouseState; //Field offset: 0x70
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40000BD")]
	private bool _isPenPresent; //Field offset: 0x98
	[FieldOffset(Offset = "0x99")]
	[Token(Token = "0x40000BE")]
	private bool _seenAtLeastOnePenPosition; //Field offset: 0x99
	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x40000BF")]
	private Vector2 _lastSeenPenPositionForDetection; //Field offset: 0x9C
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40000C0")]
	private PointerState _penState; //Field offset: 0xA8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x40000C1")]
	private PenData _lastPenData; //Field offset: 0xD0
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x40000C2")]
	private Dictionary<Int32, Int32> _touchFingerIdToFingerIndex; //Field offset: 0xF8
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x40000C3")]
	private int _touchNextFingerIndex; //Field offset: 0x100
	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x40000C4")]
	private PointerState _touchState; //Field offset: 0x108

	[Token(Token = "0x17000031")]
	private EventModifiers _eventModifiers
	{
		[Address(RVA = "0x1A9E4D0", Offset = "0x1A9E4D0", Length = "0x18")]
		[Token(Token = "0x600008D")]
		private get { } //Length: 24
	}

	[Address(RVA = "0x1A9CE38", Offset = "0x1A9CE38", Length = "0x148")]
	[Token(Token = "0x600008E")]
	public InputManagerProvider() { }

	[Address(RVA = "0x1AA0B94", Offset = "0x1AA0B94", Length = "0x78")]
	[Token(Token = "0x60000A5")]
	internal static Vector2 AzimuthAndAlitutudeToTilt(float altitude, float azimuth) { }

	[Address(RVA = "0x1AA01FC", Offset = "0x1AA01FC", Length = "0x190")]
	[Token(Token = "0x600009B")]
	private void CheckIfIMEChanged(DiscreteTime currentTime) { }

	[Address(RVA = "0x1A9F898", Offset = "0x1A9F898", Length = "0x640")]
	[Token(Token = "0x6000096")]
	private void CheckMouseEvents(DiscreteTime currentTime, bool muted = false) { }

	[Address(RVA = "0x1A9FED8", Offset = "0x1A9FED8", Length = "0x324")]
	[Token(Token = "0x6000097")]
	private void CheckMouseScroll(DiscreteTime currentTime) { }

	[Address(RVA = "0x1A9F4F8", Offset = "0x1A9F4F8", Length = "0x3A0")]
	[Token(Token = "0x6000095")]
	private bool CheckPenEvent(DiscreteTime currentTime, in PenData currentPenData) { }

	[Address(RVA = "0x1A9EEEC", Offset = "0x1A9EEEC", Length = "0x60C")]
	[Token(Token = "0x6000092")]
	private bool CheckTouchEvents(DiscreteTime currentTime) { }

	[Address(RVA = "0x1A9EDF0", Offset = "0x1A9EDF0", Length = "0xFC")]
	[Token(Token = "0x6000093")]
	private void DetectPen() { }

	[Address(RVA = "0x1AA038C", Offset = "0x1AA038C", Length = "0x1E4")]
	[Token(Token = "0x600009A")]
	private void DirectionNavigation(DiscreteTime currentTime) { }

	[Address(RVA = "0x1A9E4D0", Offset = "0x1A9E4D0", Length = "0x18")]
	[Token(Token = "0x600008D")]
	private EventModifiers get__eventModifiers() { }

	[Address(RVA = "0x1AA0F24", Offset = "0x1AA0F24", Length = "0x34")]
	[Token(Token = "0x600009D")]
	private EventSource GetEventSourceFromPressedKey() { }

	[Address(RVA = "0x1A9E720", Offset = "0x1A9E720", Length = "0x26C")]
	[Token(Token = "0x600008F")]
	public override void Initialize() { }

	[Address(RVA = "0x1AA1528", Offset = "0x1AA1528", Length = "0x140")]
	[Token(Token = "0x60000A0")]
	private float InputManagerGetAxisRawOrDefault(string axisName) { }

	[Address(RVA = "0x1AA0DE0", Offset = "0x1AA0DE0", Length = "0x144")]
	[Token(Token = "0x60000A1")]
	private bool InputManagerGetButtonDownOrDefault(string axisName) { }

	[Address(RVA = "0x1AA1450", Offset = "0x1AA1450", Length = "0xD8")]
	[Token(Token = "0x600009E")]
	private bool InputManagerJoystickWasPressed() { }

	[Address(RVA = "0x1AA1378", Offset = "0x1AA1378", Length = "0xD8")]
	[Token(Token = "0x600009F")]
	private bool InputManagerKeyboardWasPressed() { }

	[Address(RVA = "0x1AA08B8", Offset = "0x1AA08B8", Length = "0xFC")]
	[Token(Token = "0x60000A7")]
	private static Vector2 MultiDisplayBottomLeftToPanelPosition(Vector2 position, out int targetDisplay) { }

	[Address(RVA = "0x1AA1668", Offset = "0x1AA1668", Length = "0x164")]
	[Token(Token = "0x60000A8")]
	private static Vector2 MultiDisplayToLocalScreenPosition(Vector2 position, out Nullable<Int32>& targetDisplay) { }

	[Address(RVA = "0x1AA0748", Offset = "0x1AA0748", Length = "0x170")]
	[Token(Token = "0x6000098")]
	private void NextPreviousNavigation(DiscreteTime currentTime) { }

	[Address(RVA = "0x1AA11EC", Offset = "0x1AA11EC", Length = "0x18C")]
	[Token(Token = "0x600009C")]
	public override void OnFocusChanged(bool focus) { }

	[Address(RVA = "0x1AA0C0C", Offset = "0x1AA0C0C", Length = "0x1C")]
	[Token(Token = "0x6000094")]
	private static Button PenStatusToButton(PenStatus status) { }

	[Address(RVA = "0x1AA0F58", Offset = "0x1AA0F58", Length = "0x108")]
	[Token(Token = "0x60000A2")]
	private ValueTuple<Vector2, Boolean> ReadCurrentNavigationMoveVector() { }

	[Address(RVA = "0x1AA09B4", Offset = "0x1AA09B4", Length = "0x8")]
	[Token(Token = "0x60000AA")]
	private static Vector2 ScreenBottomLeftToPanelDelta(Vector2 delta) { }

	[Address(RVA = "0x1AA17CC", Offset = "0x1AA17CC", Length = "0xE4")]
	[Token(Token = "0x60000A9")]
	private static Vector2 ScreenBottomLeftToPanelPosition(Vector2 position, int targetDisplay) { }

	[Address(RVA = "0x1A9EA58", Offset = "0x1A9EA58", Length = "0x4")]
	[Token(Token = "0x6000090")]
	public override void Shutdown() { }

	[Address(RVA = "0x1AA0570", Offset = "0x1AA0570", Length = "0x1D8")]
	[Token(Token = "0x6000099")]
	private void SubmitCancelNavigation(DiscreteTime currentTime) { }

	[Address(RVA = "0x1A9B030", Offset = "0x1A9B030", Length = "0x3C")]
	[Token(Token = "0x60000A6")]
	internal static float TiltToAltitude(Vector2 tilt) { }

	[Address(RVA = "0x1A9AF4C", Offset = "0x1A9AF4C", Length = "0xA8")]
	[Token(Token = "0x60000A4")]
	internal static float TiltToAzimuth(Vector2 tilt) { }

	[Address(RVA = "0x1AA11C8", Offset = "0x1AA11C8", Length = "0x24")]
	[Token(Token = "0x60000A3")]
	private IMECompositionEvent ToIMECompositionEvent(DiscreteTime currentTime, string compositionString) { }

	[Address(RVA = "0x1A9EA5C", Offset = "0x1A9EA5C", Length = "0x394")]
	[Token(Token = "0x6000091")]
	public override void Update() { }

}

