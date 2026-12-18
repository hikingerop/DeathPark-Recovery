namespace UnityEngine.UIElements;

[Token(Token = "0x2000164")]
public class TreeView : BaseTreeView
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000165")]
	internal class UxmlFactory : UxmlFactory<TreeView, UxmlTraits>
	{

		[Address(RVA = "0x1C675C8", Offset = "0x1C675C8", Length = "0x48")]
		[Token(Token = "0x6000AD9")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000166")]
	internal class UxmlTraits : UxmlTraits
	{
		[FieldOffset(Offset = "0xD0")]
		[Token(Token = "0x400070C")]
		private UxmlAssetAttributeDescription<VisualTreeAsset> m_ItemTemplate; //Field offset: 0xD0

		[Address(RVA = "0x1C67734", Offset = "0x1C67734", Length = "0xA0")]
		[Token(Token = "0x6000ADB")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C67610", Offset = "0x1C67610", Length = "0x124")]
		[Token(Token = "0x6000ADA")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x4000701")]
	internal static readonly BindingId itemTemplateProperty; //Field offset: 0x0
	[Token(Token = "0x4000702")]
	internal static readonly BindingId makeItemProperty; //Field offset: 0x98
	[Token(Token = "0x4000703")]
	internal static readonly BindingId bindItemProperty; //Field offset: 0x130
	[Token(Token = "0x4000704")]
	internal static readonly BindingId unbindItemProperty; //Field offset: 0x1C8
	[Token(Token = "0x4000705")]
	internal static readonly BindingId destroyItemProperty; //Field offset: 0x260
	[FieldOffset(Offset = "0x5C0")]
	[Token(Token = "0x4000706")]
	private Func<VisualElement> m_MakeItem; //Field offset: 0x5C0
	[FieldOffset(Offset = "0x5C8")]
	[Token(Token = "0x4000707")]
	private Func<VisualElement> m_TemplateMakeItem; //Field offset: 0x5C8
	[FieldOffset(Offset = "0x5D0")]
	[Token(Token = "0x4000708")]
	private VisualTreeAsset m_ItemTemplate; //Field offset: 0x5D0
	[FieldOffset(Offset = "0x5D8")]
	[Token(Token = "0x4000709")]
	private Action<VisualElement, Int32> m_BindItem; //Field offset: 0x5D8
	[FieldOffset(Offset = "0x5E0")]
	[Token(Token = "0x400070A")]
	private Action<VisualElement, Int32> m_UnbindItem; //Field offset: 0x5E0
	[FieldOffset(Offset = "0x5E8")]
	[Token(Token = "0x400070B")]
	private Action<VisualElement> m_DestroyItem; //Field offset: 0x5E8

	[CreateProperty]
	[Token(Token = "0x170001D7")]
	public Action<VisualElement, Int32> bindItem
	{
		[Address(RVA = "0x1C670DC", Offset = "0x1C670DC", Length = "0x8")]
		[Token(Token = "0x6000ACE")]
		 get { } //Length: 8
		[Address(RVA = "0x1C670E4", Offset = "0x1C670E4", Length = "0x98")]
		[Token(Token = "0x6000ACF")]
		 set { } //Length: 152
	}

	[CreateProperty]
	[Token(Token = "0x170001D9")]
	public Action<VisualElement> destroyItem
	{
		[Address(RVA = "0x1C67210", Offset = "0x1C67210", Length = "0x8")]
		[Token(Token = "0x6000AD2")]
		 get { } //Length: 8
		[Address(RVA = "0x1C67218", Offset = "0x1C67218", Length = "0x8C")]
		[Token(Token = "0x6000AD3")]
		 set { } //Length: 140
	}

	[CreateProperty]
	[Token(Token = "0x170001D6")]
	public VisualTreeAsset itemTemplate
	{
		[Address(RVA = "0x1C66F04", Offset = "0x1C66F04", Length = "0x8")]
		[Token(Token = "0x6000ACB")]
		 get { } //Length: 8
		[Address(RVA = "0x1C66F0C", Offset = "0x1C66F0C", Length = "0xEC")]
		[Token(Token = "0x6000ACC")]
		 set { } //Length: 236
	}

	[CreateProperty]
	[Token(Token = "0x170001D5")]
	public Func<VisualElement> makeItem
	{
		[Address(RVA = "0x1C66E64", Offset = "0x1C66E64", Length = "0x8")]
		[Token(Token = "0x6000AC9")]
		 get { } //Length: 8
		[Address(RVA = "0x1C66E6C", Offset = "0x1C66E6C", Length = "0x98")]
		[Token(Token = "0x6000ACA")]
		 set { } //Length: 152
	}

	[CreateProperty]
	[Token(Token = "0x170001D8")]
	public Action<VisualElement, Int32> unbindItem
	{
		[Address(RVA = "0x1C6717C", Offset = "0x1C6717C", Length = "0x8")]
		[Token(Token = "0x6000AD0")]
		 get { } //Length: 8
		[Address(RVA = "0x1C67184", Offset = "0x1C67184", Length = "0x8C")]
		[Token(Token = "0x6000AD1")]
		 set { } //Length: 140
	}

	[Address(RVA = "0x1C67428", Offset = "0x1C67428", Length = "0x1A0")]
	[Token(Token = "0x6000AD8")]
	private static TreeView() { }

	[Address(RVA = "0x1C6734C", Offset = "0x1C6734C", Length = "0xC")]
	[Token(Token = "0x6000AD6")]
	public TreeView() { }

	[Address(RVA = "0x1C67358", Offset = "0x1C67358", Length = "0xD0")]
	[Token(Token = "0x6000AD7")]
	public TreeView(Func<VisualElement> makeItem, Action<VisualElement, Int32> bindItem) { }

	[Address(RVA = "0x1C672E4", Offset = "0x1C672E4", Length = "0x68")]
	[Token(Token = "0x6000AD5")]
	protected virtual CollectionViewController CreateViewController() { }

	[Address(RVA = "0x1C670DC", Offset = "0x1C670DC", Length = "0x8")]
	[Token(Token = "0x6000ACE")]
	public Action<VisualElement, Int32> get_bindItem() { }

	[Address(RVA = "0x1C67210", Offset = "0x1C67210", Length = "0x8")]
	[Token(Token = "0x6000AD2")]
	public Action<VisualElement> get_destroyItem() { }

	[Address(RVA = "0x1C66F04", Offset = "0x1C66F04", Length = "0x8")]
	[Token(Token = "0x6000ACB")]
	public VisualTreeAsset get_itemTemplate() { }

	[Address(RVA = "0x1C66E64", Offset = "0x1C66E64", Length = "0x8")]
	[Token(Token = "0x6000AC9")]
	public Func<VisualElement> get_makeItem() { }

	[Address(RVA = "0x1C6717C", Offset = "0x1C6717C", Length = "0x8")]
	[Token(Token = "0x6000AD0")]
	public Action<VisualElement, Int32> get_unbindItem() { }

	[Address(RVA = "0x1C672A4", Offset = "0x1C672A4", Length = "0x40")]
	[Token(Token = "0x6000AD4")]
	internal virtual bool HasValidDataAndBindings() { }

	[Address(RVA = "0x1C670E4", Offset = "0x1C670E4", Length = "0x98")]
	[Token(Token = "0x6000ACF")]
	public void set_bindItem(Action<VisualElement, Int32> value) { }

	[Address(RVA = "0x1C67218", Offset = "0x1C67218", Length = "0x8C")]
	[Token(Token = "0x6000AD3")]
	public void set_destroyItem(Action<VisualElement> value) { }

	[Address(RVA = "0x1C66F0C", Offset = "0x1C66F0C", Length = "0xEC")]
	[Token(Token = "0x6000ACC")]
	public void set_itemTemplate(VisualTreeAsset value) { }

	[Address(RVA = "0x1C66E6C", Offset = "0x1C66E6C", Length = "0x98")]
	[Token(Token = "0x6000ACA")]
	public void set_makeItem(Func<VisualElement> value) { }

	[Address(RVA = "0x1C67184", Offset = "0x1C67184", Length = "0x8C")]
	[Token(Token = "0x6000AD1")]
	public void set_unbindItem(Action<VisualElement, Int32> value) { }

	[Address(RVA = "0x1C66FF8", Offset = "0x1C66FF8", Length = "0xE4")]
	[Token(Token = "0x6000ACD")]
	private VisualElement TemplateMakeItem() { }

}

