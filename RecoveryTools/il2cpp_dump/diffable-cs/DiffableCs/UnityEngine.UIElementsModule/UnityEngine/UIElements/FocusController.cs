namespace UnityEngine.UIElements;

[Token(Token = "0x2000252")]
public class FocusController
{
	[Token(Token = "0x2000253")]
	private struct FocusedElement
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000911")]
		public VisualElement m_SubTreeRoot; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000912")]
		public VisualElement m_FocusedElement; //Field offset: 0x8

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400090A")]
	private readonly IFocusRing <focusRing>k__BackingField; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400090B")]
	private TextElement m_SelectedTextElement; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400090C")]
	private List<FocusedElement> m_FocusedElements; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400090D")]
	private Focusable m_LastFocusedElement; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400090E")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal Focusable m_LastPendingFocusedElement; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400090F")]
	private int m_PendingFocusCount; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000910")]
	private int <imguiKeyboardControl>k__BackingField; //Field offset: 0x3C

	[Token(Token = "0x170002F6")]
	public Focusable focusedElement
	{
		[Address(RVA = "0x1C95114", Offset = "0x1C95114", Length = "0x44")]
		[Token(Token = "0x6001021")]
		 get { } //Length: 68
	}

	[Token(Token = "0x170002F4")]
	private IFocusRing focusRing
	{
		[Address(RVA = "0x1C95044", Offset = "0x1C95044", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600101F")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170002F7")]
	internal int imguiKeyboardControl
	{
		[Address(RVA = "0x1C96E70", Offset = "0x1C96E70", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001038")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C96E78", Offset = "0x1C96E78", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001039")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170002F5")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal TextElement selectedTextElement
	{
		[Address(RVA = "0x1C9504C", Offset = "0x1C9504C", Length = "0xC8")]
		[Token(Token = "0x6001020")]
		internal set { } //Length: 200
	}

	[Address(RVA = "0x1C94FB4", Offset = "0x1C94FB4", Length = "0x90")]
	[Token(Token = "0x600101E")]
	public FocusController(IFocusRing focusRing) { }

	[Address(RVA = "0x1C964C4", Offset = "0x1C964C4", Length = "0x17C")]
	[Token(Token = "0x6001030")]
	private void AboutToGrabFocus(Focusable focusable, Focusable willTakeFocusFrom, FocusChangeDirection direction, DispatchMode dispatchMode) { }

	[Address(RVA = "0x1C95F50", Offset = "0x1C95F50", Length = "0x17C")]
	[Token(Token = "0x600102E")]
	private void AboutToReleaseFocus(Focusable focusable, Focusable willGiveFocusTo, FocusChangeDirection direction, DispatchMode dispatchMode) { }

	[Address(RVA = "0x1C9462C", Offset = "0x1C9462C", Length = "0x58")]
	[Token(Token = "0x6001032")]
	internal void Blur(Focusable focusable, bool bIsFocusDelegated = false, DispatchMode dispatchMode = 1) { }

	[Address(RVA = "0x1C95920", Offset = "0x1C95920", Length = "0x94")]
	[Token(Token = "0x6001029")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void BlurLastFocusedElement() { }

	[Address(RVA = "0x1C959B4", Offset = "0x1C959B4", Length = "0xA4")]
	[Token(Token = "0x600102A")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void DoFocusChange(Focusable f) { }

	[Address(RVA = "0x1C95E6C", Offset = "0x1C95E6C", Length = "0xE4")]
	[Token(Token = "0x600102D")]
	internal Focusable FocusNextInDirection(Focusable currentFocusable, FocusChangeDirection direction) { }

	[Address(RVA = "0x1C95114", Offset = "0x1C95114", Length = "0x44")]
	[Token(Token = "0x6001021")]
	public Focusable get_focusedElement() { }

	[Address(RVA = "0x1C95044", Offset = "0x1C95044", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600101F")]
	private IFocusRing get_focusRing() { }

	[Address(RVA = "0x1C96E70", Offset = "0x1C96E70", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001038")]
	internal int get_imguiKeyboardControl() { }

	[Address(RVA = "0x1C96D44", Offset = "0x1C96D44", Length = "0x12C")]
	[Token(Token = "0x6001037")]
	internal bool GetFocusableParentForPointerEvent(Focusable target, out Focusable effectiveTarget) { }

	[Address(RVA = "0x1C95A58", Offset = "0x1C95A58", Length = "0x104")]
	[Token(Token = "0x600102C")]
	private static void GetFocusTargets(Focusable f, List<FocusedElement> outTargets) { }

	[Address(RVA = "0x1C95720", Offset = "0x1C95720", Length = "0xB0")]
	[Token(Token = "0x6001025")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal Focusable GetLeafFocusedElement() { }

	[Address(RVA = "0x1C95158", Offset = "0x1C95158", Length = "0x27C")]
	[Token(Token = "0x6001024")]
	internal Focusable GetRetargetedFocusedElement(VisualElement retargetAgainst) { }

	[Address(RVA = "0x1C96640", Offset = "0x1C96640", Length = "0x3FC")]
	[Token(Token = "0x6001031")]
	private void GrabFocus(Focusable focusable, Focusable willTakeFocusFrom, FocusChangeDirection direction, bool bIsFocusDelegated, DispatchMode dispatchMode) { }

	[Address(RVA = "0x1C95410", Offset = "0x1C95410", Length = "0x120")]
	[Token(Token = "0x6001022")]
	public void IgnoreEvent(EventBase evt) { }

	[Address(RVA = "0x1C95530", Offset = "0x1C95530", Length = "0x1F0")]
	[Token(Token = "0x6001023")]
	internal bool IsFocused(Focusable f) { }

	[Address(RVA = "0x1C953D4", Offset = "0x1C953D4", Length = "0x3C")]
	[Token(Token = "0x6001026")]
	private bool IsLocalElement(Focusable f) { }

	[Address(RVA = "0x1C957D0", Offset = "0x1C957D0", Length = "0xC8")]
	[Token(Token = "0x6001027")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool IsPendingFocus(Focusable f) { }

	[Address(RVA = "0x1C95B5C", Offset = "0x1C95B5C", Length = "0x310")]
	[Token(Token = "0x600102B")]
	internal void ProcessPendingFocusChange(Focusable f) { }

	[Address(RVA = "0x1C96C8C", Offset = "0x1C96C8C", Length = "0xB8")]
	[Token(Token = "0x6001036")]
	internal void ReevaluateFocus() { }

	[Address(RVA = "0x1C960CC", Offset = "0x1C960CC", Length = "0x3F8")]
	[Token(Token = "0x600102F")]
	private void ReleaseFocus(Focusable focusable, Focusable willGiveFocusTo, FocusChangeDirection direction, DispatchMode dispatchMode) { }

	[Address(RVA = "0x1C96E78", Offset = "0x1C96E78", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001039")]
	internal void set_imguiKeyboardControl(int value) { }

	[Address(RVA = "0x1C9504C", Offset = "0x1C9504C", Length = "0xC8")]
	[Token(Token = "0x6001020")]
	internal void set_selectedTextElement(TextElement value) { }

	[Address(RVA = "0x1C95898", Offset = "0x1C95898", Length = "0x88")]
	[Token(Token = "0x6001028")]
	internal void SetFocusToLastFocusedElement() { }

	[Address(RVA = "0x1C9453C", Offset = "0x1C9453C", Length = "0xB8")]
	[Token(Token = "0x6001033")]
	internal void SwitchFocus(Focusable newFocusedElement, bool bIsFocusDelegated = false, DispatchMode dispatchMode = 1) { }

	[Address(RVA = "0x1C94AEC", Offset = "0x1C94AEC", Length = "0x404")]
	[Token(Token = "0x6001034")]
	internal void SwitchFocus(Focusable newFocusedElement, FocusChangeDirection direction, bool bIsFocusDelegated = false, DispatchMode dispatchMode = 1) { }

	[Address(RVA = "0x1C96A3C", Offset = "0x1C96A3C", Length = "0x250")]
	[Token(Token = "0x6001035")]
	internal void SwitchFocusOnEvent(Focusable currentFocusable, EventBase e) { }

	[Address(RVA = "0x1C96E80", Offset = "0x1C96E80", Length = "0xF8")]
	[Token(Token = "0x600103A")]
	internal void SyncIMGUIFocus(int imguiKeyboardControlID, Focusable imguiContainerHavingKeyboardControl, bool forceSwitch) { }

}

