namespace CAS.AdObject;

[AddComponentMenu("CleverAdsSolutions/Consent Flow Ad Object")]
[DisallowMultipleComponent]
[HelpURL("https://docs.page/cleveradssolutions/docs/Unity/User-Consent-Flow#inspector-implementation")]
[Token(Token = "0x2000021")]
public class ConsentFlowAdObject : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x40000B3")]
	internal bool showOnAwakeIfRequired; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40000B4")]
	public DebugGeography debugGeography; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000B5")]
	public string privacyPolicyUrl; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000B6")]
	public UnityEvent OnCompleted; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000B7")]
	public CASUEventWithError OnFailed; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000B8")]
	public CASUToggleEvent EnableOptionsButton; //Field offset: 0x40

	[Address(RVA = "0xECFAF0", Offset = "0xECFAF0", Length = "0x58")]
	[Token(Token = "0x6000195")]
	public ConsentFlowAdObject() { }

	[Address(RVA = "0xECF698", Offset = "0xECF698", Length = "0xE4")]
	[Token(Token = "0x6000190")]
	public ConsentFlow CreateFlow() { }

	[Address(RVA = "0xECFA08", Offset = "0xECFA08", Length = "0xE8")]
	[Token(Token = "0x6000194")]
	private void HandleFlowResult(Status status) { }

	[Address(RVA = "0xECF888", Offset = "0xECF888", Length = "0x9C")]
	[Token(Token = "0x6000192")]
	private void OnDestroy() { }

	[Address(RVA = "0xECF924", Offset = "0xECF924", Length = "0xE4")]
	[Token(Token = "0x6000193")]
	private void OnManagerStateChanged(int index, CASManagerBase manager) { }

	[Address(RVA = "0xECF77C", Offset = "0xECF77C", Length = "0x10")]
	[Token(Token = "0x600018F")]
	public void Show() { }

	[Address(RVA = "0xECF688", Offset = "0xECF688", Length = "0x10")]
	[Token(Token = "0x600018E")]
	public void ShowIfRequired() { }

	[Address(RVA = "0xECF78C", Offset = "0xECF78C", Length = "0xFC")]
	[Token(Token = "0x6000191")]
	private void Start() { }

}

