namespace UnityEngine.UIElements.Internal;

[Token(Token = "0x20005FE")]
internal class ColumnMover : PointerManipulator
{
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4001601")]
	private float m_StartPos; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4001602")]
	private float m_LastPos; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4001603")]
	private bool m_Active; //Field offset: 0x2C
	[FieldOffset(Offset = "0x2D")]
	[Token(Token = "0x4001604")]
	private bool m_Moving; //Field offset: 0x2D
	[FieldOffset(Offset = "0x2E")]
	[Token(Token = "0x4001605")]
	private bool m_Cancelled; //Field offset: 0x2E
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4001606")]
	private MultiColumnCollectionHeader m_Header; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4001607")]
	private VisualElement m_PreviewElement; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4001608")]
	private MultiColumnHeaderColumnMoveLocationPreview m_LocationPreviewElement; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4001609")]
	private Column m_ColumnToMove; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400160A")]
	private float m_ColumnToMovePos; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x400160B")]
	private float m_ColumnToMoveWidth; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400160C")]
	private Column m_DestinationColumn; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400160D")]
	private bool m_MoveBeforeDestination; //Field offset: 0x60
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400160E")]
	private ColumnLayout <columnLayout>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400160F")]
	private Action<ColumnMover> activeChanged; //Field offset: 0x70
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4001610")]
	private Action<ColumnMover> movingChanged; //Field offset: 0x78

	[Token(Token = "0x14000034")]
	public event Action<ColumnMover> activeChanged
	{
		[Address(RVA = "0x1C0EC64", Offset = "0x1C0EC64", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60029BE")]
		 add { } //Length: 176
		[Address(RVA = "0x1C0ED14", Offset = "0x1C0ED14", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60029BF")]
		 remove { } //Length: 176
	}

	[Token(Token = "0x14000035")]
	public event Action<ColumnMover> movingChanged
	{
		[Address(RVA = "0x1C0EDC4", Offset = "0x1C0EDC4", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60029C0")]
		 add { } //Length: 176
		[Address(RVA = "0x1C0EE74", Offset = "0x1C0EE74", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60029C1")]
		 remove { } //Length: 176
	}

	[Token(Token = "0x17000AC8")]
	public bool active
	{
		[Address(RVA = "0x1C0EBE4", Offset = "0x1C0EBE4", Length = "0x8")]
		[Token(Token = "0x60029BA")]
		 get { } //Length: 8
		[Address(RVA = "0x1C0EBEC", Offset = "0x1C0EBEC", Length = "0x38")]
		[Token(Token = "0x60029BB")]
		 set { } //Length: 56
	}

	[Token(Token = "0x17000AC7")]
	public ColumnLayout columnLayout
	{
		[Address(RVA = "0x1C0EBD4", Offset = "0x1C0EBD4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60029B8")]
		 get { } //Length: 8
		[Address(RVA = "0x1C0EBDC", Offset = "0x1C0EBDC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60029B9")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000AC9")]
	public bool moving
	{
		[Address(RVA = "0x1C0EC24", Offset = "0x1C0EC24", Length = "0x8")]
		[Token(Token = "0x60029BC")]
		 get { } //Length: 8
		[Address(RVA = "0x1C0EC2C", Offset = "0x1C0EC2C", Length = "0x38")]
		[Token(Token = "0x60029BD")]
		 set { } //Length: 56
	}

	[Address(RVA = "0x1C0EF24", Offset = "0x1C0EF24", Length = "0x74")]
	[Token(Token = "0x60029C2")]
	public ColumnMover() { }

	[Address(RVA = "0x1C0EC64", Offset = "0x1C0EC64", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60029BE")]
	public void add_activeChanged(Action<ColumnMover> value) { }

	[Address(RVA = "0x1C0EDC4", Offset = "0x1C0EDC4", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60029C0")]
	public void add_movingChanged(Action<ColumnMover> value) { }

	[Address(RVA = "0x1C0FF00", Offset = "0x1C0FF00", Length = "0x43C")]
	[Token(Token = "0x60029CF")]
	private void BeginDragMove(float pos) { }

	[Address(RVA = "0x1C1033C", Offset = "0x1C1033C", Length = "0x8")]
	[Token(Token = "0x60029D0")]
	internal void DragMove(float pos) { }

	[Address(RVA = "0x1C0FD74", Offset = "0x1C0FD74", Length = "0x120")]
	[Token(Token = "0x60029D3")]
	private void EndDragMove(bool cancelled) { }

	[Address(RVA = "0x1C0EBE4", Offset = "0x1C0EBE4", Length = "0x8")]
	[Token(Token = "0x60029BA")]
	public bool get_active() { }

	[Address(RVA = "0x1C0EBD4", Offset = "0x1C0EBD4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60029B8")]
	public ColumnLayout get_columnLayout() { }

	[Address(RVA = "0x1C0EC24", Offset = "0x1C0EC24", Length = "0x8")]
	[Token(Token = "0x60029BC")]
	public bool get_moving() { }

	[Address(RVA = "0x1C0FE94", Offset = "0x1C0FE94", Length = "0x6C")]
	[Token(Token = "0x60029CB")]
	private void OnKeyDown(KeyDownEvent e) { }

	[Address(RVA = "0x1C0FBB0", Offset = "0x1C0FBB0", Length = "0x78")]
	[Token(Token = "0x60029C8")]
	private void OnPointerCancel(PointerCancelEvent evt) { }

	[Address(RVA = "0x1C0FD10", Offset = "0x1C0FD10", Length = "0x64")]
	[Token(Token = "0x60029C9")]
	private void OnPointerCaptureOut(PointerCaptureOutEvent evt) { }

	[Address(RVA = "0x1C0F630", Offset = "0x1C0F630", Length = "0x80")]
	[Token(Token = "0x60029C5")]
	private void OnPointerDown(PointerDownEvent evt) { }

	[Address(RVA = "0x1C0F894", Offset = "0x1C0F894", Length = "0x64")]
	[Token(Token = "0x60029C6")]
	private void OnPointerMove(PointerMoveEvent evt) { }

	[Address(RVA = "0x1C0FA10", Offset = "0x1C0FA10", Length = "0x84")]
	[Token(Token = "0x60029C7")]
	private void OnPointerUp(PointerUpEvent evt) { }

	[Address(RVA = "0x1C0FC28", Offset = "0x1C0FC28", Length = "0xE8")]
	[Token(Token = "0x60029CA")]
	protected void ProcessCancelEvent(EventBase evt, int pointerId) { }

	[Address(RVA = "0x1C0F6B0", Offset = "0x1C0F6B0", Length = "0x1E4")]
	[Token(Token = "0x60029CC")]
	private void ProcessDownEvent(EventBase evt, Vector2 localPosition, int pointerId) { }

	[Address(RVA = "0x1C0F8F8", Offset = "0x1C0F8F8", Length = "0x118")]
	[Token(Token = "0x60029CD")]
	private void ProcessMoveEvent(EventBase e, Vector2 localPosition) { }

	[Address(RVA = "0x1C0FA94", Offset = "0x1C0FA94", Length = "0x11C")]
	[Token(Token = "0x60029CE")]
	private void ProcessUpEvent(EventBase evt, Vector2 localPosition, int pointerId) { }

	[Address(RVA = "0x1C0EF98", Offset = "0x1C0EF98", Length = "0x34C")]
	[Token(Token = "0x60029C3")]
	protected virtual void RegisterCallbacksOnTarget() { }

	[Address(RVA = "0x1C0ED14", Offset = "0x1C0ED14", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60029BF")]
	public void remove_activeChanged(Action<ColumnMover> value) { }

	[Address(RVA = "0x1C0EE74", Offset = "0x1C0EE74", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60029C1")]
	public void remove_movingChanged(Action<ColumnMover> value) { }

	[Address(RVA = "0x1C0EBEC", Offset = "0x1C0EBEC", Length = "0x38")]
	[Token(Token = "0x60029BB")]
	public void set_active(bool value) { }

	[Address(RVA = "0x1C0EBDC", Offset = "0x1C0EBDC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60029B9")]
	public void set_columnLayout(ColumnLayout value) { }

	[Address(RVA = "0x1C0EC2C", Offset = "0x1C0EC2C", Length = "0x38")]
	[Token(Token = "0x60029BD")]
	public void set_moving(bool value) { }

	[Address(RVA = "0x1C0F2E4", Offset = "0x1C0F2E4", Length = "0x34C")]
	[Token(Token = "0x60029C4")]
	protected virtual void UnregisterCallbacksFromTarget() { }

	[Address(RVA = "0x1C10344", Offset = "0x1C10344", Length = "0x32C")]
	[Token(Token = "0x60029D2")]
	private void UpdateMoveLocation() { }

	[Address(RVA = "0x1C10670", Offset = "0x1C10670", Length = "0x268")]
	[Token(Token = "0x60029D1")]
	private void UpdatePreviewPosition() { }

}

