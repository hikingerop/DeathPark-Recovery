namespace UnityEngine.UIElements;

[Token(Token = "0x200013A")]
public class ScrollView : VisualElement
{
	[CompilerGenerated]
	[Token(Token = "0x2000140")]
	private sealed class <>c
	{
		[Token(Token = "0x400065D")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400065E")]
		public static Predicate<VisualElement> <>9__196_0; //Field offset: 0x8

		[Address(RVA = "0x1C5B50C", Offset = "0x1C5B50C", Length = "0x5C")]
		[Token(Token = "0x60009DA")]
		private static <>c() { }

		[Address(RVA = "0x1C5B568", Offset = "0x1C5B568", Length = "0x8")]
		[Token(Token = "0x60009DB")]
		public <>c() { }

		[Address(RVA = "0x1C5B570", Offset = "0x1C5B570", Length = "0x14")]
		[Token(Token = "0x60009DC")]
		internal bool <ReadSingleLineHeight>b__196_0(VisualElement x) { }

	}

	[Token(Token = "0x200013E")]
	internal enum NestedInteractionKind
	{
		Default = 0,
		StopScrolling = 1,
		ForwardScrolling = 2,
	}

	[Token(Token = "0x200013D")]
	internal enum TouchScrollBehavior
	{
		Unrestricted = 0,
		Elastic = 1,
		Clamped = 2,
	}

	[Token(Token = "0x200013F")]
	public enum TouchScrollingResult
	{
		Apply = 0,
		Forward = 1,
		Block = 2,
	}

	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x200013B")]
	internal class UxmlFactory : UxmlFactory<ScrollView, UxmlTraits>
	{

		[Address(RVA = "0x1C5ABD4", Offset = "0x1C5ABD4", Length = "0x48")]
		[Token(Token = "0x60009D7")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x200013C")]
	internal class UxmlTraits : UxmlTraits
	{
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000645")]
		private UxmlEnumAttributeDescription<ScrollViewMode> m_ScrollViewMode; //Field offset: 0x88
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x4000646")]
		private UxmlEnumAttributeDescription<NestedInteractionKind> m_NestedInteractionKind; //Field offset: 0x90
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x4000647")]
		private UxmlBoolAttributeDescription m_ShowHorizontal; //Field offset: 0x98
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x4000648")]
		private UxmlBoolAttributeDescription m_ShowVertical; //Field offset: 0xA0
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x4000649")]
		private UxmlEnumAttributeDescription<ScrollerVisibility> m_HorizontalScrollerVisibility; //Field offset: 0xA8
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x400064A")]
		private UxmlEnumAttributeDescription<ScrollerVisibility> m_VerticalScrollerVisibility; //Field offset: 0xB0
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x400064B")]
		private UxmlFloatAttributeDescription m_HorizontalPageSize; //Field offset: 0xB8
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x400064C")]
		private UxmlFloatAttributeDescription m_VerticalPageSize; //Field offset: 0xC0
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x400064D")]
		private UxmlFloatAttributeDescription m_MouseWheelScrollSize; //Field offset: 0xC8
		[FieldOffset(Offset = "0xD0")]
		[Token(Token = "0x400064E")]
		private UxmlEnumAttributeDescription<TouchScrollBehavior> m_TouchScrollBehavior; //Field offset: 0xD0
		[FieldOffset(Offset = "0xD8")]
		[Token(Token = "0x400064F")]
		private UxmlFloatAttributeDescription m_ScrollDecelerationRate; //Field offset: 0xD8
		[FieldOffset(Offset = "0xE0")]
		[Token(Token = "0x4000650")]
		private UxmlFloatAttributeDescription m_Elasticity; //Field offset: 0xE0

		[Address(RVA = "0x1C5B020", Offset = "0x1C5B020", Length = "0x4EC")]
		[Token(Token = "0x60009D9")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C5AC1C", Offset = "0x1C5AC1C", Length = "0x404")]
		[Token(Token = "0x60009D8")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x40005FC")]
	internal static readonly BindingId horizontalScrollerVisibilityProperty; //Field offset: 0x0
	[Token(Token = "0x40005FD")]
	internal static readonly BindingId verticalScrollerVisibilityProperty; //Field offset: 0x98
	[Token(Token = "0x40005FE")]
	internal static readonly BindingId scrollOffsetProperty; //Field offset: 0x130
	[Token(Token = "0x40005FF")]
	internal static readonly BindingId horizontalPageSizeProperty; //Field offset: 0x1C8
	[Token(Token = "0x4000600")]
	internal static readonly BindingId verticalPageSizeProperty; //Field offset: 0x260
	[Token(Token = "0x4000601")]
	internal static readonly BindingId mouseWheelScrollSizeProperty; //Field offset: 0x2F8
	[Token(Token = "0x4000602")]
	internal static readonly BindingId scrollDecelerationRateProperty; //Field offset: 0x390
	[Token(Token = "0x4000603")]
	internal static readonly BindingId elasticityProperty; //Field offset: 0x428
	[Token(Token = "0x4000604")]
	internal static readonly BindingId touchScrollBehaviorProperty; //Field offset: 0x4C0
	[Token(Token = "0x4000605")]
	internal static readonly BindingId nestedInteractionKindProperty; //Field offset: 0x558
	[Token(Token = "0x4000606")]
	internal static readonly BindingId modeProperty; //Field offset: 0x5F0
	[Token(Token = "0x4000607")]
	internal static readonly BindingId elasticAnimationIntervalMsProperty; //Field offset: 0x688
	[Token(Token = "0x4000614")]
	private static readonly float k_DefaultScrollDecelerationRate; //Field offset: 0x720
	[Token(Token = "0x4000618")]
	private static readonly float k_DefaultElasticity; //Field offset: 0x724
	[Token(Token = "0x4000625")]
	public static readonly string ussClassName; //Field offset: 0x728
	[Token(Token = "0x4000626")]
	public static readonly string viewportUssClassName; //Field offset: 0x730
	[Token(Token = "0x4000627")]
	public static readonly string horizontalVariantViewportUssClassName; //Field offset: 0x738
	[Token(Token = "0x4000628")]
	public static readonly string verticalVariantViewportUssClassName; //Field offset: 0x740
	[Token(Token = "0x4000629")]
	public static readonly string verticalHorizontalVariantViewportUssClassName; //Field offset: 0x748
	[Token(Token = "0x400062A")]
	public static readonly string contentAndVerticalScrollUssClassName; //Field offset: 0x750
	[Token(Token = "0x400062B")]
	public static readonly string contentUssClassName; //Field offset: 0x758
	[Token(Token = "0x400062C")]
	public static readonly string horizontalVariantContentUssClassName; //Field offset: 0x760
	[Token(Token = "0x400062D")]
	public static readonly string verticalVariantContentUssClassName; //Field offset: 0x768
	[Token(Token = "0x400062E")]
	public static readonly string verticalHorizontalVariantContentUssClassName; //Field offset: 0x770
	[Token(Token = "0x400062F")]
	public static readonly string hScrollerUssClassName; //Field offset: 0x778
	[Token(Token = "0x4000630")]
	public static readonly string vScrollerUssClassName; //Field offset: 0x780
	[Token(Token = "0x4000631")]
	public static readonly string horizontalVariantUssClassName; //Field offset: 0x788
	[Token(Token = "0x4000632")]
	public static readonly string verticalVariantUssClassName; //Field offset: 0x790
	[Token(Token = "0x4000633")]
	public static readonly string verticalHorizontalVariantUssClassName; //Field offset: 0x798
	[Token(Token = "0x4000634")]
	public static readonly string scrollVariantUssClassName; //Field offset: 0x7A0
	[FieldOffset(Offset = "0x4A8")]
	[Token(Token = "0x4000608")]
	private int m_FirstLayoutPass; //Field offset: 0x4A8
	[FieldOffset(Offset = "0x4AC")]
	[Token(Token = "0x4000609")]
	private ScrollerVisibility m_HorizontalScrollerVisibility; //Field offset: 0x4AC
	[FieldOffset(Offset = "0x4B0")]
	[Token(Token = "0x400060A")]
	private ScrollerVisibility m_VerticalScrollerVisibility; //Field offset: 0x4B0
	[FieldOffset(Offset = "0x4B8")]
	[Token(Token = "0x400060B")]
	private long m_ElasticAnimationIntervalMs; //Field offset: 0x4B8
	[FieldOffset(Offset = "0x4C0")]
	[Token(Token = "0x400060C")]
	private VisualElement m_AttachedRootVisualContainer; //Field offset: 0x4C0
	[FieldOffset(Offset = "0x4C8")]
	[Token(Token = "0x400060D")]
	private float m_SingleLineHeight; //Field offset: 0x4C8
	[FieldOffset(Offset = "0x4CC")]
	[Token(Token = "0x400060E")]
	private bool m_SingleLineHeightDirtyFlag; //Field offset: 0x4CC
	[FieldOffset(Offset = "0x4CD")]
	[Token(Token = "0x400060F")]
	internal bool m_MouseWheelScrollSizeIsInline; //Field offset: 0x4CD
	[DontCreateProperty]
	[FieldOffset(Offset = "0x4D0")]
	[SerializeField]
	[Token(Token = "0x4000610")]
	private Vector2 m_ScrollOffset; //Field offset: 0x4D0
	[FieldOffset(Offset = "0x4D8")]
	[Token(Token = "0x4000611")]
	private float m_HorizontalPageSize; //Field offset: 0x4D8
	[FieldOffset(Offset = "0x4DC")]
	[Token(Token = "0x4000612")]
	private float m_VerticalPageSize; //Field offset: 0x4DC
	[FieldOffset(Offset = "0x4E0")]
	[Token(Token = "0x4000613")]
	private float m_MouseWheelScrollSize; //Field offset: 0x4E0
	[FieldOffset(Offset = "0x4E4")]
	[Token(Token = "0x4000615")]
	private float m_ScrollDecelerationRate; //Field offset: 0x4E4
	[FieldOffset(Offset = "0x4E8")]
	[Token(Token = "0x4000616")]
	private float k_ScaledPixelsPerPointMultiplier; //Field offset: 0x4E8
	[FieldOffset(Offset = "0x4EC")]
	[Token(Token = "0x4000617")]
	private float k_TouchScrollInertiaBaseTimeInterval; //Field offset: 0x4EC
	[FieldOffset(Offset = "0x4F0")]
	[Token(Token = "0x4000619")]
	private float m_Elasticity; //Field offset: 0x4F0
	[FieldOffset(Offset = "0x4F4")]
	[Token(Token = "0x400061A")]
	private TouchScrollBehavior m_TouchScrollBehavior; //Field offset: 0x4F4
	[FieldOffset(Offset = "0x4F8")]
	[Token(Token = "0x400061B")]
	private NestedInteractionKind m_NestedInteractionKind; //Field offset: 0x4F8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x500")]
	[Token(Token = "0x400061C")]
	private readonly VisualElement <contentViewport>k__BackingField; //Field offset: 0x500
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x508")]
	[Token(Token = "0x400061D")]
	private readonly Scroller <horizontalScroller>k__BackingField; //Field offset: 0x508
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x510")]
	[Token(Token = "0x400061E")]
	private readonly Scroller <verticalScroller>k__BackingField; //Field offset: 0x510
	[FieldOffset(Offset = "0x518")]
	[Token(Token = "0x400061F")]
	private VisualElement m_ContentContainer; //Field offset: 0x518
	[FieldOffset(Offset = "0x520")]
	[Token(Token = "0x4000620")]
	private VisualElement m_ContentAndVerticalScrollContainer; //Field offset: 0x520
	[FieldOffset(Offset = "0x528")]
	[Token(Token = "0x4000621")]
	private float previousVerticalTouchScrollTimeStamp; //Field offset: 0x528
	[FieldOffset(Offset = "0x52C")]
	[Token(Token = "0x4000622")]
	private float previousHorizontalTouchScrollTimeStamp; //Field offset: 0x52C
	[FieldOffset(Offset = "0x530")]
	[Token(Token = "0x4000623")]
	private float elapsedTimeSinceLastVerticalTouchScroll; //Field offset: 0x530
	[FieldOffset(Offset = "0x534")]
	[Token(Token = "0x4000624")]
	private float elapsedTimeSinceLastHorizontalTouchScroll; //Field offset: 0x534
	[FieldOffset(Offset = "0x538")]
	[Token(Token = "0x4000635")]
	private ScrollViewMode m_Mode; //Field offset: 0x538
	[FieldOffset(Offset = "0x540")]
	[Token(Token = "0x4000636")]
	private IVisualElementScheduledItem m_ScheduledLayoutPassResetItem; //Field offset: 0x540
	[FieldOffset(Offset = "0x548")]
	[Token(Token = "0x4000637")]
	private Vector2 m_StartPosition; //Field offset: 0x548
	[FieldOffset(Offset = "0x550")]
	[Token(Token = "0x4000638")]
	private Vector2 m_PointerStartPosition; //Field offset: 0x550
	[FieldOffset(Offset = "0x558")]
	[Token(Token = "0x4000639")]
	private Vector2 m_Velocity; //Field offset: 0x558
	[FieldOffset(Offset = "0x560")]
	[Token(Token = "0x400063A")]
	private Vector2 m_SpringBackVelocity; //Field offset: 0x560
	[FieldOffset(Offset = "0x568")]
	[Token(Token = "0x400063B")]
	private Vector2 m_LowBounds; //Field offset: 0x568
	[FieldOffset(Offset = "0x570")]
	[Token(Token = "0x400063C")]
	private Vector2 m_HighBounds; //Field offset: 0x570
	[FieldOffset(Offset = "0x578")]
	[Token(Token = "0x400063D")]
	private float m_LastVelocityLerpTime; //Field offset: 0x578
	[FieldOffset(Offset = "0x57C")]
	[Token(Token = "0x400063E")]
	private bool m_StartedMoving; //Field offset: 0x57C
	[FieldOffset(Offset = "0x57D")]
	[Token(Token = "0x400063F")]
	private bool m_TouchPointerMoveAllowed; //Field offset: 0x57D
	[FieldOffset(Offset = "0x57E")]
	[Token(Token = "0x4000640")]
	private bool m_TouchStoppedVelocity; //Field offset: 0x57E
	[FieldOffset(Offset = "0x580")]
	[Token(Token = "0x4000641")]
	private VisualElement m_CapturedTarget; //Field offset: 0x580
	[FieldOffset(Offset = "0x588")]
	[Token(Token = "0x4000642")]
	private EventCallback<PointerMoveEvent> m_CapturedTargetPointerMoveCallback; //Field offset: 0x588
	[FieldOffset(Offset = "0x590")]
	[Token(Token = "0x4000643")]
	private EventCallback<PointerUpEvent> m_CapturedTargetPointerUpCallback; //Field offset: 0x590
	[FieldOffset(Offset = "0x598")]
	[Token(Token = "0x4000644")]
	internal IVisualElementScheduledItem m_PostPointerUpAnimation; //Field offset: 0x598

	[Token(Token = "0x170001AE")]
	public virtual VisualElement contentContainer
	{
		[Address(RVA = "0x1C55974", Offset = "0x1C55974", Length = "0x8")]
		[Token(Token = "0x60009AA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001AB")]
	public VisualElement contentViewport
	{
		[Address(RVA = "0x1C5595C", Offset = "0x1C5595C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009A7")]
		 get { } //Length: 8
	}

	[CreateProperty]
	[Token(Token = "0x17000199")]
	public long elasticAnimationIntervalMs
	{
		[Address(RVA = "0x1C53D60", Offset = "0x1C53D60", Length = "0x8")]
		[Token(Token = "0x6000983")]
		 get { } //Length: 8
		[Address(RVA = "0x1C53D68", Offset = "0x1C53D68", Length = "0x1DC")]
		[Token(Token = "0x6000984")]
		 set { } //Length: 476
	}

	[CreateProperty]
	[Token(Token = "0x170001A8")]
	public float elasticity
	{
		[Address(RVA = "0x1C54FC0", Offset = "0x1C54FC0", Length = "0x8")]
		[Token(Token = "0x6000998")]
		 get { } //Length: 8
		[Address(RVA = "0x1C54FC8", Offset = "0x1C54FC8", Length = "0x100")]
		[Token(Token = "0x6000999")]
		 set { } //Length: 256
	}

	[Token(Token = "0x170001A6")]
	private bool hasInertia
	{
		[Address(RVA = "0x1C54EA8", Offset = "0x1C54EA8", Length = "0x10")]
		[Token(Token = "0x6000995")]
		private get { } //Length: 16
	}

	[CreateProperty]
	[Token(Token = "0x170001A1")]
	public float horizontalPageSize
	{
		[Address(RVA = "0x1C5476C", Offset = "0x1C5476C", Length = "0x8")]
		[Token(Token = "0x600098D")]
		 get { } //Length: 8
		[Address(RVA = "0x1C54774", Offset = "0x1C54774", Length = "0x100")]
		[Token(Token = "0x600098E")]
		 set { } //Length: 256
	}

	[Token(Token = "0x170001AC")]
	public Scroller horizontalScroller
	{
		[Address(RVA = "0x1C55964", Offset = "0x1C55964", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009A8")]
		 get { } //Length: 8
	}

	[CreateProperty]
	[Token(Token = "0x17000197")]
	public ScrollerVisibility horizontalScrollerVisibility
	{
		[Address(RVA = "0x1C534C4", Offset = "0x1C534C4", Length = "0x8")]
		[Token(Token = "0x600097F")]
		 get { } //Length: 8
		[Address(RVA = "0x1C534CC", Offset = "0x1C534CC", Length = "0x110")]
		[Token(Token = "0x6000980")]
		 set { } //Length: 272
	}

	[Token(Token = "0x1700019F")]
	internal bool isHorizontalScrollDisplayed
	{
		[Address(RVA = "0x1C540D4", Offset = "0x1C540D4", Length = "0xC0")]
		[Token(Token = "0x600098A")]
		internal get { } //Length: 192
	}

	[Token(Token = "0x1700019E")]
	internal bool isVerticalScrollDisplayed
	{
		[Address(RVA = "0x1C54014", Offset = "0x1C54014", Length = "0xC0")]
		[Token(Token = "0x6000989")]
		internal get { } //Length: 192
	}

	[CreateProperty]
	[Token(Token = "0x170001AF")]
	public ScrollViewMode mode
	{
		[Address(RVA = "0x1C56E14", Offset = "0x1C56E14", Length = "0x8")]
		[Token(Token = "0x60009AD")]
		 get { } //Length: 8
		[Address(RVA = "0x1C56E1C", Offset = "0x1C56E1C", Length = "0x90")]
		[Token(Token = "0x60009AE")]
		 set { } //Length: 144
	}

	[CreateProperty]
	[Token(Token = "0x170001A3")]
	public float mouseWheelScrollSize
	{
		[Address(RVA = "0x1C54DDC", Offset = "0x1C54DDC", Length = "0x8")]
		[Token(Token = "0x6000991")]
		 get { } //Length: 8
		[Address(RVA = "0x1C54DE4", Offset = "0x1C54DE4", Length = "0xC4")]
		[Token(Token = "0x6000992")]
		 set { } //Length: 196
	}

	[Token(Token = "0x1700019C")]
	internal bool needsHorizontal
	{
		[Address(RVA = "0x1C535DC", Offset = "0x1C535DC", Length = "0x48")]
		[Token(Token = "0x6000987")]
		internal get { } //Length: 72
	}

	[Token(Token = "0x1700019D")]
	internal bool needsVertical
	{
		[Address(RVA = "0x1C53624", Offset = "0x1C53624", Length = "0x4C")]
		[Token(Token = "0x6000988")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 76
	}

	[CreateProperty]
	[Token(Token = "0x170001AA")]
	public NestedInteractionKind nestedInteractionKind
	{
		[Address(RVA = "0x1C552A0", Offset = "0x1C552A0", Length = "0x8")]
		[Token(Token = "0x600099C")]
		 get { } //Length: 8
		[Address(RVA = "0x1C552A8", Offset = "0x1C552A8", Length = "0x84")]
		[Token(Token = "0x600099D")]
		 set { } //Length: 132
	}

	[Token(Token = "0x170001A5")]
	internal float scrollableHeight
	{
		[Address(RVA = "0x1C53FC4", Offset = "0x1C53FC4", Length = "0x50")]
		[Token(Token = "0x6000994")]
		internal get { } //Length: 80
	}

	[Token(Token = "0x170001A4")]
	internal float scrollableWidth
	{
		[Address(RVA = "0x1C53F74", Offset = "0x1C53F74", Length = "0x50")]
		[Token(Token = "0x6000993")]
		internal get { } //Length: 80
	}

	[CreateProperty]
	[Token(Token = "0x170001A7")]
	public float scrollDecelerationRate
	{
		[Address(RVA = "0x1C54EB8", Offset = "0x1C54EB8", Length = "0x8")]
		[Token(Token = "0x6000996")]
		 get { } //Length: 8
		[Address(RVA = "0x1C54EC0", Offset = "0x1C54EC0", Length = "0x100")]
		[Token(Token = "0x6000997")]
		 set { } //Length: 256
	}

	[CreateProperty]
	[Token(Token = "0x170001A0")]
	public Vector2 scrollOffset
	{
		[Address(RVA = "0x1C54194", Offset = "0x1C54194", Length = "0xC")]
		[Token(Token = "0x600098B")]
		 get { } //Length: 12
		[Address(RVA = "0x1C541A0", Offset = "0x1C541A0", Length = "0x1D4")]
		[Token(Token = "0x600098C")]
		 set { } //Length: 468
	}

	[Obsolete("showHorizontal is obsolete. Use horizontalScrollerVisibility instead")]
	[Token(Token = "0x1700019A")]
	public bool showHorizontal
	{
		[Address(RVA = "0x1C53F44", Offset = "0x1C53F44", Length = "0x18")]
		[Token(Token = "0x6000985")]
		 set { } //Length: 24
	}

	[Obsolete("showVertical is obsolete. Use verticalScrollerVisibility instead")]
	[Token(Token = "0x1700019B")]
	public bool showVertical
	{
		[Address(RVA = "0x1C53F5C", Offset = "0x1C53F5C", Length = "0x18")]
		[Token(Token = "0x6000986")]
		 set { } //Length: 24
	}

	[CreateProperty]
	[Token(Token = "0x170001A9")]
	public TouchScrollBehavior touchScrollBehavior
	{
		[Address(RVA = "0x1C550C8", Offset = "0x1C550C8", Length = "0x8")]
		[Token(Token = "0x600099A")]
		 get { } //Length: 8
		[Address(RVA = "0x1C550D0", Offset = "0x1C550D0", Length = "0x1D0")]
		[Token(Token = "0x600099B")]
		 set { } //Length: 464
	}

	[CreateProperty]
	[Token(Token = "0x170001A2")]
	public float verticalPageSize
	{
		[Address(RVA = "0x1C54AA4", Offset = "0x1C54AA4", Length = "0x8")]
		[Token(Token = "0x600098F")]
		 get { } //Length: 8
		[Address(RVA = "0x1C54AAC", Offset = "0x1C54AAC", Length = "0x100")]
		[Token(Token = "0x6000990")]
		 set { } //Length: 256
	}

	[Token(Token = "0x170001AD")]
	public Scroller verticalScroller
	{
		[Address(RVA = "0x1C5596C", Offset = "0x1C5596C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009A9")]
		 get { } //Length: 8
	}

	[CreateProperty]
	[Token(Token = "0x17000198")]
	public ScrollerVisibility verticalScrollerVisibility
	{
		[Address(RVA = "0x1C53C34", Offset = "0x1C53C34", Length = "0x8")]
		[Token(Token = "0x6000981")]
		 get { } //Length: 8
		[Address(RVA = "0x1C53C3C", Offset = "0x1C53C3C", Length = "0x124")]
		[Token(Token = "0x6000982")]
		 set { } //Length: 292
	}

	[Address(RVA = "0x1C5A594", Offset = "0x1C5A594", Length = "0x5FC")]
	[Token(Token = "0x60009D4")]
	private static ScrollView() { }

	[Address(RVA = "0x1C55984", Offset = "0x1C55984", Length = "0xDC0")]
	[Token(Token = "0x60009AC")]
	public ScrollView(ScrollViewMode scrollViewMode) { }

	[Address(RVA = "0x1C5597C", Offset = "0x1C5597C", Length = "0x8")]
	[Token(Token = "0x60009AB")]
	public ScrollView() { }

	[Address(RVA = "0x1C5AB90", Offset = "0x1C5AB90", Length = "0x1C")]
	[CompilerGenerated]
	[Token(Token = "0x60009D5")]
	private void <.ctor>b__140_0(float value) { }

	[Address(RVA = "0x1C5ABAC", Offset = "0x1C5ABAC", Length = "0x28")]
	[CompilerGenerated]
	[Token(Token = "0x60009D6")]
	private void <.ctor>b__140_1(float value) { }

	[Address(RVA = "0x1C59788", Offset = "0x1C59788", Length = "0x104")]
	[Token(Token = "0x60009C9")]
	private void AdjustScrollers() { }

	[Address(RVA = "0x1C58584", Offset = "0x1C58584", Length = "0x1EC")]
	[Token(Token = "0x60009BE")]
	internal void ApplyScrollInertia() { }

	[Address(RVA = "0x1C5937C", Offset = "0x1C5937C", Length = "0x208")]
	[Token(Token = "0x60009C6")]
	private bool ApplyTouchScrolling(Vector2 newScrollOffset) { }

	[Address(RVA = "0x1C58260", Offset = "0x1C58260", Length = "0xF4")]
	[Token(Token = "0x60009BB")]
	private static float ComputeElasticOffset(float deltaPointer, float initialScrollOffset, float lowLimit, float hardLowLimit, float highLimit, float hardHighLimit) { }

	[Address(RVA = "0x1C58354", Offset = "0x1C58354", Length = "0xBC")]
	[Token(Token = "0x60009BC")]
	private void ComputeInitialSpringBackVelocity() { }

	[Address(RVA = "0x1C58E28", Offset = "0x1C58E28", Length = "0x3F0")]
	[Token(Token = "0x60009C5")]
	internal TouchScrollingResult ComputeTouchScrolling(Vector2 position) { }

	[Address(RVA = "0x1C59584", Offset = "0x1C59584", Length = "0x204")]
	[Token(Token = "0x60009C8")]
	private void ExecuteElasticSpringAnimation() { }

	[Address(RVA = "0x1C55974", Offset = "0x1C55974", Length = "0x8")]
	[Token(Token = "0x60009AA")]
	public virtual VisualElement get_contentContainer() { }

	[Address(RVA = "0x1C5595C", Offset = "0x1C5595C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009A7")]
	public VisualElement get_contentViewport() { }

	[Address(RVA = "0x1C53D60", Offset = "0x1C53D60", Length = "0x8")]
	[Token(Token = "0x6000983")]
	public long get_elasticAnimationIntervalMs() { }

	[Address(RVA = "0x1C54FC0", Offset = "0x1C54FC0", Length = "0x8")]
	[Token(Token = "0x6000998")]
	public float get_elasticity() { }

	[Address(RVA = "0x1C54EA8", Offset = "0x1C54EA8", Length = "0x10")]
	[Token(Token = "0x6000995")]
	private bool get_hasInertia() { }

	[Address(RVA = "0x1C5476C", Offset = "0x1C5476C", Length = "0x8")]
	[Token(Token = "0x600098D")]
	public float get_horizontalPageSize() { }

	[Address(RVA = "0x1C55964", Offset = "0x1C55964", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009A8")]
	public Scroller get_horizontalScroller() { }

	[Address(RVA = "0x1C534C4", Offset = "0x1C534C4", Length = "0x8")]
	[Token(Token = "0x600097F")]
	public ScrollerVisibility get_horizontalScrollerVisibility() { }

	[Address(RVA = "0x1C540D4", Offset = "0x1C540D4", Length = "0xC0")]
	[Token(Token = "0x600098A")]
	internal bool get_isHorizontalScrollDisplayed() { }

	[Address(RVA = "0x1C54014", Offset = "0x1C54014", Length = "0xC0")]
	[Token(Token = "0x6000989")]
	internal bool get_isVerticalScrollDisplayed() { }

	[Address(RVA = "0x1C56E14", Offset = "0x1C56E14", Length = "0x8")]
	[Token(Token = "0x60009AD")]
	public ScrollViewMode get_mode() { }

	[Address(RVA = "0x1C54DDC", Offset = "0x1C54DDC", Length = "0x8")]
	[Token(Token = "0x6000991")]
	public float get_mouseWheelScrollSize() { }

	[Address(RVA = "0x1C535DC", Offset = "0x1C535DC", Length = "0x48")]
	[Token(Token = "0x6000987")]
	internal bool get_needsHorizontal() { }

	[Address(RVA = "0x1C53624", Offset = "0x1C53624", Length = "0x4C")]
	[Token(Token = "0x6000988")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool get_needsVertical() { }

	[Address(RVA = "0x1C552A0", Offset = "0x1C552A0", Length = "0x8")]
	[Token(Token = "0x600099C")]
	public NestedInteractionKind get_nestedInteractionKind() { }

	[Address(RVA = "0x1C53FC4", Offset = "0x1C53FC4", Length = "0x50")]
	[Token(Token = "0x6000994")]
	internal float get_scrollableHeight() { }

	[Address(RVA = "0x1C53F74", Offset = "0x1C53F74", Length = "0x50")]
	[Token(Token = "0x6000993")]
	internal float get_scrollableWidth() { }

	[Address(RVA = "0x1C54EB8", Offset = "0x1C54EB8", Length = "0x8")]
	[Token(Token = "0x6000996")]
	public float get_scrollDecelerationRate() { }

	[Address(RVA = "0x1C54194", Offset = "0x1C54194", Length = "0xC")]
	[Token(Token = "0x600098B")]
	public Vector2 get_scrollOffset() { }

	[Address(RVA = "0x1C550C8", Offset = "0x1C550C8", Length = "0x8")]
	[Token(Token = "0x600099A")]
	public TouchScrollBehavior get_touchScrollBehavior() { }

	[Address(RVA = "0x1C54AA4", Offset = "0x1C54AA4", Length = "0x8")]
	[Token(Token = "0x600098F")]
	public float get_verticalPageSize() { }

	[Address(RVA = "0x1C5596C", Offset = "0x1C5596C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009A9")]
	public Scroller get_verticalScroller() { }

	[Address(RVA = "0x1C53C34", Offset = "0x1C53C34", Length = "0x8")]
	[Token(Token = "0x6000981")]
	public ScrollerVisibility get_verticalScrollerVisibility() { }

	[Address(RVA = "0x1C558AC", Offset = "0x1C558AC", Length = "0x54")]
	[Token(Token = "0x60009A6")]
	private float GetDeltaDistance(float viewMin, float viewMax, float childBoundaryMin, float childBoundaryMax) { }

	[Address(RVA = "0x1C556F8", Offset = "0x1C556F8", Length = "0x1B4")]
	[Token(Token = "0x60009A4")]
	private float GetXDeltaOffset(VisualElement child) { }

	[Address(RVA = "0x1C55548", Offset = "0x1C55548", Length = "0x1B0")]
	[Token(Token = "0x60009A5")]
	private float GetYDeltaOffset(VisualElement child) { }

	[Address(RVA = "0x1C58B18", Offset = "0x1C58B18", Length = "0x124")]
	[Token(Token = "0x60009C4")]
	internal void InitTouchScrolling(Vector2 position) { }

	[Address(RVA = "0x1C574B8", Offset = "0x1C574B8", Length = "0xC")]
	[Token(Token = "0x60009CE")]
	private void MarkSingleLineHeightDirty() { }

	[Address(RVA = "0x1C56EAC", Offset = "0x1C56EAC", Length = "0x60C")]
	[Token(Token = "0x60009B0")]
	private void OnAttachToPanel(AttachToPanelEvent evt) { }

	[Address(RVA = "0x1C574C4", Offset = "0x1C574C4", Length = "0x5F0")]
	[Token(Token = "0x60009B1")]
	private void OnDetachFromPanel(DetachFromPanelEvent evt) { }

	[Address(RVA = "0x1C57CF0", Offset = "0x1C57CF0", Length = "0x154")]
	[Token(Token = "0x60009B4")]
	private void OnGeometryChanged(GeometryChangedEvent evt) { }

	[Address(RVA = "0x1C5532C", Offset = "0x1C5532C", Length = "0x38")]
	[Token(Token = "0x600099E")]
	private void OnHorizontalScrollDragElementChanged(GeometryChangedEvent evt) { }

	[Address(RVA = "0x1C58254", Offset = "0x1C58254", Length = "0xC")]
	[Token(Token = "0x60009B8")]
	private void OnHorizontalScrollerSetValueWithoutNotify(float value) { }

	[Address(RVA = "0x1C581E8", Offset = "0x1C581E8", Length = "0x60")]
	[Token(Token = "0x60009B6")]
	private void OnHorizontalSliderViewDataRestored() { }

	[Address(RVA = "0x1C59218", Offset = "0x1C59218", Length = "0x60")]
	[Token(Token = "0x60009C2")]
	private void OnPointerCancel(PointerCancelEvent evt) { }

	[Address(RVA = "0x1C57AC0", Offset = "0x1C57AC0", Length = "0xA4")]
	[Token(Token = "0x60009B2")]
	private void OnPointerCapture(PointerCaptureEvent evt) { }

	[Address(RVA = "0x1C57B64", Offset = "0x1C57B64", Length = "0xC0")]
	[Token(Token = "0x60009B3")]
	private void OnPointerCaptureOut(PointerCaptureOutEvent evt) { }

	[Address(RVA = "0x1C588E4", Offset = "0x1C588E4", Length = "0x234")]
	[Token(Token = "0x60009C0")]
	private void OnPointerDown(PointerDownEvent evt) { }

	[Address(RVA = "0x1C58C3C", Offset = "0x1C58C3C", Length = "0x1EC")]
	[Token(Token = "0x60009C1")]
	private void OnPointerMove(PointerMoveEvent evt) { }

	[Address(RVA = "0x1C59278", Offset = "0x1C59278", Length = "0xA8")]
	[Token(Token = "0x60009C3")]
	private void OnPointerUp(PointerUpEvent evt) { }

	[Address(RVA = "0x1C5A410", Offset = "0x1C5A410", Length = "0xC")]
	[Token(Token = "0x60009CD")]
	private void OnRootCustomStyleResolved(CustomStyleResolvedEvent evt) { }

	[Address(RVA = "0x1C5A41C", Offset = "0x1C5A41C", Length = "0x8")]
	[Token(Token = "0x60009CF")]
	private void OnRootPointerUp(PointerUpEvent evt) { }

	[Address(RVA = "0x1C59A60", Offset = "0x1C59A60", Length = "0x170")]
	[Token(Token = "0x60009CB")]
	private void OnScrollersGeometryChanged(GeometryChangedEvent evt) { }

	[Address(RVA = "0x1C59BD0", Offset = "0x1C59BD0", Length = "0x454")]
	[Token(Token = "0x60009CC")]
	private void OnScrollWheel(WheelEvent evt) { }

	[Address(RVA = "0x1C55364", Offset = "0x1C55364", Length = "0x38")]
	[Token(Token = "0x600099F")]
	private void OnVerticalScrollDragElementChanged(GeometryChangedEvent evt) { }

	[Address(RVA = "0x1C58248", Offset = "0x1C58248", Length = "0xC")]
	[Token(Token = "0x60009B7")]
	private void OnVerticalScrollerSetValueWithoutNotify(float value) { }

	[Address(RVA = "0x1C5802C", Offset = "0x1C5802C", Length = "0x60")]
	[Token(Token = "0x60009B5")]
	private void OnVerticalSliderViewDataRestored() { }

	[Address(RVA = "0x1C5A4DC", Offset = "0x1C5A4DC", Length = "0xB8")]
	[Token(Token = "0x60009D3")]
	internal virtual void OnViewDataReady() { }

	[Address(RVA = "0x1C58770", Offset = "0x1C58770", Length = "0x174")]
	[Token(Token = "0x60009BF")]
	private void PostPointerUpAnimation() { }

	[Address(RVA = "0x1C5A024", Offset = "0x1C5A024", Length = "0x314")]
	[Token(Token = "0x60009D0")]
	private void ReadSingleLineHeight() { }

	[Address(RVA = "0x1C57C24", Offset = "0x1C57C24", Length = "0xCC")]
	[Token(Token = "0x60009C7")]
	private bool ReleaseScrolling(int pointerId, IEventHandler target) { }

	[Address(RVA = "0x1C57AB4", Offset = "0x1C57AB4", Length = "0xC")]
	[Token(Token = "0x60009BA")]
	private void ResetLayoutPass() { }

	[Address(RVA = "0x1C57E44", Offset = "0x1C57E44", Length = "0x1E8")]
	[Token(Token = "0x60009B9")]
	private void ScheduleResetLayoutPass() { }

	[Address(RVA = "0x1C5539C", Offset = "0x1C5539C", Length = "0x1AC")]
	[Token(Token = "0x60009A3")]
	public void ScrollTo(VisualElement child) { }

	[Address(RVA = "0x1C53D68", Offset = "0x1C53D68", Length = "0x1DC")]
	[Token(Token = "0x6000984")]
	public void set_elasticAnimationIntervalMs(long value) { }

	[Address(RVA = "0x1C54FC8", Offset = "0x1C54FC8", Length = "0x100")]
	[Token(Token = "0x6000999")]
	public void set_elasticity(float value) { }

	[Address(RVA = "0x1C54774", Offset = "0x1C54774", Length = "0x100")]
	[Token(Token = "0x600098E")]
	public void set_horizontalPageSize(float value) { }

	[Address(RVA = "0x1C534CC", Offset = "0x1C534CC", Length = "0x110")]
	[Token(Token = "0x6000980")]
	public void set_horizontalScrollerVisibility(ScrollerVisibility value) { }

	[Address(RVA = "0x1C56E1C", Offset = "0x1C56E1C", Length = "0x90")]
	[Token(Token = "0x60009AE")]
	public void set_mode(ScrollViewMode value) { }

	[Address(RVA = "0x1C54DE4", Offset = "0x1C54DE4", Length = "0xC4")]
	[Token(Token = "0x6000992")]
	public void set_mouseWheelScrollSize(float value) { }

	[Address(RVA = "0x1C552A8", Offset = "0x1C552A8", Length = "0x84")]
	[Token(Token = "0x600099D")]
	public void set_nestedInteractionKind(NestedInteractionKind value) { }

	[Address(RVA = "0x1C54EC0", Offset = "0x1C54EC0", Length = "0x100")]
	[Token(Token = "0x6000997")]
	public void set_scrollDecelerationRate(float value) { }

	[Address(RVA = "0x1C541A0", Offset = "0x1C541A0", Length = "0x1D4")]
	[Token(Token = "0x600098C")]
	public void set_scrollOffset(Vector2 value) { }

	[Address(RVA = "0x1C53F44", Offset = "0x1C53F44", Length = "0x18")]
	[Token(Token = "0x6000985")]
	public void set_showHorizontal(bool value) { }

	[Address(RVA = "0x1C53F5C", Offset = "0x1C53F5C", Length = "0x18")]
	[Token(Token = "0x6000986")]
	public void set_showVertical(bool value) { }

	[Address(RVA = "0x1C550D0", Offset = "0x1C550D0", Length = "0x1D0")]
	[Token(Token = "0x600099B")]
	public void set_touchScrollBehavior(TouchScrollBehavior value) { }

	[Address(RVA = "0x1C54AAC", Offset = "0x1C54AAC", Length = "0x100")]
	[Token(Token = "0x6000990")]
	public void set_verticalPageSize(float value) { }

	[Address(RVA = "0x1C53C3C", Offset = "0x1C53C3C", Length = "0x124")]
	[Token(Token = "0x6000982")]
	public void set_verticalScrollerVisibility(ScrollerVisibility value) { }

	[Address(RVA = "0x1C5A424", Offset = "0x1C5A424", Length = "0xB8")]
	[Token(Token = "0x60009D2")]
	internal void SetScrollOffsetWithoutNotify(Vector2 value) { }

	[Address(RVA = "0x1C56744", Offset = "0x1C56744", Length = "0x350")]
	[Token(Token = "0x60009AF")]
	private void SetScrollViewMode(ScrollViewMode mode) { }

	[Address(RVA = "0x1C58410", Offset = "0x1C58410", Length = "0x174")]
	[Token(Token = "0x60009BD")]
	private void SpringBack() { }

	[Address(RVA = "0x1C544D4", Offset = "0x1C544D4", Length = "0x298")]
	[Token(Token = "0x60009A2")]
	internal void UpdateContentViewTransform() { }

	[Address(RVA = "0x1C5A338", Offset = "0x1C5A338", Length = "0xD8")]
	[Token(Token = "0x60009D1")]
	private void UpdateElasticBehaviour() { }

	[Address(RVA = "0x1C54874", Offset = "0x1C54874", Length = "0x230")]
	[Token(Token = "0x60009A0")]
	private void UpdateHorizontalSliderPageSize() { }

	[Address(RVA = "0x1C53670", Offset = "0x1C53670", Length = "0x5C4")]
	[Token(Token = "0x60009CA")]
	internal void UpdateScrollers(bool displayHorizontal, bool displayVertical) { }

	[Address(RVA = "0x1C54BAC", Offset = "0x1C54BAC", Length = "0x230")]
	[Token(Token = "0x60009A1")]
	private void UpdateVerticalSliderPageSize() { }

}

