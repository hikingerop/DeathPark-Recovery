namespace UnityEngine.UIElements;

[Token(Token = "0x2000181")]
internal class DefaultEventSystem
{
	[CompilerGenerated]
	[Token(Token = "0x200018C")]
	private sealed class <>c
	{
		[Token(Token = "0x400078E")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1C759E8", Offset = "0x1C759E8", Length = "0x5C")]
		[Token(Token = "0x6000BDD")]
		private static <>c() { }

		[Address(RVA = "0x1C75A44", Offset = "0x1C75A44", Length = "0x8")]
		[Token(Token = "0x6000BDE")]
		public <>c() { }

		[Address(RVA = "0x1C75A4C", Offset = "0x1C75A4C", Length = "0x8")]
		[Token(Token = "0x6000BDF")]
		internal bool <.cctor>b__48_0() { }

	}

	[Token(Token = "0x200018B")]
	public struct FocusBasedEventSequenceContext : IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400078D")]
		private DefaultEventSystem es; //Field offset: 0x0

		[Address(RVA = "0x1C700C4", Offset = "0x1C700C4", Length = "0x48")]
		[Token(Token = "0x6000BDB")]
		public FocusBasedEventSequenceContext(DefaultEventSystem es) { }

		[Address(RVA = "0x1C71F60", Offset = "0x1C71F60", Length = "0x18")]
		[Token(Token = "0x6000BDC")]
		public override void Dispose() { }

	}

	[Token(Token = "0x2000182")]
	private class InputForUIProcessor
	{
		[CompilerGenerated]
		[Token(Token = "0x2000183")]
		private sealed class <>c
		{
			[Token(Token = "0x4000760")]
			public static readonly <>c <>9; //Field offset: 0x0
			[Token(Token = "0x4000761")]
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"pointerEvent", "pointerId", "deltaTime"})]
			public static Func<Vector3, Vector3, ValueTuple`3<PointerEvent, Int32, Single>, EventBase> <>9__9_0; //Field offset: 0x8
			[Token(Token = "0x4000762")]
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"pointerEvent", "pointerId", "deltaTime"})]
			public static Func<Vector3, Vector3, ValueTuple`3<PointerEvent, Int32, Single>, EventBase> <>9__9_1; //Field offset: 0x10
			[Token(Token = "0x4000763")]
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"pointerEvent", "pointerId", "deltaTime"})]
			public static Func<Vector3, Vector3, ValueTuple`3<PointerEvent, Int32, Single>, EventBase> <>9__9_2; //Field offset: 0x18
			[Token(Token = "0x4000764")]
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"pointerEvent", "pointerId", "deltaTime"})]
			public static Func<Vector3, Vector3, ValueTuple`3<PointerEvent, Int32, Single>, EventBase> <>9__9_3; //Field offset: 0x20
			[Token(Token = "0x4000765")]
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"modifiers", "scrollDelta"})]
			public static Func<Vector3, Vector3, ValueTuple`2<EventModifiers, Vector2>, EventBase> <>9__9_4; //Field offset: 0x28
			[Token(Token = "0x4000766")]
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"move", "deviceType", "mod"})]
			public static Func<ValueTuple`3<Vector2, NavigationDeviceType, EventModifiers>, EventBase> <>9__10_2; //Field offset: 0x30
			[Token(Token = "0x4000767")]
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"direction", "deviceType", "mod"})]
			public static Func<ValueTuple`3<Direction, NavigationDeviceType, EventModifiers>, EventBase> <>9__10_3; //Field offset: 0x38
			[Token(Token = "0x4000768")]
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"deviceType", "mod"})]
			public static Func<ValueTuple`2<NavigationDeviceType, EventModifiers>, EventBase> <>9__10_0; //Field offset: 0x40
			[Token(Token = "0x4000769")]
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"deviceType", "mod"})]
			public static Func<ValueTuple`2<NavigationDeviceType, EventModifiers>, EventBase> <>9__10_1; //Field offset: 0x48
			[Token(Token = "0x400076A")]
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"modifiers", "keyCode"})]
			public static Func<ValueTuple`2<EventModifiers, KeyCode>, EventBase> <>9__11_0; //Field offset: 0x50
			[Token(Token = "0x400076B")]
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"modifiers", "keyCode"})]
			public static Func<ValueTuple`2<EventModifiers, KeyCode>, EventBase> <>9__11_1; //Field offset: 0x58
			[Token(Token = "0x400076C")]
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"modifiers", "character"})]
			public static Func<ValueTuple`2<EventModifiers, Char>, EventBase> <>9__12_0; //Field offset: 0x60

			[Address(RVA = "0x1C72040", Offset = "0x1C72040", Length = "0x5C")]
			[Token(Token = "0x6000B84")]
			private static <>c() { }

			[Address(RVA = "0x1C7209C", Offset = "0x1C7209C", Length = "0x8")]
			[Token(Token = "0x6000B85")]
			public <>c() { }

			[Address(RVA = "0x1C72528", Offset = "0x1C72528", Length = "0x50")]
			[Token(Token = "0x6000B8F")]
			internal EventBase <ProcessKeyEvent>b__11_0(ValueTuple<EventModifiers, KeyCode> t) { }

			[Address(RVA = "0x1C72578", Offset = "0x1C72578", Length = "0x50")]
			[Token(Token = "0x6000B90")]
			internal EventBase <ProcessKeyEvent>b__11_1(ValueTuple<EventModifiers, KeyCode> t) { }

			[Address(RVA = "0x1C72490", Offset = "0x1C72490", Length = "0x4C")]
			[Token(Token = "0x6000B8D")]
			internal EventBase <ProcessNavigationEvent>b__10_0(ValueTuple<NavigationDeviceType, EventModifiers> t) { }

			[Address(RVA = "0x1C724DC", Offset = "0x1C724DC", Length = "0x4C")]
			[Token(Token = "0x6000B8E")]
			internal EventBase <ProcessNavigationEvent>b__10_1(ValueTuple<NavigationDeviceType, EventModifiers> t) { }

			[Address(RVA = "0x1C723B0", Offset = "0x1C723B0", Length = "0x74")]
			[Token(Token = "0x6000B8B")]
			internal EventBase <ProcessNavigationEvent>b__10_2(ValueTuple<Vector2, NavigationDeviceType, EventModifiers> t) { }

			[Address(RVA = "0x1C72424", Offset = "0x1C72424", Length = "0x6C")]
			[Token(Token = "0x6000B8C")]
			internal EventBase <ProcessNavigationEvent>b__10_3(ValueTuple<Direction, NavigationDeviceType, EventModifiers> t) { }

			[Address(RVA = "0x1C720A4", Offset = "0x1C720A4", Length = "0x9C")]
			[Token(Token = "0x6000B86")]
			internal EventBase <ProcessPointerEvent>b__9_0(Vector3 panelPosition, Vector3 panelDelta, ValueTuple<PointerEvent, Int32, Single> t) { }

			[Address(RVA = "0x1C72140", Offset = "0x1C72140", Length = "0x9C")]
			[Token(Token = "0x6000B87")]
			internal EventBase <ProcessPointerEvent>b__9_1(Vector3 panelPosition, Vector3 panelDelta, ValueTuple<PointerEvent, Int32, Single> t) { }

			[Address(RVA = "0x1C721DC", Offset = "0x1C721DC", Length = "0x9C")]
			[Token(Token = "0x6000B88")]
			internal EventBase <ProcessPointerEvent>b__9_2(Vector3 panelPosition, Vector3 panelDelta, ValueTuple<PointerEvent, Int32, Single> t) { }

			[Address(RVA = "0x1C72278", Offset = "0x1C72278", Length = "0x9C")]
			[Token(Token = "0x6000B89")]
			internal EventBase <ProcessPointerEvent>b__9_3(Vector3 panelPosition, Vector3 panelDelta, ValueTuple<PointerEvent, Int32, Single> t) { }

			[Address(RVA = "0x1C72314", Offset = "0x1C72314", Length = "0x9C")]
			[Token(Token = "0x6000B8A")]
			internal EventBase <ProcessPointerEvent>b__9_4(Vector3 panelPosition, Vector3 _, ValueTuple<EventModifiers, Vector2> t) { }

			[Address(RVA = "0x1C725C8", Offset = "0x1C725C8", Length = "0x50")]
			[Token(Token = "0x6000B91")]
			internal EventBase <ProcessTextInputEvent>b__12_0(ValueTuple<EventModifiers, Char> t) { }

		}

		[CompilerGenerated]
		[Token(Token = "0x2000184")]
		private sealed class <>c__DisplayClass14_0
		{
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400076D")]
			public IMECompositionEvent compositionEvent; //Field offset: 0x10

			[Address(RVA = "0x1C72038", Offset = "0x1C72038", Length = "0x8")]
			[Token(Token = "0x6000B92")]
			public <>c__DisplayClass14_0() { }

			[Address(RVA = "0x1C72618", Offset = "0x1C72618", Length = "0x5C")]
			[Token(Token = "0x6000B93")]
			internal EventBase <ProcessIMECompositionEvent>b__0(int _) { }

		}

		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400075C")]
		private readonly DefaultEventSystem m_EventSystem; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400075D")]
		private DiscreteTime m_LastPointerTimestamp; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400075E")]
		private DiscreteTime m_NextPointerTimestamp; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400075F")]
		private readonly Queue<Event> m_EventList; //Field offset: 0x28

		[Address(RVA = "0x1C6FD98", Offset = "0x1C6FD98", Length = "0xC8")]
		[Token(Token = "0x6000B7A")]
		public InputForUIProcessor(DefaultEventSystem eventSystem) { }

		[Address(RVA = "0x1C71F78", Offset = "0x1C71F78", Length = "0xC0")]
		[Token(Token = "0x6000B7D")]
		private EventModifiers GetModifiers(EventModifiers eventModifiers) { }

		[Address(RVA = "0x1C709F4", Offset = "0x1C709F4", Length = "0xB4")]
		[Token(Token = "0x6000B7B")]
		public bool OnEvent(in Event ev) { }

		[Address(RVA = "0x1C719CC", Offset = "0x1C719CC", Length = "0x80")]
		[Token(Token = "0x6000B82")]
		private void ProcessCommandEvent(CommandEvent commandEvent) { }

		[Address(RVA = "0x1C71894", Offset = "0x1C71894", Length = "0x138")]
		[Token(Token = "0x6000B83")]
		private void ProcessIMECompositionEvent(IMECompositionEvent compositionEvent) { }

		[Address(RVA = "0x1C6F3E0", Offset = "0x1C6F3E0", Length = "0x7AC")]
		[Token(Token = "0x6000B7C")]
		public void ProcessInputForUIEvents() { }

		[Address(RVA = "0x1C71474", Offset = "0x1C71474", Length = "0x27C")]
		[Token(Token = "0x6000B80")]
		private void ProcessKeyEvent(KeyEvent keyEvent) { }

		[Address(RVA = "0x1C71A4C", Offset = "0x1C71A4C", Length = "0x514")]
		[Token(Token = "0x6000B7F")]
		private void ProcessNavigationEvent(NavigationEvent navigationEvent) { }

		[Address(RVA = "0x1C70AA8", Offset = "0x1C70AA8", Length = "0x9CC")]
		[Token(Token = "0x6000B7E")]
		private void ProcessPointerEvent(PointerEvent pointerEvent) { }

		[Address(RVA = "0x1C716F0", Offset = "0x1C716F0", Length = "0x1A4")]
		[Token(Token = "0x6000B81")]
		private void ProcessTextInputEvent(TextInputEvent textInputEvent) { }

	}

	[Token(Token = "0x2000185")]
	public class LegacyInputProcessor
	{
		[CompilerGenerated]
		[Token(Token = "0x2000189")]
		private sealed class <>c
		{
			[Token(Token = "0x400077D")]
			public static readonly <>c <>9; //Field offset: 0x0
			[Token(Token = "0x400077E")]
			public static Func<Event, EventBase> <>9__26_0; //Field offset: 0x8
			[Token(Token = "0x400077F")]
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"modifiers", "scrollDelta"})]
			public static Func<Vector3, Vector3, ValueTuple`2<EventModifiers, Vector2>, EventBase> <>9__26_1; //Field offset: 0x10
			[Token(Token = "0x4000780")]
			public static Func<Vector3, Vector3, Event, EventBase> <>9__26_2; //Field offset: 0x18
			[Token(Token = "0x4000781")]
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"modifiers", "targetDisplay"})]
			public static Func<Vector3, Vector3, ValueTuple`2<EventModifiers, Nullable`1<Int32>>, EventBase> <>9__27_0; //Field offset: 0x20
			[Token(Token = "0x4000782")]
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"button", "clickCount", "modifiers", "targetDisplay"})]
			public static Func<Vector3, Vector3, ValueTuple`4<Int32, Int32, EventModifiers, Nullable`1<Int32>>, EventBase> <>9__27_1; //Field offset: 0x28
			[Token(Token = "0x4000783")]
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"button", "clickCount", "modifiers", "targetDisplay"})]
			public static Func<Vector3, Vector3, ValueTuple`4<Int32, Int32, EventModifiers, Nullable`1<Int32>>, EventBase> <>9__27_2; //Field offset: 0x30
			[Token(Token = "0x4000784")]
			public static Func<LegacyInputProcessor, EventBase> <>9__28_0; //Field offset: 0x38
			[Token(Token = "0x4000785")]
			public static Func<LegacyInputProcessor, EventBase> <>9__28_1; //Field offset: 0x40
			[Token(Token = "0x4000786")]
			public static Func<LegacyInputProcessor, EventBase> <>9__28_2; //Field offset: 0x48
			[Token(Token = "0x4000787")]
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"touch", "targetDisplay"})]
			public static Func<Vector3, Vector3, ValueTuple`2<Touch, Nullable`1<Int32>>, EventBase> <>9__29_0; //Field offset: 0x50
			[Token(Token = "0x4000788")]
			public static Func<Vector3, Vector3, PenData, EventBase> <>9__30_0; //Field offset: 0x58
			[Token(Token = "0x4000789")]
			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"direction", "modifiers", "input"})]
			public static Func<ValueTuple`3<Direction, EventModifiers, IInput>, EventBase> <>9__37_0; //Field offset: 0x60

			[Address(RVA = "0x1C74F2C", Offset = "0x1C74F2C", Length = "0x5C")]
			[Token(Token = "0x6000BCD")]
			private static <>c() { }

			[Address(RVA = "0x1C74F88", Offset = "0x1C74F88", Length = "0x8")]
			[Token(Token = "0x6000BCE")]
			public <>c() { }

			[Address(RVA = "0x1C7512C", Offset = "0x1C7512C", Length = "0x138")]
			[Token(Token = "0x6000BD2")]
			internal EventBase <ProcessMouseEvents>b__27_0(Vector3 panelPosition, Vector3 panelDelta, ValueTuple<EventModifiers, Nullable`1<Int32>> t) { }

			[Address(RVA = "0x1C75264", Offset = "0x1C75264", Length = "0x11C")]
			[Token(Token = "0x6000BD3")]
			internal EventBase <ProcessMouseEvents>b__27_1(Vector3 panelPosition, Vector3 panelDelta, ValueTuple<Int32, Int32, EventModifiers, Nullable`1<Int32>> t) { }

			[Address(RVA = "0x1C75380", Offset = "0x1C75380", Length = "0x11C")]
			[Token(Token = "0x6000BD4")]
			internal EventBase <ProcessMouseEvents>b__27_2(Vector3 panelPosition, Vector3 panelDelta, ValueTuple<Int32, Int32, EventModifiers, Nullable`1<Int32>> t) { }

			[Address(RVA = "0x1C7585C", Offset = "0x1C7585C", Length = "0xA0")]
			[Token(Token = "0x6000BD9")]
			internal EventBase <ProcessPenEvents>b__30_0(Vector3 panelPosition, Vector3 panelDelta, PenData _pen) { }

			[Address(RVA = "0x1C758FC", Offset = "0x1C758FC", Length = "0xEC")]
			[Token(Token = "0x6000BDA")]
			internal EventBase <ProcessTabEvent>b__37_0(ValueTuple<Direction, EventModifiers, IInput> t) { }

			[Address(RVA = "0x1C75700", Offset = "0x1C75700", Length = "0x15C")]
			[Token(Token = "0x6000BD8")]
			internal EventBase <ProcessTouchEvents>b__29_0(Vector3 panelPosition, Vector3 panelDelta, ValueTuple<Touch, Nullable`1<Int32>> t) { }

			[Address(RVA = "0x1C74F90", Offset = "0x1C74F90", Length = "0x58")]
			[Token(Token = "0x6000BCF")]
			internal EventBase <SendIMGUIEvents>b__26_0(Event e) { }

			[Address(RVA = "0x1C74FE8", Offset = "0x1C74FE8", Length = "0x9C")]
			[Token(Token = "0x6000BD0")]
			internal EventBase <SendIMGUIEvents>b__26_1(Vector3 panelPosition, Vector3 _, ValueTuple<EventModifiers, Vector2> t) { }

			[Address(RVA = "0x1C75084", Offset = "0x1C75084", Length = "0xA8")]
			[Token(Token = "0x6000BD1")]
			internal EventBase <SendIMGUIEvents>b__26_2(Vector3 panelPosition, Vector3 panelDelta, Event evt) { }

			[Address(RVA = "0x1C7549C", Offset = "0x1C7549C", Length = "0x94")]
			[Token(Token = "0x6000BD5")]
			internal EventBase <SendInputEvents>b__28_0(LegacyInputProcessor self) { }

			[Address(RVA = "0x1C75530", Offset = "0x1C75530", Length = "0xE8")]
			[Token(Token = "0x6000BD6")]
			internal EventBase <SendInputEvents>b__28_1(LegacyInputProcessor self) { }

			[Address(RVA = "0x1C75618", Offset = "0x1C75618", Length = "0xE8")]
			[Token(Token = "0x6000BD7")]
			internal EventBase <SendInputEvents>b__28_2(LegacyInputProcessor self) { }

		}

		[Token(Token = "0x2000186")]
		public interface IInput
		{

			[Token(Token = "0x17000208")]
			public bool anyKey
			{
				[Token(Token = "0x6000BAC")]
				 get { } //Length: 0
			}

			[Token(Token = "0x1700020A")]
			public float doubleClickTime
			{
				[Token(Token = "0x6000BAE")]
				 get { } //Length: 0
			}

			[Token(Token = "0x17000207")]
			public int mouseButtonCount
			{
				[Token(Token = "0x6000BAB")]
				 get { } //Length: 0
			}

			[Token(Token = "0x17000206")]
			public Vector3 mousePosition
			{
				[Token(Token = "0x6000BAA")]
				 get { } //Length: 0
			}

			[Token(Token = "0x17000205")]
			public bool mousePresent
			{
				[Token(Token = "0x6000BA7")]
				 get { } //Length: 0
			}

			[Token(Token = "0x17000204")]
			public int touchCount
			{
				[Token(Token = "0x6000BA5")]
				 get { } //Length: 0
			}

			[Token(Token = "0x17000209")]
			public float unscaledTime
			{
				[Token(Token = "0x6000BAD")]
				 get { } //Length: 0
			}

			[Token(Token = "0x6000BA3")]
			public void ClearLastPenContactEvent() { }

			[Token(Token = "0x6000BAC")]
			public bool get_anyKey() { }

			[Token(Token = "0x6000BAE")]
			public float get_doubleClickTime() { }

			[Token(Token = "0x6000BAB")]
			public int get_mouseButtonCount() { }

			[Token(Token = "0x6000BAA")]
			public Vector3 get_mousePosition() { }

			[Token(Token = "0x6000BA7")]
			public bool get_mousePresent() { }

			[Token(Token = "0x6000BA5")]
			public int get_touchCount() { }

			[Token(Token = "0x6000BAD")]
			public float get_unscaledTime() { }

			[Token(Token = "0x6000BA2")]
			public float GetAxisRaw(string axis) { }

			[Token(Token = "0x6000BA1")]
			public bool GetButtonDown(string button) { }

			[Token(Token = "0x6000BA4")]
			public PenData GetLastPenContactEvent() { }

			[Token(Token = "0x6000BA8")]
			public bool GetMouseButtonDown(int button) { }

			[Token(Token = "0x6000BA9")]
			public bool GetMouseButtonUp(int button) { }

			[Token(Token = "0x6000BA6")]
			public Touch GetTouch(int index) { }

		}

		[Token(Token = "0x2000187")]
		private class Input : IInput
		{

			[Token(Token = "0x1700020F")]
			public override bool anyKey
			{
				[Address(RVA = "0x1C74E6C", Offset = "0x1C74E6C", Length = "0x8")]
				[Token(Token = "0x6000BBA")]
				 get { } //Length: 8
			}

			[Token(Token = "0x17000211")]
			public override float doubleClickTime
			{
				[Address(RVA = "0x1C74E7C", Offset = "0x1C74E7C", Length = "0x24")]
				[Token(Token = "0x6000BBC")]
				 get { } //Length: 36
			}

			[Token(Token = "0x1700020E")]
			public override int mouseButtonCount
			{
				[Address(RVA = "0x1C74E64", Offset = "0x1C74E64", Length = "0x8")]
				[Token(Token = "0x6000BB9")]
				 get { } //Length: 8
			}

			[Token(Token = "0x1700020D")]
			public override Vector3 mousePosition
			{
				[Address(RVA = "0x1C74E5C", Offset = "0x1C74E5C", Length = "0x8")]
				[Token(Token = "0x6000BB8")]
				 get { } //Length: 8
			}

			[Token(Token = "0x1700020C")]
			public override bool mousePresent
			{
				[Address(RVA = "0x1C74E3C", Offset = "0x1C74E3C", Length = "0x8")]
				[Token(Token = "0x6000BB5")]
				 get { } //Length: 8
			}

			[Token(Token = "0x1700020B")]
			public override int touchCount
			{
				[Address(RVA = "0x1C74DFC", Offset = "0x1C74DFC", Length = "0x8")]
				[Token(Token = "0x6000BB3")]
				 get { } //Length: 8
			}

			[Token(Token = "0x17000210")]
			public override float unscaledTime
			{
				[Address(RVA = "0x1C74E74", Offset = "0x1C74E74", Length = "0x8")]
				[Token(Token = "0x6000BBB")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1C72844", Offset = "0x1C72844", Length = "0x8")]
			[Token(Token = "0x6000BBD")]
			public Input() { }

			[Address(RVA = "0x1C74DBC", Offset = "0x1C74DBC", Length = "0x8")]
			[Token(Token = "0x6000BB1")]
			public override void ClearLastPenContactEvent() { }

			[Address(RVA = "0x1C74E6C", Offset = "0x1C74E6C", Length = "0x8")]
			[Token(Token = "0x6000BBA")]
			public override bool get_anyKey() { }

			[Address(RVA = "0x1C74E7C", Offset = "0x1C74E7C", Length = "0x24")]
			[Token(Token = "0x6000BBC")]
			public override float get_doubleClickTime() { }

			[Address(RVA = "0x1C74E64", Offset = "0x1C74E64", Length = "0x8")]
			[Token(Token = "0x6000BB9")]
			public override int get_mouseButtonCount() { }

			[Address(RVA = "0x1C74E5C", Offset = "0x1C74E5C", Length = "0x8")]
			[Token(Token = "0x6000BB8")]
			public override Vector3 get_mousePosition() { }

			[Address(RVA = "0x1C74E3C", Offset = "0x1C74E3C", Length = "0x8")]
			[Token(Token = "0x6000BB5")]
			public override bool get_mousePresent() { }

			[Address(RVA = "0x1C74DFC", Offset = "0x1C74DFC", Length = "0x8")]
			[Token(Token = "0x6000BB3")]
			public override int get_touchCount() { }

			[Address(RVA = "0x1C74E74", Offset = "0x1C74E74", Length = "0x8")]
			[Token(Token = "0x6000BBB")]
			public override float get_unscaledTime() { }

			[Address(RVA = "0x1C74DB0", Offset = "0x1C74DB0", Length = "0xC")]
			[Token(Token = "0x6000BB0")]
			public override float GetAxisRaw(string axis) { }

			[Address(RVA = "0x1C74DA4", Offset = "0x1C74DA4", Length = "0xC")]
			[Token(Token = "0x6000BAF")]
			public override bool GetButtonDown(string button) { }

			[Address(RVA = "0x1C74DC4", Offset = "0x1C74DC4", Length = "0x38")]
			[Token(Token = "0x6000BB2")]
			public override PenData GetLastPenContactEvent() { }

			[Address(RVA = "0x1C74E44", Offset = "0x1C74E44", Length = "0xC")]
			[Token(Token = "0x6000BB6")]
			public override bool GetMouseButtonDown(int button) { }

			[Address(RVA = "0x1C74E50", Offset = "0x1C74E50", Length = "0xC")]
			[Token(Token = "0x6000BB7")]
			public override bool GetMouseButtonUp(int button) { }

			[Address(RVA = "0x1C74E04", Offset = "0x1C74E04", Length = "0x38")]
			[Token(Token = "0x6000BB4")]
			public override Touch GetTouch(int index) { }

		}

		[Token(Token = "0x2000188")]
		private class NoInput : IInput
		{

			[Token(Token = "0x17000216")]
			public override bool anyKey
			{
				[Address(RVA = "0x1C74F10", Offset = "0x1C74F10", Length = "0x8")]
				[Token(Token = "0x6000BC9")]
				 get { } //Length: 8
			}

			[Token(Token = "0x17000218")]
			public override float doubleClickTime
			{
				[Address(RVA = "0x1C74F20", Offset = "0x1C74F20", Length = "0xC")]
				[Token(Token = "0x6000BCB")]
				 get { } //Length: 12
			}

			[Token(Token = "0x17000215")]
			public override int mouseButtonCount
			{
				[Address(RVA = "0x1C74F08", Offset = "0x1C74F08", Length = "0x8")]
				[Token(Token = "0x6000BC8")]
				 get { } //Length: 8
			}

			[Token(Token = "0x17000214")]
			public override Vector3 mousePosition
			{
				[Address(RVA = "0x1C74EF8", Offset = "0x1C74EF8", Length = "0x10")]
				[Token(Token = "0x6000BC7")]
				 get { } //Length: 16
			}

			[Token(Token = "0x17000213")]
			public override bool mousePresent
			{
				[Address(RVA = "0x1C74EE0", Offset = "0x1C74EE0", Length = "0x8")]
				[Token(Token = "0x6000BC4")]
				 get { } //Length: 8
			}

			[Token(Token = "0x17000212")]
			public override int touchCount
			{
				[Address(RVA = "0x1C74EB0", Offset = "0x1C74EB0", Length = "0x8")]
				[Token(Token = "0x6000BC0")]
				 get { } //Length: 8
			}

			[Token(Token = "0x17000217")]
			public override float unscaledTime
			{
				[Address(RVA = "0x1C74F18", Offset = "0x1C74F18", Length = "0x8")]
				[Token(Token = "0x6000BCA")]
				 get { } //Length: 8
			}

			[Address(RVA = "0x1C7284C", Offset = "0x1C7284C", Length = "0x8")]
			[Token(Token = "0x6000BCC")]
			public NoInput() { }

			[Address(RVA = "0x1C74ECC", Offset = "0x1C74ECC", Length = "0x4")]
			[Token(Token = "0x6000BC2")]
			public override void ClearLastPenContactEvent() { }

			[Address(RVA = "0x1C74F10", Offset = "0x1C74F10", Length = "0x8")]
			[Token(Token = "0x6000BC9")]
			public override bool get_anyKey() { }

			[Address(RVA = "0x1C74F20", Offset = "0x1C74F20", Length = "0xC")]
			[Token(Token = "0x6000BCB")]
			public override float get_doubleClickTime() { }

			[Address(RVA = "0x1C74F08", Offset = "0x1C74F08", Length = "0x8")]
			[Token(Token = "0x6000BC8")]
			public override int get_mouseButtonCount() { }

			[Address(RVA = "0x1C74EF8", Offset = "0x1C74EF8", Length = "0x10")]
			[Token(Token = "0x6000BC7")]
			public override Vector3 get_mousePosition() { }

			[Address(RVA = "0x1C74EE0", Offset = "0x1C74EE0", Length = "0x8")]
			[Token(Token = "0x6000BC4")]
			public override bool get_mousePresent() { }

			[Address(RVA = "0x1C74EB0", Offset = "0x1C74EB0", Length = "0x8")]
			[Token(Token = "0x6000BC0")]
			public override int get_touchCount() { }

			[Address(RVA = "0x1C74F18", Offset = "0x1C74F18", Length = "0x8")]
			[Token(Token = "0x6000BCA")]
			public override float get_unscaledTime() { }

			[Address(RVA = "0x1C74EA8", Offset = "0x1C74EA8", Length = "0x8")]
			[Token(Token = "0x6000BBF")]
			public override float GetAxisRaw(string axis) { }

			[Address(RVA = "0x1C74EA0", Offset = "0x1C74EA0", Length = "0x8")]
			[Token(Token = "0x6000BBE")]
			public override bool GetButtonDown(string button) { }

			[Address(RVA = "0x1C74ED0", Offset = "0x1C74ED0", Length = "0x10")]
			[Token(Token = "0x6000BC3")]
			public override PenData GetLastPenContactEvent() { }

			[Address(RVA = "0x1C74EE8", Offset = "0x1C74EE8", Length = "0x8")]
			[Token(Token = "0x6000BC5")]
			public override bool GetMouseButtonDown(int button) { }

			[Address(RVA = "0x1C74EF0", Offset = "0x1C74EF0", Length = "0x8")]
			[Token(Token = "0x6000BC6")]
			public override bool GetMouseButtonUp(int button) { }

			[Address(RVA = "0x1C74EB8", Offset = "0x1C74EB8", Length = "0x14")]
			[Token(Token = "0x6000BC1")]
			public override Touch GetTouch(int index) { }

		}

		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400076E")]
		private bool m_SendingTouchEvents; //Field offset: 0x10
		[FieldOffset(Offset = "0x11")]
		[Token(Token = "0x400076F")]
		private bool m_SendingPenEvent; //Field offset: 0x11
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000770")]
		private EventModifiers m_CurrentModifiers; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000771")]
		private int m_LastMousePressButton; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000772")]
		private float m_NextMousePressTime; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000773")]
		private int m_LastMouseClickCount; //Field offset: 0x20
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000774")]
		private Vector2 m_LastMousePosition; //Field offset: 0x24
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000775")]
		private bool m_MouseProcessedAtLeastOnce; //Field offset: 0x2C
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000776")]
		private IInput m_Input; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000777")]
		private readonly Event m_Event; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000778")]
		private readonly DefaultEventSystem m_EventSystem; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000779")]
		private int m_ConsecutiveMoveCount; //Field offset: 0x48
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x400077A")]
		private Vector2 m_LastMoveVector; //Field offset: 0x4C
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x400077B")]
		private float m_PrevActionTime; //Field offset: 0x54
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x400077C")]
		private bool m_IsMoveFromKeyboard; //Field offset: 0x58

		[Token(Token = "0x17000203")]
		public IInput input
		{
			[Address(RVA = "0x1C72680", Offset = "0x1C72680", Length = "0x24")]
			[Token(Token = "0x6000B95")]
			 get { } //Length: 36
		}

		[Token(Token = "0x17000202")]
		private EventModifiers m_CurrentPointerModifiers
		{
			[Address(RVA = "0x1C72674", Offset = "0x1C72674", Length = "0xC")]
			[Token(Token = "0x6000B94")]
			private get { } //Length: 12
		}

		[Address(RVA = "0x1C6FCE0", Offset = "0x1C6FCE0", Length = "0xB8")]
		[Token(Token = "0x6000B96")]
		public LegacyInputProcessor(DefaultEventSystem eventSystem) { }

		[Address(RVA = "0x1C72680", Offset = "0x1C72680", Length = "0x24")]
		[Token(Token = "0x6000B95")]
		public IInput get_input() { }

		[Address(RVA = "0x1C72674", Offset = "0x1C72674", Length = "0xC")]
		[Token(Token = "0x6000B94")]
		private EventModifiers get_m_CurrentPointerModifiers() { }

		[Address(RVA = "0x1C726A4", Offset = "0x1C726A4", Length = "0x1A0")]
		[Token(Token = "0x6000B97")]
		public IInput GetDefaultInput() { }

		[Address(RVA = "0x1C74AC0", Offset = "0x1C74AC0", Length = "0x2E4")]
		[Token(Token = "0x6000B9E")]
		private Vector2 GetRawMoveVector() { }

		[Address(RVA = "0x1C6FBF0", Offset = "0x1C6FBF0", Length = "0xF0")]
		[Token(Token = "0x6000B98")]
		public void ProcessLegacyInputEvents() { }

		[Address(RVA = "0x1C72FEC", Offset = "0x1C72FEC", Length = "0xA28")]
		[Token(Token = "0x6000B9A")]
		private void ProcessMouseEvents() { }

		[Address(RVA = "0x1C72854", Offset = "0x1C72854", Length = "0x2D0")]
		[Token(Token = "0x6000B9D")]
		private bool ProcessPenEvents() { }

		[Address(RVA = "0x1C74500", Offset = "0x1C74500", Length = "0x19C")]
		[Token(Token = "0x6000BA0")]
		private void ProcessTabEvent(Event e, EventModifiers modifiers) { }

		[Address(RVA = "0x1C72B24", Offset = "0x1C72B24", Length = "0x4C8")]
		[Token(Token = "0x6000B9C")]
		private bool ProcessTouchEvents() { }

		[Address(RVA = "0x1C73A14", Offset = "0x1C73A14", Length = "0x748")]
		[Token(Token = "0x6000B99")]
		private void SendIMGUIEvents() { }

		[Address(RVA = "0x1C7415C", Offset = "0x1C7415C", Length = "0x3A4")]
		[Token(Token = "0x6000B9B")]
		private void SendInputEvents() { }

		[Address(RVA = "0x1C7469C", Offset = "0x1C7469C", Length = "0x424")]
		[Token(Token = "0x6000B9F")]
		private bool ShouldSendMoveFromInput() { }

	}

	[Token(Token = "0x200018A")]
	internal enum UpdateMode
	{
		Always = 0,
		IgnoreIfAppNotFocused = 1,
	}

	[Token(Token = "0x400074F")]
	internal static Func<Boolean> IsEditorRemoteConnected; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000750")]
	private BaseRuntimePanel m_FocusedPanel; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000751")]
	private BaseRuntimePanel m_PreviousFocusedPanel; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000752")]
	private Focusable m_PreviousFocusedElement; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000753")]
	private LegacyInputProcessor m_LegacyInputProcessor; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000754")]
	private InputForUIProcessor m_InputForUIProcessor; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000755")]
	private bool m_IsInputReady; //Field offset: 0x38
	[FieldOffset(Offset = "0x39")]
	[Token(Token = "0x4000756")]
	private bool m_UseInputForUI; //Field offset: 0x39
	[FieldOffset(Offset = "0x3A")]
	[Token(Token = "0x4000757")]
	private bool m_IsInputForUIActive; //Field offset: 0x3A
	[FieldOffset(Offset = "0x3B")]
	[Token(Token = "0x4000758")]
	internal bool verbose; //Field offset: 0x3B
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000759")]
	internal bool logToGameScreen; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400075A")]
	private Label m_LogLabel; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400075B")]
	private List<String> m_LogLines; //Field offset: 0x48

	[Token(Token = "0x170001FE")]
	public BaseRuntimePanel focusedPanel
	{
		[Address(RVA = "0x1C6F2A8", Offset = "0x1C6F2A8", Length = "0x8")]
		[Token(Token = "0x6000B66")]
		 get { } //Length: 8
		[Address(RVA = "0x1C6F2B0", Offset = "0x1C6F2B0", Length = "0x50")]
		[Token(Token = "0x6000B67")]
		 set { } //Length: 80
	}

	[Token(Token = "0x17000200")]
	private InputForUIProcessor inputForUIProcessor
	{
		[Address(RVA = "0x1C6F37C", Offset = "0x1C6F37C", Length = "0x64")]
		[Token(Token = "0x6000B6A")]
		private get { } //Length: 100
	}

	[Token(Token = "0x170001FD")]
	private bool isAppFocused
	{
		[Address(RVA = "0x1C6F238", Offset = "0x1C6F238", Length = "0x50")]
		[Token(Token = "0x6000B64")]
		private get { } //Length: 80
	}

	[Token(Token = "0x17000201")]
	internal bool isInputReady
	{
		[Address(RVA = "0x1C6FE60", Offset = "0x1C6FE60", Length = "0x24")]
		[Token(Token = "0x6000B6B")]
		internal set { } //Length: 36
	}

	[Token(Token = "0x170001FF")]
	internal LegacyInputProcessor legacyInputProcessor
	{
		[Address(RVA = "0x1C6FB8C", Offset = "0x1C6FB8C", Length = "0x64")]
		[Token(Token = "0x6000B69")]
		internal get { } //Length: 100
	}

	[Address(RVA = "0x1C70930", Offset = "0x1C70930", Length = "0xC4")]
	[Token(Token = "0x6000B79")]
	private static DefaultEventSystem() { }

	[Address(RVA = "0x1C708A8", Offset = "0x1C708A8", Length = "0x88")]
	[Token(Token = "0x6000B78")]
	public DefaultEventSystem() { }

	[Address(RVA = "0x1C700A8", Offset = "0x1C700A8", Length = "0x1C")]
	[Token(Token = "0x6000B6C")]
	internal FocusBasedEventSequenceContext FocusBasedEventSequence() { }

	[Address(RVA = "0x1C6F2A8", Offset = "0x1C6F2A8", Length = "0x8")]
	[Token(Token = "0x6000B66")]
	public BaseRuntimePanel get_focusedPanel() { }

	[Address(RVA = "0x1C6F37C", Offset = "0x1C6F37C", Length = "0x64")]
	[Token(Token = "0x6000B6A")]
	private InputForUIProcessor get_inputForUIProcessor() { }

	[Address(RVA = "0x1C6F238", Offset = "0x1C6F238", Length = "0x50")]
	[Token(Token = "0x6000B64")]
	private bool get_isAppFocused() { }

	[Address(RVA = "0x1C6FB8C", Offset = "0x1C6FB8C", Length = "0x64")]
	[Token(Token = "0x6000B69")]
	internal LegacyInputProcessor get_legacyInputProcessor() { }

	[Address(RVA = "0x1C6FE84", Offset = "0x1C6FE84", Length = "0x154")]
	[Token(Token = "0x6000B6E")]
	private void InitInputProcessor() { }

	[Address(RVA = "0x1C70388", Offset = "0x1C70388", Length = "0xC0")]
	[Token(Token = "0x6000B75")]
	private void Log(object o) { }

	[Address(RVA = "0x1C70448", Offset = "0x1C70448", Length = "0x394")]
	[Token(Token = "0x6000B77")]
	private void LogToGameScreen(string s) { }

	[Address(RVA = "0x1C707DC", Offset = "0x1C707DC", Length = "0xCC")]
	[Token(Token = "0x6000B76")]
	private void LogWarning(object o) { }

	[Address(RVA = "0x1C702B4", Offset = "0x1C702B4", Length = "0xD4")]
	[Token(Token = "0x6000B74")]
	private static EventBase MakePenEvent(PenData pen, EventModifiers modifiers, int targetDisplay) { }

	[Address(RVA = "0x1C70188", Offset = "0x1C70188", Length = "0x12C")]
	[Token(Token = "0x6000B73")]
	private static EventBase MakeTouchEvent(Touch touch, EventModifiers modifiers, int targetDisplay) { }

	[Address(RVA = "0x1C7010C", Offset = "0x1C7010C", Length = "0x4")]
	[Token(Token = "0x6000B6F")]
	internal void OnFocusEvent(RuntimePanel panel, FocusEvent evt) { }

	[Address(RVA = "0x1C6FFD8", Offset = "0x1C6FFD8", Length = "0xD0")]
	[Token(Token = "0x6000B6D")]
	private void RemoveInputProcessor() { }

	[Address(RVA = "0xF10260", Offset = "0xF10260", Length = "0x6AC")]
	[Token(Token = "0x6000B70")]
	internal void SendFocusBasedEvent(Func<TArg, EventBase> evtFactory, TArg arg) { }

	[Address(RVA = "0xF1090C", Offset = "0xF1090C", Length = "0xDF4")]
	[Token(Token = "0x6000B71")]
	private void SendPositionBasedEvent(Vector3 mousePosition, Vector3 delta, int pointerId, Nullable<Int32> targetDisplay, Func<Vector3, Vector3, TArg, EventBase> evtFactory, TArg arg, bool deselectIfNoTarget = false) { }

	[Address(RVA = "0x1C6F2B0", Offset = "0x1C6F2B0", Length = "0x50")]
	[Token(Token = "0x6000B67")]
	public void set_focusedPanel(BaseRuntimePanel value) { }

	[Address(RVA = "0x1C6FE60", Offset = "0x1C6FE60", Length = "0x24")]
	[Token(Token = "0x6000B6B")]
	internal void set_isInputReady(bool value) { }

	[Address(RVA = "0x1C6F288", Offset = "0x1C6F288", Length = "0x20")]
	[Token(Token = "0x6000B65")]
	private bool ShouldIgnoreEventsOnAppNotFocused() { }

	[Address(RVA = "0x1C6F300", Offset = "0x1C6F300", Length = "0x7C")]
	[Token(Token = "0x6000B68")]
	public void Update(UpdateMode updateMode = 0) { }

	[Address(RVA = "0x1C70110", Offset = "0x1C70110", Length = "0x78")]
	[Token(Token = "0x6000B72")]
	private void UpdateFocusedPanel(BaseRuntimePanel runtimePanel) { }

}

