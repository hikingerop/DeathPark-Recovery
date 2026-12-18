namespace UnityEngine.UIElements;

[Token(Token = "0x2000196")]
internal interface IListDragAndDropArgs
{

	[Token(Token = "0x17000225")]
	public int childIndex
	{
		[Token(Token = "0x6000C1B")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000226")]
	public DragAndDropData dragAndDropData
	{
		[Token(Token = "0x6000C1C")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000227")]
	public DragAndDropPosition dragAndDropPosition
	{
		[Token(Token = "0x6000C1D")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000223")]
	public int insertAtIndex
	{
		[Token(Token = "0x6000C19")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000224")]
	public int parentId
	{
		[Token(Token = "0x6000C1A")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6000C1B")]
	public int get_childIndex() { }

	[Token(Token = "0x6000C1C")]
	public DragAndDropData get_dragAndDropData() { }

	[Token(Token = "0x6000C1D")]
	public DragAndDropPosition get_dragAndDropPosition() { }

	[Token(Token = "0x6000C19")]
	public int get_insertAtIndex() { }

	[Token(Token = "0x6000C1A")]
	public int get_parentId() { }

}

