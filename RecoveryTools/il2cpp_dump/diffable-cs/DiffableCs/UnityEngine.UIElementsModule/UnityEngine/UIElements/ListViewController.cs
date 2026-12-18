namespace UnityEngine.UIElements;

[Token(Token = "0x200005B")]
public class ListViewController : BaseListViewController
{

	[Token(Token = "0x17000067")]
	protected ListView listView
	{
		[Address(RVA = "0x1B4552C", Offset = "0x1B4552C", Length = "0x7C")]
		[Token(Token = "0x6000312")]
		 get { } //Length: 124
	}

	[Address(RVA = "0x1B45948", Offset = "0x1B45948", Length = "0x8")]
	[Token(Token = "0x6000317")]
	public ListViewController() { }

	[Address(RVA = "0x1B4569C", Offset = "0x1B4569C", Length = "0x224")]
	[Token(Token = "0x6000314")]
	protected virtual void BindItem(VisualElement element, int index) { }

	[Address(RVA = "0x1B4590C", Offset = "0x1B4590C", Length = "0x3C")]
	[Token(Token = "0x6000316")]
	protected virtual void DestroyItem(VisualElement element) { }

	[Address(RVA = "0x1B4552C", Offset = "0x1B4552C", Length = "0x7C")]
	[Token(Token = "0x6000312")]
	protected ListView get_listView() { }

	[Address(RVA = "0x1B455A8", Offset = "0x1B455A8", Length = "0xF4")]
	[Token(Token = "0x6000313")]
	protected virtual VisualElement MakeItem() { }

	[Address(RVA = "0x1B458C0", Offset = "0x1B458C0", Length = "0x4C")]
	[Token(Token = "0x6000315")]
	protected virtual void UnbindItem(VisualElement element, int index) { }

}

