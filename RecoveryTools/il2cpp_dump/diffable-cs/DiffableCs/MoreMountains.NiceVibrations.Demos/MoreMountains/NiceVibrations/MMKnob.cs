namespace MoreMountains.NiceVibrations;

[RequireComponent(typeof(Rect))]
[Token(Token = "0x200001D")]
public class MMKnob : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000CB")]
	private RenderMode <ParentCanvasRenderMode>k__BackingField; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Header("Bindings")]
	[Token(Token = "0x40000CC")]
	public Camera TargetCamera; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Header("Settings")]
	[Token(Token = "0x40000CD")]
	public float MinimumAngle; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40000CE")]
	public float MaximumAngle; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000CF")]
	public float MaximumDistance; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40000D0")]
	public Color ActiveColor; //Field offset: 0x3C
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x40000D1")]
	public Color InactiveColor; //Field offset: 0x4C
	[FieldOffset(Offset = "0x5C")]
	[Header("Output")]
	[Token(Token = "0x40000D2")]
	public bool Dragging; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40000D3")]
	public float Value; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x40000D4")]
	public bool Active; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40000D5")]
	public Image _image; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40000D6")]
	protected PointerEventData _pointerEventData; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40000D7")]
	protected float _distance; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40000D8")]
	public RectTransform _rectTransform; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40000D9")]
	protected Vector3 _rotation; //Field offset: 0x88
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40000DA")]
	protected Canvas _canvas; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40000DB")]
	protected Vector2 _workPosition; //Field offset: 0xA0

	[Token(Token = "0x1700000B")]
	public RenderMode ParentCanvasRenderMode
	{
		[Address(RVA = "0x111ECC8", Offset = "0x111ECC8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000093")]
		 get { } //Length: 8
		[Address(RVA = "0x111ECD0", Offset = "0x111ECD0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000094")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x111F3C8", Offset = "0x111F3C8", Length = "0x78")]
	[Token(Token = "0x600009D")]
	public MMKnob() { }

	[Address(RVA = "0x111ECD8", Offset = "0x111ECD8", Length = "0xF8")]
	[Token(Token = "0x6000095")]
	protected override void Awake() { }

	[Address(RVA = "0x111ECC8", Offset = "0x111ECC8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000093")]
	public RenderMode get_ParentCanvasRenderMode() { }

	[Address(RVA = "0x111F294", Offset = "0x111F294", Length = "0x134")]
	[Token(Token = "0x600009C")]
	protected override Vector3 GetWorldPosition(Vector3 testPosition) { }

	[Address(RVA = "0x111F278", Offset = "0x111F278", Length = "0x10")]
	[Token(Token = "0x600009A")]
	public override void OnPointerDown(PointerEventData eventData) { }

	[Address(RVA = "0x111F288", Offset = "0x111F288", Length = "0xC")]
	[Token(Token = "0x600009B")]
	public override void OnPointerUp(PointerEventData eventData) { }

	[Address(RVA = "0x111ECD0", Offset = "0x111ECD0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000094")]
	protected void set_ParentCanvasRenderMode(RenderMode value) { }

	[Address(RVA = "0x111F180", Offset = "0x111F180", Length = "0x8")]
	[Token(Token = "0x6000098")]
	public override void SetActive(bool status) { }

	[Address(RVA = "0x111F0AC", Offset = "0x111F0AC", Length = "0xD4")]
	[Token(Token = "0x6000097")]
	protected override void SetRotation(float angle) { }

	[Address(RVA = "0x111F188", Offset = "0x111F188", Length = "0xF0")]
	[Token(Token = "0x6000099")]
	public override void SetValue(float value) { }

	[Address(RVA = "0x111EDD0", Offset = "0x111EDD0", Length = "0x2DC")]
	[Token(Token = "0x6000096")]
	protected override void Update() { }

}

