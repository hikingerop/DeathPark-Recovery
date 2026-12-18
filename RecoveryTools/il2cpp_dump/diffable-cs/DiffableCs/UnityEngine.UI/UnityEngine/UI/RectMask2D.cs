namespace UnityEngine.UI;

[AddComponentMenu("UI/Rect Mask 2D", 14)]
[DisallowMultipleComponent]
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
[Token(Token = "0x200005F")]
public class RectMask2D : UIBehaviour, IClipper, ICanvasRaycastFilter
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001B4")]
	private readonly RectangularVertexClipper m_VertexClipper; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001B5")]
	private RectTransform m_RectTransform; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40001B6")]
	private HashSet<MaskableGraphic> m_MaskableTargets; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40001B7")]
	private HashSet<IClippable> m_ClipTargets; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40001B8")]
	private bool m_ShouldRecalculateClipRects; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40001B9")]
	private List<RectMask2D> m_Clippers; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40001BA")]
	private Rect m_LastClipRectCanvasSpace; //Field offset: 0x50
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40001BB")]
	private bool m_ForceClip; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[SerializeField]
	[Token(Token = "0x40001BC")]
	private Vector4 m_Padding; //Field offset: 0x64
	[FieldOffset(Offset = "0x74")]
	[SerializeField]
	[Token(Token = "0x40001BD")]
	private Vector2Int m_Softness; //Field offset: 0x74
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40001BE")]
	private Canvas m_Canvas; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40001BF")]
	private Vector3[] m_Corners; //Field offset: 0x88

	[Token(Token = "0x170000E8")]
	internal Canvas Canvas
	{
		[Address(RVA = "0x1CEE5AC", Offset = "0x1CEE5AC", Length = "0x170")]
		[Token(Token = "0x6000385")]
		internal get { } //Length: 368
	}

	[Token(Token = "0x170000E9")]
	public Rect canvasRect
	{
		[Address(RVA = "0x1CEE71C", Offset = "0x1CEE71C", Length = "0x44")]
		[Token(Token = "0x6000386")]
		 get { } //Length: 68
	}

	[Token(Token = "0x170000E6")]
	public Vector4 padding
	{
		[Address(RVA = "0x1CEE568", Offset = "0x1CEE568", Length = "0xC")]
		[Token(Token = "0x6000381")]
		 get { } //Length: 12
		[Address(RVA = "0x1CEE574", Offset = "0x1CEE574", Length = "0x10")]
		[Token(Token = "0x6000382")]
		 set { } //Length: 16
	}

	[Token(Token = "0x170000EA")]
	public RectTransform rectTransform
	{
		[Address(RVA = "0x1CEE760", Offset = "0x1CEE760", Length = "0x60")]
		[Token(Token = "0x6000387")]
		 get { } //Length: 96
	}

	[Token(Token = "0x170000EB")]
	private Rect rootCanvasRect
	{
		[Address(RVA = "0x1CEEB58", Offset = "0x1CEEB58", Length = "0xFC")]
		[Token(Token = "0x600038D")]
		private get { } //Length: 252
	}

	[Token(Token = "0x170000E7")]
	public Vector2Int softness
	{
		[Address(RVA = "0x1CEE584", Offset = "0x1CEE584", Length = "0x8")]
		[Token(Token = "0x6000383")]
		 get { } //Length: 8
		[Address(RVA = "0x1CEE58C", Offset = "0x1CEE58C", Length = "0x20")]
		[Token(Token = "0x6000384")]
		 set { } //Length: 32
	}

	[Address(RVA = "0x1CEE7C0", Offset = "0x1CEE7C0", Length = "0x168")]
	[Token(Token = "0x6000388")]
	protected RectMask2D() { }

	[Address(RVA = "0x1CEFA48", Offset = "0x1CEFA48", Length = "0x114")]
	[Token(Token = "0x6000390")]
	public void AddClippable(IClippable clippable) { }

	[Address(RVA = "0x1CEE5AC", Offset = "0x1CEE5AC", Length = "0x170")]
	[Token(Token = "0x6000385")]
	internal Canvas get_Canvas() { }

	[Address(RVA = "0x1CEE71C", Offset = "0x1CEE71C", Length = "0x44")]
	[Token(Token = "0x6000386")]
	public Rect get_canvasRect() { }

	[Address(RVA = "0x1CEE568", Offset = "0x1CEE568", Length = "0xC")]
	[Token(Token = "0x6000381")]
	public Vector4 get_padding() { }

	[Address(RVA = "0x1CEE760", Offset = "0x1CEE760", Length = "0x60")]
	[Token(Token = "0x6000387")]
	public RectTransform get_rectTransform() { }

	[Address(RVA = "0x1CEEB58", Offset = "0x1CEEB58", Length = "0xFC")]
	[Token(Token = "0x600038D")]
	private Rect get_rootCanvasRect() { }

	[Address(RVA = "0x1CEE584", Offset = "0x1CEE584", Length = "0x8")]
	[Token(Token = "0x6000383")]
	public Vector2Int get_softness() { }

	[Address(RVA = "0x1CEEA7C", Offset = "0x1CEEA7C", Length = "0xDC")]
	[Token(Token = "0x600038C")]
	public override bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera) { }

	[Address(RVA = "0x1CEFD20", Offset = "0x1CEFD20", Length = "0x24")]
	[Token(Token = "0x6000393")]
	protected virtual void OnCanvasHierarchyChanged() { }

	[Address(RVA = "0x1CEEA5C", Offset = "0x1CEEA5C", Length = "0x20")]
	[Token(Token = "0x600038B")]
	protected virtual void OnDestroy() { }

	[Address(RVA = "0x1CEE95C", Offset = "0x1CEE95C", Length = "0x100")]
	[Token(Token = "0x600038A")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0x1CEE928", Offset = "0x1CEE928", Length = "0x34")]
	[Token(Token = "0x6000389")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0x1CEFCFC", Offset = "0x1CEFCFC", Length = "0x24")]
	[Token(Token = "0x6000392")]
	protected virtual void OnTransformParentChanged() { }

	[Address(RVA = "0x1CEEC54", Offset = "0x1CEEC54", Length = "0xA18")]
	[Token(Token = "0x600038E")]
	public override void PerformClipping() { }

	[Address(RVA = "0x1CEFB5C", Offset = "0x1CEFB5C", Length = "0x1A0")]
	[Token(Token = "0x6000391")]
	public void RemoveClippable(IClippable clippable) { }

	[Address(RVA = "0x1CEE574", Offset = "0x1CEE574", Length = "0x10")]
	[Token(Token = "0x6000382")]
	public void set_padding(Vector4 value) { }

	[Address(RVA = "0x1CEE58C", Offset = "0x1CEE58C", Length = "0x20")]
	[Token(Token = "0x6000384")]
	public void set_softness(Vector2Int value) { }

	[Address(RVA = "0x1CEF66C", Offset = "0x1CEF66C", Length = "0x3DC")]
	[Token(Token = "0x600038F")]
	public override void UpdateClipSoftness() { }

}

