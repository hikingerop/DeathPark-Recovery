namespace UnityEngine.UI;

[AddComponentMenu("Layout/Aspect Ratio Fitter", 142)]
[DisallowMultipleComponent]
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
[Token(Token = "0x200003A")]
public class AspectRatioFitter : UIBehaviour, ILayoutSelfController, ILayoutController
{
	[Token(Token = "0x200003B")]
	internal enum AspectMode
	{
		None = 0,
		WidthControlsHeight = 1,
		HeightControlsWidth = 2,
		FitInParent = 3,
		EnvelopeParent = 4,
	}

	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000127")]
	private AspectMode m_AspectMode; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[SerializeField]
	[Token(Token = "0x4000128")]
	private float m_AspectRatio; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000129")]
	private RectTransform m_Rect; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400012A")]
	private bool m_DelayedSetDirty; //Field offset: 0x30
	[FieldOffset(Offset = "0x31")]
	[Token(Token = "0x400012B")]
	private bool m_DoesParentExist; //Field offset: 0x31
	[FieldOffset(Offset = "0x32")]
	[Token(Token = "0x400012C")]
	private DrivenRectTransformTracker m_Tracker; //Field offset: 0x32

	[Token(Token = "0x17000098")]
	public AspectMode aspectMode
	{
		[Address(RVA = "0x1CE33F0", Offset = "0x1CE33F0", Length = "0x8")]
		[Token(Token = "0x6000245")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE33F8", Offset = "0x1CE33F8", Length = "0x6C")]
		[Token(Token = "0x6000246")]
		 set { } //Length: 108
	}

	[Token(Token = "0x17000099")]
	public float aspectRatio
	{
		[Address(RVA = "0x1CE3468", Offset = "0x1CE3468", Length = "0x8")]
		[Token(Token = "0x6000247")]
		 get { } //Length: 8
		[Address(RVA = "0x1CE3470", Offset = "0x1CE3470", Length = "0x6C")]
		[Token(Token = "0x6000248")]
		 set { } //Length: 108
	}

	[Token(Token = "0x1700009A")]
	private RectTransform rectTransform
	{
		[Address(RVA = "0x1CE34DC", Offset = "0x1CE34DC", Length = "0xA4")]
		[Token(Token = "0x6000249")]
		private get { } //Length: 164
	}

	[Address(RVA = "0x1CE3580", Offset = "0x1CE3580", Length = "0x10")]
	[Token(Token = "0x600024A")]
	protected AspectRatioFitter() { }

	[Address(RVA = "0x1CE40B4", Offset = "0x1CE40B4", Length = "0x8")]
	[Token(Token = "0x6000259")]
	private bool DoesParentExists() { }

	[Address(RVA = "0x1CE33F0", Offset = "0x1CE33F0", Length = "0x8")]
	[Token(Token = "0x6000245")]
	public AspectMode get_aspectMode() { }

	[Address(RVA = "0x1CE3468", Offset = "0x1CE3468", Length = "0x8")]
	[Token(Token = "0x6000247")]
	public float get_aspectRatio() { }

	[Address(RVA = "0x1CE34DC", Offset = "0x1CE34DC", Length = "0xA4")]
	[Token(Token = "0x6000249")]
	private RectTransform get_rectTransform() { }

	[Address(RVA = "0x1CE3EC0", Offset = "0x1CE3EC0", Length = "0xF8")]
	[Token(Token = "0x6000253")]
	private Vector2 GetParentSize() { }

	[Address(RVA = "0x1CE3FB8", Offset = "0x1CE3FB8", Length = "0xF4")]
	[Token(Token = "0x6000252")]
	private float GetSizeDeltaToProduceSize(float size, int axis) { }

	[Address(RVA = "0x1CE3744", Offset = "0x1CE3744", Length = "0x28")]
	[Token(Token = "0x6000258")]
	public bool IsAspectModeValid() { }

	[Address(RVA = "0x1CE3678", Offset = "0x1CE3678", Length = "0xCC")]
	[Token(Token = "0x6000257")]
	public bool IsComponentValidOnObject() { }

	[Address(RVA = "0x1CE376C", Offset = "0x1CE376C", Length = "0x7C")]
	[Token(Token = "0x600024D")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0x1CE3590", Offset = "0x1CE3590", Length = "0x98")]
	[Token(Token = "0x600024B")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0x1CE3C6C", Offset = "0x1CE3C6C", Length = "0x4")]
	[Token(Token = "0x6000250")]
	protected virtual void OnRectTransformDimensionsChange() { }

	[Address(RVA = "0x1CE3BC0", Offset = "0x1CE3BC0", Length = "0x98")]
	[Token(Token = "0x600024E")]
	protected virtual void OnTransformParentChanged() { }

	[Address(RVA = "0x1CE33F8", Offset = "0x1CE33F8", Length = "0x6C")]
	[Token(Token = "0x6000246")]
	public void set_aspectMode(AspectMode value) { }

	[Address(RVA = "0x1CE3470", Offset = "0x1CE3470", Length = "0x6C")]
	[Token(Token = "0x6000248")]
	public void set_aspectRatio(float value) { }

	[Address(RVA = "0x1CE3464", Offset = "0x1CE3464", Length = "0x4")]
	[Token(Token = "0x6000256")]
	protected void SetDirty() { }

	[Address(RVA = "0x1CE40AC", Offset = "0x1CE40AC", Length = "0x4")]
	[Token(Token = "0x6000254")]
	public override void SetLayoutHorizontal() { }

	[Address(RVA = "0x1CE40B0", Offset = "0x1CE40B0", Length = "0x4")]
	[Token(Token = "0x6000255")]
	public override void SetLayoutVertical() { }

	[Address(RVA = "0x1CE3628", Offset = "0x1CE3628", Length = "0x50")]
	[Token(Token = "0x600024C")]
	protected virtual void Start() { }

	[Address(RVA = "0x1CE3C58", Offset = "0x1CE3C58", Length = "0x14")]
	[Token(Token = "0x600024F")]
	protected override void Update() { }

	[Address(RVA = "0x1CE3C70", Offset = "0x1CE3C70", Length = "0x250")]
	[Token(Token = "0x6000251")]
	private void UpdateRect() { }

}

