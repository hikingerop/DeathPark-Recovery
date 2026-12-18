namespace UnityEngine.UIElements;

[Token(Token = "0x200016C")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal class TwoPaneSplitViewResizer : PointerManipulator
{
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000732")]
	private Vector3 m_Start; //Field offset: 0x24
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000733")]
	protected bool m_Active; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000734")]
	private TwoPaneSplitView m_SplitView; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000735")]
	private int m_Direction; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000736")]
	private float m_Delta; //Field offset: 0x44

	[Token(Token = "0x170001E6")]
	private VisualElement fixedPane
	{
		[Address(RVA = "0x1C6B538", Offset = "0x1C6B538", Length = "0x18")]
		[Token(Token = "0x6000AFD")]
		private get { } //Length: 24
	}

	[Token(Token = "0x170001E9")]
	private float fixedPaneMargins
	{
		[Address(RVA = "0x1C6B6A0", Offset = "0x1C6B6A0", Length = "0x230")]
		[Token(Token = "0x6000B00")]
		private get { } //Length: 560
	}

	[Token(Token = "0x170001E8")]
	private float fixedPaneMinDimension
	{
		[Address(RVA = "0x1C6B568", Offset = "0x1C6B568", Length = "0x138")]
		[Token(Token = "0x6000AFF")]
		private get { } //Length: 312
	}

	[Token(Token = "0x170001E7")]
	private VisualElement flexedPane
	{
		[Address(RVA = "0x1C6B550", Offset = "0x1C6B550", Length = "0x18")]
		[Token(Token = "0x6000AFE")]
		private get { } //Length: 24
	}

	[Token(Token = "0x170001EB")]
	private float flexedPaneMargin
	{
		[Address(RVA = "0x1C6BA08", Offset = "0x1C6BA08", Length = "0x230")]
		[Token(Token = "0x6000B02")]
		private get { } //Length: 560
	}

	[Token(Token = "0x170001EA")]
	private float flexedPaneMinDimension
	{
		[Address(RVA = "0x1C6B8D0", Offset = "0x1C6B8D0", Length = "0x138")]
		[Token(Token = "0x6000B01")]
		private get { } //Length: 312
	}

	[Token(Token = "0x170001E5")]
	private TwoPaneSplitViewOrientation orientation
	{
		[Address(RVA = "0x1C6B520", Offset = "0x1C6B520", Length = "0x18")]
		[Token(Token = "0x6000AFC")]
		private get { } //Length: 24
	}

	[Address(RVA = "0x1C6A11C", Offset = "0x1C6A11C", Length = "0x90")]
	[Token(Token = "0x6000B03")]
	public TwoPaneSplitViewResizer(TwoPaneSplitView splitView, int dir) { }

	[Address(RVA = "0x1C6BFB8", Offset = "0x1C6BFB8", Length = "0xBB0")]
	[Token(Token = "0x6000B06")]
	public void ApplyDelta(float delta) { }

	[Address(RVA = "0x1C6B538", Offset = "0x1C6B538", Length = "0x18")]
	[Token(Token = "0x6000AFD")]
	private VisualElement get_fixedPane() { }

	[Address(RVA = "0x1C6B6A0", Offset = "0x1C6B6A0", Length = "0x230")]
	[Token(Token = "0x6000B00")]
	private float get_fixedPaneMargins() { }

	[Address(RVA = "0x1C6B568", Offset = "0x1C6B568", Length = "0x138")]
	[Token(Token = "0x6000AFF")]
	private float get_fixedPaneMinDimension() { }

	[Address(RVA = "0x1C6B550", Offset = "0x1C6B550", Length = "0x18")]
	[Token(Token = "0x6000AFE")]
	private VisualElement get_flexedPane() { }

	[Address(RVA = "0x1C6BA08", Offset = "0x1C6BA08", Length = "0x230")]
	[Token(Token = "0x6000B02")]
	private float get_flexedPaneMargin() { }

	[Address(RVA = "0x1C6B8D0", Offset = "0x1C6B8D0", Length = "0x138")]
	[Token(Token = "0x6000B01")]
	private float get_flexedPaneMinDimension() { }

	[Address(RVA = "0x1C6B520", Offset = "0x1C6B520", Length = "0x18")]
	[Token(Token = "0x6000AFC")]
	private TwoPaneSplitViewOrientation get_orientation() { }

	[Address(RVA = "0x1C6CF74", Offset = "0x1C6CF74", Length = "0x88")]
	[Token(Token = "0x6000B0A")]
	protected void InterruptPointerMove(PointerMoveEvent e) { }

	[Address(RVA = "0x1C6CB68", Offset = "0x1C6CB68", Length = "0xC8")]
	[Token(Token = "0x6000B07")]
	protected void OnPointerDown(PointerDownEvent e) { }

	[Address(RVA = "0x1C6CC30", Offset = "0x1C6CC30", Length = "0x344")]
	[Token(Token = "0x6000B08")]
	protected void OnPointerMove(PointerMoveEvent e) { }

	[Address(RVA = "0x1C6CFFC", Offset = "0x1C6CFFC", Length = "0xAC")]
	[Token(Token = "0x6000B09")]
	protected void OnPointerUp(PointerUpEvent e) { }

	[Address(RVA = "0x1C6BC38", Offset = "0x1C6BC38", Length = "0x1C0")]
	[Token(Token = "0x6000B04")]
	protected virtual void RegisterCallbacksOnTarget() { }

	[Address(RVA = "0x1C6BDF8", Offset = "0x1C6BDF8", Length = "0x1C0")]
	[Token(Token = "0x6000B05")]
	protected virtual void UnregisterCallbacksFromTarget() { }

}

