namespace MoreMountains.NiceVibrations;

[Token(Token = "0x200000E")]
public class CarDemoManager : DemoManager
{
	[FieldOffset(Offset = "0x38")]
	[Header("Control")]
	[Token(Token = "0x4000032")]
	public MMKnob Knob; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000033")]
	public float MinimumKnobValue; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000034")]
	public float MaximumPowerDuration; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000035")]
	public float ChargingSpeed; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000036")]
	public float CarSpeed; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000037")]
	public float Power; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000038")]
	public float StartClickDuration; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000039")]
	public float DentDuration; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400003A")]
	public List<Single> Dents; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Header("Car")]
	[Token(Token = "0x400003B")]
	public AudioSource CarEngineAudioSource; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400003C")]
	public Transform LeftWheel; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400003D")]
	public Transform RightWheel; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400003E")]
	public RectTransform CarBody; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x400003F")]
	public Vector3 WheelRotationSpeed; //Field offset: 0x88
	[FieldOffset(Offset = "0x98")]
	[Header("UI")]
	[Token(Token = "0x4000040")]
	public GameObject ReloadingPrompt; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000041")]
	public AnimationCurve StartClickCurve; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000042")]
	public MMProgressBar PowerBar; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000043")]
	public List<PowerBarElement> SpeedBars; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000044")]
	public Color ActiveColor; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000045")]
	public Color InactiveColor; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD8")]
	[Header("Debug")]
	[Token(Token = "0x4000046")]
	public bool _carStarted; //Field offset: 0xD8
	[FieldOffset(Offset = "0xDC")]
	[Token(Token = "0x4000047")]
	public float _carStartedAt; //Field offset: 0xDC
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x4000048")]
	public float _lastStartClickAt; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE4")]
	[Token(Token = "0x4000049")]
	protected float _knobValueLastFrame; //Field offset: 0xE4
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x400004A")]
	protected float _lastDentAt; //Field offset: 0xE8
	[FieldOffset(Offset = "0xEC")]
	[Token(Token = "0x400004B")]
	protected float _knobValue; //Field offset: 0xEC
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x400004C")]
	protected Vector3 _initialCarPosition; //Field offset: 0xF0
	[FieldOffset(Offset = "0xFC")]
	[Token(Token = "0x400004D")]
	protected Vector3 _carPosition; //Field offset: 0xFC

	[Address(RVA = "0x1118FE0", Offset = "0x1118FE0", Length = "0x34")]
	[Token(Token = "0x6000038")]
	public CarDemoManager() { }

	[Address(RVA = "0x1118410", Offset = "0x1118410", Length = "0x48")]
	[Token(Token = "0x6000033")]
	protected override void Awake() { }

	[Address(RVA = "0x11184A8", Offset = "0x11184A8", Length = "0x370")]
	[Token(Token = "0x6000035")]
	protected override void HandlePower() { }

	[Address(RVA = "0x1118458", Offset = "0x1118458", Length = "0x50")]
	[Token(Token = "0x6000034")]
	protected override void Update() { }

	[Address(RVA = "0x1118818", Offset = "0x1118818", Length = "0x19C")]
	[Token(Token = "0x6000036")]
	protected override void UpdateCar() { }

	[Address(RVA = "0x11189D0", Offset = "0x11189D0", Length = "0x610")]
	[Token(Token = "0x6000037")]
	protected override void UpdateUI() { }

}

