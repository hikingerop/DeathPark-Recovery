namespace UnityEngine.UIElements;

[Token(Token = "0x2000194")]
internal interface IDragAndDrop
{

	[Token(Token = "0x17000220")]
	public DragAndDropData data
	{
		[Token(Token = "0x6000C14")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6000C11")]
	public void AcceptDrag() { }

	[Token(Token = "0x6000C12")]
	public void DragCleanup() { }

	[Token(Token = "0x6000C14")]
	public DragAndDropData get_data() { }

	[Token(Token = "0x6000C13")]
	public void SetVisualMode(DragVisualMode visualMode) { }

	[Token(Token = "0x6000C0F")]
	public void StartDrag(StartDragArgs args, Vector3 pointerPosition) { }

	[Token(Token = "0x6000C10")]
	public void UpdateDrag(Vector3 pointerPosition) { }

}

