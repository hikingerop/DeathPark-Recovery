namespace UnityEngine.UIElements.Internal;

[Token(Token = "0x2000600")]
internal class ColumnResizer : PointerManipulator
{
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4001613")]
	private Vector2 m_Start; //Field offset: 0x24
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4001614")]
	protected bool m_Active; //Field offset: 0x2C
	[FieldOffset(Offset = "0x2D")]
	[Token(Token = "0x4001615")]
	private bool m_Resizing; //Field offset: 0x2D
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4001616")]
	private MultiColumnCollectionHeader m_Header; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4001617")]
	private Column m_Column; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4001618")]
	private VisualElement m_PreviewElement; //Field offset: 0x40
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4001619")]
	private ColumnLayout <columnLayout>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400161A")]
	private bool <preview>k__BackingField; //Field offset: 0x50

	[Token(Token = "0x17000ACA")]
	public ColumnLayout columnLayout
	{
		[Address(RVA = "0x1C10AA8", Offset = "0x1C10AA8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60029D6")]
		 get { } //Length: 8
		[Address(RVA = "0x1C10AB0", Offset = "0x1C10AB0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60029D7")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000ACB")]
	public bool preview
	{
		[Address(RVA = "0x1C10AB8", Offset = "0x1C10AB8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60029D8")]
		 get { } //Length: 8
		[Address(RVA = "0x1C10AC0", Offset = "0x1C10AC0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60029D9")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1C10AC8", Offset = "0x1C10AC8", Length = "0x80")]
	[Token(Token = "0x60029DA")]
	public ColumnResizer(Column column) { }

	[Address(RVA = "0x1C112B0", Offset = "0x1C112B0", Length = "0x48")]
	[Token(Token = "0x60029E1")]
	private void BeginDragResize(float pos) { }

	[Address(RVA = "0x1C113F4", Offset = "0x1C113F4", Length = "0x40")]
	[Token(Token = "0x60029E2")]
	private void DragResize(float pos) { }

	[Address(RVA = "0x1C11044", Offset = "0x1C11044", Length = "0x5C")]
	[Token(Token = "0x60029E4")]
	private void EndDragResize(float pos, bool cancelled) { }

	[Address(RVA = "0x1C10AA8", Offset = "0x1C10AA8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60029D6")]
	public ColumnLayout get_columnLayout() { }

	[Address(RVA = "0x1C10AB8", Offset = "0x1C10AB8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60029D8")]
	public bool get_preview() { }

	[Address(RVA = "0x1C10FD0", Offset = "0x1C10FD0", Length = "0x74")]
	[Token(Token = "0x60029DD")]
	private void OnKeyDown(KeyDownEvent e) { }

	[Address(RVA = "0x1C110A0", Offset = "0x1C110A0", Length = "0x210")]
	[Token(Token = "0x60029DE")]
	private void OnPointerDown(PointerDownEvent e) { }

	[Address(RVA = "0x1C112F8", Offset = "0x1C112F8", Length = "0xFC")]
	[Token(Token = "0x60029DF")]
	private void OnPointerMove(PointerMoveEvent e) { }

	[Address(RVA = "0x1C11434", Offset = "0x1C11434", Length = "0x130")]
	[Token(Token = "0x60029E0")]
	private void OnPointerUp(PointerUpEvent e) { }

	[Address(RVA = "0x1C10B48", Offset = "0x1C10B48", Length = "0x244")]
	[Token(Token = "0x60029DB")]
	protected virtual void RegisterCallbacksOnTarget() { }

	[Address(RVA = "0x1C10AB0", Offset = "0x1C10AB0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60029D7")]
	public void set_columnLayout(ColumnLayout value) { }

	[Address(RVA = "0x1C10AC0", Offset = "0x1C10AC0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60029D9")]
	public void set_preview(bool value) { }

	[Address(RVA = "0x1C10D8C", Offset = "0x1C10D8C", Length = "0x244")]
	[Token(Token = "0x60029DC")]
	protected virtual void UnregisterCallbacksFromTarget() { }

	[Address(RVA = "0x1C11564", Offset = "0x1C11564", Length = "0x108")]
	[Token(Token = "0x60029E3")]
	private void UpdatePreviewPosition() { }

}

