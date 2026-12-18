namespace MoreMountains.NiceVibrations;

[Token(Token = "0x200001A")]
public class HapticCurve : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Range(0, 1)]
	[Token(Token = "0x40000B2")]
	public float Intensity; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Range(0, 1)]
	[Token(Token = "0x40000B3")]
	public float Sharpness; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000B4")]
	public int PointsCount; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40000B5")]
	public float AmplitudeFactor; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000B6")]
	public int Period; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000B7")]
	public RectTransform StartPoint; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000B8")]
	public RectTransform EndPoint; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Header("Movement")]
	[Token(Token = "0x40000B9")]
	public bool Move; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x40000BA")]
	public float MovementSpeed; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40000BB")]
	protected LineRenderer _targetLineRenderer; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40000BC")]
	protected List<Vector3> Points; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40000BD")]
	protected Canvas _canvas; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40000BE")]
	protected Camera _camera; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40000BF")]
	protected Vector3 _startPosition; //Field offset: 0x70
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x40000C0")]
	protected Vector3 _endPosition; //Field offset: 0x7C
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40000C1")]
	protected Vector3 _workPoint; //Field offset: 0x88

	[Address(RVA = "0x111BEF8", Offset = "0x111BEF8", Length = "0x28")]
	[Token(Token = "0x600008A")]
	public HapticCurve() { }

	[Address(RVA = "0x111B904", Offset = "0x111B904", Length = "0xC")]
	[Token(Token = "0x6000085")]
	protected override void Awake() { }

	[Address(RVA = "0x111BA1C", Offset = "0x111BA1C", Length = "0x2D8")]
	[Token(Token = "0x6000087")]
	protected override void DrawCurve() { }

	[Address(RVA = "0x111B910", Offset = "0x111B910", Length = "0x10C")]
	[Token(Token = "0x6000086")]
	protected override void Initialization() { }

	[Address(RVA = "0x111BED8", Offset = "0x111BED8", Length = "0x10")]
	[Token(Token = "0x6000088")]
	protected override void Update() { }

	[Address(RVA = "0x111BEE8", Offset = "0x111BEE8", Length = "0x10")]
	[Token(Token = "0x6000089")]
	public override void UpdateCurve(float intensity, float sharpness) { }

}

