namespace UnityEngine.UIElements;

[Token(Token = "0x2000197")]
internal struct DragAndDropArgs : IListDragAndDropArgs
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40007A3")]
	private object <target>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40007A4")]
	private int <insertAtIndex>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40007A5")]
	private int <parentId>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40007A6")]
	private int <childIndex>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40007A7")]
	private DragAndDropPosition <dragAndDropPosition>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40007A8")]
	private DragAndDropData <dragAndDropData>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x1700022B")]
	public override int childIndex
	{
		[Address(RVA = "0x1C78384", Offset = "0x1C78384", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000C23")]
		 get { } //Length: 8
		[Address(RVA = "0x1C7838C", Offset = "0x1C7838C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C24")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700022D")]
	public override DragAndDropData dragAndDropData
	{
		[Address(RVA = "0x1C783A4", Offset = "0x1C783A4", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000C27")]
		 get { } //Length: 8
		[Address(RVA = "0x1C783AC", Offset = "0x1C783AC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C28")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700022C")]
	public override DragAndDropPosition dragAndDropPosition
	{
		[Address(RVA = "0x1C78394", Offset = "0x1C78394", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000C25")]
		 get { } //Length: 8
		[Address(RVA = "0x1C7839C", Offset = "0x1C7839C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C26")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000229")]
	public override int insertAtIndex
	{
		[Address(RVA = "0x1C78364", Offset = "0x1C78364", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000C1F")]
		 get { } //Length: 8
		[Address(RVA = "0x1C7836C", Offset = "0x1C7836C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C20")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700022A")]
	public override int parentId
	{
		[Address(RVA = "0x1C78374", Offset = "0x1C78374", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000C21")]
		 get { } //Length: 8
		[Address(RVA = "0x1C7837C", Offset = "0x1C7837C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C22")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000228")]
	public object target
	{
		[Address(RVA = "0x1C7835C", Offset = "0x1C7835C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C1E")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1C78384", Offset = "0x1C78384", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000C23")]
	public override int get_childIndex() { }

	[Address(RVA = "0x1C783A4", Offset = "0x1C783A4", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000C27")]
	public override DragAndDropData get_dragAndDropData() { }

	[Address(RVA = "0x1C78394", Offset = "0x1C78394", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000C25")]
	public override DragAndDropPosition get_dragAndDropPosition() { }

	[Address(RVA = "0x1C78364", Offset = "0x1C78364", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000C1F")]
	public override int get_insertAtIndex() { }

	[Address(RVA = "0x1C78374", Offset = "0x1C78374", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000C21")]
	public override int get_parentId() { }

	[Address(RVA = "0x1C7838C", Offset = "0x1C7838C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C24")]
	public void set_childIndex(int value) { }

	[Address(RVA = "0x1C783AC", Offset = "0x1C783AC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C28")]
	public void set_dragAndDropData(DragAndDropData value) { }

	[Address(RVA = "0x1C7839C", Offset = "0x1C7839C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C26")]
	public void set_dragAndDropPosition(DragAndDropPosition value) { }

	[Address(RVA = "0x1C7836C", Offset = "0x1C7836C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C20")]
	public void set_insertAtIndex(int value) { }

	[Address(RVA = "0x1C7837C", Offset = "0x1C7837C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C22")]
	public void set_parentId(int value) { }

	[Address(RVA = "0x1C7835C", Offset = "0x1C7835C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C1E")]
	public void set_target(object value) { }

}

