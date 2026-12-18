namespace UnityEngine.UIElements;

[Token(Token = "0x200005F")]
public abstract class TreeViewController : BaseTreeViewController
{

	[Token(Token = "0x1700006A")]
	protected TreeView treeView
	{
		[Address(RVA = "0x1B46C38", Offset = "0x1B46C38", Length = "0x7C")]
		[Token(Token = "0x6000337")]
		 get { } //Length: 124
	}

	[Address(RVA = "0x1B46FC0", Offset = "0x1B46FC0", Length = "0x54")]
	[Token(Token = "0x600033C")]
	protected TreeViewController() { }

	[Address(RVA = "0x1B46DA8", Offset = "0x1B46DA8", Length = "0x190")]
	[Token(Token = "0x6000339")]
	protected virtual void BindItem(VisualElement element, int index) { }

	[Address(RVA = "0x1B46F84", Offset = "0x1B46F84", Length = "0x3C")]
	[Token(Token = "0x600033B")]
	protected virtual void DestroyItem(VisualElement element) { }

	[Address(RVA = "0x1B46C38", Offset = "0x1B46C38", Length = "0x7C")]
	[Token(Token = "0x6000337")]
	protected TreeView get_treeView() { }

	[Address(RVA = "0x1B46CB4", Offset = "0x1B46CB4", Length = "0xF4")]
	[Token(Token = "0x6000338")]
	protected virtual VisualElement MakeItem() { }

	[Address(RVA = "0x1B46F38", Offset = "0x1B46F38", Length = "0x4C")]
	[Token(Token = "0x600033A")]
	protected virtual void UnbindItem(VisualElement element, int index) { }

}

