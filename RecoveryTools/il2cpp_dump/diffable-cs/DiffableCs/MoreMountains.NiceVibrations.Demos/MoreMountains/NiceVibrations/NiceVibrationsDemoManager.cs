namespace MoreMountains.NiceVibrations;

[Token(Token = "0x2000030")]
public class NiceVibrationsDemoManager : MonoBehaviour
{
	[Token(Token = "0x400017C")]
	protected const string _CURRENTVERSION = "1.7"; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000179")]
	public Text DebugTextBox; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400017A")]
	protected string _debugString; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400017B")]
	protected string _platformString; //Field offset: 0x30

	[Address(RVA = "0x1123BAC", Offset = "0x1123BAC", Length = "0x8")]
	[Token(Token = "0x6000109")]
	public NiceVibrationsDemoManager() { }

	[Address(RVA = "0x112368C", Offset = "0x112368C", Length = "0x8")]
	[Token(Token = "0x60000FC")]
	protected override void Awake() { }

	[Address(RVA = "0x11236A0", Offset = "0x11236A0", Length = "0x1F0")]
	[Token(Token = "0x60000FE")]
	protected override void DisplayInformation() { }

	[Address(RVA = "0x1123890", Offset = "0x1123890", Length = "0x8")]
	[Token(Token = "0x60000FF")]
	protected override void OnDisable() { }

	[Address(RVA = "0x1123694", Offset = "0x1123694", Length = "0xC")]
	[Token(Token = "0x60000FD")]
	protected override void Start() { }

	[Address(RVA = "0x1123898", Offset = "0x1123898", Length = "0x8")]
	[Token(Token = "0x6000100")]
	public override void TriggerDefault() { }

	[Address(RVA = "0x1123A1C", Offset = "0x1123A1C", Length = "0x64")]
	[Token(Token = "0x6000105")]
	public override void TriggerFailure() { }

	[Address(RVA = "0x1123B48", Offset = "0x1123B48", Length = "0x64")]
	[Token(Token = "0x6000108")]
	public override void TriggerHeavyImpact() { }

	[Address(RVA = "0x1123A80", Offset = "0x1123A80", Length = "0x64")]
	[Token(Token = "0x6000106")]
	public override void TriggerLightImpact() { }

	[Address(RVA = "0x1123AE4", Offset = "0x1123AE4", Length = "0x64")]
	[Token(Token = "0x6000107")]
	public override void TriggerMediumImpact() { }

	[Address(RVA = "0x11238F0", Offset = "0x11238F0", Length = "0x64")]
	[Token(Token = "0x6000102")]
	public override void TriggerSelection() { }

	[Address(RVA = "0x1123954", Offset = "0x1123954", Length = "0x64")]
	[Token(Token = "0x6000103")]
	public override void TriggerSuccess() { }

	[Address(RVA = "0x11238A0", Offset = "0x11238A0", Length = "0x50")]
	[Token(Token = "0x6000101")]
	public override void TriggerVibrate() { }

	[Address(RVA = "0x11239B8", Offset = "0x11239B8", Length = "0x64")]
	[Token(Token = "0x6000104")]
	public override void TriggerWarning() { }

}

