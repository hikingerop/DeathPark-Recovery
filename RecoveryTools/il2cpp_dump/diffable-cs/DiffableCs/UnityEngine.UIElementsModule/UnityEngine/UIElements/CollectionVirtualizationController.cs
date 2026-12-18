namespace UnityEngine.UIElements;

[Token(Token = "0x2000060")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal abstract class CollectionVirtualizationController
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001C2")]
	protected readonly ScrollView m_ScrollView; //Field offset: 0x10

	[Token(Token = "0x1700006D")]
	public abstract IEnumerable<ReusableCollectionItem> activeItems
	{
		[Token(Token = "0x600034B")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700006B")]
	public abstract int firstVisibleIndex
	{
		[Token(Token = "0x600033D")]
		 get { } //Length: 0
		[Token(Token = "0x600033E")]
		 set { } //Length: 0
	}

	[Token(Token = "0x1700006C")]
	public abstract int visibleItemCount
	{
		[Token(Token = "0x600033F")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x1B47014", Offset = "0x1B47014", Length = "0x28")]
	[Token(Token = "0x6000340")]
	protected CollectionVirtualizationController(ScrollView scrollView) { }

	[Token(Token = "0x600034D")]
	internal abstract void EndDrag(int dropIndex) { }

	[Token(Token = "0x600034B")]
	public abstract IEnumerable<ReusableCollectionItem> get_activeItems() { }

	[Token(Token = "0x600033D")]
	public abstract int get_firstVisibleIndex() { }

	[Token(Token = "0x600033F")]
	public abstract int get_visibleItemCount() { }

	[Token(Token = "0x6000347")]
	public abstract float GetExpectedContentHeight() { }

	[Token(Token = "0x6000346")]
	public abstract float GetExpectedItemHeight(int index) { }

	[Token(Token = "0x6000345")]
	public abstract int GetIndexFromPosition(Vector2 position) { }

	[Token(Token = "0x6000348")]
	public abstract void OnFocusIn(VisualElement leafTarget) { }

	[Token(Token = "0x6000349")]
	public abstract void OnFocusOut(VisualElement willFocus) { }

	[Token(Token = "0x6000344")]
	public abstract void OnScroll(Vector2 offset) { }

	[Token(Token = "0x6000341")]
	public abstract void Refresh(bool rebuild) { }

	[Token(Token = "0x6000343")]
	public abstract void Resize(Vector2 size) { }

	[Token(Token = "0x6000342")]
	public abstract void ScrollToItem(int id) { }

	[Token(Token = "0x600033E")]
	protected abstract void set_firstVisibleIndex(int value) { }

	[Token(Token = "0x600034C")]
	internal abstract void StartDragItem(ReusableCollectionItem item) { }

	[Token(Token = "0x600034E")]
	public abstract void UnbindAll() { }

	[Token(Token = "0x600034A")]
	public abstract void UpdateBackground() { }

}

