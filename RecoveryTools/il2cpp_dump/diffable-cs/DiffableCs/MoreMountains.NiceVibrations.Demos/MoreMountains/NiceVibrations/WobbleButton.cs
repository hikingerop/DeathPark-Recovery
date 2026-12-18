namespace MoreMountains.NiceVibrations;

[Token(Token = "0x2000015")]
public class WobbleButton : MonoBehaviour, IPointerExitHandler, IEventSystemHandler, IPointerEnterHandler
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000087")]
	private RenderMode <ParentCanvasRenderMode>k__BackingField; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Header("Bindings")]
	[Token(Token = "0x4000088")]
	public Camera TargetCamera; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000089")]
	public AudioSource SpringAudioSource; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400008A")]
	public Animator TargetAnimator; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Header("Haptics")]
	[Token(Token = "0x400008B")]
	public TextAsset AHAPFile; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Header("Colors")]
	[Token(Token = "0x400008C")]
	public Image TargetModel; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Header("Wobble")]
	[Token(Token = "0x400008D")]
	public float OffDuration; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x400008E")]
	public float MaxRange; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400008F")]
	public AnimationCurve WobbleCurve; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000090")]
	public float DragResetDuration; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000091")]
	public float WobbleFactor; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000092")]
	protected Vector3 _neutralPosition; //Field offset: 0x68
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000093")]
	protected Canvas _canvas; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000094")]
	protected Vector3 _newTargetPosition; //Field offset: 0x80
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x4000095")]
	protected Vector3 _eventPosition; //Field offset: 0x8C
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000096")]
	protected Vector2 _workPosition; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000097")]
	protected float _initialZPosition; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x4000098")]
	protected bool _dragging; //Field offset: 0xA4
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000099")]
	protected int _pointerID; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x400009A")]
	protected PointerEventData _pointerEventData; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x400009B")]
	protected RectTransform _rectTransform; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x400009C")]
	protected Vector3 _dragEndedPosition; //Field offset: 0xC0
	[FieldOffset(Offset = "0xCC")]
	[Token(Token = "0x400009D")]
	protected float _dragEndedAt; //Field offset: 0xCC
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x400009E")]
	protected Vector3 _dragResetDirection; //Field offset: 0xD0
	[FieldOffset(Offset = "0xDC")]
	[Token(Token = "0x400009F")]
	protected bool _pointerOn; //Field offset: 0xDC
	[FieldOffset(Offset = "0xDD")]
	[Token(Token = "0x40000A0")]
	protected bool _draggedOnce; //Field offset: 0xDD
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x40000A1")]
	protected int _sparkAnimationParameter; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x40000A2")]
	protected Int64[] _wobbleAndroidPattern; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x40000A3")]
	protected Int32[] _wobbleAndroidAmplitude; //Field offset: 0xF0

	[Token(Token = "0x1700000A")]
	public RenderMode ParentCanvasRenderMode
	{
		[Address(RVA = "0x111A814", Offset = "0x111A814", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600006F")]
		 get { } //Length: 8
		[Address(RVA = "0x111A81C", Offset = "0x111A81C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000070")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x111B008", Offset = "0x111B008", Length = "0xF4")]
	[Token(Token = "0x600007C")]
	public WobbleButton() { }

	[Address(RVA = "0x111A814", Offset = "0x111A814", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600006F")]
	public RenderMode get_ParentCanvasRenderMode() { }

	[Address(RVA = "0x111A988", Offset = "0x111A988", Length = "0x134")]
	[Token(Token = "0x6000075")]
	protected override Vector3 GetWorldPosition(Vector3 testPosition) { }

	[Address(RVA = "0x111ACF4", Offset = "0x111ACF4", Length = "0xDC")]
	[Token(Token = "0x6000078")]
	protected override void GoBackToInitialPosition() { }

	[Address(RVA = "0x111A840", Offset = "0x111A840", Length = "0x110")]
	[Token(Token = "0x6000073")]
	public override void Initialization() { }

	[Address(RVA = "0x111ADD0", Offset = "0x111ADD0", Length = "0x24")]
	[Token(Token = "0x6000079")]
	public override void OnPointerEnter(PointerEventData data) { }

	[Address(RVA = "0x111ADF4", Offset = "0x111ADF4", Length = "0x1F8")]
	[Token(Token = "0x600007A")]
	public override void OnPointerExit(PointerEventData data) { }

	[Address(RVA = "0x111AFEC", Offset = "0x111AFEC", Length = "0x1C")]
	[Token(Token = "0x600007B")]
	protected override float Remap(float x, float A, float B, float C, float D) { }

	[Address(RVA = "0x111A81C", Offset = "0x111A81C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000070")]
	protected void set_ParentCanvasRenderMode(RenderMode value) { }

	[Address(RVA = "0x111A950", Offset = "0x111A950", Length = "0x38")]
	[Token(Token = "0x6000074")]
	public override void SetNeutralPosition() { }

	[Address(RVA = "0x111A828", Offset = "0x111A828", Length = "0x18")]
	[Token(Token = "0x6000072")]
	public override void SetPitch(float newPitch) { }

	[Address(RVA = "0x111A824", Offset = "0x111A824", Length = "0x4")]
	[Token(Token = "0x6000071")]
	protected override void Start() { }

	[Address(RVA = "0x111ABE4", Offset = "0x111ABE4", Length = "0x110")]
	[Token(Token = "0x6000077")]
	protected override void StickToPointer() { }

	[Address(RVA = "0x111AABC", Offset = "0x111AABC", Length = "0x128")]
	[Token(Token = "0x6000076")]
	protected override void Update() { }

}

