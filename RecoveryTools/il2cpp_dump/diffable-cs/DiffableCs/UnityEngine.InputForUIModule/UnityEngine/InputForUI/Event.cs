namespace UnityEngine.InputForUI;

[Token(Token = "0x2000005")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal struct Event : IEventProperties
{
	[Token(Token = "0x2000007")]
	private interface IMapFn
	{

		[Token(Token = "0x600001D")]
		public TOutputType Map(ref TEventType ev) { }

	}

	[Token(Token = "0x200000A")]
	private struct MapAsEventModifiers : IMapFn<EventModifiers>
	{

		[Address(RVA = "0xF61F90", Offset = "0xF61F90", Length = "0xE4")]
		[Token(Token = "0x6000020")]
		public override EventModifiers Map(ref TEventType ev) { }

	}

	[Token(Token = "0x2000009")]
	private struct MapAsEventSource : IMapFn<EventSource>
	{

		[Address(RVA = "0xF62074", Offset = "0xF62074", Length = "0xE4")]
		[Token(Token = "0x600001F")]
		public override EventSource Map(ref TEventType ev) { }

	}

	[Token(Token = "0x2000008")]
	private struct MapAsObject : IMapFn<IEventProperties>
	{

		[Address(RVA = "0xF62158", Offset = "0xF62158", Length = "0x98")]
		[Token(Token = "0x600001E")]
		public override IEventProperties Map(ref TEventType ev) { }

	}

	[Token(Token = "0x2000006")]
	internal enum Type
	{
		Invalid = 0,
		KeyEvent = 1,
		PointerEvent = 2,
		TextInputEvent = 3,
		IMECompositionEvent = 4,
		CommandEvent = 5,
		NavigationEvent = 6,
	}

	[Token(Token = "0x4000023")]
	public static Type[] TypesWithState; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000024")]
	private Type _type; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000025")]
	private object _managedEvent; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000026")]
	private KeyEvent _keyEvent; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000027")]
	private PointerEvent _pointerEvent; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000028")]
	private TextInputEvent _textInputEvent; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000029")]
	private CommandEvent _commandEvent; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400002A")]
	private NavigationEvent _navigationEvent; //Field offset: 0x10

	[Token(Token = "0x1700000D")]
	public CommandEvent asCommandEvent
	{
		[Address(RVA = "0x1A9A2A0", Offset = "0x1A9A2A0", Length = "0x70")]
		[Token(Token = "0x6000017")]
		 get { } //Length: 112
	}

	[Token(Token = "0x1700000C")]
	public IMECompositionEvent asIMECompositionEvent
	{
		[Address(RVA = "0x1A9A17C", Offset = "0x1A9A17C", Length = "0xB0")]
		[Token(Token = "0x6000015")]
		 get { } //Length: 176
	}

	[Token(Token = "0x17000009")]
	public KeyEvent asKeyEvent
	{
		[Address(RVA = "0x1A99EA8", Offset = "0x1A99EA8", Length = "0x74")]
		[Token(Token = "0x600000F")]
		 get { } //Length: 116
	}

	[Token(Token = "0x1700000E")]
	public NavigationEvent asNavigationEvent
	{
		[Address(RVA = "0x1A9A39C", Offset = "0x1A9A39C", Length = "0x78")]
		[Token(Token = "0x6000019")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000006")]
	private IEventProperties asObject
	{
		[Address(RVA = "0x1A9984C", Offset = "0x1A9984C", Length = "0x80")]
		[Token(Token = "0x6000009")]
		private get { } //Length: 128
	}

	[Token(Token = "0x1700000A")]
	public PointerEvent asPointerEvent
	{
		[Address(RVA = "0x1A99F9C", Offset = "0x1A99F9C", Length = "0x74")]
		[Token(Token = "0x6000011")]
		 get { } //Length: 116
	}

	[Token(Token = "0x1700000B")]
	public TextInputEvent asTextInputEvent
	{
		[Address(RVA = "0x1A9A084", Offset = "0x1A9A084", Length = "0x70")]
		[Token(Token = "0x6000013")]
		 get { } //Length: 112
	}

	[Token(Token = "0x17000008")]
	public override EventModifiers eventModifiers
	{
		[Address(RVA = "0x1A9994C", Offset = "0x1A9994C", Length = "0x80")]
		[Token(Token = "0x600000B")]
		 get { } //Length: 128
	}

	[Token(Token = "0x17000007")]
	public override EventSource eventSource
	{
		[Address(RVA = "0x1A998CC", Offset = "0x1A998CC", Length = "0x80")]
		[Token(Token = "0x600000A")]
		 get { } //Length: 128
	}

	[Token(Token = "0x17000005")]
	public Type type
	{
		[Address(RVA = "0x1A99844", Offset = "0x1A99844", Length = "0x8")]
		[Token(Token = "0x6000008")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1A9A414", Offset = "0x1A9A414", Length = "0x94")]
	[Token(Token = "0x600001C")]
	private static Event() { }

	[Address(RVA = "0x1A999CC", Offset = "0x1A999CC", Length = "0x90")]
	[Token(Token = "0x600000C")]
	private void Ensure(Type t) { }

	[Address(RVA = "0x1A9A310", Offset = "0x1A9A310", Length = "0x8C")]
	[Token(Token = "0x6000018")]
	public static Event From(NavigationEvent navigationEvent) { }

	[Address(RVA = "0x1A9A22C", Offset = "0x1A9A22C", Length = "0x74")]
	[Token(Token = "0x6000016")]
	public static Event From(CommandEvent commandEvent) { }

	[Address(RVA = "0x1A9A0F4", Offset = "0x1A9A0F4", Length = "0x88")]
	[Token(Token = "0x6000014")]
	public static Event From(IMECompositionEvent imeCompositionEvent) { }

	[Address(RVA = "0x1A99F1C", Offset = "0x1A99F1C", Length = "0x80")]
	[Token(Token = "0x6000010")]
	public static Event From(PointerEvent pointerEvent) { }

	[Address(RVA = "0x1A9A010", Offset = "0x1A9A010", Length = "0x74")]
	[Token(Token = "0x6000012")]
	public static Event From(TextInputEvent textInputEvent) { }

	[Address(RVA = "0x1A99E1C", Offset = "0x1A99E1C", Length = "0x8C")]
	[Token(Token = "0x600000E")]
	public static Event From(KeyEvent keyEvent) { }

	[Address(RVA = "0x1A9A2A0", Offset = "0x1A9A2A0", Length = "0x70")]
	[Token(Token = "0x6000017")]
	public CommandEvent get_asCommandEvent() { }

	[Address(RVA = "0x1A9A17C", Offset = "0x1A9A17C", Length = "0xB0")]
	[Token(Token = "0x6000015")]
	public IMECompositionEvent get_asIMECompositionEvent() { }

	[Address(RVA = "0x1A99EA8", Offset = "0x1A99EA8", Length = "0x74")]
	[Token(Token = "0x600000F")]
	public KeyEvent get_asKeyEvent() { }

	[Address(RVA = "0x1A9A39C", Offset = "0x1A9A39C", Length = "0x78")]
	[Token(Token = "0x6000019")]
	public NavigationEvent get_asNavigationEvent() { }

	[Address(RVA = "0x1A9984C", Offset = "0x1A9984C", Length = "0x80")]
	[Token(Token = "0x6000009")]
	private IEventProperties get_asObject() { }

	[Address(RVA = "0x1A99F9C", Offset = "0x1A99F9C", Length = "0x74")]
	[Token(Token = "0x6000011")]
	public PointerEvent get_asPointerEvent() { }

	[Address(RVA = "0x1A9A084", Offset = "0x1A9A084", Length = "0x70")]
	[Token(Token = "0x6000013")]
	public TextInputEvent get_asTextInputEvent() { }

	[Address(RVA = "0x1A9994C", Offset = "0x1A9994C", Length = "0x80")]
	[Token(Token = "0x600000B")]
	public override EventModifiers get_eventModifiers() { }

	[Address(RVA = "0x1A998CC", Offset = "0x1A998CC", Length = "0x80")]
	[Token(Token = "0x600000A")]
	public override EventSource get_eventSource() { }

	[Address(RVA = "0x1A99844", Offset = "0x1A99844", Length = "0x8")]
	[Token(Token = "0x6000008")]
	public Type get_type() { }

	[Address(RVA = "0xF20FD4", Offset = "0xF20FD4", Length = "0x144")]
	[Token(Token = "0x600001B")]
	private TOutputType Map() { }

	[Address(RVA = "0xF21118", Offset = "0xF21118", Length = "0x5B4")]
	[Token(Token = "0x600001A")]
	private TOutputType Map(TMapType fn) { }

	[Address(RVA = "0x1A99A5C", Offset = "0x1A99A5C", Length = "0x168")]
	[Token(Token = "0x600000D")]
	public virtual string ToString() { }

}

