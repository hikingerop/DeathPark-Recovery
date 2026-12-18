namespace UnityEngine.UI;

[AddComponentMenu("Layout/Layout Element", 140)]
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
[Token(Token = "0x200004D")]
public class LayoutElement : UIBehaviour, ILayoutElement, ILayoutIgnorer
{
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000172")]
	private bool m_IgnoreLayout; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[SerializeField]
	[Token(Token = "0x4000173")]
	private float m_MinWidth; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000174")]
	private float m_MinHeight; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[SerializeField]
	[Token(Token = "0x4000175")]
	private float m_PreferredWidth; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x4000176")]
	private float m_PreferredHeight; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[SerializeField]
	[Token(Token = "0x4000177")]
	private float m_FlexibleWidth; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x4000178")]
	private float m_FlexibleHeight; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	[Token(Token = "0x4000179")]
	private int m_LayoutPriority; //Field offset: 0x3C

	[Token(Token = "0x170000C4")]
	public override float flexibleHeight
	{
		[Address(RVA = "0x1CE7990", Offset = "0x1CE7990", Length = "0x8")]
		[Token(Token = "0x60002CB")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE7998", Offset = "0x1CE7998", Length = "0x6C")]
		[Token(Token = "0x60002CC")]
		 set { } //Length: 108
	}

	[Token(Token = "0x170000C3")]
	public override float flexibleWidth
	{
		[Address(RVA = "0x1CE791C", Offset = "0x1CE791C", Length = "0x8")]
		[Token(Token = "0x60002C9")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE7924", Offset = "0x1CE7924", Length = "0x6C")]
		[Token(Token = "0x60002CA")]
		 set { } //Length: 108
	}

	[Token(Token = "0x170000BE")]
	public override bool ignoreLayout
	{
		[Address(RVA = "0x1CE7614", Offset = "0x1CE7614", Length = "0x8")]
		[Token(Token = "0x60002BD")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE761C", Offset = "0x1CE761C", Length = "0x70")]
		[Token(Token = "0x60002BE")]
		 set { } //Length: 112
	}

	[Token(Token = "0x170000C5")]
	public override int layoutPriority
	{
		[Address(RVA = "0x1CE7A04", Offset = "0x1CE7A04", Length = "0x8")]
		[Token(Token = "0x60002CD")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE7A0C", Offset = "0x1CE7A0C", Length = "0x6C")]
		[Token(Token = "0x60002CE")]
		 set { } //Length: 108
	}

	[Token(Token = "0x170000C0")]
	public override float minHeight
	{
		[Address(RVA = "0x1CE77C0", Offset = "0x1CE77C0", Length = "0x8")]
		[Token(Token = "0x60002C3")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE77C8", Offset = "0x1CE77C8", Length = "0x6C")]
		[Token(Token = "0x60002C4")]
		 set { } //Length: 108
	}

	[Token(Token = "0x170000BF")]
	public override float minWidth
	{
		[Address(RVA = "0x1CE774C", Offset = "0x1CE774C", Length = "0x8")]
		[Token(Token = "0x60002C1")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE7754", Offset = "0x1CE7754", Length = "0x6C")]
		[Token(Token = "0x60002C2")]
		 set { } //Length: 108
	}

	[Token(Token = "0x170000C2")]
	public override float preferredHeight
	{
		[Address(RVA = "0x1CE78A8", Offset = "0x1CE78A8", Length = "0x8")]
		[Token(Token = "0x60002C7")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE78B0", Offset = "0x1CE78B0", Length = "0x6C")]
		[Token(Token = "0x60002C8")]
		 set { } //Length: 108
	}

	[Token(Token = "0x170000C1")]
	public override float preferredWidth
	{
		[Address(RVA = "0x1CE7834", Offset = "0x1CE7834", Length = "0x8")]
		[Token(Token = "0x60002C5")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE783C", Offset = "0x1CE783C", Length = "0x6C")]
		[Token(Token = "0x60002C6")]
		 set { } //Length: 108
	}

	[Address(RVA = "0x1CE7A78", Offset = "0x1CE7A78", Length = "0x20")]
	[Token(Token = "0x60002CF")]
	protected LayoutElement() { }

	[Address(RVA = "0x1CE7744", Offset = "0x1CE7744", Length = "0x4")]
	[Token(Token = "0x60002BF")]
	public override void CalculateLayoutInputHorizontal() { }

	[Address(RVA = "0x1CE7748", Offset = "0x1CE7748", Length = "0x4")]
	[Token(Token = "0x60002C0")]
	public override void CalculateLayoutInputVertical() { }

	[Address(RVA = "0x1CE7990", Offset = "0x1CE7990", Length = "0x8")]
	[Token(Token = "0x60002CB")]
	public override float get_flexibleHeight() { }

	[Address(RVA = "0x1CE791C", Offset = "0x1CE791C", Length = "0x8")]
	[Token(Token = "0x60002C9")]
	public override float get_flexibleWidth() { }

	[Address(RVA = "0x1CE7614", Offset = "0x1CE7614", Length = "0x8")]
	[Token(Token = "0x60002BD")]
	public override bool get_ignoreLayout() { }

	[Address(RVA = "0x1CE7A04", Offset = "0x1CE7A04", Length = "0x8")]
	[Token(Token = "0x60002CD")]
	public override int get_layoutPriority() { }

	[Address(RVA = "0x1CE77C0", Offset = "0x1CE77C0", Length = "0x8")]
	[Token(Token = "0x60002C3")]
	public override float get_minHeight() { }

	[Address(RVA = "0x1CE774C", Offset = "0x1CE774C", Length = "0x8")]
	[Token(Token = "0x60002C1")]
	public override float get_minWidth() { }

	[Address(RVA = "0x1CE78A8", Offset = "0x1CE78A8", Length = "0x8")]
	[Token(Token = "0x60002C7")]
	public override float get_preferredHeight() { }

	[Address(RVA = "0x1CE7834", Offset = "0x1CE7834", Length = "0x8")]
	[Token(Token = "0x60002C5")]
	public override float get_preferredWidth() { }

	[Address(RVA = "0x1CE7AD8", Offset = "0x1CE7AD8", Length = "0x4")]
	[Token(Token = "0x60002D4")]
	protected virtual void OnBeforeTransformParentChanged() { }

	[Address(RVA = "0x1CE7AD4", Offset = "0x1CE7AD4", Length = "0x4")]
	[Token(Token = "0x60002D3")]
	protected virtual void OnDidApplyAnimationProperties() { }

	[Address(RVA = "0x1CE7AB8", Offset = "0x1CE7AB8", Length = "0x1C")]
	[Token(Token = "0x60002D2")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0x1CE7A98", Offset = "0x1CE7A98", Length = "0x1C")]
	[Token(Token = "0x60002D0")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0x1CE7AB4", Offset = "0x1CE7AB4", Length = "0x4")]
	[Token(Token = "0x60002D1")]
	protected virtual void OnTransformParentChanged() { }

	[Address(RVA = "0x1CE7998", Offset = "0x1CE7998", Length = "0x6C")]
	[Token(Token = "0x60002CC")]
	public override void set_flexibleHeight(float value) { }

	[Address(RVA = "0x1CE7924", Offset = "0x1CE7924", Length = "0x6C")]
	[Token(Token = "0x60002CA")]
	public override void set_flexibleWidth(float value) { }

	[Address(RVA = "0x1CE761C", Offset = "0x1CE761C", Length = "0x70")]
	[Token(Token = "0x60002BE")]
	public override void set_ignoreLayout(bool value) { }

	[Address(RVA = "0x1CE7A0C", Offset = "0x1CE7A0C", Length = "0x6C")]
	[Token(Token = "0x60002CE")]
	public override void set_layoutPriority(int value) { }

	[Address(RVA = "0x1CE77C8", Offset = "0x1CE77C8", Length = "0x6C")]
	[Token(Token = "0x60002C4")]
	public override void set_minHeight(float value) { }

	[Address(RVA = "0x1CE7754", Offset = "0x1CE7754", Length = "0x6C")]
	[Token(Token = "0x60002C2")]
	public override void set_minWidth(float value) { }

	[Address(RVA = "0x1CE78B0", Offset = "0x1CE78B0", Length = "0x6C")]
	[Token(Token = "0x60002C8")]
	public override void set_preferredHeight(float value) { }

	[Address(RVA = "0x1CE783C", Offset = "0x1CE783C", Length = "0x6C")]
	[Token(Token = "0x60002C6")]
	public override void set_preferredWidth(float value) { }

	[Address(RVA = "0x1CE768C", Offset = "0x1CE768C", Length = "0xB8")]
	[Token(Token = "0x60002D5")]
	protected void SetDirty() { }

}

