namespace UnityEngine.UI;

[AddComponentMenu("Layout/Content Size Fitter", 141)]
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
[Token(Token = "0x2000040")]
public class ContentSizeFitter : UIBehaviour, ILayoutSelfController, ILayoutController
{
	[Token(Token = "0x2000041")]
	internal enum FitMode
	{
		Unconstrained = 0,
		MinSize = 1,
		PreferredSize = 2,
	}

	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000150")]
	protected FitMode m_HorizontalFit; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[SerializeField]
	[Token(Token = "0x4000151")]
	protected FitMode m_VerticalFit; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000152")]
	private RectTransform m_Rect; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000153")]
	private DrivenRectTransformTracker m_Tracker; //Field offset: 0x30

	[Token(Token = "0x170000A5")]
	public FitMode horizontalFit
	{
		[Address(RVA = "0x1CE4828", Offset = "0x1CE4828", Length = "0x8")]
		[Token(Token = "0x6000279")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE4830", Offset = "0x1CE4830", Length = "0x6C")]
		[Token(Token = "0x600027A")]
		 set { } //Length: 108
	}

	[Token(Token = "0x170000A7")]
	private RectTransform rectTransform
	{
		[Address(RVA = "0x1CE4994", Offset = "0x1CE4994", Length = "0xA4")]
		[Token(Token = "0x600027D")]
		private get { } //Length: 164
	}

	[Token(Token = "0x170000A6")]
	public FitMode verticalFit
	{
		[Address(RVA = "0x1CE4920", Offset = "0x1CE4920", Length = "0x8")]
		[Token(Token = "0x600027B")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE4928", Offset = "0x1CE4928", Length = "0x6C")]
		[Token(Token = "0x600027C")]
		 set { } //Length: 108
	}

	[Address(RVA = "0x1CE4A38", Offset = "0x1CE4A38", Length = "0x8")]
	[Token(Token = "0x600027E")]
	protected ContentSizeFitter() { }

	[Address(RVA = "0x1CE4828", Offset = "0x1CE4828", Length = "0x8")]
	[Token(Token = "0x6000279")]
	public FitMode get_horizontalFit() { }

	[Address(RVA = "0x1CE4994", Offset = "0x1CE4994", Length = "0xA4")]
	[Token(Token = "0x600027D")]
	private RectTransform get_rectTransform() { }

	[Address(RVA = "0x1CE4920", Offset = "0x1CE4920", Length = "0x8")]
	[Token(Token = "0x600027B")]
	public FitMode get_verticalFit() { }

	[Address(RVA = "0x1CE4ADC", Offset = "0x1CE4ADC", Length = "0xD4")]
	[Token(Token = "0x6000282")]
	private void HandleSelfFittingAlongAxis(int axis) { }

	[Address(RVA = "0x1CE4A5C", Offset = "0x1CE4A5C", Length = "0x7C")]
	[Token(Token = "0x6000280")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0x1CE4A40", Offset = "0x1CE4A40", Length = "0x1C")]
	[Token(Token = "0x600027F")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0x1CE4AD8", Offset = "0x1CE4AD8", Length = "0x4")]
	[Token(Token = "0x6000281")]
	protected virtual void OnRectTransformDimensionsChange() { }

	[Address(RVA = "0x1CE4830", Offset = "0x1CE4830", Length = "0x6C")]
	[Token(Token = "0x600027A")]
	public void set_horizontalFit(FitMode value) { }

	[Address(RVA = "0x1CE4928", Offset = "0x1CE4928", Length = "0x6C")]
	[Token(Token = "0x600027C")]
	public void set_verticalFit(FitMode value) { }

	[Address(RVA = "0x1CE489C", Offset = "0x1CE489C", Length = "0x84")]
	[Token(Token = "0x6000285")]
	protected void SetDirty() { }

	[Address(RVA = "0x1CE4BC8", Offset = "0x1CE4BC8", Length = "0x24")]
	[Token(Token = "0x6000283")]
	public override void SetLayoutHorizontal() { }

	[Address(RVA = "0x1CE4BEC", Offset = "0x1CE4BEC", Length = "0x8")]
	[Token(Token = "0x6000284")]
	public override void SetLayoutVertical() { }

}

