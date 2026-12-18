namespace UnityEngine.UIElements;

[Token(Token = "0x2000070")]
public abstract class BaseBoolField : BaseField<Boolean>
{
	[Token(Token = "0x4000215")]
	internal static readonly BindingId textProperty; //Field offset: 0x0
	[Token(Token = "0x4000216")]
	internal static readonly BindingId toggleOnLabelClickProperty; //Field offset: 0x98
	[FieldOffset(Offset = "0x538")]
	[Token(Token = "0x4000217")]
	protected Label m_Label; //Field offset: 0x538
	[FieldOffset(Offset = "0x540")]
	[Token(Token = "0x4000218")]
	protected private readonly VisualElement m_CheckMark; //Field offset: 0x540
	[FieldOffset(Offset = "0x548")]
	[Token(Token = "0x4000219")]
	internal readonly Clickable m_Clickable; //Field offset: 0x548
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x550")]
	[Token(Token = "0x400021A")]
	private bool <toggleOnLabelClick>k__BackingField; //Field offset: 0x550
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x551")]
	[Token(Token = "0x400021B")]
	private bool <toggleOnTextClick>k__BackingField; //Field offset: 0x551
	[FieldOffset(Offset = "0x558")]
	[Token(Token = "0x400021C")]
	private string m_OriginalText; //Field offset: 0x558

	[Token(Token = "0x1700008B")]
	internal bool acceptClicksIfDisabled
	{
		[Address(RVA = "0x1B49B94", Offset = "0x1B49B94", Length = "0x18")]
		[Token(Token = "0x6000401")]
		internal set { } //Length: 24
	}

	[CreateProperty]
	[Token(Token = "0x1700008E")]
	public string text
	{
		[Address(RVA = "0x1B49F7C", Offset = "0x1B49F7C", Length = "0x1C")]
		[Token(Token = "0x6000408")]
		 get { } //Length: 28
		[Address(RVA = "0x1B49E58", Offset = "0x1B49E58", Length = "0xF0")]
		[Token(Token = "0x6000409")]
		 set { } //Length: 240
	}

	[CreateProperty]
	[Token(Token = "0x1700008C")]
	public bool toggleOnLabelClick
	{
		[Address(RVA = "0x1B49BAC", Offset = "0x1B49BAC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000402")]
		 get { } //Length: 8
		[Address(RVA = "0x1B49BB4", Offset = "0x1B49BB4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000403")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700008D")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool toggleOnTextClick
	{
		[Address(RVA = "0x1B49BBC", Offset = "0x1B49BBC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000404")]
		internal get { } //Length: 8
		[Address(RVA = "0x1B49BC4", Offset = "0x1B49BC4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000405")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x1B4AA30", Offset = "0x1B4AA30", Length = "0xE4")]
	[Token(Token = "0x6000412")]
	private static BaseBoolField() { }

	[Address(RVA = "0x1B49BCC", Offset = "0x1B49BCC", Length = "0x28C")]
	[Token(Token = "0x6000406")]
	public BaseBoolField(string label) { }

	[Address(RVA = "0x1B49F7C", Offset = "0x1B49F7C", Length = "0x1C")]
	[Token(Token = "0x6000408")]
	public string get_text() { }

	[Address(RVA = "0x1B49BAC", Offset = "0x1B49BAC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000402")]
	public bool get_toggleOnLabelClick() { }

	[Address(RVA = "0x1B49BBC", Offset = "0x1B49BBC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000404")]
	internal bool get_toggleOnTextClick() { }

	[Address(RVA = "0x1B49F98", Offset = "0x1B49F98", Length = "0x120")]
	[Token(Token = "0x600040A")]
	protected override void InitLabel() { }

	[Address(RVA = "0x1B4A1B8", Offset = "0x1B4A1B8", Length = "0x360")]
	[Token(Token = "0x600040C")]
	private void OnClickEvent(EventBase evt) { }

	[Address(RVA = "0x1B49F48", Offset = "0x1B49F48", Length = "0x34")]
	[Token(Token = "0x6000407")]
	private void OnNavigationSubmit(NavigationSubmitEvent evt) { }

	[Address(RVA = "0x1B4A800", Offset = "0x1B4A800", Length = "0x118")]
	[Token(Token = "0x6000410")]
	internal virtual void RegisterEditingCallbacks() { }

	[Address(RVA = "0x1B49B94", Offset = "0x1B49B94", Length = "0x18")]
	[Token(Token = "0x6000401")]
	internal void set_acceptClicksIfDisabled(bool value) { }

	[Address(RVA = "0x1B49E58", Offset = "0x1B49E58", Length = "0xF0")]
	[Token(Token = "0x6000409")]
	public void set_text(string value) { }

	[Address(RVA = "0x1B49BB4", Offset = "0x1B49BB4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000403")]
	public void set_toggleOnLabelClick(bool value) { }

	[Address(RVA = "0x1B49BC4", Offset = "0x1B49BC4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000405")]
	internal void set_toggleOnTextClick(bool value) { }

	[Address(RVA = "0x1B4A0B8", Offset = "0x1B4A0B8", Length = "0x100")]
	[Token(Token = "0x600040B")]
	public virtual void SetValueWithoutNotify(bool newValue) { }

	[Address(RVA = "0x1B4A518", Offset = "0x1B4A518", Length = "0xF4")]
	[Token(Token = "0x600040D")]
	private bool ShouldIgnoreClick(Vector3 position) { }

	[Address(RVA = "0x1B4A60C", Offset = "0x1B4A60C", Length = "0x38")]
	[Token(Token = "0x600040E")]
	protected override void ToggleValue() { }

	[Address(RVA = "0x1B4A918", Offset = "0x1B4A918", Length = "0x118")]
	[Token(Token = "0x6000411")]
	internal virtual void UnregisterEditingCallbacks() { }

	[Address(RVA = "0x1B4A644", Offset = "0x1B4A644", Length = "0x1BC")]
	[Token(Token = "0x600040F")]
	protected virtual void UpdateMixedValueContent() { }

}

