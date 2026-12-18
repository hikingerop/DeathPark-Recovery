namespace UnityEngine.UIElements;

[Token(Token = "0x200006E")]
public abstract class ContextualMenuManager
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000213")]
	private bool <displayMenuHandledOSX>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x1700008A")]
	internal bool displayMenuHandledOSX
	{
		[Address(RVA = "0x1B48CBC", Offset = "0x1B48CBC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60003ED")]
		internal get { } //Length: 8
		[Address(RVA = "0x1B48CC4", Offset = "0x1B48CC4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60003EE")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x1B49094", Offset = "0x1B49094", Length = "0x8")]
	[Token(Token = "0x60003F3")]
	protected ContextualMenuManager() { }

	[Address(RVA = "0x1B48CCC", Offset = "0x1B48CCC", Length = "0x74")]
	[Token(Token = "0x60003F0")]
	public void DisplayMenu(EventBase triggerEvent, IEventHandler target) { }

	[Address(RVA = "0x1B48D40", Offset = "0x1B48D40", Length = "0x354")]
	[Token(Token = "0x60003F1")]
	internal void DisplayMenu(EventBase triggerEvent, IEventHandler target, DropdownMenu menu) { }

	[Token(Token = "0x60003EF")]
	public abstract void DisplayMenuIfEventMatches(EventBase evt, IEventHandler eventHandler) { }

	[Token(Token = "0x60003F2")]
	protected private abstract void DoDisplayMenu(DropdownMenu menu, EventBase triggerEvent) { }

	[Address(RVA = "0x1B48CBC", Offset = "0x1B48CBC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60003ED")]
	internal bool get_displayMenuHandledOSX() { }

	[Address(RVA = "0x1B48CC4", Offset = "0x1B48CC4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60003EE")]
	internal void set_displayMenuHandledOSX(bool value) { }

}

