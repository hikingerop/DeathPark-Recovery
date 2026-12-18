namespace MoreMountains.NiceVibrations;

[Token(Token = "0x2000014")]
public class TransientHapticsDemoManager : DemoManager
{
	[FieldOffset(Offset = "0x38")]
	[Header("Transient Haptics")]
	[Token(Token = "0x4000080")]
	public MMProgressBar IntensityProgressBar; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000081")]
	public MMProgressBar SharpnessProgressBar; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000082")]
	public HapticCurve TargetCurve; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000083")]
	public float TransientIntensity; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000084")]
	public float TransientSharpness; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000085")]
	public Text TransientIntensityText; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000086")]
	public Text TransientSharpnessText; //Field offset: 0x60

	[Address(RVA = "0x111A804", Offset = "0x111A804", Length = "0x10")]
	[Token(Token = "0x600006E")]
	public TransientHapticsDemoManager() { }

	[Address(RVA = "0x111A770", Offset = "0x111A770", Length = "0x94")]
	[Token(Token = "0x600006D")]
	protected override void OnDisable() { }

	[Address(RVA = "0x111A6DC", Offset = "0x111A6DC", Length = "0x94")]
	[Token(Token = "0x600006C")]
	protected override void OnEnable() { }

	[Address(RVA = "0x111A6CC", Offset = "0x111A6CC", Length = "0xC")]
	[Token(Token = "0x600006A")]
	protected override void OnHapticsStopped() { }

	[Address(RVA = "0x111A6D8", Offset = "0x111A6D8", Length = "0x4")]
	[Token(Token = "0x600006B")]
	protected override void ResetPlayState() { }

	[Address(RVA = "0x111A454", Offset = "0x111A454", Length = "0x68")]
	[Token(Token = "0x6000066")]
	protected override void Start() { }

	[Address(RVA = "0x111A5E4", Offset = "0x111A5E4", Length = "0xE8")]
	[Token(Token = "0x6000069")]
	public override void TransientHapticsButton() { }

	[Address(RVA = "0x111A4BC", Offset = "0x111A4BC", Length = "0x94")]
	[Token(Token = "0x6000067")]
	public override void UpdateTransientIntensity(float newIntensity) { }

	[Address(RVA = "0x111A550", Offset = "0x111A550", Length = "0x94")]
	[Token(Token = "0x6000068")]
	public override void UpdateTransientSharpness(float newSharpness) { }

}

