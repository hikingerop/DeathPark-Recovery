namespace UnityEngine.UIElements;

[EventCategory(EventCategory::Keyboard (6))]
[Token(Token = "0x20001EA")]
public abstract class KeyboardEventBase : EventBase<T>, IKeyboardEvent
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000874")]
	private EventModifiers <modifiers>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000875")]
	private char <character>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000876")]
	private KeyCode <keyCode>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x17000278")]
	public override bool actionKey
	{
		[Address(RVA = "0x100929C", Offset = "0x100929C", Length = "0x98")]
		[Token(Token = "0x6000DE2")]
		 get { } //Length: 152
	}

	[Token(Token = "0x17000276")]
	public override bool altKey
	{
		[Address(RVA = "0x1009284", Offset = "0x1009284", Length = "0xC")]
		[Token(Token = "0x6000DE0")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000271")]
	public override char character
	{
		[Address(RVA = "0x1009240", Offset = "0x1009240", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000DD9")]
		 get { } //Length: 8
		[Address(RVA = "0x1009248", Offset = "0x1009248", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000DDA")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000275")]
	public override bool commandKey
	{
		[Address(RVA = "0x1009278", Offset = "0x1009278", Length = "0xC")]
		[Token(Token = "0x6000DDF")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000274")]
	public override bool ctrlKey
	{
		[Address(RVA = "0x100926C", Offset = "0x100926C", Length = "0xC")]
		[Token(Token = "0x6000DDE")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000277")]
	internal bool functionKey
	{
		[Address(RVA = "0x1009290", Offset = "0x1009290", Length = "0xC")]
		[Token(Token = "0x6000DE1")]
		internal get { } //Length: 12
	}

	[Token(Token = "0x17000272")]
	public override KeyCode keyCode
	{
		[Address(RVA = "0x1009250", Offset = "0x1009250", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000DDB")]
		 get { } //Length: 8
		[Address(RVA = "0x1009258", Offset = "0x1009258", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000DDC")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000270")]
	public override EventModifiers modifiers
	{
		[Address(RVA = "0x1009230", Offset = "0x1009230", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000DD7")]
		 get { } //Length: 8
		[Address(RVA = "0x1009238", Offset = "0x1009238", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000DD8")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000273")]
	public override bool shiftKey
	{
		[Address(RVA = "0x1009260", Offset = "0x1009260", Length = "0xC")]
		[Token(Token = "0x6000DDD")]
		 get { } //Length: 12
	}

	[Address(RVA = "0x10095A4", Offset = "0x10095A4", Length = "0x80")]
	[Token(Token = "0x6000DE8")]
	protected KeyboardEventBase`1() { }

	[Address(RVA = "0x100959C", Offset = "0x100959C", Length = "0x8")]
	[Token(Token = "0x6000DE7")]
	internal virtual void Dispatch(BaseVisualElementPanel panel) { }

	[Address(RVA = "0x100929C", Offset = "0x100929C", Length = "0x98")]
	[Token(Token = "0x6000DE2")]
	public override bool get_actionKey() { }

	[Address(RVA = "0x1009284", Offset = "0x1009284", Length = "0xC")]
	[Token(Token = "0x6000DE0")]
	public override bool get_altKey() { }

	[Address(RVA = "0x1009240", Offset = "0x1009240", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000DD9")]
	public override char get_character() { }

	[Address(RVA = "0x1009278", Offset = "0x1009278", Length = "0xC")]
	[Token(Token = "0x6000DDF")]
	public override bool get_commandKey() { }

	[Address(RVA = "0x100926C", Offset = "0x100926C", Length = "0xC")]
	[Token(Token = "0x6000DDE")]
	public override bool get_ctrlKey() { }

	[Address(RVA = "0x1009290", Offset = "0x1009290", Length = "0xC")]
	[Token(Token = "0x6000DE1")]
	internal bool get_functionKey() { }

	[Address(RVA = "0x1009250", Offset = "0x1009250", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000DDB")]
	public override KeyCode get_keyCode() { }

	[Address(RVA = "0x1009230", Offset = "0x1009230", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000DD7")]
	public override EventModifiers get_modifiers() { }

	[Address(RVA = "0x1009260", Offset = "0x1009260", Length = "0xC")]
	[Token(Token = "0x6000DDD")]
	public override bool get_shiftKey() { }

	[Address(RVA = "0x1009394", Offset = "0x1009394", Length = "0xE0")]
	[Token(Token = "0x6000DE5")]
	public static T GetPooled(char c, KeyCode keyCode, EventModifiers modifiers) { }

	[Address(RVA = "0x1009474", Offset = "0x1009474", Length = "0x128")]
	[Token(Token = "0x6000DE6")]
	public static T GetPooled(Event systemEvent) { }

	[Address(RVA = "0x1009334", Offset = "0x1009334", Length = "0x3C")]
	[Token(Token = "0x6000DE3")]
	protected virtual void Init() { }

	[Address(RVA = "0x1009370", Offset = "0x1009370", Length = "0x24")]
	[Token(Token = "0x6000DE4")]
	private void LocalInit() { }

	[Address(RVA = "0x1009248", Offset = "0x1009248", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000DDA")]
	protected void set_character(char value) { }

	[Address(RVA = "0x1009258", Offset = "0x1009258", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000DDC")]
	protected void set_keyCode(KeyCode value) { }

	[Address(RVA = "0x1009238", Offset = "0x1009238", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000DD8")]
	protected void set_modifiers(EventModifiers value) { }

}

