namespace MoreMountains.NiceVibrations;

[Token(Token = "0x2000011")]
public class ContinuousHapticsDemoManager : DemoManager
{
	[FieldOffset(Offset = "0x38")]
	[Header("Texts")]
	[Token(Token = "0x4000059")]
	public float ContinuousIntensity; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400005A")]
	public float ContinuousSharpness; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400005B")]
	public float ContinuousDuration; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400005C")]
	public Text ContinuousIntensityText; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400005D")]
	public Text ContinuousSharpnessText; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400005E")]
	public Text ContinuousDurationText; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400005F")]
	public Text ContinuousButtonText; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Header("Interface")]
	[Token(Token = "0x4000060")]
	public MMTouchButton ContinuousButton; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000061")]
	public MMProgressBar IntensityProgressBar; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000062")]
	public MMProgressBar SharpnessProgressBar; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000063")]
	public MMProgressBar DurationProgressBar; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000064")]
	public MMProgressBar ContinuousProgressBar; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000065")]
	public HapticCurve TargetCurve; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000066")]
	public Slider DurationSlider; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000067")]
	protected float _timeLeft; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x4000068")]
	protected Color _continuousButtonOnColor; //Field offset: 0xA4
	[FieldOffset(Offset = "0xB4")]
	[Token(Token = "0x4000069")]
	protected Color _continuousButtonOffColor; //Field offset: 0xB4
	[FieldOffset(Offset = "0xC4")]
	[Token(Token = "0x400006A")]
	protected bool _continuousActive; //Field offset: 0xC4
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x400006B")]
	protected float _intensityLastFrame; //Field offset: 0xC8
	[FieldOffset(Offset = "0xCC")]
	[Token(Token = "0x400006C")]
	protected float _sharpnessLastFrame; //Field offset: 0xCC

	[Address(RVA = "0x1119CB0", Offset = "0x1119CB0", Length = "0x38")]
	[Token(Token = "0x6000052")]
	public ContinuousHapticsDemoManager() { }

	[Address(RVA = "0x1119338", Offset = "0x1119338", Length = "0x10C")]
	[Token(Token = "0x6000044")]
	protected override void Awake() { }

	[Address(RVA = "0x11198E8", Offset = "0x11198E8", Length = "0x140")]
	[Token(Token = "0x600004B")]
	public override void ContinuousHapticsButton() { }

	[Address(RVA = "0x1119BBC", Offset = "0x1119BBC", Length = "0xF4")]
	[Token(Token = "0x6000051")]
	protected override void OnDisable() { }

	[Address(RVA = "0x1119AC8", Offset = "0x1119AC8", Length = "0xF4")]
	[Token(Token = "0x6000050")]
	protected override void OnEnable() { }

	[Address(RVA = "0x1119A38", Offset = "0x1119A38", Length = "0x4")]
	[Token(Token = "0x600004D")]
	protected override void OnHapticsError() { }

	[Address(RVA = "0x1119A3C", Offset = "0x1119A3C", Length = "0x4")]
	[Token(Token = "0x600004E")]
	protected override void OnHapticsReset() { }

	[Address(RVA = "0x1119A28", Offset = "0x1119A28", Length = "0x10")]
	[Token(Token = "0x600004C")]
	protected override void OnHapticsStopped() { }

	[Address(RVA = "0x1119A40", Offset = "0x1119A40", Length = "0x88")]
	[Token(Token = "0x600004F")]
	protected override void ResetPlayState() { }

	[Address(RVA = "0x1119444", Offset = "0x1119444", Length = "0xC")]
	[Token(Token = "0x6000045")]
	protected override void Update() { }

	[Address(RVA = "0x1119824", Offset = "0x1119824", Length = "0xC4")]
	[Token(Token = "0x600004A")]
	protected override void UpdateContinuous() { }

	[Address(RVA = "0x1119450", Offset = "0x1119450", Length = "0x170")]
	[Token(Token = "0x6000046")]
	protected override void UpdateContinuousDemo() { }

	[Address(RVA = "0x11197A4", Offset = "0x11197A4", Length = "0x80")]
	[Token(Token = "0x6000049")]
	public override void UpdateContinuousDuration(float newDuration) { }

	[Address(RVA = "0x11195C0", Offset = "0x11195C0", Length = "0xA0")]
	[Token(Token = "0x6000047")]
	public override void UpdateContinuousIntensity(float newIntensity) { }

	[Address(RVA = "0x1119704", Offset = "0x1119704", Length = "0xA0")]
	[Token(Token = "0x6000048")]
	public override void UpdateContinuousSharpness(float newSharpness) { }

}

