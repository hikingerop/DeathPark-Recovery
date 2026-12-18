namespace UnityEngine.UIElements;

[Token(Token = "0x2000168")]
public class TwoPaneSplitView : VisualElement
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000169")]
	internal class UxmlFactory : UxmlFactory<TwoPaneSplitView, UxmlTraits>
	{

		[Address(RVA = "0x1C6B1A4", Offset = "0x1C6B1A4", Length = "0x48")]
		[Token(Token = "0x6000AF9")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x200016A")]
	internal class UxmlTraits : UxmlTraits
	{
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x400072C")]
		private UxmlIntAttributeDescription m_FixedPaneIndex; //Field offset: 0x88
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x400072D")]
		private UxmlIntAttributeDescription m_FixedPaneInitialDimension; //Field offset: 0x90
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x400072E")]
		private UxmlEnumAttributeDescription<TwoPaneSplitViewOrientation> m_Orientation; //Field offset: 0x98

		[Address(RVA = "0x1C6B388", Offset = "0x1C6B388", Length = "0x198")]
		[Token(Token = "0x6000AFB")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C6B1EC", Offset = "0x1C6B1EC", Length = "0x19C")]
		[Token(Token = "0x6000AFA")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x4000710")]
	internal static readonly BindingId fixedPaneIndexProperty; //Field offset: 0x0
	[Token(Token = "0x4000711")]
	internal static readonly BindingId fixedPaneInitialDimensionProperty; //Field offset: 0x98
	[Token(Token = "0x4000712")]
	internal static readonly BindingId orientationProperty; //Field offset: 0x130
	[Token(Token = "0x4000713")]
	private static readonly string s_UssClassName; //Field offset: 0x1C8
	[Token(Token = "0x4000714")]
	private static readonly string s_ContentContainerClassName; //Field offset: 0x1D0
	[Token(Token = "0x4000715")]
	private static readonly string s_HandleDragLineClassName; //Field offset: 0x1D8
	[Token(Token = "0x4000716")]
	private static readonly string s_HandleDragLineVerticalClassName; //Field offset: 0x1E0
	[Token(Token = "0x4000717")]
	private static readonly string s_HandleDragLineHorizontalClassName; //Field offset: 0x1E8
	[Token(Token = "0x4000718")]
	private static readonly string s_HandleDragLineAnchorClassName; //Field offset: 0x1F0
	[Token(Token = "0x4000719")]
	private static readonly string s_HandleDragLineAnchorVerticalClassName; //Field offset: 0x1F8
	[Token(Token = "0x400071A")]
	private static readonly string s_HandleDragLineAnchorHorizontalClassName; //Field offset: 0x200
	[Token(Token = "0x400071B")]
	private static readonly string s_VerticalClassName; //Field offset: 0x208
	[Token(Token = "0x400071C")]
	private static readonly string s_HorizontalClassName; //Field offset: 0x210
	[FieldOffset(Offset = "0x4A8")]
	[Token(Token = "0x400071D")]
	private VisualElement m_LeftPane; //Field offset: 0x4A8
	[FieldOffset(Offset = "0x4B0")]
	[Token(Token = "0x400071E")]
	private VisualElement m_RightPane; //Field offset: 0x4B0
	[FieldOffset(Offset = "0x4B8")]
	[Token(Token = "0x400071F")]
	private VisualElement m_FixedPane; //Field offset: 0x4B8
	[FieldOffset(Offset = "0x4C0")]
	[Token(Token = "0x4000720")]
	private VisualElement m_FlexedPane; //Field offset: 0x4C0
	[DontCreateProperty]
	[FieldOffset(Offset = "0x4C8")]
	[SerializeField]
	[Token(Token = "0x4000721")]
	private float m_FixedPaneDimension; //Field offset: 0x4C8
	[FieldOffset(Offset = "0x4D0")]
	[Token(Token = "0x4000722")]
	private VisualElement m_DragLine; //Field offset: 0x4D0
	[FieldOffset(Offset = "0x4D8")]
	[Token(Token = "0x4000723")]
	private VisualElement m_DragLineAnchor; //Field offset: 0x4D8
	[FieldOffset(Offset = "0x4E0")]
	[Token(Token = "0x4000724")]
	private bool m_CollapseMode; //Field offset: 0x4E0
	[FieldOffset(Offset = "0x4E1")]
	[Token(Token = "0x4000725")]
	private bool m_PendingCollapseToExecute; //Field offset: 0x4E1
	[FieldOffset(Offset = "0x4E4")]
	[Token(Token = "0x4000726")]
	private int m_CollapsedChildIndex; //Field offset: 0x4E4
	[FieldOffset(Offset = "0x4E8")]
	[Token(Token = "0x4000727")]
	private VisualElement m_Content; //Field offset: 0x4E8
	[FieldOffset(Offset = "0x4F0")]
	[Token(Token = "0x4000728")]
	private TwoPaneSplitViewOrientation m_Orientation; //Field offset: 0x4F0
	[FieldOffset(Offset = "0x4F4")]
	[Token(Token = "0x4000729")]
	private int m_FixedPaneIndex; //Field offset: 0x4F4
	[FieldOffset(Offset = "0x4F8")]
	[Token(Token = "0x400072A")]
	private float m_FixedPaneInitialDimension; //Field offset: 0x4F8
	[FieldOffset(Offset = "0x500")]
	[Token(Token = "0x400072B")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal TwoPaneSplitViewResizer m_Resizer; //Field offset: 0x500

	[Token(Token = "0x170001E4")]
	public virtual VisualElement contentContainer
	{
		[Address(RVA = "0x1C6AEE8", Offset = "0x1C6AEE8", Length = "0x8")]
		[Token(Token = "0x6000AF4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001DF")]
	internal VisualElement dragLine
	{
		[Address(RVA = "0x1C677E4", Offset = "0x1C677E4", Length = "0x8")]
		[Token(Token = "0x6000AE1")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170001DD")]
	public VisualElement fixedPane
	{
		[Address(RVA = "0x1C677D4", Offset = "0x1C677D4", Length = "0x8")]
		[Token(Token = "0x6000ADF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001E3")]
	internal float fixedPaneDimension
	{
		[Address(RVA = "0x1C679EC", Offset = "0x1C679EC", Length = "0x30")]
		[Token(Token = "0x6000AE8")]
		internal get { } //Length: 48
		[Address(RVA = "0x1C67A1C", Offset = "0x1C67A1C", Length = "0x1C")]
		[Token(Token = "0x6000AE9")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal set { } //Length: 28
	}

	[CreateProperty]
	[Token(Token = "0x170001E0")]
	public int fixedPaneIndex
	{
		[Address(RVA = "0x1C677EC", Offset = "0x1C677EC", Length = "0x8")]
		[Token(Token = "0x6000AE2")]
		 get { } //Length: 8
		[Address(RVA = "0x1C677F4", Offset = "0x1C677F4", Length = "0x9C")]
		[Token(Token = "0x6000AE3")]
		 set { } //Length: 156
	}

	[CreateProperty]
	[Token(Token = "0x170001E1")]
	public float fixedPaneInitialDimension
	{
		[Address(RVA = "0x1C67890", Offset = "0x1C67890", Length = "0x8")]
		[Token(Token = "0x6000AE4")]
		 get { } //Length: 8
		[Address(RVA = "0x1C67898", Offset = "0x1C67898", Length = "0xAC")]
		[Token(Token = "0x6000AE5")]
		 set { } //Length: 172
	}

	[Token(Token = "0x170001DE")]
	public VisualElement flexedPane
	{
		[Address(RVA = "0x1C677DC", Offset = "0x1C677DC", Length = "0x8")]
		[Token(Token = "0x6000AE0")]
		 get { } //Length: 8
	}

	[CreateProperty]
	[Token(Token = "0x170001E2")]
	public TwoPaneSplitViewOrientation orientation
	{
		[Address(RVA = "0x1C67944", Offset = "0x1C67944", Length = "0x8")]
		[Token(Token = "0x6000AE6")]
		 get { } //Length: 8
		[Address(RVA = "0x1C6794C", Offset = "0x1C6794C", Length = "0xA0")]
		[Token(Token = "0x6000AE7")]
		 set { } //Length: 160
	}

	[Address(RVA = "0x1C6AF2C", Offset = "0x1C6AF2C", Length = "0x278")]
	[Token(Token = "0x6000AF8")]
	private static TwoPaneSplitView() { }

	[Address(RVA = "0x1C67A38", Offset = "0x1C67A38", Length = "0x98")]
	[Token(Token = "0x6000AEA")]
	public TwoPaneSplitView() { }

	[Address(RVA = "0x1C68328", Offset = "0x1C68328", Length = "0x630")]
	[Token(Token = "0x6000AEF")]
	private void AdjustPanesBasedOnAnchor() { }

	[Address(RVA = "0x1C67CB4", Offset = "0x1C67CB4", Length = "0x674")]
	[Token(Token = "0x6000AEC")]
	public void CollapseChild(int index) { }

	[Address(RVA = "0x1C6AEE8", Offset = "0x1C6AEE8", Length = "0x8")]
	[Token(Token = "0x6000AF4")]
	public virtual VisualElement get_contentContainer() { }

	[Address(RVA = "0x1C677E4", Offset = "0x1C677E4", Length = "0x8")]
	[Token(Token = "0x6000AE1")]
	internal VisualElement get_dragLine() { }

	[Address(RVA = "0x1C677D4", Offset = "0x1C677D4", Length = "0x8")]
	[Token(Token = "0x6000ADF")]
	public VisualElement get_fixedPane() { }

	[Address(RVA = "0x1C679EC", Offset = "0x1C679EC", Length = "0x30")]
	[Token(Token = "0x6000AE8")]
	internal float get_fixedPaneDimension() { }

	[Address(RVA = "0x1C677EC", Offset = "0x1C677EC", Length = "0x8")]
	[Token(Token = "0x6000AE2")]
	public int get_fixedPaneIndex() { }

	[Address(RVA = "0x1C67890", Offset = "0x1C67890", Length = "0x8")]
	[Token(Token = "0x6000AE4")]
	public float get_fixedPaneInitialDimension() { }

	[Address(RVA = "0x1C677DC", Offset = "0x1C677DC", Length = "0x8")]
	[Token(Token = "0x6000AE0")]
	public VisualElement get_flexedPane() { }

	[Address(RVA = "0x1C67944", Offset = "0x1C67944", Length = "0x8")]
	[Token(Token = "0x6000AE6")]
	public TwoPaneSplitViewOrientation get_orientation() { }

	[Address(RVA = "0x1C6A0A4", Offset = "0x1C6A0A4", Length = "0x78")]
	[Token(Token = "0x6000AF0")]
	private void IdentifyLeftAndRightPane() { }

	[Address(RVA = "0x1C68958", Offset = "0x1C68958", Length = "0x308")]
	[Token(Token = "0x6000AED")]
	internal override void Init(int fixedPaneIndex, float fixedPaneInitialDimension, TwoPaneSplitViewOrientation orientation) { }

	[Address(RVA = "0x1C69F78", Offset = "0x1C69F78", Length = "0x12C")]
	[Token(Token = "0x6000AEE")]
	private void OnPostDisplaySetup(GeometryChangedEvent evt) { }

	[Address(RVA = "0x1C6A1AC", Offset = "0x1C6A1AC", Length = "0xC")]
	[Token(Token = "0x6000AF2")]
	private void OnSizeChange(GeometryChangedEvent evt) { }

	[Address(RVA = "0x1C6AEF0", Offset = "0x1C6AEF0", Length = "0x3C")]
	[Token(Token = "0x6000AF5")]
	internal virtual void OnViewDataReady() { }

	[Address(RVA = "0x1C68C60", Offset = "0x1C68C60", Length = "0x1318")]
	[Token(Token = "0x6000AF1")]
	private void PostDisplaySetup() { }

	[Address(RVA = "0x1C67A1C", Offset = "0x1C67A1C", Length = "0x1C")]
	[Token(Token = "0x6000AE9")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void set_fixedPaneDimension(float value) { }

	[Address(RVA = "0x1C677F4", Offset = "0x1C677F4", Length = "0x9C")]
	[Token(Token = "0x6000AE3")]
	public void set_fixedPaneIndex(int value) { }

	[Address(RVA = "0x1C67898", Offset = "0x1C67898", Length = "0xAC")]
	[Token(Token = "0x6000AE5")]
	public void set_fixedPaneInitialDimension(float value) { }

	[Address(RVA = "0x1C6794C", Offset = "0x1C6794C", Length = "0xA0")]
	[Token(Token = "0x6000AE7")]
	public void set_orientation(TwoPaneSplitViewOrientation value) { }

	[Address(RVA = "0x1C6AC30", Offset = "0x1C6AC30", Length = "0x15C")]
	[Token(Token = "0x6000AF6")]
	private void SetDragLineOffset(float offset) { }

	[Address(RVA = "0x1C6AD8C", Offset = "0x1C6AD8C", Length = "0x15C")]
	[Token(Token = "0x6000AF7")]
	private void SetFixedPaneDimension(float dimension) { }

	[Address(RVA = "0x1C67AD0", Offset = "0x1C67AD0", Length = "0x1E4")]
	[Token(Token = "0x6000AEB")]
	private void SetupSplitView() { }

	[Address(RVA = "0x1C6A1B8", Offset = "0x1C6A1B8", Length = "0xA78")]
	[Token(Token = "0x6000AF3")]
	private void UpdateLayout(bool updateFixedPane, bool updateDragLine) { }

}

