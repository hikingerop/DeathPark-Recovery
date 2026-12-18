namespace UnityEngine.UIElements;

[Token(Token = "0x2000190")]
internal class DefaultDragAndDropClient : DragAndDropData, IDragAndDrop
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000795")]
	private readonly Hashtable m_GenericData; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000796")]
	private Label m_DraggedInfoLabel; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000797")]
	private DragVisualMode m_VisualMode; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000798")]
	private IEnumerable<Object> m_UnityObjectReferences; //Field offset: 0x30

	[Token(Token = "0x1700021B")]
	public override DragAndDropData data
	{
		[Address(RVA = "0x1C76C3C", Offset = "0x1C76C3C", Length = "0x4")]
		[Token(Token = "0x6000BF5")]
		 get { } //Length: 4
	}

	[Token(Token = "0x1700021A")]
	public virtual object source
	{
		[Address(RVA = "0x1C7631C", Offset = "0x1C7631C", Length = "0x50")]
		[Token(Token = "0x6000BEE")]
		 get { } //Length: 80
	}

	[Address(RVA = "0x1C762BC", Offset = "0x1C762BC", Length = "0x60")]
	[Token(Token = "0x6000BF6")]
	public DefaultDragAndDropClient() { }

	[Address(RVA = "0x1C76BDC", Offset = "0x1C76BDC", Length = "0x4")]
	[Token(Token = "0x6000BF2")]
	public override void AcceptDrag() { }

	[Address(RVA = "0x1C76BE8", Offset = "0x1C76BE8", Length = "0x54")]
	[Token(Token = "0x6000BF4")]
	public override void DragCleanup() { }

	[Address(RVA = "0x1C76C3C", Offset = "0x1C76C3C", Length = "0x4")]
	[Token(Token = "0x6000BF5")]
	public override DragAndDropData get_data() { }

	[Address(RVA = "0x1C7631C", Offset = "0x1C7631C", Length = "0x50")]
	[Token(Token = "0x6000BEE")]
	public virtual object get_source() { }

	[Address(RVA = "0x1C7636C", Offset = "0x1C7636C", Length = "0x64")]
	[Token(Token = "0x6000BEF")]
	public virtual object GetGenericData(string key) { }

	[Address(RVA = "0x1C76BE0", Offset = "0x1C76BE0", Length = "0x8")]
	[Token(Token = "0x6000BF3")]
	public override void SetVisualMode(DragVisualMode mode) { }

	[Address(RVA = "0x1C763D0", Offset = "0x1C763D0", Length = "0x680")]
	[Token(Token = "0x6000BF0")]
	public override void StartDrag(StartDragArgs args, Vector3 pointerPosition) { }

	[Address(RVA = "0x1C76A50", Offset = "0x1C76A50", Length = "0x18C")]
	[Token(Token = "0x6000BF1")]
	public override void UpdateDrag(Vector3 pointerPosition) { }

}

