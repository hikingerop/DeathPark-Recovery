namespace UnityEngine.UI;

[AddComponentMenu("UI/Scroll Rect", 37)]
[DisallowMultipleComponent]
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
[SelectionBase]
[Token(Token = "0x2000065")]
public class ScrollRect : UIBehaviour, IInitializePotentialDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler, IDragHandler, IScrollHandler, ICanvasElement, ILayoutElement, ILayoutGroup, ILayoutController
{
	[Token(Token = "0x2000066")]
	internal enum MovementType
	{
		Unrestricted = 0,
		Elastic = 1,
		Clamped = 2,
	}

	[Token(Token = "0x2000067")]
	internal enum ScrollbarVisibility
	{
		Permanent = 0,
		AutoHide = 1,
		AutoHideAndExpandViewport = 2,
	}

	[Token(Token = "0x2000068")]
	internal class ScrollRectEvent : UnityEvent<Vector2>
	{

		[Address(RVA = "0x1CF249C", Offset = "0x1CF249C", Length = "0x48")]
		[Token(Token = "0x6000423")]
		public ScrollRectEvent() { }

	}

	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x40001D9")]
	private RectTransform m_Content; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x40001DA")]
	private bool m_Horizontal; //Field offset: 0x28
	[FieldOffset(Offset = "0x29")]
	[SerializeField]
	[Token(Token = "0x40001DB")]
	private bool m_Vertical; //Field offset: 0x29
	[FieldOffset(Offset = "0x2C")]
	[SerializeField]
	[Token(Token = "0x40001DC")]
	private MovementType m_MovementType; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x40001DD")]
	private float m_Elasticity; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[SerializeField]
	[Token(Token = "0x40001DE")]
	private bool m_Inertia; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x40001DF")]
	private float m_DecelerationRate; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	[Token(Token = "0x40001E0")]
	private float m_ScrollSensitivity; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[Token(Token = "0x40001E1")]
	private RectTransform m_Viewport; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	[Token(Token = "0x40001E2")]
	private Scrollbar m_HorizontalScrollbar; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	[Token(Token = "0x40001E3")]
	private Scrollbar m_VerticalScrollbar; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	[Token(Token = "0x40001E4")]
	private ScrollbarVisibility m_HorizontalScrollbarVisibility; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[SerializeField]
	[Token(Token = "0x40001E5")]
	private ScrollbarVisibility m_VerticalScrollbarVisibility; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	[Token(Token = "0x40001E6")]
	private float m_HorizontalScrollbarSpacing; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[SerializeField]
	[Token(Token = "0x40001E7")]
	private float m_VerticalScrollbarSpacing; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	[Token(Token = "0x40001E8")]
	private ScrollRectEvent m_OnValueChanged; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40001E9")]
	private Vector2 m_PointerStartLocalCursor; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40001EA")]
	protected Vector2 m_ContentStartPosition; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40001EB")]
	private RectTransform m_ViewRect; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40001EC")]
	protected Bounds m_ContentBounds; //Field offset: 0x88
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40001ED")]
	private Bounds m_ViewBounds; //Field offset: 0xA0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x40001EE")]
	private Vector2 m_Velocity; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x40001EF")]
	private bool m_Dragging; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC1")]
	[Token(Token = "0x40001F0")]
	private bool m_Scrolling; //Field offset: 0xC1
	[FieldOffset(Offset = "0xC4")]
	[Token(Token = "0x40001F1")]
	private Vector2 m_PrevPosition; //Field offset: 0xC4
	[FieldOffset(Offset = "0xCC")]
	[Token(Token = "0x40001F2")]
	private Bounds m_PrevContentBounds; //Field offset: 0xCC
	[FieldOffset(Offset = "0xE4")]
	[Token(Token = "0x40001F3")]
	private Bounds m_PrevViewBounds; //Field offset: 0xE4
	[FieldOffset(Offset = "0xFC")]
	[Token(Token = "0x40001F4")]
	private bool m_HasRebuiltLayout; //Field offset: 0xFC
	[FieldOffset(Offset = "0xFD")]
	[Token(Token = "0x40001F5")]
	private bool m_HSliderExpand; //Field offset: 0xFD
	[FieldOffset(Offset = "0xFE")]
	[Token(Token = "0x40001F6")]
	private bool m_VSliderExpand; //Field offset: 0xFE
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x40001F7")]
	private float m_HSliderHeight; //Field offset: 0x100
	[FieldOffset(Offset = "0x104")]
	[Token(Token = "0x40001F8")]
	private float m_VSliderWidth; //Field offset: 0x104
	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x40001F9")]
	private RectTransform m_Rect; //Field offset: 0x108
	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x40001FA")]
	private RectTransform m_HorizontalScrollbarRect; //Field offset: 0x110
	[FieldOffset(Offset = "0x118")]
	[Token(Token = "0x40001FB")]
	private RectTransform m_VerticalScrollbarRect; //Field offset: 0x118
	[FieldOffset(Offset = "0x120")]
	[Token(Token = "0x40001FC")]
	private DrivenRectTransformTracker m_Tracker; //Field offset: 0x120
	[FieldOffset(Offset = "0x128")]
	[Token(Token = "0x40001FD")]
	private readonly Vector3[] m_Corners; //Field offset: 0x128

	[Token(Token = "0x170000F7")]
	public RectTransform content
	{
		[Address(RVA = "0x1CF1CD0", Offset = "0x1CF1CD0", Length = "0x8")]
		[Token(Token = "0x60003C8")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF1CD8", Offset = "0x1CF1CD8", Length = "0x8")]
		[Token(Token = "0x60003C9")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000FD")]
	public float decelerationRate
	{
		[Address(RVA = "0x1CF1D30", Offset = "0x1CF1D30", Length = "0x8")]
		[Token(Token = "0x60003D4")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF1D38", Offset = "0x1CF1D38", Length = "0x8")]
		[Token(Token = "0x60003D5")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000FB")]
	public float elasticity
	{
		[Address(RVA = "0x1CF1D10", Offset = "0x1CF1D10", Length = "0x8")]
		[Token(Token = "0x60003D0")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF1D18", Offset = "0x1CF1D18", Length = "0x8")]
		[Token(Token = "0x60003D1")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000114")]
	public override float flexibleHeight
	{
		[Address(RVA = "0x1CF46E8", Offset = "0x1CF46E8", Length = "0x8")]
		[Token(Token = "0x6000413")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000111")]
	public override float flexibleWidth
	{
		[Address(RVA = "0x1CF46D0", Offset = "0x1CF46D0", Length = "0x8")]
		[Token(Token = "0x6000410")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000F8")]
	public bool horizontal
	{
		[Address(RVA = "0x1CF1CE0", Offset = "0x1CF1CE0", Length = "0x8")]
		[Token(Token = "0x60003CA")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF1CE8", Offset = "0x1CF1CE8", Length = "0x8")]
		[Token(Token = "0x60003CB")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700010B")]
	public float horizontalNormalizedPosition
	{
		[Address(RVA = "0x1CF4004", Offset = "0x1CF4004", Length = "0xF8")]
		[Token(Token = "0x6000401")]
		 get { } //Length: 248
		[Address(RVA = "0x1CF423C", Offset = "0x1CF423C", Length = "0x14")]
		[Token(Token = "0x6000402")]
		 set { } //Length: 20
	}

	[Token(Token = "0x17000100")]
	public Scrollbar horizontalScrollbar
	{
		[Address(RVA = "0x1CF1E14", Offset = "0x1CF1E14", Length = "0x8")]
		[Token(Token = "0x60003DA")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF1E1C", Offset = "0x1CF1E1C", Length = "0x17C")]
		[Token(Token = "0x60003DB")]
		 set { } //Length: 380
	}

	[Token(Token = "0x17000104")]
	public float horizontalScrollbarSpacing
	{
		[Address(RVA = "0x1CF213C", Offset = "0x1CF213C", Length = "0x8")]
		[Token(Token = "0x60003E2")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF2144", Offset = "0x1CF2144", Length = "0x8")]
		[Token(Token = "0x60003E3")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000102")]
	public ScrollbarVisibility horizontalScrollbarVisibility
	{
		[Address(RVA = "0x1CF211C", Offset = "0x1CF211C", Length = "0x8")]
		[Token(Token = "0x60003DE")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF2124", Offset = "0x1CF2124", Length = "0x8")]
		[Token(Token = "0x60003DF")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700010D")]
	private bool hScrollingNeeded
	{
		[Address(RVA = "0x1CF45A8", Offset = "0x1CF45A8", Length = "0x88")]
		[Token(Token = "0x600040A")]
		private get { } //Length: 136
	}

	[Token(Token = "0x170000FC")]
	public bool inertia
	{
		[Address(RVA = "0x1CF1D20", Offset = "0x1CF1D20", Length = "0x8")]
		[Token(Token = "0x60003D2")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF1D28", Offset = "0x1CF1D28", Length = "0x8")]
		[Token(Token = "0x60003D3")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000115")]
	public override int layoutPriority
	{
		[Address(RVA = "0x1CF46F0", Offset = "0x1CF46F0", Length = "0x8")]
		[Token(Token = "0x6000414")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000112")]
	public override float minHeight
	{
		[Address(RVA = "0x1CF46D8", Offset = "0x1CF46D8", Length = "0x8")]
		[Token(Token = "0x6000411")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700010F")]
	public override float minWidth
	{
		[Address(RVA = "0x1CF46C0", Offset = "0x1CF46C0", Length = "0x8")]
		[Token(Token = "0x600040E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000FA")]
	public MovementType movementType
	{
		[Address(RVA = "0x1CF1D00", Offset = "0x1CF1D00", Length = "0x8")]
		[Token(Token = "0x60003CE")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF1D08", Offset = "0x1CF1D08", Length = "0x8")]
		[Token(Token = "0x60003CF")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700010A")]
	public Vector2 normalizedPosition
	{
		[Address(RVA = "0x1CF3F94", Offset = "0x1CF3F94", Length = "0x30")]
		[Token(Token = "0x60003FF")]
		 get { } //Length: 48
		[Address(RVA = "0x1CF41F4", Offset = "0x1CF41F4", Length = "0x48")]
		[Token(Token = "0x6000400")]
		 set { } //Length: 72
	}

	[Token(Token = "0x17000106")]
	public ScrollRectEvent onValueChanged
	{
		[Address(RVA = "0x1CF21E4", Offset = "0x1CF21E4", Length = "0x8")]
		[Token(Token = "0x60003E6")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF21EC", Offset = "0x1CF21EC", Length = "0x8")]
		[Token(Token = "0x60003E7")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000113")]
	public override float preferredHeight
	{
		[Address(RVA = "0x1CF46E0", Offset = "0x1CF46E0", Length = "0x8")]
		[Token(Token = "0x6000412")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000110")]
	public override float preferredWidth
	{
		[Address(RVA = "0x1CF46C8", Offset = "0x1CF46C8", Length = "0x8")]
		[Token(Token = "0x600040F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000109")]
	private RectTransform rectTransform
	{
		[Address(RVA = "0x1CF22F4", Offset = "0x1CF22F4", Length = "0xA4")]
		[Token(Token = "0x60003EB")]
		private get { } //Length: 164
	}

	[Token(Token = "0x170000FE")]
	public float scrollSensitivity
	{
		[Address(RVA = "0x1CF1D40", Offset = "0x1CF1D40", Length = "0x8")]
		[Token(Token = "0x60003D6")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF1D48", Offset = "0x1CF1D48", Length = "0x8")]
		[Token(Token = "0x60003D7")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000108")]
	public Vector2 velocity
	{
		[Address(RVA = "0x1CF22E4", Offset = "0x1CF22E4", Length = "0x8")]
		[Token(Token = "0x60003E9")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF22EC", Offset = "0x1CF22EC", Length = "0x8")]
		[Token(Token = "0x60003EA")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000F9")]
	public bool vertical
	{
		[Address(RVA = "0x1CF1CF0", Offset = "0x1CF1CF0", Length = "0x8")]
		[Token(Token = "0x60003CC")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF1CF8", Offset = "0x1CF1CF8", Length = "0x8")]
		[Token(Token = "0x60003CD")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700010C")]
	public float verticalNormalizedPosition
	{
		[Address(RVA = "0x1CF40FC", Offset = "0x1CF40FC", Length = "0xF8")]
		[Token(Token = "0x6000403")]
		 get { } //Length: 248
		[Address(RVA = "0x1CF4250", Offset = "0x1CF4250", Length = "0x14")]
		[Token(Token = "0x6000404")]
		 set { } //Length: 20
	}

	[Token(Token = "0x17000101")]
	public Scrollbar verticalScrollbar
	{
		[Address(RVA = "0x1CF1F98", Offset = "0x1CF1F98", Length = "0x8")]
		[Token(Token = "0x60003DC")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF1FA0", Offset = "0x1CF1FA0", Length = "0x17C")]
		[Token(Token = "0x60003DD")]
		 set { } //Length: 380
	}

	[Token(Token = "0x17000105")]
	public float verticalScrollbarSpacing
	{
		[Address(RVA = "0x1CF21D4", Offset = "0x1CF21D4", Length = "0x8")]
		[Token(Token = "0x60003E4")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF21DC", Offset = "0x1CF21DC", Length = "0x8")]
		[Token(Token = "0x60003E5")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000103")]
	public ScrollbarVisibility verticalScrollbarVisibility
	{
		[Address(RVA = "0x1CF212C", Offset = "0x1CF212C", Length = "0x8")]
		[Token(Token = "0x60003E0")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF2134", Offset = "0x1CF2134", Length = "0x8")]
		[Token(Token = "0x60003E1")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000FF")]
	public RectTransform viewport
	{
		[Address(RVA = "0x1CF1D50", Offset = "0x1CF1D50", Length = "0x8")]
		[Token(Token = "0x60003D8")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF1D58", Offset = "0x1CF1D58", Length = "0x8")]
		[Token(Token = "0x60003D9")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000107")]
	protected RectTransform viewRect
	{
		[Address(RVA = "0x1CF21F4", Offset = "0x1CF21F4", Length = "0xF0")]
		[Token(Token = "0x60003E8")]
		 get { } //Length: 240
	}

	[Token(Token = "0x1700010E")]
	private bool vScrollingNeeded
	{
		[Address(RVA = "0x1CF4630", Offset = "0x1CF4630", Length = "0x88")]
		[Token(Token = "0x600040B")]
		private get { } //Length: 136
	}

	[Address(RVA = "0x1CF2398", Offset = "0x1CF2398", Length = "0x104")]
	[Token(Token = "0x60003EC")]
	protected ScrollRect() { }

	[Address(RVA = "0x1CF510C", Offset = "0x1CF510C", Length = "0x7C")]
	[Token(Token = "0x600041B")]
	internal static void AdjustBounds(ref Bounds viewBounds, ref Vector2 contentPivot, ref Vector3 contentSize, ref Vector3 contentPos) { }

	[Address(RVA = "0x1CF46B8", Offset = "0x1CF46B8", Length = "0x4")]
	[Token(Token = "0x600040C")]
	public override void CalculateLayoutInputHorizontal() { }

	[Address(RVA = "0x1CF46BC", Offset = "0x1CF46BC", Length = "0x4")]
	[Token(Token = "0x600040D")]
	public override void CalculateLayoutInputVertical() { }

	[Address(RVA = "0x1CF3520", Offset = "0x1CF3520", Length = "0x30")]
	[Token(Token = "0x600041E")]
	private Vector2 CalculateOffset(Vector2 delta) { }

	[Address(RVA = "0x1CF32EC", Offset = "0x1CF32EC", Length = "0x74")]
	[Token(Token = "0x60003F4")]
	private void EnsureLayoutHasRebuilt() { }

	[Address(RVA = "0x1CF1CD0", Offset = "0x1CF1CD0", Length = "0x8")]
	[Token(Token = "0x60003C8")]
	public RectTransform get_content() { }

	[Address(RVA = "0x1CF1D30", Offset = "0x1CF1D30", Length = "0x8")]
	[Token(Token = "0x60003D4")]
	public float get_decelerationRate() { }

	[Address(RVA = "0x1CF1D10", Offset = "0x1CF1D10", Length = "0x8")]
	[Token(Token = "0x60003D0")]
	public float get_elasticity() { }

	[Address(RVA = "0x1CF46E8", Offset = "0x1CF46E8", Length = "0x8")]
	[Token(Token = "0x6000413")]
	public override float get_flexibleHeight() { }

	[Address(RVA = "0x1CF46D0", Offset = "0x1CF46D0", Length = "0x8")]
	[Token(Token = "0x6000410")]
	public override float get_flexibleWidth() { }

	[Address(RVA = "0x1CF1CE0", Offset = "0x1CF1CE0", Length = "0x8")]
	[Token(Token = "0x60003CA")]
	public bool get_horizontal() { }

	[Address(RVA = "0x1CF4004", Offset = "0x1CF4004", Length = "0xF8")]
	[Token(Token = "0x6000401")]
	public float get_horizontalNormalizedPosition() { }

	[Address(RVA = "0x1CF1E14", Offset = "0x1CF1E14", Length = "0x8")]
	[Token(Token = "0x60003DA")]
	public Scrollbar get_horizontalScrollbar() { }

	[Address(RVA = "0x1CF213C", Offset = "0x1CF213C", Length = "0x8")]
	[Token(Token = "0x60003E2")]
	public float get_horizontalScrollbarSpacing() { }

	[Address(RVA = "0x1CF211C", Offset = "0x1CF211C", Length = "0x8")]
	[Token(Token = "0x60003DE")]
	public ScrollbarVisibility get_horizontalScrollbarVisibility() { }

	[Address(RVA = "0x1CF45A8", Offset = "0x1CF45A8", Length = "0x88")]
	[Token(Token = "0x600040A")]
	private bool get_hScrollingNeeded() { }

	[Address(RVA = "0x1CF1D20", Offset = "0x1CF1D20", Length = "0x8")]
	[Token(Token = "0x60003D2")]
	public bool get_inertia() { }

	[Address(RVA = "0x1CF46F0", Offset = "0x1CF46F0", Length = "0x8")]
	[Token(Token = "0x6000414")]
	public override int get_layoutPriority() { }

	[Address(RVA = "0x1CF46D8", Offset = "0x1CF46D8", Length = "0x8")]
	[Token(Token = "0x6000411")]
	public override float get_minHeight() { }

	[Address(RVA = "0x1CF46C0", Offset = "0x1CF46C0", Length = "0x8")]
	[Token(Token = "0x600040E")]
	public override float get_minWidth() { }

	[Address(RVA = "0x1CF1D00", Offset = "0x1CF1D00", Length = "0x8")]
	[Token(Token = "0x60003CE")]
	public MovementType get_movementType() { }

	[Address(RVA = "0x1CF3F94", Offset = "0x1CF3F94", Length = "0x30")]
	[Token(Token = "0x60003FF")]
	public Vector2 get_normalizedPosition() { }

	[Address(RVA = "0x1CF21E4", Offset = "0x1CF21E4", Length = "0x8")]
	[Token(Token = "0x60003E6")]
	public ScrollRectEvent get_onValueChanged() { }

	[Address(RVA = "0x1CF46E0", Offset = "0x1CF46E0", Length = "0x8")]
	[Token(Token = "0x6000412")]
	public override float get_preferredHeight() { }

	[Address(RVA = "0x1CF46C8", Offset = "0x1CF46C8", Length = "0x8")]
	[Token(Token = "0x600040F")]
	public override float get_preferredWidth() { }

	[Address(RVA = "0x1CF22F4", Offset = "0x1CF22F4", Length = "0xA4")]
	[Token(Token = "0x60003EB")]
	private RectTransform get_rectTransform() { }

	[Address(RVA = "0x1CF1D40", Offset = "0x1CF1D40", Length = "0x8")]
	[Token(Token = "0x60003D6")]
	public float get_scrollSensitivity() { }

	[Address(RVA = "0x1CF22E4", Offset = "0x1CF22E4", Length = "0x8")]
	[Token(Token = "0x60003E9")]
	public Vector2 get_velocity() { }

	[Address(RVA = "0x1CF1CF0", Offset = "0x1CF1CF0", Length = "0x8")]
	[Token(Token = "0x60003CC")]
	public bool get_vertical() { }

	[Address(RVA = "0x1CF40FC", Offset = "0x1CF40FC", Length = "0xF8")]
	[Token(Token = "0x6000403")]
	public float get_verticalNormalizedPosition() { }

	[Address(RVA = "0x1CF1F98", Offset = "0x1CF1F98", Length = "0x8")]
	[Token(Token = "0x60003DC")]
	public Scrollbar get_verticalScrollbar() { }

	[Address(RVA = "0x1CF21D4", Offset = "0x1CF21D4", Length = "0x8")]
	[Token(Token = "0x60003E4")]
	public float get_verticalScrollbarSpacing() { }

	[Address(RVA = "0x1CF212C", Offset = "0x1CF212C", Length = "0x8")]
	[Token(Token = "0x60003E0")]
	public ScrollbarVisibility get_verticalScrollbarVisibility() { }

	[Address(RVA = "0x1CF1D50", Offset = "0x1CF1D50", Length = "0x8")]
	[Token(Token = "0x60003D8")]
	public RectTransform get_viewport() { }

	[Address(RVA = "0x1CF21F4", Offset = "0x1CF21F4", Length = "0xF0")]
	[Token(Token = "0x60003E8")]
	protected RectTransform get_viewRect() { }

	[Address(RVA = "0x1CF4630", Offset = "0x1CF4630", Length = "0x88")]
	[Token(Token = "0x600040B")]
	private bool get_vScrollingNeeded() { }

	[Address(RVA = "0x1CF4BD8", Offset = "0x1CF4BD8", Length = "0x100")]
	[Token(Token = "0x600041C")]
	private Bounds GetBounds() { }

	[Address(RVA = "0x1CF2E7C", Offset = "0x1CF2E7C", Length = "0x4")]
	[Token(Token = "0x60003EF")]
	public override void GraphicUpdateComplete() { }

	[Address(RVA = "0x1CF52DC", Offset = "0x1CF52DC", Length = "0x144")]
	[Token(Token = "0x600041F")]
	internal static Vector2 InternalCalculateOffset(ref Bounds viewBounds, ref Bounds contentBounds, bool horizontal, bool vertical, MovementType movementType, ref Vector2 delta) { }

	[Address(RVA = "0x1CF5188", Offset = "0x1CF5188", Length = "0x154")]
	[Token(Token = "0x600041D")]
	internal static Bounds InternalGetBounds(Vector3[] corners, ref Matrix4x4 viewWorldToLocalMatrix) { }

	[Address(RVA = "0x1CF326C", Offset = "0x1CF326C", Length = "0x80")]
	[Token(Token = "0x60003F3")]
	public virtual bool IsActive() { }

	[Address(RVA = "0x1CF39E4", Offset = "0x1CF39E4", Length = "0x5B0")]
	[Token(Token = "0x60003FC")]
	protected override void LateUpdate() { }

	[Address(RVA = "0x1CF2E78", Offset = "0x1CF2E78", Length = "0x4")]
	[Token(Token = "0x60003EE")]
	public override void LayoutComplete() { }

	[Address(RVA = "0x1CF35B0", Offset = "0x1CF35B0", Length = "0x12C")]
	[Token(Token = "0x60003F8")]
	public override void OnBeginDrag(PointerEventData eventData) { }

	[Address(RVA = "0x1CF303C", Offset = "0x1CF303C", Length = "0x230")]
	[Token(Token = "0x60003F2")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0x1CF36FC", Offset = "0x1CF36FC", Length = "0x1FC")]
	[Token(Token = "0x60003FA")]
	public override void OnDrag(PointerEventData eventData) { }

	[Address(RVA = "0x1CF2E80", Offset = "0x1CF2E80", Length = "0x1BC")]
	[Token(Token = "0x60003F1")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0x1CF36DC", Offset = "0x1CF36DC", Length = "0x20")]
	[Token(Token = "0x60003F9")]
	public override void OnEndDrag(PointerEventData eventData) { }

	[Address(RVA = "0x1CF3550", Offset = "0x1CF3550", Length = "0x60")]
	[Token(Token = "0x60003F7")]
	public override void OnInitializePotentialDrag(PointerEventData eventData) { }

	[Address(RVA = "0x1CF45A4", Offset = "0x1CF45A4", Length = "0x4")]
	[Token(Token = "0x6000409")]
	protected virtual void OnRectTransformDimensionsChange() { }

	[Address(RVA = "0x1CF33B0", Offset = "0x1CF33B0", Length = "0x170")]
	[Token(Token = "0x60003F6")]
	public override void OnScroll(PointerEventData data) { }

	[Address(RVA = "0x1CF24E4", Offset = "0x1CF24E4", Length = "0x88")]
	[Token(Token = "0x60003ED")]
	public override void Rebuild(CanvasUpdate executing) { }

	[Address(RVA = "0x1CF38F8", Offset = "0x1CF38F8", Length = "0x38")]
	[Token(Token = "0x6000408")]
	private static float RubberDelta(float overStretching, float viewSize) { }

	[Address(RVA = "0x1CF1CD8", Offset = "0x1CF1CD8", Length = "0x8")]
	[Token(Token = "0x60003C9")]
	public void set_content(RectTransform value) { }

	[Address(RVA = "0x1CF1D38", Offset = "0x1CF1D38", Length = "0x8")]
	[Token(Token = "0x60003D5")]
	public void set_decelerationRate(float value) { }

	[Address(RVA = "0x1CF1D18", Offset = "0x1CF1D18", Length = "0x8")]
	[Token(Token = "0x60003D1")]
	public void set_elasticity(float value) { }

	[Address(RVA = "0x1CF1CE8", Offset = "0x1CF1CE8", Length = "0x8")]
	[Token(Token = "0x60003CB")]
	public void set_horizontal(bool value) { }

	[Address(RVA = "0x1CF423C", Offset = "0x1CF423C", Length = "0x14")]
	[Token(Token = "0x6000402")]
	public void set_horizontalNormalizedPosition(float value) { }

	[Address(RVA = "0x1CF1E1C", Offset = "0x1CF1E1C", Length = "0x17C")]
	[Token(Token = "0x60003DB")]
	public void set_horizontalScrollbar(Scrollbar value) { }

	[Address(RVA = "0x1CF2144", Offset = "0x1CF2144", Length = "0x8")]
	[Token(Token = "0x60003E3")]
	public void set_horizontalScrollbarSpacing(float value) { }

	[Address(RVA = "0x1CF2124", Offset = "0x1CF2124", Length = "0x8")]
	[Token(Token = "0x60003DF")]
	public void set_horizontalScrollbarVisibility(ScrollbarVisibility value) { }

	[Address(RVA = "0x1CF1D28", Offset = "0x1CF1D28", Length = "0x8")]
	[Token(Token = "0x60003D3")]
	public void set_inertia(bool value) { }

	[Address(RVA = "0x1CF1D08", Offset = "0x1CF1D08", Length = "0x8")]
	[Token(Token = "0x60003CF")]
	public void set_movementType(MovementType value) { }

	[Address(RVA = "0x1CF41F4", Offset = "0x1CF41F4", Length = "0x48")]
	[Token(Token = "0x6000400")]
	public void set_normalizedPosition(Vector2 value) { }

	[Address(RVA = "0x1CF21EC", Offset = "0x1CF21EC", Length = "0x8")]
	[Token(Token = "0x60003E7")]
	public void set_onValueChanged(ScrollRectEvent value) { }

	[Address(RVA = "0x1CF1D48", Offset = "0x1CF1D48", Length = "0x8")]
	[Token(Token = "0x60003D7")]
	public void set_scrollSensitivity(float value) { }

	[Address(RVA = "0x1CF22EC", Offset = "0x1CF22EC", Length = "0x8")]
	[Token(Token = "0x60003EA")]
	public void set_velocity(Vector2 value) { }

	[Address(RVA = "0x1CF1CF8", Offset = "0x1CF1CF8", Length = "0x8")]
	[Token(Token = "0x60003CD")]
	public void set_vertical(bool value) { }

	[Address(RVA = "0x1CF4250", Offset = "0x1CF4250", Length = "0x14")]
	[Token(Token = "0x6000404")]
	public void set_verticalNormalizedPosition(float value) { }

	[Address(RVA = "0x1CF1FA0", Offset = "0x1CF1FA0", Length = "0x17C")]
	[Token(Token = "0x60003DD")]
	public void set_verticalScrollbar(Scrollbar value) { }

	[Address(RVA = "0x1CF21DC", Offset = "0x1CF21DC", Length = "0x8")]
	[Token(Token = "0x60003E5")]
	public void set_verticalScrollbarSpacing(float value) { }

	[Address(RVA = "0x1CF2134", Offset = "0x1CF2134", Length = "0x8")]
	[Token(Token = "0x60003E1")]
	public void set_verticalScrollbarVisibility(ScrollbarVisibility value) { }

	[Address(RVA = "0x1CF1D58", Offset = "0x1CF1D58", Length = "0x8")]
	[Token(Token = "0x60003D9")]
	public void set_viewport(RectTransform value) { }

	[Address(RVA = "0x1CF3930", Offset = "0x1CF3930", Length = "0xB4")]
	[Token(Token = "0x60003FB")]
	protected override void SetContentAnchoredPosition(Vector2 position) { }

	[Address(RVA = "0x1CF214C", Offset = "0x1CF214C", Length = "0x88")]
	[Token(Token = "0x6000420")]
	protected void SetDirty() { }

	[Address(RVA = "0x1CF1D60", Offset = "0x1CF1D60", Length = "0xB4")]
	[Token(Token = "0x6000421")]
	protected void SetDirtyCaching() { }

	[Address(RVA = "0x1CF4264", Offset = "0x1CF4264", Length = "0x4C")]
	[Token(Token = "0x6000405")]
	private void SetHorizontalNormalizedPosition(float value) { }

	[Address(RVA = "0x1CF46F8", Offset = "0x1CF46F8", Length = "0x4E0")]
	[Token(Token = "0x6000415")]
	public override void SetLayoutHorizontal() { }

	[Address(RVA = "0x1CF4CD8", Offset = "0x1CF4CD8", Length = "0xB4")]
	[Token(Token = "0x6000416")]
	public override void SetLayoutVertical() { }

	[Address(RVA = "0x1CF42FC", Offset = "0x1CF42FC", Length = "0x2A8")]
	[Token(Token = "0x6000407")]
	protected override void SetNormalizedPosition(float value, int axis) { }

	[Address(RVA = "0x1CF42B0", Offset = "0x1CF42B0", Length = "0x4C")]
	[Token(Token = "0x6000406")]
	private void SetVerticalNormalizedPosition(float value) { }

	[Address(RVA = "0x1CF3360", Offset = "0x1CF3360", Length = "0x50")]
	[Token(Token = "0x60003F5")]
	public override void StopMovement() { }

	[Address(RVA = "0x1CF5420", Offset = "0x1CF5420", Length = "0x8")]
	[Token(Token = "0x6000422")]
	private override Transform UnityEngine.UI.ICanvasElement.get_transform() { }

	[Address(RVA = "0x1CF28B4", Offset = "0x1CF28B4", Length = "0x364")]
	[Token(Token = "0x600041A")]
	protected void UpdateBounds() { }

	[Address(RVA = "0x1CF256C", Offset = "0x1CF256C", Length = "0x348")]
	[Token(Token = "0x60003F0")]
	private void UpdateCachedData() { }

	[Address(RVA = "0x1CF4FEC", Offset = "0x1CF4FEC", Length = "0x120")]
	[Token(Token = "0x6000418")]
	private static void UpdateOneScrollbarVisibility(bool xScrollingNeeded, bool xAxisEnabled, ScrollbarVisibility scrollbarVisibility, Scrollbar scrollbar) { }

	[Address(RVA = "0x1CF2DA0", Offset = "0x1CF2DA0", Length = "0xD8")]
	[Token(Token = "0x60003FD")]
	protected void UpdatePrevData() { }

	[Address(RVA = "0x1CF4D8C", Offset = "0x1CF4D8C", Length = "0x260")]
	[Token(Token = "0x6000419")]
	private void UpdateScrollbarLayout() { }

	[Address(RVA = "0x1CF2C18", Offset = "0x1CF2C18", Length = "0x188")]
	[Token(Token = "0x60003FE")]
	private void UpdateScrollbars(Vector2 offset) { }

	[Address(RVA = "0x1CF3FC4", Offset = "0x1CF3FC4", Length = "0x40")]
	[Token(Token = "0x6000417")]
	private void UpdateScrollbarVisibility() { }

}

