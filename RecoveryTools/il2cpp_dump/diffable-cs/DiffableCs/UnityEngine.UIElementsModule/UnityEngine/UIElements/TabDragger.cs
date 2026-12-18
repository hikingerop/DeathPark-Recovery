namespace UnityEngine.UIElements;

[Token(Token = "0x2000152")]
internal class TabDragger : PointerManipulator
{
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40006B1")]
	private float m_StartPos; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40006B2")]
	private float m_LastPos; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40006B3")]
	private bool m_Moving; //Field offset: 0x2C
	[FieldOffset(Offset = "0x2D")]
	[Token(Token = "0x40006B4")]
	private bool m_Cancelled; //Field offset: 0x2D
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40006B5")]
	private VisualElement m_Header; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40006B6")]
	private TabView m_TabView; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40006B7")]
	private VisualElement m_PreviewElement; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40006B8")]
	private TabDragLocationPreview m_LocationPreviewElement; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40006B9")]
	private VisualElement m_TabToMove; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40006BA")]
	private float m_TabToMovePos; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40006BB")]
	private VisualElement m_DestinationTab; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40006BC")]
	private bool m_MoveBeforeDestination; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x40006BD")]
	private int m_DraggingPointerId; //Field offset: 0x6C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40006BE")]
	private TabLayout <tabLayout>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40006BF")]
	private bool <active>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x79")]
	[Token(Token = "0x40006C0")]
	private bool <isVertical>k__BackingField; //Field offset: 0x79

	[Token(Token = "0x170001C0")]
	internal bool active
	{
		[Address(RVA = "0x1C60D5C", Offset = "0x1C60D5C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000A43")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C60D64", Offset = "0x1C60D64", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000A44")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170001C1")]
	internal bool isVertical
	{
		[Address(RVA = "0x1C60D6C", Offset = "0x1C60D6C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000A45")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C60D74", Offset = "0x1C60D74", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000A46")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170001C2")]
	internal bool moving
	{
		[Address(RVA = "0x1C60D7C", Offset = "0x1C60D7C", Length = "0x8")]
		[Token(Token = "0x6000A47")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C60D84", Offset = "0x1C60D84", Length = "0xA0")]
		[Token(Token = "0x6000A48")]
		private set { } //Length: 160
	}

	[Token(Token = "0x170001BF")]
	private TabLayout tabLayout
	{
		[Address(RVA = "0x1C60D4C", Offset = "0x1C60D4C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000A41")]
		private get { } //Length: 8
		[Address(RVA = "0x1C60D54", Offset = "0x1C60D54", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000A42")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1C60E24", Offset = "0x1C60E24", Length = "0xA8")]
	[Token(Token = "0x6000A49")]
	public TabDragger() { }

	[Address(RVA = "0x1C61EB4", Offset = "0x1C61EB4", Length = "0x410")]
	[Token(Token = "0x6000A56")]
	private void BeginDragMove(float pos) { }

	[Address(RVA = "0x1C622C4", Offset = "0x1C622C4", Length = "0x8")]
	[Token(Token = "0x6000A57")]
	private void DragMove(float pos) { }

	[Address(RVA = "0x1C61CD0", Offset = "0x1C61CD0", Length = "0x108")]
	[Token(Token = "0x6000A5A")]
	private void EndDragMove(bool cancelled) { }

	[Address(RVA = "0x1C60D5C", Offset = "0x1C60D5C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000A43")]
	internal bool get_active() { }

	[Address(RVA = "0x1C60D6C", Offset = "0x1C60D6C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000A45")]
	internal bool get_isVertical() { }

	[Address(RVA = "0x1C60D7C", Offset = "0x1C60D7C", Length = "0x8")]
	[Token(Token = "0x6000A47")]
	internal bool get_moving() { }

	[Address(RVA = "0x1C60D4C", Offset = "0x1C60D4C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000A41")]
	private TabLayout get_tabLayout() { }

	[Address(RVA = "0x1C61DD8", Offset = "0x1C61DD8", Length = "0xDC")]
	[Token(Token = "0x6000A52")]
	private void OnKeyDown(KeyDownEvent e) { }

	[Address(RVA = "0x1C61B30", Offset = "0x1C61B30", Length = "0x78")]
	[Token(Token = "0x6000A4F")]
	private void OnPointerCancel(PointerCancelEvent evt) { }

	[Address(RVA = "0x1C61C6C", Offset = "0x1C61C6C", Length = "0x64")]
	[Token(Token = "0x6000A50")]
	private void OnPointerCaptureOut(PointerCaptureOutEvent evt) { }

	[Address(RVA = "0x1C61564", Offset = "0x1C61564", Length = "0xA0")]
	[Token(Token = "0x6000A4C")]
	private void OnPointerDown(PointerDownEvent evt) { }

	[Address(RVA = "0x1C6186C", Offset = "0x1C6186C", Length = "0x64")]
	[Token(Token = "0x6000A4D")]
	private void OnPointerMove(PointerMoveEvent evt) { }

	[Address(RVA = "0x1C619F0", Offset = "0x1C619F0", Length = "0x84")]
	[Token(Token = "0x6000A4E")]
	private void OnPointerUp(PointerUpEvent evt) { }

	[Address(RVA = "0x1C61BA8", Offset = "0x1C61BA8", Length = "0xC4")]
	[Token(Token = "0x6000A51")]
	private void ProcessCancelEvent(EventBase evt, int pointerId) { }

	[Address(RVA = "0x1C61604", Offset = "0x1C61604", Length = "0x268")]
	[Token(Token = "0x6000A53")]
	private void ProcessDownEvent(EventBase evt, Vector2 localPosition, int pointerId) { }

	[Address(RVA = "0x1C618D0", Offset = "0x1C618D0", Length = "0x120")]
	[Token(Token = "0x6000A54")]
	private void ProcessMoveEvent(EventBase e, Vector2 localPosition) { }

	[Address(RVA = "0x1C61A74", Offset = "0x1C61A74", Length = "0xBC")]
	[Token(Token = "0x6000A55")]
	private void ProcessUpEvent(EventBase evt, Vector2 localPosition, int pointerId) { }

	[Address(RVA = "0x1C60ECC", Offset = "0x1C60ECC", Length = "0x34C")]
	[Token(Token = "0x6000A4A")]
	protected virtual void RegisterCallbacksOnTarget() { }

	[Address(RVA = "0x1C60D64", Offset = "0x1C60D64", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000A44")]
	internal void set_active(bool value) { }

	[Address(RVA = "0x1C60D74", Offset = "0x1C60D74", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000A46")]
	internal void set_isVertical(bool value) { }

	[Address(RVA = "0x1C60D84", Offset = "0x1C60D84", Length = "0xA0")]
	[Token(Token = "0x6000A48")]
	private void set_moving(bool value) { }

	[Address(RVA = "0x1C60D54", Offset = "0x1C60D54", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000A42")]
	private void set_tabLayout(TabLayout value) { }

	[Address(RVA = "0x1C61218", Offset = "0x1C61218", Length = "0x34C")]
	[Token(Token = "0x6000A4B")]
	protected virtual void UnregisterCallbacksFromTarget() { }

	[Address(RVA = "0x1C62438", Offset = "0x1C62438", Length = "0x238")]
	[Token(Token = "0x6000A59")]
	private void UpdateMoveLocation() { }

	[Address(RVA = "0x1C62670", Offset = "0x1C62670", Length = "0x584")]
	[Token(Token = "0x6000A58")]
	private void UpdatePreviewPosition() { }

}

