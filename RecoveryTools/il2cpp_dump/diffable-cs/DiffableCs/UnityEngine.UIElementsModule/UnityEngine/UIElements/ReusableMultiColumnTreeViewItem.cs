namespace UnityEngine.UIElements;

[Token(Token = "0x200006A")]
internal class ReusableMultiColumnTreeViewItem : ReusableTreeViewItem
{

	[Token(Token = "0x1700007E")]
	public virtual VisualElement rootElement
	{
		[Address(RVA = "0x1B47DDC", Offset = "0x1B47DDC", Length = "0x8")]
		[Token(Token = "0x60003B3")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1B482AC", Offset = "0x1B482AC", Length = "0x4")]
	[Token(Token = "0x60003B6")]
	public ReusableMultiColumnTreeViewItem() { }

	[Address(RVA = "0x1B47DDC", Offset = "0x1B47DDC", Length = "0x8")]
	[Token(Token = "0x60003B3")]
	public virtual VisualElement get_rootElement() { }

	[Address(RVA = "0x1B47DE4", Offset = "0x1B47DE4", Length = "0x4")]
	[Token(Token = "0x60003B4")]
	public virtual void Init(VisualElement item) { }

	[Address(RVA = "0x1B46770", Offset = "0x1B46770", Length = "0x3A8")]
	[Token(Token = "0x60003B5")]
	public void Init(VisualElement container, Columns columns) { }

}

