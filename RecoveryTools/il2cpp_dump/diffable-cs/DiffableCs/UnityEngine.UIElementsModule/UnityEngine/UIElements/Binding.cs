namespace UnityEngine.UIElements;

[Token(Token = "0x200001B")]
[UxmlObject]
public abstract class Binding
{
	[Token(Token = "0x4000031")]
	internal const string k_UpdateTriggerTooltip = "This informs the binding system of whether the binding object should be updated on every frame, when a change occurs in the source or on every frame if change detection is impossible, and when explicitly marked as dirty."; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000032")]
	private bool m_Dirty; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000033")]
	private BindingUpdateTrigger m_UpdateTrigger; //Field offset: 0x14
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000034")]
	private string <property>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x1700001B")]
	public bool isDirty
	{
		[Address(RVA = "0x1B22918", Offset = "0x1B22918", Length = "0x8")]
		[Token(Token = "0x600007E")]
		 get { } //Length: 8
	}

	[CreateProperty]
	[Token(Token = "0x1700001C")]
	public BindingUpdateTrigger updateTrigger
	{
		[Address(RVA = "0x1B22920", Offset = "0x1B22920", Length = "0x8")]
		[Token(Token = "0x600007F")]
		 get { } //Length: 8
		[Address(RVA = "0x1B22928", Offset = "0x1B22928", Length = "0x8")]
		[Token(Token = "0x6000080")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1B22930", Offset = "0x1B22930", Length = "0x20")]
	[Token(Token = "0x6000081")]
	internal Binding() { }

	[Address(RVA = "0x1B2295C", Offset = "0x1B2295C", Length = "0x8")]
	[Token(Token = "0x6000083")]
	internal void ClearDirty() { }

	[Address(RVA = "0x1B22918", Offset = "0x1B22918", Length = "0x8")]
	[Token(Token = "0x600007E")]
	public bool get_isDirty() { }

	[Address(RVA = "0x1B22920", Offset = "0x1B22920", Length = "0x8")]
	[Token(Token = "0x600007F")]
	public BindingUpdateTrigger get_updateTrigger() { }

	[Address(RVA = "0x1B22950", Offset = "0x1B22950", Length = "0xC")]
	[Token(Token = "0x6000082")]
	public void MarkDirty() { }

	[Address(RVA = "0x1B22964", Offset = "0x1B22964", Length = "0x4")]
	[Token(Token = "0x6000084")]
	protected private override void OnActivated(in BindingActivationContext context) { }

	[Address(RVA = "0x1B2296C", Offset = "0x1B2296C", Length = "0x4")]
	[Token(Token = "0x6000086")]
	protected private override void OnDataSourceChanged(in DataSourceContextChanged context) { }

	[Address(RVA = "0x1B22968", Offset = "0x1B22968", Length = "0x4")]
	[Token(Token = "0x6000085")]
	protected private override void OnDeactivated(in BindingActivationContext context) { }

	[Address(RVA = "0x1B22884", Offset = "0x1B22884", Length = "0x8C")]
	[Token(Token = "0x600007D")]
	public static void ResetPanelLogLevel(IPanel panel) { }

	[Address(RVA = "0x1B22928", Offset = "0x1B22928", Length = "0x8")]
	[Token(Token = "0x6000080")]
	public void set_updateTrigger(BindingUpdateTrigger value) { }

	[Address(RVA = "0x1B2271C", Offset = "0x1B2271C", Length = "0x5C")]
	[Token(Token = "0x600007B")]
	public static void SetGlobalLogLevel(BindingLogLevel logLevel) { }

	[Address(RVA = "0x1B22778", Offset = "0x1B22778", Length = "0x9C")]
	[Token(Token = "0x600007C")]
	public static void SetPanelLogLevel(IPanel panel, BindingLogLevel logLevel) { }

}

