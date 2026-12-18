namespace UnityEngine.UIElements;

[Token(Token = "0x2000069")]
internal class ReusableMultiColumnListViewItem : ReusableListViewItem
{

	[Token(Token = "0x1700007D")]
	public virtual VisualElement rootElement
	{
		[Address(RVA = "0x1B47D7C", Offset = "0x1B47D7C", Length = "0x8")]
		[Token(Token = "0x60003AF")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1B47D88", Offset = "0x1B47D88", Length = "0x54")]
	[Token(Token = "0x60003B2")]
	public ReusableMultiColumnListViewItem() { }

	[Address(RVA = "0x1B47D7C", Offset = "0x1B47D7C", Length = "0x8")]
	[Token(Token = "0x60003AF")]
	public virtual VisualElement get_rootElement() { }

	[Address(RVA = "0x1B47D84", Offset = "0x1B47D84", Length = "0x4")]
	[Token(Token = "0x60003B0")]
	public virtual void Init(VisualElement item) { }

	[Address(RVA = "0x1B45BB4", Offset = "0x1B45BB4", Length = "0x3B8")]
	[Token(Token = "0x60003B1")]
	public void Init(VisualElement container, Columns columns, bool usesAnimatedDrag) { }

}

