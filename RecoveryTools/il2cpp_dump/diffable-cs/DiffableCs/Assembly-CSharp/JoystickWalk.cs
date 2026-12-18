//Type is in global namespace

[Token(Token = "0x2000187")]
public class JoystickWalk : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IDragHandler, IPointerUpHandler
{
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000666")]
	private float handleRange; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[SerializeField]
	[Token(Token = "0x4000667")]
	private float deadZone; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000668")]
	private AxisOptions axisOptions; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[SerializeField]
	[Token(Token = "0x4000669")]
	private bool snapX; //Field offset: 0x2C
	[FieldOffset(Offset = "0x2D")]
	[SerializeField]
	[Token(Token = "0x400066A")]
	private bool snapY; //Field offset: 0x2D
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x400066B")]
	protected RectTransform background; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x400066C")]
	private RectTransform handle; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400066D")]
	private RectTransform baseRect; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400066E")]
	private Canvas canvas; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400066F")]
	private Camera cam; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000670")]
	private Vector2 input; //Field offset: 0x58

	[Token(Token = "0x17000145")]
	public AxisOptions AxisOptions
	{
		[Address(RVA = "0xE54228", Offset = "0xE54228", Length = "0x4")]
		[Token(Token = "0x600077F")]
		 get { } //Length: 4
		[Address(RVA = "0xE5422C", Offset = "0xE5422C", Length = "0x8")]
		[Token(Token = "0x6000780")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000144")]
	public float DeadZone
	{
		[Address(RVA = "0xE54214", Offset = "0xE54214", Length = "0x8")]
		[Token(Token = "0x600077D")]
		 get { } //Length: 8
		[Address(RVA = "0xE5421C", Offset = "0xE5421C", Length = "0xC")]
		[Token(Token = "0x600077E")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000142")]
	public Vector2 Direction
	{
		[Address(RVA = "0xE541A4", Offset = "0xE541A4", Length = "0x5C")]
		[Token(Token = "0x600077A")]
		 get { } //Length: 92
	}

	[Token(Token = "0x17000143")]
	public float HandleRange
	{
		[Address(RVA = "0xE54200", Offset = "0xE54200", Length = "0x8")]
		[Token(Token = "0x600077B")]
		 get { } //Length: 8
		[Address(RVA = "0xE54208", Offset = "0xE54208", Length = "0xC")]
		[Token(Token = "0x600077C")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000140")]
	public float Horizontal
	{
		[Address(RVA = "0xE52CF0", Offset = "0xE52CF0", Length = "0x18")]
		[Token(Token = "0x6000778")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000146")]
	public bool SnapX
	{
		[Address(RVA = "0xE54234", Offset = "0xE54234", Length = "0x8")]
		[Token(Token = "0x6000781")]
		 get { } //Length: 8
		[Address(RVA = "0xE5423C", Offset = "0xE5423C", Length = "0x8")]
		[Token(Token = "0x6000782")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000147")]
	public bool SnapY
	{
		[Address(RVA = "0xE54244", Offset = "0xE54244", Length = "0x8")]
		[Token(Token = "0x6000783")]
		 get { } //Length: 8
		[Address(RVA = "0xE5424C", Offset = "0xE5424C", Length = "0x8")]
		[Token(Token = "0x6000784")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000141")]
	public float Vertical
	{
		[Address(RVA = "0xE52D08", Offset = "0xE52D08", Length = "0x18")]
		[Token(Token = "0x6000779")]
		 get { } //Length: 24
	}

	[Address(RVA = "0xE549B8", Offset = "0xE549B8", Length = "0x60")]
	[Token(Token = "0x600078E")]
	public JoystickWalk() { }

	[Address(RVA = "0xE546C0", Offset = "0xE546C0", Length = "0x24")]
	[Token(Token = "0x6000789")]
	private void FormatInput() { }

	[Address(RVA = "0xE54228", Offset = "0xE54228", Length = "0x4")]
	[Token(Token = "0x600077F")]
	public AxisOptions get_AxisOptions() { }

	[Address(RVA = "0xE54214", Offset = "0xE54214", Length = "0x8")]
	[Token(Token = "0x600077D")]
	public float get_DeadZone() { }

	[Address(RVA = "0xE541A4", Offset = "0xE541A4", Length = "0x5C")]
	[Token(Token = "0x600077A")]
	public Vector2 get_Direction() { }

	[Address(RVA = "0xE54200", Offset = "0xE54200", Length = "0x8")]
	[Token(Token = "0x600077B")]
	public float get_HandleRange() { }

	[Address(RVA = "0xE52CF0", Offset = "0xE52CF0", Length = "0x18")]
	[Token(Token = "0x6000778")]
	public float get_Horizontal() { }

	[Address(RVA = "0xE54234", Offset = "0xE54234", Length = "0x8")]
	[Token(Token = "0x6000781")]
	public bool get_SnapX() { }

	[Address(RVA = "0xE54244", Offset = "0xE54244", Length = "0x8")]
	[Token(Token = "0x6000783")]
	public bool get_SnapY() { }

	[Address(RVA = "0xE52D08", Offset = "0xE52D08", Length = "0x18")]
	[Token(Token = "0x6000779")]
	public float get_Vertical() { }

	[Address(RVA = "0xE546E4", Offset = "0xE546E4", Length = "0x6C")]
	[Token(Token = "0x6000788")]
	protected override void HandleInput(float magnitude, Vector2 normalised, Vector2 radius, Camera cam) { }

	[Address(RVA = "0xE54420", Offset = "0xE54420", Length = "0x2A0")]
	[Token(Token = "0x6000787")]
	public override void OnDrag(PointerEventData eventData) { }

	[Address(RVA = "0xE54950", Offset = "0xE54950", Length = "0x68")]
	[Token(Token = "0x600078D")]
	private void OnEnable() { }

	[Address(RVA = "0xE5441C", Offset = "0xE5441C", Length = "0x4")]
	[Token(Token = "0x6000786")]
	public override void OnPointerDown(PointerEventData eventData) { }

	[Address(RVA = "0xE54750", Offset = "0xE54750", Length = "0x68")]
	[Token(Token = "0x600078B")]
	public override void OnPointerUp(PointerEventData eventData) { }

	[Address(RVA = "0xE547B8", Offset = "0xE547B8", Length = "0x198")]
	[Token(Token = "0x600078C")]
	protected Vector2 ScreenPointToAnchoredPosition(Vector2 screenPosition) { }

	[Address(RVA = "0xE5422C", Offset = "0xE5422C", Length = "0x8")]
	[Token(Token = "0x6000780")]
	public void set_AxisOptions(AxisOptions value) { }

	[Address(RVA = "0xE5421C", Offset = "0xE5421C", Length = "0xC")]
	[Token(Token = "0x600077E")]
	public void set_DeadZone(float value) { }

	[Address(RVA = "0xE54208", Offset = "0xE54208", Length = "0xC")]
	[Token(Token = "0x600077C")]
	public void set_HandleRange(float value) { }

	[Address(RVA = "0xE5423C", Offset = "0xE5423C", Length = "0x8")]
	[Token(Token = "0x6000782")]
	public void set_SnapX(bool value) { }

	[Address(RVA = "0xE5424C", Offset = "0xE5424C", Length = "0x8")]
	[Token(Token = "0x6000784")]
	public void set_SnapY(bool value) { }

	[Address(RVA = "0xE53FD4", Offset = "0xE53FD4", Length = "0x1D0")]
	[Token(Token = "0x600078A")]
	private float SnapFloat(float value, AxisOptions snapAxis) { }

	[Address(RVA = "0xE54254", Offset = "0xE54254", Length = "0x1C8")]
	[Token(Token = "0x6000785")]
	protected override void Start() { }

}

