namespace UnityEngine.UI;

[AddComponentMenu("UI/Selectable", 35)]
[DisallowMultipleComponent]
[ExecuteAlways]
[SelectionBase]
[Token(Token = "0x2000069")]
public class Selectable : UIBehaviour, IMoveHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
	[Token(Token = "0x200006B")]
	internal enum SelectionState
	{
		Normal = 0,
		Highlighted = 1,
		Pressed = 2,
		Selected = 3,
		Disabled = 4,
	}

	[Token(Token = "0x200006A")]
	internal enum Transition
	{
		None = 0,
		ColorTint = 1,
		SpriteSwap = 2,
		Animation = 3,
	}

	[Token(Token = "0x4000206")]
	protected static Selectable[] s_Selectables; //Field offset: 0x0
	[Token(Token = "0x4000207")]
	protected static int s_SelectableCount; //Field offset: 0x8
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000208")]
	private bool m_EnableCalled; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[FormerlySerializedAs("navigation")]
	[SerializeField]
	[Token(Token = "0x4000209")]
	private Navigation m_Navigation; //Field offset: 0x28
	[FieldOffset(Offset = "0x50")]
	[FormerlySerializedAs("transition")]
	[SerializeField]
	[Token(Token = "0x400020A")]
	private Transition m_Transition; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[FormerlySerializedAs("colors")]
	[SerializeField]
	[Token(Token = "0x400020B")]
	private ColorBlock m_Colors; //Field offset: 0x54
	[FieldOffset(Offset = "0xB0")]
	[FormerlySerializedAs("spriteState")]
	[SerializeField]
	[Token(Token = "0x400020C")]
	private SpriteState m_SpriteState; //Field offset: 0xB0
	[FieldOffset(Offset = "0xD0")]
	[FormerlySerializedAs("animationTriggers")]
	[SerializeField]
	[Token(Token = "0x400020D")]
	private AnimationTriggers m_AnimationTriggers; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	[Token(Token = "0x400020E")]
	[Tooltip("Can the Selectable be interacted with?")]
	private bool m_Interactable; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[FormerlySerializedAs("highlightGraphic")]
	[FormerlySerializedAs("m_HighlightGraphic")]
	[SerializeField]
	[Token(Token = "0x400020F")]
	private Graphic m_TargetGraphic; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x4000210")]
	private bool m_GroupsAllowInteraction; //Field offset: 0xE8
	[FieldOffset(Offset = "0xEC")]
	[Token(Token = "0x4000211")]
	protected int m_CurrentIndex; //Field offset: 0xEC
	[CompilerGenerated]
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x4000212")]
	private bool <isPointerInside>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xF1")]
	[Token(Token = "0x4000213")]
	private bool <isPointerDown>k__BackingField; //Field offset: 0xF1
	[CompilerGenerated]
	[FieldOffset(Offset = "0xF2")]
	[Token(Token = "0x4000214")]
	private bool <hasSelection>k__BackingField; //Field offset: 0xF2
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x4000215")]
	private readonly List<CanvasGroup> m_CanvasGroupCache; //Field offset: 0xF8

	[Token(Token = "0x17000117")]
	public static int allSelectableCount
	{
		[Address(RVA = "0x1CF54C4", Offset = "0x1CF54C4", Length = "0x58")]
		[Token(Token = "0x6000425")]
		 get { } //Length: 88
	}

	[Obsolete("Replaced with allSelectablesArray to have better performance when disabling a element", False)]
	[Token(Token = "0x17000118")]
	public static List<Selectable> allSelectables
	{
		[Address(RVA = "0x1CF551C", Offset = "0x1CF551C", Length = "0x9C")]
		[Token(Token = "0x6000426")]
		 get { } //Length: 156
	}

	[Token(Token = "0x17000116")]
	public static Selectable[] allSelectablesArray
	{
		[Address(RVA = "0x1CF5428", Offset = "0x1CF5428", Length = "0x9C")]
		[Token(Token = "0x6000424")]
		 get { } //Length: 156
	}

	[Token(Token = "0x1700011D")]
	public AnimationTriggers animationTriggers
	{
		[Address(RVA = "0x1CF58F8", Offset = "0x1CF58F8", Length = "0x8")]
		[Token(Token = "0x6000430")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF5900", Offset = "0x1CF5900", Length = "0x74")]
		[Token(Token = "0x6000431")]
		 set { } //Length: 116
	}

	[Token(Token = "0x17000124")]
	public Animator animator
	{
		[Address(RVA = "0x1CF5C14", Offset = "0x1CF5C14", Length = "0x5C")]
		[Token(Token = "0x600043F")]
		 get { } //Length: 92
	}

	[Token(Token = "0x1700011B")]
	public ColorBlock colors
	{
		[Address(RVA = "0x1CF57E4", Offset = "0x1CF57E4", Length = "0x10")]
		[Token(Token = "0x600042C")]
		 get { } //Length: 16
		[Address(RVA = "0x1CF57F4", Offset = "0x1CF57F4", Length = "0x80")]
		[Token(Token = "0x600042D")]
		 set { } //Length: 128
	}

	[Token(Token = "0x17000125")]
	protected SelectionState currentSelectionState
	{
		[Address(RVA = "0x1CF5EF4", Offset = "0x1CF5EF4", Length = "0x50")]
		[Token(Token = "0x600044A")]
		 get { } //Length: 80
	}

	[Token(Token = "0x17000122")]
	private bool hasSelection
	{
		[Address(RVA = "0x1CF5B80", Offset = "0x1CF5B80", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600043A")]
		private get { } //Length: 8
		[Address(RVA = "0x1CF5B88", Offset = "0x1CF5B88", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600043B")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000123")]
	public Image image
	{
		[Address(RVA = "0x1CF5B90", Offset = "0x1CF5B90", Length = "0x7C")]
		[Token(Token = "0x600043D")]
		 get { } //Length: 124
		[Address(RVA = "0x1CF5C0C", Offset = "0x1CF5C0C", Length = "0x8")]
		[Token(Token = "0x600043E")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700011F")]
	public bool interactable
	{
		[Address(RVA = "0x1CF59F0", Offset = "0x1CF59F0", Length = "0x8")]
		[Token(Token = "0x6000434")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF59F8", Offset = "0x1CF59F8", Length = "0x168")]
		[Token(Token = "0x6000435")]
		 set { } //Length: 360
	}

	[Token(Token = "0x17000121")]
	private bool isPointerDown
	{
		[Address(RVA = "0x1CF5B70", Offset = "0x1CF5B70", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000438")]
		private get { } //Length: 8
		[Address(RVA = "0x1CF5B78", Offset = "0x1CF5B78", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000439")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000120")]
	private bool isPointerInside
	{
		[Address(RVA = "0x1CF5B60", Offset = "0x1CF5B60", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000436")]
		private get { } //Length: 8
		[Address(RVA = "0x1CF5B68", Offset = "0x1CF5B68", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000437")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000119")]
	public Navigation navigation
	{
		[Address(RVA = "0x1CF5674", Offset = "0x1CF5674", Length = "0x18")]
		[Token(Token = "0x6000428")]
		 get { } //Length: 24
		[Address(RVA = "0x1CF568C", Offset = "0x1CF568C", Length = "0x80")]
		[Token(Token = "0x6000429")]
		 set { } //Length: 128
	}

	[Token(Token = "0x1700011C")]
	public SpriteState spriteState
	{
		[Address(RVA = "0x1CF5874", Offset = "0x1CF5874", Length = "0xC")]
		[Token(Token = "0x600042E")]
		 get { } //Length: 12
		[Address(RVA = "0x1CF5880", Offset = "0x1CF5880", Length = "0x78")]
		[Token(Token = "0x600042F")]
		 set { } //Length: 120
	}

	[Token(Token = "0x1700011E")]
	public Graphic targetGraphic
	{
		[Address(RVA = "0x1CF5974", Offset = "0x1CF5974", Length = "0x8")]
		[Token(Token = "0x6000432")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF597C", Offset = "0x1CF597C", Length = "0x74")]
		[Token(Token = "0x6000433")]
		 set { } //Length: 116
	}

	[Token(Token = "0x1700011A")]
	public Transition transition
	{
		[Address(RVA = "0x1CF5770", Offset = "0x1CF5770", Length = "0x8")]
		[Token(Token = "0x600042A")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF5778", Offset = "0x1CF5778", Length = "0x6C")]
		[Token(Token = "0x600042B")]
		 set { } //Length: 108
	}

	[Address(RVA = "0x1CF6F18", Offset = "0x1CF6F18", Length = "0x74")]
	[Token(Token = "0x6000462")]
	private static Selectable() { }

	[Address(RVA = "0x1CF01F8", Offset = "0x1CF01F8", Length = "0x110")]
	[Token(Token = "0x600043C")]
	protected Selectable() { }

	[Address(RVA = "0x1CF55B8", Offset = "0x1CF55B8", Length = "0xBC")]
	[Token(Token = "0x6000427")]
	public static int AllSelectablesNoAlloc(Selectable[] selectables) { }

	[Address(RVA = "0x1CF5C70", Offset = "0x1CF5C70", Length = "0x9C")]
	[Token(Token = "0x6000440")]
	protected virtual void Awake() { }

	[Address(RVA = "0x1CF6184", Offset = "0x1CF6184", Length = "0xA8")]
	[Token(Token = "0x6000456")]
	private void DoSpriteSwap(Sprite newSprite) { }

	[Address(RVA = "0x1CF63B4", Offset = "0x1CF63B4", Length = "0x270")]
	[Token(Token = "0x600044C")]
	protected override void DoStateTransition(SelectionState state, bool instant) { }

	[Address(RVA = "0x1CF6D54", Offset = "0x1CF6D54", Length = "0x98")]
	[Token(Token = "0x600045A")]
	private void EvaluateAndTransitionToSelectionState() { }

	[Address(RVA = "0x1CF6624", Offset = "0x1CF6624", Length = "0x49C")]
	[Token(Token = "0x600044D")]
	public Selectable FindSelectable(Vector3 dir) { }

	[Address(RVA = "0x1CF18F8", Offset = "0x1CF18F8", Length = "0xD8")]
	[Token(Token = "0x6000453")]
	public override Selectable FindSelectableOnDown() { }

	[Address(RVA = "0x1CF1604", Offset = "0x1CF1604", Length = "0xD8")]
	[Token(Token = "0x6000450")]
	public override Selectable FindSelectableOnLeft() { }

	[Address(RVA = "0x1CF1700", Offset = "0x1CF1700", Length = "0xD8")]
	[Token(Token = "0x6000451")]
	public override Selectable FindSelectableOnRight() { }

	[Address(RVA = "0x1CF17FC", Offset = "0x1CF17FC", Length = "0xD8")]
	[Token(Token = "0x6000452")]
	public override Selectable FindSelectableOnUp() { }

	[Address(RVA = "0x1CF54C4", Offset = "0x1CF54C4", Length = "0x58")]
	[Token(Token = "0x6000425")]
	public static int get_allSelectableCount() { }

	[Address(RVA = "0x1CF551C", Offset = "0x1CF551C", Length = "0x9C")]
	[Token(Token = "0x6000426")]
	public static List<Selectable> get_allSelectables() { }

	[Address(RVA = "0x1CF5428", Offset = "0x1CF5428", Length = "0x9C")]
	[Token(Token = "0x6000424")]
	public static Selectable[] get_allSelectablesArray() { }

	[Address(RVA = "0x1CF58F8", Offset = "0x1CF58F8", Length = "0x8")]
	[Token(Token = "0x6000430")]
	public AnimationTriggers get_animationTriggers() { }

	[Address(RVA = "0x1CF5C14", Offset = "0x1CF5C14", Length = "0x5C")]
	[Token(Token = "0x600043F")]
	public Animator get_animator() { }

	[Address(RVA = "0x1CF57E4", Offset = "0x1CF57E4", Length = "0x10")]
	[Token(Token = "0x600042C")]
	public ColorBlock get_colors() { }

	[Address(RVA = "0x1CF5EF4", Offset = "0x1CF5EF4", Length = "0x50")]
	[Token(Token = "0x600044A")]
	protected SelectionState get_currentSelectionState() { }

	[Address(RVA = "0x1CF5B80", Offset = "0x1CF5B80", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600043A")]
	private bool get_hasSelection() { }

	[Address(RVA = "0x1CF5B90", Offset = "0x1CF5B90", Length = "0x7C")]
	[Token(Token = "0x600043D")]
	public Image get_image() { }

	[Address(RVA = "0x1CF59F0", Offset = "0x1CF59F0", Length = "0x8")]
	[Token(Token = "0x6000434")]
	public bool get_interactable() { }

	[Address(RVA = "0x1CF5B70", Offset = "0x1CF5B70", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000438")]
	private bool get_isPointerDown() { }

	[Address(RVA = "0x1CF5B60", Offset = "0x1CF5B60", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000436")]
	private bool get_isPointerInside() { }

	[Address(RVA = "0x1CF5674", Offset = "0x1CF5674", Length = "0x18")]
	[Token(Token = "0x6000428")]
	public Navigation get_navigation() { }

	[Address(RVA = "0x1CF5874", Offset = "0x1CF5874", Length = "0xC")]
	[Token(Token = "0x600042E")]
	public SpriteState get_spriteState() { }

	[Address(RVA = "0x1CF5974", Offset = "0x1CF5974", Length = "0x8")]
	[Token(Token = "0x6000432")]
	public Graphic get_targetGraphic() { }

	[Address(RVA = "0x1CF5770", Offset = "0x1CF5770", Length = "0x8")]
	[Token(Token = "0x600042A")]
	public Transition get_transition() { }

	[Address(RVA = "0x1CF6AC0", Offset = "0x1CF6AC0", Length = "0x180")]
	[Token(Token = "0x600044E")]
	private static Vector3 GetPointOnRectEdge(RectTransform rect, Vector2 dir) { }

	[Address(RVA = "0x1CF6014", Offset = "0x1CF6014", Length = "0x60")]
	[Token(Token = "0x600044B")]
	protected override void InstantClearState() { }

	[Address(RVA = "0x1CF6CF8", Offset = "0x1CF6CF8", Length = "0x5C")]
	[Token(Token = "0x6000458")]
	protected bool IsHighlighted() { }

	[Address(RVA = "0x1CF5ED0", Offset = "0x1CF5ED0", Length = "0x20")]
	[Token(Token = "0x6000443")]
	public override bool IsInteractable() { }

	[Address(RVA = "0x1CF5FC8", Offset = "0x1CF5FC8", Length = "0x4C")]
	[Token(Token = "0x6000459")]
	protected bool IsPressed() { }

	[Address(RVA = "0x1CF6C40", Offset = "0x1CF6C40", Length = "0xB8")]
	[Token(Token = "0x600044F")]
	private void Navigate(AxisEventData eventData, Selectable sel) { }

	[Address(RVA = "0x1CF5F6C", Offset = "0x1CF5F6C", Length = "0x5C")]
	[Token(Token = "0x6000449")]
	private void OnApplicationFocus(bool hasFocus) { }

	[Address(RVA = "0x1CF5D0C", Offset = "0x1CF5D0C", Length = "0x34")]
	[Token(Token = "0x6000441")]
	protected virtual void OnCanvasGroupChanged() { }

	[Address(RVA = "0x1CF6E0C", Offset = "0x1CF6E0C", Length = "0x8")]
	[Token(Token = "0x6000460")]
	public override void OnDeselect(BaseEventData eventData) { }

	[Address(RVA = "0x1CF5EF0", Offset = "0x1CF5EF0", Length = "0x4")]
	[Token(Token = "0x6000444")]
	protected virtual void OnDidApplyAnimationProperties() { }

	[Address(RVA = "0x1CF08E8", Offset = "0x1CF08E8", Length = "0x124")]
	[Token(Token = "0x6000448")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0x1CF0610", Offset = "0x1CF0610", Length = "0x2B8")]
	[Token(Token = "0x6000445")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0x1CF1548", Offset = "0x1CF1548", Length = "0x98")]
	[Token(Token = "0x6000454")]
	public override void OnMove(AxisEventData eventData) { }

	[Address(RVA = "0x1CF10B0", Offset = "0x1CF10B0", Length = "0x130")]
	[Token(Token = "0x600045B")]
	public override void OnPointerDown(PointerEventData eventData) { }

	[Address(RVA = "0x1CF6DEC", Offset = "0x1CF6DEC", Length = "0xC")]
	[Token(Token = "0x600045D")]
	public override void OnPointerEnter(PointerEventData eventData) { }

	[Address(RVA = "0x1CF6DF8", Offset = "0x1CF6DF8", Length = "0x8")]
	[Token(Token = "0x600045E")]
	public override void OnPointerExit(PointerEventData eventData) { }

	[Address(RVA = "0x1CF12E4", Offset = "0x1CF12E4", Length = "0x20")]
	[Token(Token = "0x600045C")]
	public override void OnPointerUp(PointerEventData eventData) { }

	[Address(RVA = "0x1CF6E00", Offset = "0x1CF6E00", Length = "0xC")]
	[Token(Token = "0x600045F")]
	public override void OnSelect(BaseEventData eventData) { }

	[Address(RVA = "0x1CF570C", Offset = "0x1CF570C", Length = "0x64")]
	[Token(Token = "0x6000447")]
	private void OnSetProperty() { }

	[Address(RVA = "0x1CF5F44", Offset = "0x1CF5F44", Length = "0x28")]
	[Token(Token = "0x6000446")]
	protected virtual void OnTransformParentChanged() { }

	[Address(RVA = "0x1CF5D40", Offset = "0x1CF5D40", Length = "0x190")]
	[Token(Token = "0x6000442")]
	private bool ParentGroupAllowsInteraction() { }

	[Address(RVA = "0x1CF6E14", Offset = "0x1CF6E14", Length = "0x104")]
	[Token(Token = "0x6000461")]
	public override void Select() { }

	[Address(RVA = "0x1CF5900", Offset = "0x1CF5900", Length = "0x74")]
	[Token(Token = "0x6000431")]
	public void set_animationTriggers(AnimationTriggers value) { }

	[Address(RVA = "0x1CF57F4", Offset = "0x1CF57F4", Length = "0x80")]
	[Token(Token = "0x600042D")]
	public void set_colors(ColorBlock value) { }

	[Address(RVA = "0x1CF5B88", Offset = "0x1CF5B88", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600043B")]
	private void set_hasSelection(bool value) { }

	[Address(RVA = "0x1CF5C0C", Offset = "0x1CF5C0C", Length = "0x8")]
	[Token(Token = "0x600043E")]
	public void set_image(Image value) { }

	[Address(RVA = "0x1CF59F8", Offset = "0x1CF59F8", Length = "0x168")]
	[Token(Token = "0x6000435")]
	public void set_interactable(bool value) { }

	[Address(RVA = "0x1CF5B78", Offset = "0x1CF5B78", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000439")]
	private void set_isPointerDown(bool value) { }

	[Address(RVA = "0x1CF5B68", Offset = "0x1CF5B68", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000437")]
	private void set_isPointerInside(bool value) { }

	[Address(RVA = "0x1CF568C", Offset = "0x1CF568C", Length = "0x80")]
	[Token(Token = "0x6000429")]
	public void set_navigation(Navigation value) { }

	[Address(RVA = "0x1CF5880", Offset = "0x1CF5880", Length = "0x78")]
	[Token(Token = "0x600042F")]
	public void set_spriteState(SpriteState value) { }

	[Address(RVA = "0x1CF597C", Offset = "0x1CF597C", Length = "0x74")]
	[Token(Token = "0x6000433")]
	public void set_targetGraphic(Graphic value) { }

	[Address(RVA = "0x1CF5778", Offset = "0x1CF5778", Length = "0x6C")]
	[Token(Token = "0x600042B")]
	public void set_transition(Transition value) { }

	[Address(RVA = "0x1CF6074", Offset = "0x1CF6074", Length = "0x110")]
	[Token(Token = "0x6000455")]
	private void StartColorTween(Color targetColor, bool instant) { }

	[Address(RVA = "0x1CF622C", Offset = "0x1CF622C", Length = "0x188")]
	[Token(Token = "0x6000457")]
	private void TriggerAnimation(string triggername) { }

}

