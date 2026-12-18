namespace UnityEngine.UIElements;

[Token(Token = "0x20000F8")]
public class ListView : BaseListView
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000F9")]
	internal class UxmlFactory : UxmlFactory<ListView, UxmlTraits>
	{

		[Address(RVA = "0x1C3C34C", Offset = "0x1C3C34C", Length = "0x48")]
		[Token(Token = "0x60007C0")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000FA")]
	internal class UxmlTraits : UxmlTraits
	{
		[FieldOffset(Offset = "0x108")]
		[Token(Token = "0x40004CB")]
		private UxmlAssetAttributeDescription<VisualTreeAsset> m_ItemTemplate; //Field offset: 0x108

		[Address(RVA = "0x1C3C4B8", Offset = "0x1C3C4B8", Length = "0xA0")]
		[Token(Token = "0x60007C2")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C3C394", Offset = "0x1C3C394", Length = "0x124")]
		[Token(Token = "0x60007C1")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x40004C0")]
	internal static readonly BindingId itemTemplateProperty; //Field offset: 0x0
	[Token(Token = "0x40004C1")]
	internal static readonly BindingId makeItemProperty; //Field offset: 0x98
	[Token(Token = "0x40004C2")]
	internal static readonly BindingId bindItemProperty; //Field offset: 0x130
	[Token(Token = "0x40004C3")]
	internal static readonly BindingId unbindItemProperty; //Field offset: 0x1C8
	[Token(Token = "0x40004C4")]
	internal static readonly BindingId destroyItemProperty; //Field offset: 0x260
	[FieldOffset(Offset = "0x6A8")]
	[Token(Token = "0x40004C5")]
	private Func<VisualElement> m_MakeItem; //Field offset: 0x6A8
	[FieldOffset(Offset = "0x6B0")]
	[Token(Token = "0x40004C6")]
	private Func<VisualElement> m_TemplateMakeItem; //Field offset: 0x6B0
	[FieldOffset(Offset = "0x6B8")]
	[Token(Token = "0x40004C7")]
	private VisualTreeAsset m_ItemTemplate; //Field offset: 0x6B8
	[FieldOffset(Offset = "0x6C0")]
	[Token(Token = "0x40004C8")]
	private Action<VisualElement, Int32> m_BindItem; //Field offset: 0x6C0
	[FieldOffset(Offset = "0x6C8")]
	[Token(Token = "0x40004C9")]
	private Action<VisualElement, Int32> m_UnbindItem; //Field offset: 0x6C8
	[FieldOffset(Offset = "0x6D0")]
	[Token(Token = "0x40004CA")]
	private Action<VisualElement> m_DestroyItem; //Field offset: 0x6D0

	[CreateProperty]
	[Token(Token = "0x1700013B")]
	public Action<VisualElement, Int32> bindItem
	{
		[Address(RVA = "0x1C3BE70", Offset = "0x1C3BE70", Length = "0x8")]
		[Token(Token = "0x60007B6")]
		 get { } //Length: 8
		[Address(RVA = "0x1C3BE78", Offset = "0x1C3BE78", Length = "0x98")]
		[Token(Token = "0x60007B7")]
		 set { } //Length: 152
	}

	[CreateProperty]
	[Token(Token = "0x1700013D")]
	public Action<VisualElement> destroyItem
	{
		[Address(RVA = "0x1C3BFA4", Offset = "0x1C3BFA4", Length = "0x8")]
		[Token(Token = "0x60007BA")]
		 get { } //Length: 8
		[Address(RVA = "0x1C3BFAC", Offset = "0x1C3BFAC", Length = "0x8C")]
		[Token(Token = "0x60007BB")]
		 set { } //Length: 140
	}

	[CreateProperty]
	[Token(Token = "0x1700013A")]
	public VisualTreeAsset itemTemplate
	{
		[Address(RVA = "0x1C3BC9C", Offset = "0x1C3BC9C", Length = "0x8")]
		[Token(Token = "0x60007B3")]
		 get { } //Length: 8
		[Address(RVA = "0x1C3BCA4", Offset = "0x1C3BCA4", Length = "0xEC")]
		[Token(Token = "0x60007B4")]
		 set { } //Length: 236
	}

	[CreateProperty]
	[Token(Token = "0x17000139")]
	public Func<VisualElement> makeItem
	{
		[Address(RVA = "0x1C3BBFC", Offset = "0x1C3BBFC", Length = "0x8")]
		[Token(Token = "0x60007B1")]
		 get { } //Length: 8
		[Address(RVA = "0x1C3BC04", Offset = "0x1C3BC04", Length = "0x98")]
		[Token(Token = "0x60007B2")]
		 set { } //Length: 152
	}

	[CreateProperty]
	[Token(Token = "0x1700013C")]
	public Action<VisualElement, Int32> unbindItem
	{
		[Address(RVA = "0x1C3BF10", Offset = "0x1C3BF10", Length = "0x8")]
		[Token(Token = "0x60007B8")]
		 get { } //Length: 8
		[Address(RVA = "0x1C3BF18", Offset = "0x1C3BF18", Length = "0x8C")]
		[Token(Token = "0x60007B9")]
		 set { } //Length: 140
	}

	[Address(RVA = "0x1C3C1AC", Offset = "0x1C3C1AC", Length = "0x1A0")]
	[Token(Token = "0x60007BF")]
	private static ListView() { }

	[Address(RVA = "0x1C3C0E8", Offset = "0x1C3C0E8", Length = "0xC4")]
	[Token(Token = "0x60007BE")]
	public ListView() { }

	[Address(RVA = "0x1C3C094", Offset = "0x1C3C094", Length = "0x54")]
	[Token(Token = "0x60007BD")]
	protected virtual CollectionViewController CreateViewController() { }

	[Address(RVA = "0x1C3BE70", Offset = "0x1C3BE70", Length = "0x8")]
	[Token(Token = "0x60007B6")]
	public Action<VisualElement, Int32> get_bindItem() { }

	[Address(RVA = "0x1C3BFA4", Offset = "0x1C3BFA4", Length = "0x8")]
	[Token(Token = "0x60007BA")]
	public Action<VisualElement> get_destroyItem() { }

	[Address(RVA = "0x1C3BC9C", Offset = "0x1C3BC9C", Length = "0x8")]
	[Token(Token = "0x60007B3")]
	public VisualTreeAsset get_itemTemplate() { }

	[Address(RVA = "0x1C3BBFC", Offset = "0x1C3BBFC", Length = "0x8")]
	[Token(Token = "0x60007B1")]
	public Func<VisualElement> get_makeItem() { }

	[Address(RVA = "0x1C3BF10", Offset = "0x1C3BF10", Length = "0x8")]
	[Token(Token = "0x60007B8")]
	public Action<VisualElement, Int32> get_unbindItem() { }

	[Address(RVA = "0x1C3C038", Offset = "0x1C3C038", Length = "0x5C")]
	[Token(Token = "0x60007BC")]
	internal virtual bool HasValidDataAndBindings() { }

	[Address(RVA = "0x1C3BE78", Offset = "0x1C3BE78", Length = "0x98")]
	[Token(Token = "0x60007B7")]
	public void set_bindItem(Action<VisualElement, Int32> value) { }

	[Address(RVA = "0x1C3BFAC", Offset = "0x1C3BFAC", Length = "0x8C")]
	[Token(Token = "0x60007BB")]
	public void set_destroyItem(Action<VisualElement> value) { }

	[Address(RVA = "0x1C3BCA4", Offset = "0x1C3BCA4", Length = "0xEC")]
	[Token(Token = "0x60007B4")]
	public void set_itemTemplate(VisualTreeAsset value) { }

	[Address(RVA = "0x1C3BC04", Offset = "0x1C3BC04", Length = "0x98")]
	[Token(Token = "0x60007B2")]
	public void set_makeItem(Func<VisualElement> value) { }

	[Address(RVA = "0x1C3BF18", Offset = "0x1C3BF18", Length = "0x8C")]
	[Token(Token = "0x60007B9")]
	public void set_unbindItem(Action<VisualElement, Int32> value) { }

	[Address(RVA = "0x1C3BD90", Offset = "0x1C3BD90", Length = "0xE0")]
	[Token(Token = "0x60007B5")]
	private VisualElement TemplateMakeItem() { }

}

