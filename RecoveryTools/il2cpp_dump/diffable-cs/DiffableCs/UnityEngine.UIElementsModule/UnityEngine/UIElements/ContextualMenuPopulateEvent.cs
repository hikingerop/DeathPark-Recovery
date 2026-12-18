namespace UnityEngine.UIElements;

[Token(Token = "0x200020B")]
public class ContextualMenuPopulateEvent : MouseEventBase<ContextualMenuPopulateEvent>
{
	[CompilerGenerated]
	[Token(Token = "0x200020C")]
	private sealed class <>c
	{
		[Token(Token = "0x4000895")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1C8DA3C", Offset = "0x1C8DA3C", Length = "0x5C")]
		[Token(Token = "0x6000E9D")]
		private static <>c() { }

		[Address(RVA = "0x1C8DA98", Offset = "0x1C8DA98", Length = "0x8")]
		[Token(Token = "0x6000E9E")]
		public <>c() { }

		[Address(RVA = "0x1C8DAA0", Offset = "0x1C8DAA0", Length = "0x50")]
		[Token(Token = "0x6000E9F")]
		internal ContextualMenuPopulateEvent <.cctor>b__0_0() { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000892")]
	private DropdownMenu <menu>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000893")]
	private EventBase <triggerEvent>k__BackingField; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000894")]
	private ContextualMenuManager m_ContextualMenuManager; //Field offset: 0xA8

	[Token(Token = "0x17000294")]
	public private DropdownMenu menu
	{
		[Address(RVA = "0x1C8D0BC", Offset = "0x1C8D0BC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000E94")]
		 get { } //Length: 8
		[Address(RVA = "0x1C8D0C4", Offset = "0x1C8D0C4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000E95")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000295")]
	public private EventBase triggerEvent
	{
		[Address(RVA = "0x1C8D0CC", Offset = "0x1C8D0CC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000E96")]
		 get { } //Length: 8
		[Address(RVA = "0x1C8D0D4", Offset = "0x1C8D0D4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000E97")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1C8CFD0", Offset = "0x1C8CFD0", Length = "0xEC")]
	[Token(Token = "0x6000E93")]
	private static ContextualMenuPopulateEvent() { }

	[Address(RVA = "0x1C8D934", Offset = "0x1C8D934", Length = "0x70")]
	[Token(Token = "0x6000E9B")]
	public ContextualMenuPopulateEvent() { }

	[Address(RVA = "0x1C8D0BC", Offset = "0x1C8D0BC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000E94")]
	public DropdownMenu get_menu() { }

	[Address(RVA = "0x1C8D0CC", Offset = "0x1C8D0CC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000E96")]
	public EventBase get_triggerEvent() { }

	[Address(RVA = "0x1C8D0DC", Offset = "0x1C8D0DC", Length = "0x7B4")]
	[Token(Token = "0x6000E98")]
	public static ContextualMenuPopulateEvent GetPooled(EventBase triggerEvent, DropdownMenu menu, IEventHandler target, ContextualMenuManager menuManager) { }

	[Address(RVA = "0x1C8D890", Offset = "0x1C8D890", Length = "0x70")]
	[Token(Token = "0x6000E99")]
	protected virtual void Init() { }

	[Address(RVA = "0x1C8D900", Offset = "0x1C8D900", Length = "0x34")]
	[Token(Token = "0x6000E9A")]
	private void LocalInit() { }

	[Address(RVA = "0x1C8D9A4", Offset = "0x1C8D9A4", Length = "0x98")]
	[Token(Token = "0x6000E9C")]
	protected private virtual void PostDispatch(IPanel panel) { }

	[Address(RVA = "0x1C8D0C4", Offset = "0x1C8D0C4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000E95")]
	private void set_menu(DropdownMenu value) { }

	[Address(RVA = "0x1C8D0D4", Offset = "0x1C8D0D4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000E97")]
	private void set_triggerEvent(EventBase value) { }

}

