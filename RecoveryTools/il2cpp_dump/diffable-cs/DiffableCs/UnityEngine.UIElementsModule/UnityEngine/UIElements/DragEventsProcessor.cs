namespace UnityEngine.UIElements;

[Token(Token = "0x2000191")]
internal abstract class DragEventsProcessor
{
	[Token(Token = "0x2000192")]
	public enum DragState
	{
		None = 0,
		CanStartDrag = 1,
		Dragging = 2,
	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000799")]
	private bool m_IsRegistered; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400079A")]
	private DragState m_DragState; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400079B")]
	private Vector3 m_Start; //Field offset: 0x18
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400079C")]
	private bool m_PendingPerformDrag; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400079D")]
	protected readonly VisualElement m_Target; //Field offset: 0x28

	[Token(Token = "0x1700021E")]
	protected IDragAndDrop dragAndDrop
	{
		[Address(RVA = "0x1C76C80", Offset = "0x1C76C80", Length = "0x20")]
		[Token(Token = "0x6000BF9")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700021F")]
	internal override bool isEditorContext
	{
		[Address(RVA = "0x1C76CA0", Offset = "0x1C76CA0", Length = "0x120")]
		[Token(Token = "0x6000BFA")]
		internal get { } //Length: 288
	}

	[Token(Token = "0x1700021C")]
	protected override bool supportsDragEvents
	{
		[Address(RVA = "0x1C76C40", Offset = "0x1C76C40", Length = "0x8")]
		[Token(Token = "0x6000BF7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700021D")]
	private bool useDragEvents
	{
		[Address(RVA = "0x1C76C48", Offset = "0x1C76C48", Length = "0x38")]
		[Token(Token = "0x6000BF8")]
		private get { } //Length: 56
	}

	[Address(RVA = "0x1C76DC0", Offset = "0x1C76DC0", Length = "0x134")]
	[Token(Token = "0x6000BFB")]
	internal DragEventsProcessor(VisualElement target) { }

	[Address(RVA = "0x1C77BE4", Offset = "0x1C77BE4", Length = "0x13C")]
	[Token(Token = "0x6000C0C")]
	private void CancelDragAndDrop(int releaseCapturePointerId = -1) { }

	[Token(Token = "0x6000C00")]
	protected abstract bool CanStartDrag(Vector3 pointerPosition) { }

	[Token(Token = "0x6000C04")]
	protected abstract void ClearDragAndDropUI(bool dragCancelled) { }

	[Address(RVA = "0x1C76C80", Offset = "0x1C76C80", Length = "0x20")]
	[Token(Token = "0x6000BF9")]
	protected IDragAndDrop get_dragAndDrop() { }

	[Address(RVA = "0x1C76CA0", Offset = "0x1C76CA0", Length = "0x120")]
	[Token(Token = "0x6000BFA")]
	internal override bool get_isEditorContext() { }

	[Address(RVA = "0x1C76C40", Offset = "0x1C76C40", Length = "0x8")]
	[Token(Token = "0x6000BF7")]
	protected override bool get_supportsDragEvents() { }

	[Address(RVA = "0x1C76C48", Offset = "0x1C76C48", Length = "0x38")]
	[Token(Token = "0x6000BF8")]
	private bool get_useDragEvents() { }

	[Address(RVA = "0x1C77AA0", Offset = "0x1C77AA0", Length = "0xE8")]
	[Token(Token = "0x6000C0E")]
	private DragEventsProcessor GetDropTarget(Vector2 position) { }

	[Token(Token = "0x6000C03")]
	protected private abstract void OnDrop(Vector3 pointerPosition) { }

	[Address(RVA = "0x1C77D28", Offset = "0x1C77D28", Length = "0xD4")]
	[Token(Token = "0x6000C0B")]
	private void OnGeometryChanged(GeometryChangedEvent evt) { }

	[Address(RVA = "0x1C77B98", Offset = "0x1C77B98", Length = "0x4C")]
	[Token(Token = "0x6000C09")]
	private void OnPointerCancelEvent(PointerCancelEvent evt) { }

	[Address(RVA = "0x1C77D20", Offset = "0x1C77D20", Length = "0x8")]
	[Token(Token = "0x6000C0A")]
	private void OnPointerCapturedOut(PointerCaptureOutEvent evt) { }

	[Address(RVA = "0x1C777CC", Offset = "0x1C777CC", Length = "0x94")]
	[Token(Token = "0x6000C05")]
	private void OnPointerDownEvent(PointerDownEvent evt) { }

	[Address(RVA = "0x1C77B88", Offset = "0x1C77B88", Length = "0x10")]
	[Token(Token = "0x6000C08")]
	private void OnPointerLeaveEvent(PointerLeaveEvent evt) { }

	[Address(RVA = "0x1C77DFC", Offset = "0x1C77DFC", Length = "0x550")]
	[Token(Token = "0x6000C0D")]
	private void OnPointerMoveEvent(PointerMoveEvent evt) { }

	[Address(RVA = "0x1C77860", Offset = "0x1C77860", Length = "0x9C")]
	[Token(Token = "0x6000C06")]
	private void OnPointerOutEvent(PointerOutEvent evt) { }

	[Address(RVA = "0x1C778FC", Offset = "0x1C778FC", Length = "0x1A4")]
	[Token(Token = "0x6000C07")]
	internal void OnPointerUpEvent(PointerUpEvent evt) { }

	[Address(RVA = "0x1C76EF4", Offset = "0x1C76EF4", Length = "0x3E8")]
	[Token(Token = "0x6000BFD")]
	private void RegisterCallbacksFromTarget() { }

	[Address(RVA = "0x1C772DC", Offset = "0x1C772DC", Length = "0x4")]
	[Token(Token = "0x6000BFC")]
	private void RegisterCallbacksFromTarget(AttachToPanelEvent evt) { }

	[Token(Token = "0x6000C01")]
	protected private abstract StartDragArgs StartDrag(Vector3 pointerPosition) { }

	[Address(RVA = "0x1C772E0", Offset = "0x1C772E0", Length = "0x8")]
	[Token(Token = "0x6000BFE")]
	private void UnregisterCallbacksFromTarget(DetachFromPanelEvent evt) { }

	[Address(RVA = "0x1C772E8", Offset = "0x1C772E8", Length = "0x4E4")]
	[Token(Token = "0x6000BFF")]
	internal void UnregisterCallbacksFromTarget(bool unregisterPanelEvents = false) { }

	[Token(Token = "0x6000C02")]
	protected private abstract void UpdateDrag(Vector3 pointerPosition) { }

}

