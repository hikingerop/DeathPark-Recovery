namespace UnityEngine.UIElements;

[Token(Token = "0x200024F")]
public abstract class Focusable : CallbackEventHandler
{
	[Token(Token = "0x40008FD")]
	internal static readonly BindingId focusableProperty; //Field offset: 0x0
	[Token(Token = "0x40008FE")]
	internal static readonly BindingId tabIndexProperty; //Field offset: 0x98
	[Token(Token = "0x40008FF")]
	internal static readonly BindingId delegatesFocusProperty; //Field offset: 0x130
	[Token(Token = "0x4000900")]
	internal static readonly BindingId canGrabFocusProperty; //Field offset: 0x1C8
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000901")]
	private bool m_Focusable; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000902")]
	private int m_TabIndex; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000903")]
	private bool m_DelegatesFocus; //Field offset: 0x28
	[FieldOffset(Offset = "0x29")]
	[Token(Token = "0x4000904")]
	private bool m_ExcludeFromFocusRing; //Field offset: 0x29
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x2A")]
	[Token(Token = "0x4000905")]
	private bool <isEligibleToReceiveFocusFromDisabledChild>k__BackingField; //Field offset: 0x2A

	[CreateProperty(ReadOnly = True)]
	[Token(Token = "0x170002F0")]
	public override bool canGrabFocus
	{
		[Address(RVA = "0x1C943CC", Offset = "0x1C943CC", Length = "0x10")]
		[Token(Token = "0x600100C")]
		 get { } //Length: 16
	}

	[CreateProperty]
	[Token(Token = "0x170002ED")]
	public bool delegatesFocus
	{
		[Address(RVA = "0x1C94248", Offset = "0x1C94248", Length = "0x8")]
		[Token(Token = "0x6001006")]
		 get { } //Length: 8
		[Address(RVA = "0x1C94250", Offset = "0x1C94250", Length = "0x84")]
		[Token(Token = "0x6001007")]
		 set { } //Length: 132
	}

	[Token(Token = "0x170002EE")]
	internal bool excludeFromFocusRing
	{
		[Address(RVA = "0x1C942D4", Offset = "0x1C942D4", Length = "0x8")]
		[Token(Token = "0x6001008")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C942DC", Offset = "0x1C942DC", Length = "0xE0")]
		[Token(Token = "0x6001009")]
		internal set { } //Length: 224
	}

	[CreateProperty]
	[Token(Token = "0x170002EB")]
	public override bool focusable
	{
		[Address(RVA = "0x1C941B8", Offset = "0x1C941B8", Length = "0x8")]
		[Token(Token = "0x6001002")]
		 get { } //Length: 8
		[Address(RVA = "0x1C941C0", Offset = "0x1C941C0", Length = "0x80")]
		[Token(Token = "0x6001003")]
		 set { } //Length: 128
	}

	[Token(Token = "0x170002EA")]
	public abstract FocusController focusController
	{
		[Token(Token = "0x6001001")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002EF")]
	internal bool isEligibleToReceiveFocusFromDisabledChild
	{
		[Address(RVA = "0x1C943BC", Offset = "0x1C943BC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600100A")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C943C4", Offset = "0x1C943C4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600100B")]
		internal set { } //Length: 8
	}

	[CreateProperty]
	[Token(Token = "0x170002EC")]
	public int tabIndex
	{
		[Address(RVA = "0x1C94240", Offset = "0x1C94240", Length = "0x8")]
		[Token(Token = "0x6001004")]
		 get { } //Length: 8
		[Address(RVA = "0x1C94134", Offset = "0x1C94134", Length = "0x84")]
		[Token(Token = "0x6001005")]
		 set { } //Length: 132
	}

	[Address(RVA = "0x1C94814", Offset = "0x1C94814", Length = "0x164")]
	[Token(Token = "0x6001012")]
	private static Focusable() { }

	[Address(RVA = "0x1C940A4", Offset = "0x1C940A4", Length = "0x68")]
	[Token(Token = "0x6001000")]
	protected Focusable() { }

	[Address(RVA = "0x1C945F4", Offset = "0x1C945F4", Length = "0x38")]
	[Token(Token = "0x600100E")]
	public override void Blur() { }

	[Address(RVA = "0x1C94684", Offset = "0x1C94684", Length = "0x38")]
	[Token(Token = "0x600100F")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void BlurImmediately() { }

	[Address(RVA = "0x1C943DC", Offset = "0x1C943DC", Length = "0xAC")]
	[Token(Token = "0x600100D")]
	public override void Focus() { }

	[Address(RVA = "0x1C943CC", Offset = "0x1C943CC", Length = "0x10")]
	[Token(Token = "0x600100C")]
	public override bool get_canGrabFocus() { }

	[Address(RVA = "0x1C94248", Offset = "0x1C94248", Length = "0x8")]
	[Token(Token = "0x6001006")]
	public bool get_delegatesFocus() { }

	[Address(RVA = "0x1C942D4", Offset = "0x1C942D4", Length = "0x8")]
	[Token(Token = "0x6001008")]
	internal bool get_excludeFromFocusRing() { }

	[Address(RVA = "0x1C941B8", Offset = "0x1C941B8", Length = "0x8")]
	[Token(Token = "0x6001002")]
	public override bool get_focusable() { }

	[Token(Token = "0x6001001")]
	public abstract FocusController get_focusController() { }

	[Address(RVA = "0x1C943BC", Offset = "0x1C943BC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600100A")]
	internal bool get_isEligibleToReceiveFocusFromDisabledChild() { }

	[Address(RVA = "0x1C94240", Offset = "0x1C94240", Length = "0x8")]
	[Token(Token = "0x6001004")]
	public int get_tabIndex() { }

	[Address(RVA = "0x1C946BC", Offset = "0x1C946BC", Length = "0x158")]
	[Token(Token = "0x6001011")]
	private static Focusable GetFirstFocusableChild(VisualElement ve) { }

	[Address(RVA = "0x1C94488", Offset = "0x1C94488", Length = "0xB4")]
	[Token(Token = "0x6001010")]
	internal Focusable GetFocusDelegate() { }

	[Address(RVA = "0x1C94250", Offset = "0x1C94250", Length = "0x84")]
	[Token(Token = "0x6001007")]
	public void set_delegatesFocus(bool value) { }

	[Address(RVA = "0x1C942DC", Offset = "0x1C942DC", Length = "0xE0")]
	[Token(Token = "0x6001009")]
	internal void set_excludeFromFocusRing(bool value) { }

	[Address(RVA = "0x1C941C0", Offset = "0x1C941C0", Length = "0x80")]
	[Token(Token = "0x6001003")]
	public override void set_focusable(bool value) { }

	[Address(RVA = "0x1C943C4", Offset = "0x1C943C4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600100B")]
	internal void set_isEligibleToReceiveFocusFromDisabledChild(bool value) { }

	[Address(RVA = "0x1C94134", Offset = "0x1C94134", Length = "0x84")]
	[Token(Token = "0x6001005")]
	public void set_tabIndex(int value) { }

}

