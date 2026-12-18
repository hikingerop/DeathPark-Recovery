namespace UnityEngine.UIElements;

[Token(Token = "0x200045A")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class TextSelectingManipulator
{
	[Token(Token = "0x4000E71")]
	private const int k_DragThresholdSqr = 16; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E6B")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal TextSelectingUtilities m_SelectingUtilities; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E6C")]
	private bool selectAllOnMouseUp; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000E6D")]
	private TextElement m_TextElement; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000E6E")]
	private Vector2 m_ClickStartPosition; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000E6F")]
	private bool m_Dragged; //Field offset: 0x30
	[FieldOffset(Offset = "0x31")]
	[Token(Token = "0x4000E70")]
	private bool m_IsClicking; //Field offset: 0x31
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000E72")]
	private int m_ConsecutiveMouseDownCount; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000E73")]
	private long m_LastMouseDownTimeStamp; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000E74")]
	private readonly Event m_ImguiEvent; //Field offset: 0x40

	[Token(Token = "0x170008A3")]
	internal int cursorIndex
	{
		[Address(RVA = "0x1B96D04", Offset = "0x1B96D04", Length = "0x18")]
		[Token(Token = "0x6002057")]
		internal get { } //Length: 24
		[Address(RVA = "0x1B96D1C", Offset = "0x1B96D1C", Length = "0x18")]
		[Token(Token = "0x6002058")]
		internal set { } //Length: 24
	}

	[Token(Token = "0x170008A2")]
	internal bool isClicking
	{
		[Address(RVA = "0x1B96AB8", Offset = "0x1B96AB8", Length = "0x8")]
		[Token(Token = "0x6002054")]
		internal get { } //Length: 8
		[Address(RVA = "0x1B96AC0", Offset = "0x1B96AC0", Length = "0x18")]
		[Token(Token = "0x6002055")]
		private set { } //Length: 24
	}

	[Token(Token = "0x170008A4")]
	internal int selectIndex
	{
		[Address(RVA = "0x1B96D34", Offset = "0x1B96D34", Length = "0x18")]
		[Token(Token = "0x6002059")]
		internal get { } //Length: 24
		[Address(RVA = "0x1B96D4C", Offset = "0x1B96D4C", Length = "0x18")]
		[Token(Token = "0x600205A")]
		internal set { } //Length: 24
	}

	[Address(RVA = "0x1B96AD8", Offset = "0x1B96AD8", Length = "0x22C")]
	[Token(Token = "0x6002056")]
	public TextSelectingManipulator(TextElement textElement) { }

	[Address(RVA = "0x1B96D04", Offset = "0x1B96D04", Length = "0x18")]
	[Token(Token = "0x6002057")]
	internal int get_cursorIndex() { }

	[Address(RVA = "0x1B96AB8", Offset = "0x1B96AB8", Length = "0x8")]
	[Token(Token = "0x6002054")]
	internal bool get_isClicking() { }

	[Address(RVA = "0x1B96D34", Offset = "0x1B96D34", Length = "0x18")]
	[Token(Token = "0x6002059")]
	internal int get_selectIndex() { }

	[Address(RVA = "0x1B97070", Offset = "0x1B97070", Length = "0x32C")]
	[Token(Token = "0x6002061")]
	internal void HandleEventBubbleUp(EventBase evt) { }

	[Address(RVA = "0x1B97058", Offset = "0x1B97058", Length = "0x18")]
	[Token(Token = "0x6002060")]
	internal bool HasFocus() { }

	[Address(RVA = "0x1B96ED4", Offset = "0x1B96ED4", Length = "0x18")]
	[Token(Token = "0x600205F")]
	internal bool HasSelection() { }

	[Address(RVA = "0x1B98094", Offset = "0x1B98094", Length = "0x24")]
	[Token(Token = "0x600206A")]
	private bool MoveDistanceQualifiesForDrag(Vector2 start, Vector2 current) { }

	[Address(RVA = "0x1B975C8", Offset = "0x1B975C8", Length = "0xC0")]
	[Token(Token = "0x6002063")]
	private void OnBlurEvent() { }

	[Address(RVA = "0x1B96EEC", Offset = "0x1B96EEC", Length = "0x154")]
	[Token(Token = "0x600205D")]
	private void OnCursorIndexChange() { }

	[Address(RVA = "0x1B9780C", Offset = "0x1B9780C", Length = "0x11C")]
	[Token(Token = "0x6002069")]
	private void OnExecuteCommandEvent(ExecuteCommandEvent evt) { }

	[Address(RVA = "0x1B9739C", Offset = "0x1B9739C", Length = "0x22C")]
	[Token(Token = "0x6002062")]
	private void OnFocusEvent() { }

	[Address(RVA = "0x1B97928", Offset = "0x1B97928", Length = "0x74")]
	[Token(Token = "0x6002064")]
	private void OnKeyDown(KeyDownEvent evt) { }

	[Address(RVA = "0x1B9799C", Offset = "0x1B9799C", Length = "0x40C")]
	[Token(Token = "0x6002065")]
	private void OnPointerDownEvent(PointerDownEvent evt) { }

	[Address(RVA = "0x1B97DA8", Offset = "0x1B97DA8", Length = "0x230")]
	[Token(Token = "0x6002066")]
	private void OnPointerMoveEvent(PointerMoveEvent evt) { }

	[Address(RVA = "0x1B97FD8", Offset = "0x1B97FD8", Length = "0xBC")]
	[Token(Token = "0x6002067")]
	private void OnPointerUpEvent(PointerUpEvent evt) { }

	[Address(RVA = "0x1B96D64", Offset = "0x1B96D64", Length = "0x1C")]
	[Token(Token = "0x600205B")]
	private void OnRevealCursor() { }

	[Address(RVA = "0x1B96D80", Offset = "0x1B96D80", Length = "0x154")]
	[Token(Token = "0x600205C")]
	private void OnSelectIndexChange() { }

	[Address(RVA = "0x1B97688", Offset = "0x1B97688", Length = "0x184")]
	[Token(Token = "0x6002068")]
	private void OnValidateCommandEvent(ValidateCommandEvent evt) { }

	[Address(RVA = "0x1B97040", Offset = "0x1B97040", Length = "0x18")]
	[Token(Token = "0x600205E")]
	internal bool RevealCursor() { }

	[Address(RVA = "0x1B96D1C", Offset = "0x1B96D1C", Length = "0x18")]
	[Token(Token = "0x6002058")]
	internal void set_cursorIndex(int value) { }

	[Address(RVA = "0x1B96AC0", Offset = "0x1B96AC0", Length = "0x18")]
	[Token(Token = "0x6002055")]
	private void set_isClicking(bool value) { }

	[Address(RVA = "0x1B96D4C", Offset = "0x1B96D4C", Length = "0x18")]
	[Token(Token = "0x600205A")]
	internal void set_selectIndex(int value) { }

}

