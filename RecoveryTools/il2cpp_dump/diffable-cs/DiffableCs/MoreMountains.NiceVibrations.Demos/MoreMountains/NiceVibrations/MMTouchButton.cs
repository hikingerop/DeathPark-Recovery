namespace MoreMountains.NiceVibrations;

[RequireComponent(typeof(Rect))]
[RequireComponent(typeof(CanvasGroup))]
[Token(Token = "0x2000028")]
public class MMTouchButton : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerExitHandler, IPointerEnterHandler, ISubmitHandler
{
	[Token(Token = "0x2000029")]
	internal enum ButtonStates
	{
		Off = 0,
		ButtonDown = 1,
		ButtonPressed = 2,
		ButtonUp = 3,
		Disabled = 4,
	}

	[FieldOffset(Offset = "0x20")]
	[Header("Binding")]
	[Token(Token = "0x400012D")]
	public UnityEvent ButtonPressedFirstTime; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400012E")]
	public UnityEvent ButtonReleased; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400012F")]
	public UnityEvent ButtonPressed; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Header("Sprite Swap")]
	[Token(Token = "0x4000130")]
	public Sprite DisabledSprite; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000131")]
	public Sprite PressedSprite; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000132")]
	public Sprite HighlightedSprite; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Header("Color Changes")]
	[Token(Token = "0x4000133")]
	public bool PressedChangeColor; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000134")]
	public Color PressedColor; //Field offset: 0x54
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000135")]
	public bool LerpColor; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000136")]
	public float LerpColorDuration; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000137")]
	public AnimationCurve LerpColorCurve; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Header("Opacity")]
	[Token(Token = "0x4000138")]
	public float PressedOpacity; //Field offset: 0x78
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x4000139")]
	public float IdleOpacity; //Field offset: 0x7C
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400013A")]
	public float DisabledOpacity; //Field offset: 0x80
	[FieldOffset(Offset = "0x84")]
	[Header("Delays")]
	[Token(Token = "0x400013B")]
	public float PressedFirstTimeDelay; //Field offset: 0x84
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x400013C")]
	public float ReleasedDelay; //Field offset: 0x88
	[FieldOffset(Offset = "0x8C")]
	[Header("Buffer")]
	[Token(Token = "0x400013D")]
	public float BufferDuration; //Field offset: 0x8C
	[FieldOffset(Offset = "0x90")]
	[Header("Animation")]
	[Token(Token = "0x400013E")]
	public Animator Animator; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400013F")]
	public string IdleAnimationParameterName; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000140")]
	public string DisabledAnimationParameterName; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000141")]
	public string PressedAnimationParameterName; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Header("Mouse Mode")]
	[Token(Token = "0x4000142")]
	public bool MouseMode; //Field offset: 0xB0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xB1")]
	[Token(Token = "0x4000143")]
	private bool <ReturnToInitialSpriteAutomatically>k__BackingField; //Field offset: 0xB1
	[CompilerGenerated]
	[FieldOffset(Offset = "0xB4")]
	[Token(Token = "0x4000144")]
	private ButtonStates <CurrentState>k__BackingField; //Field offset: 0xB4
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000145")]
	protected bool _zonePressed; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000146")]
	protected CanvasGroup _canvasGroup; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000147")]
	protected float _initialOpacity; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000148")]
	protected Animator _animator; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x4000149")]
	protected Image _image; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x400014A")]
	protected Sprite _initialSprite; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x400014B")]
	protected Color _initialColor; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x400014C")]
	protected float _lastClickTimestamp; //Field offset: 0xF8
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x400014D")]
	protected Selectable _selectable; //Field offset: 0x100
	[FieldOffset(Offset = "0x108")]
	[Token(Token = "0x400014E")]
	protected float _lastStateChangeAt; //Field offset: 0x108
	[FieldOffset(Offset = "0x10C")]
	[Token(Token = "0x400014F")]
	protected Color _imageColor; //Field offset: 0x10C
	[FieldOffset(Offset = "0x11C")]
	[Token(Token = "0x4000150")]
	protected Color _fromColor; //Field offset: 0x11C
	[FieldOffset(Offset = "0x12C")]
	[Token(Token = "0x4000151")]
	protected Color _toColor; //Field offset: 0x12C

	[Token(Token = "0x17000012")]
	public ButtonStates CurrentState
	{
		[Address(RVA = "0x1121674", Offset = "0x1121674", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000C4")]
		 get { } //Length: 8
		[Address(RVA = "0x112167C", Offset = "0x112167C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000C5")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000011")]
	public bool ReturnToInitialSpriteAutomatically
	{
		[Address(RVA = "0x1121664", Offset = "0x1121664", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000C2")]
		 get { } //Length: 8
		[Address(RVA = "0x112166C", Offset = "0x112166C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000C3")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x11215A4", Offset = "0x11215A4", Length = "0xC0")]
	[Token(Token = "0x60000D9")]
	public MMTouchButton() { }

	[Address(RVA = "0x1121684", Offset = "0x1121684", Length = "0xC")]
	[Token(Token = "0x60000C6")]
	protected override void Awake() { }

	[Address(RVA = "0x1121934", Offset = "0x1121934", Length = "0xC")]
	[Token(Token = "0x60000D3")]
	public override void DisableButton() { }

	[Address(RVA = "0x1121940", Offset = "0x1121940", Length = "0x14")]
	[Token(Token = "0x60000D4")]
	public override void EnableButton() { }

	[Address(RVA = "0x1121674", Offset = "0x1121674", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000C4")]
	public ButtonStates get_CurrentState() { }

	[Address(RVA = "0x1121664", Offset = "0x1121664", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000C2")]
	public bool get_ReturnToInitialSpriteAutomatically() { }

	[Address(RVA = "0x1120B70", Offset = "0x1120B70", Length = "0x1F4")]
	[Token(Token = "0x60000C7")]
	protected override void Initialization() { }

	[Address(RVA = "0x11217D4", Offset = "0x11217D4", Length = "0x14")]
	[Token(Token = "0x60000CB")]
	protected override void InvokePressedFirstTime() { }

	[Address(RVA = "0x1121890", Offset = "0x1121890", Length = "0x14")]
	[Token(Token = "0x60000CD")]
	protected override void InvokeReleased() { }

	[Address(RVA = "0x1121690", Offset = "0x1121690", Length = "0x7C")]
	[Token(Token = "0x60000C9")]
	protected override void LateUpdate() { }

	[Address(RVA = "0x1121924", Offset = "0x1121924", Length = "0x10")]
	[Token(Token = "0x60000D2")]
	protected override void OnEnable() { }

	[Address(RVA = "0x112170C", Offset = "0x112170C", Length = "0xC8")]
	[Token(Token = "0x60000CA")]
	public override void OnPointerDown(PointerEventData data) { }

	[Address(RVA = "0x11218EC", Offset = "0x11218EC", Length = "0x1C")]
	[Token(Token = "0x60000D0")]
	public override void OnPointerEnter(PointerEventData data) { }

	[Address(RVA = "0x1121908", Offset = "0x1121908", Length = "0x1C")]
	[Token(Token = "0x60000D1")]
	public override void OnPointerExit(PointerEventData data) { }

	[Address(RVA = "0x11218A4", Offset = "0x11218A4", Length = "0x20")]
	[Token(Token = "0x60000CE")]
	public override void OnPointerPressed() { }

	[Address(RVA = "0x11217E8", Offset = "0x11217E8", Length = "0xA8")]
	[Token(Token = "0x60000CC")]
	public override void OnPointerUp(PointerEventData data) { }

	[Address(RVA = "0x1121ACC", Offset = "0x1121ACC", Length = "0x34")]
	[Token(Token = "0x60000D7")]
	public override void OnSubmit(BaseEventData eventData) { }

	[Address(RVA = "0x1121B00", Offset = "0x1121B00", Length = "0x1C")]
	[Token(Token = "0x60000D8")]
	protected override float Remap(float x, float A, float B, float C, float D) { }

	[Address(RVA = "0x11218C4", Offset = "0x11218C4", Length = "0x28")]
	[Token(Token = "0x60000CF")]
	protected override void ResetButton() { }

	[Address(RVA = "0x112167C", Offset = "0x112167C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000C5")]
	protected void set_CurrentState(ButtonStates value) { }

	[Address(RVA = "0x112166C", Offset = "0x112166C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000C3")]
	public void set_ReturnToInitialSpriteAutomatically(bool value) { }

	[Address(RVA = "0x1121954", Offset = "0x1121954", Length = "0x98")]
	[Token(Token = "0x60000D5")]
	protected override void SetOpacity(float newOpacity) { }

	[Address(RVA = "0x1121030", Offset = "0x1121030", Length = "0x410")]
	[Token(Token = "0x60000C8")]
	protected override void Update() { }

	[Address(RVA = "0x11219EC", Offset = "0x11219EC", Length = "0xE0")]
	[Token(Token = "0x60000D6")]
	protected override void UpdateAnimatorStates() { }

}

