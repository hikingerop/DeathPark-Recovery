namespace UnityEngine.UIElements;

[IsReadOnly]
[Token(Token = "0x200019D")]
public struct HandleDragAndDropArgs
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40007B8")]
	private readonly DragAndDropArgs m_DragAndDropArgs; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40007B9")]
	private readonly Vector2 <position>k__BackingField; //Field offset: 0x20

	[Address(RVA = "0x1C783DC", Offset = "0x1C783DC", Length = "0x10")]
	[Token(Token = "0x6000C32")]
	internal HandleDragAndDropArgs(Vector2 position, DragAndDropArgs dragAndDropArgs) { }

}

