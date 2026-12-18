namespace UnityEngine.UIElements;

[EventCategory(EventCategory::ChangePanel (12))]
[Token(Token = "0x2000219")]
public abstract class PanelChangedEventBase : EventBase<T>
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008A9")]
	private IPanel <originPanel>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008AA")]
	private IPanel <destinationPanel>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x1700029F")]
	public private IPanel destinationPanel
	{
		[Address(RVA = "0x102BD38", Offset = "0x102BD38", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000ECE")]
		 get { } //Length: 8
		[Address(RVA = "0x102BD40", Offset = "0x102BD40", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000ECF")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700029E")]
	public private IPanel originPanel
	{
		[Address(RVA = "0x102BD28", Offset = "0x102BD28", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000ECC")]
		 get { } //Length: 8
		[Address(RVA = "0x102BD30", Offset = "0x102BD30", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000ECD")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x102BE44", Offset = "0x102BE44", Length = "0x68")]
	[Token(Token = "0x6000ED3")]
	protected PanelChangedEventBase`1() { }

	[Address(RVA = "0x102BD38", Offset = "0x102BD38", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000ECE")]
	public IPanel get_destinationPanel() { }

	[Address(RVA = "0x102BD28", Offset = "0x102BD28", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000ECC")]
	public IPanel get_originPanel() { }

	[Address(RVA = "0x102BD7C", Offset = "0x102BD7C", Length = "0xC8")]
	[Token(Token = "0x6000ED2")]
	public static T GetPooled(IPanel originPanel, IPanel destinationPanel) { }

	[Address(RVA = "0x102BD48", Offset = "0x102BD48", Length = "0x2C")]
	[Token(Token = "0x6000ED0")]
	protected virtual void Init() { }

	[Address(RVA = "0x102BD74", Offset = "0x102BD74", Length = "0x8")]
	[Token(Token = "0x6000ED1")]
	private void LocalInit() { }

	[Address(RVA = "0x102BD40", Offset = "0x102BD40", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000ECF")]
	private void set_destinationPanel(IPanel value) { }

	[Address(RVA = "0x102BD30", Offset = "0x102BD30", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000ECD")]
	private void set_originPanel(IPanel value) { }

}

