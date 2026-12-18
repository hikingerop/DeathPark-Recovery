namespace UnityEngine.InputForUI;

[Token(Token = "0x2000023")]
internal class InputEventPartialProvider : IEventProviderImpl
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000B0")]
	private Event _ev; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000B1")]
	private OperatingSystemFamily _operatingSystemFamily; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40000B2")]
	private ButtonsState _keyboardButtonsState; //Field offset: 0x1C
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x40000B3")]
	internal EventModifiers _eventModifiers; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000B4")]
	internal bool _sendNavigationEventOnTabKey; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40000B5")]
	private IDictionary<String, Command> _IMGUICommandToInputForUICommandType; //Field offset: 0x50

	[Address(RVA = "0x1A9DF98", Offset = "0x1A9DF98", Length = "0x538")]
	[Token(Token = "0x600008C")]
	public InputEventPartialProvider() { }

	[Address(RVA = "0x1A9DF80", Offset = "0x1A9DF80", Length = "0x18")]
	[Token(Token = "0x6000086")]
	private DiscreteTime GetTimestamp(in Event ev) { }

	[Address(RVA = "0x1A9D0BC", Offset = "0x1A9D0BC", Length = "0x18C")]
	[Token(Token = "0x6000082")]
	public override void Initialize() { }

	[Address(RVA = "0x1A9DE08", Offset = "0x1A9DE08", Length = "0x178")]
	[Token(Token = "0x6000085")]
	public override void OnFocusChanged(bool focus) { }

	[Address(RVA = "0x1A9DA78", Offset = "0x1A9DA78", Length = "0x17C")]
	[Token(Token = "0x600008A")]
	private void SendNextOrPreviousNavigationEventOnTabKeyDownEvent(in Event ev) { }

	[Address(RVA = "0x1A9D248", Offset = "0x1A9D248", Length = "0x4")]
	[Token(Token = "0x6000083")]
	public override void Shutdown() { }

	[Address(RVA = "0x1A9DC5C", Offset = "0x1A9DC5C", Length = "0x1AC")]
	[Token(Token = "0x600008B")]
	private CommandEvent ToCommandEvent(in Event ev) { }

	[Address(RVA = "0x1A9D8F0", Offset = "0x1A9D8F0", Length = "0x188")]
	[Token(Token = "0x6000088")]
	private KeyEvent ToKeyEvent(in Event ev) { }

	[Address(RVA = "0x1A9DBF4", Offset = "0x1A9DBF4", Length = "0x68")]
	[Token(Token = "0x6000089")]
	private TextInputEvent ToTextInputEvent(in Event ev) { }

	[Address(RVA = "0x1A9D24C", Offset = "0x1A9D24C", Length = "0x344")]
	[Token(Token = "0x6000084")]
	public override void Update() { }

	[Address(RVA = "0x1A9D590", Offset = "0x1A9D590", Length = "0x360")]
	[Token(Token = "0x6000087")]
	private void UpdateEventModifiers(in Event ev) { }

}

