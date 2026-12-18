namespace CAS.AdObject;

[AddComponentMenu("CleverAdsSolutions/Initialize Manager Ad Object")]
[DisallowMultipleComponent]
[HelpURL("https://docs.page/cleveradssolutions/docs/Unity/Manager-Ad-object")]
[Token(Token = "0x2000023")]
public class ManagerAdObject : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000C4")]
	public ManagerIndex managerId; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x40000C5")]
	private bool initializeOnAwake; //Field offset: 0x28
	[FieldOffset(Offset = "0x29")]
	[Token(Token = "0x40000C6")]
	public bool consentFlowEnabled; //Field offset: 0x29
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000C7")]
	public ConsentFlowAdObject consentFlow; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000C8")]
	public CCPAStatus metaDataProcessing; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40000C9")]
	public ConsentStatus metaAdvertiserTracking; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000CA")]
	public UnityEvent OnInitialized; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000CB")]
	public CASUEventWithError OnInitializationFailed; //Field offset: 0x48

	[Address(RVA = "0xED0EEC", Offset = "0xED0EEC", Length = "0x10")]
	[Token(Token = "0x60001A5")]
	public ManagerAdObject() { }

	[Address(RVA = "0xED0C40", Offset = "0xED0C40", Length = "0x74")]
	[Token(Token = "0x60001A1")]
	private void Awake() { }

	[Address(RVA = "0xED08C0", Offset = "0xED08C0", Length = "0x380")]
	[Token(Token = "0x60001A0")]
	public IManagerBuilder CreateBuilder() { }

	[Address(RVA = "0xED0818", Offset = "0xED0818", Length = "0xA8")]
	[Token(Token = "0x600019F")]
	public void Initialize() { }

	[Address(RVA = "0xED0D70", Offset = "0xED0D70", Length = "0x9C")]
	[Token(Token = "0x60001A3")]
	private void OnDestroy() { }

	[Address(RVA = "0xED0E0C", Offset = "0xED0E0C", Length = "0xE0")]
	[Token(Token = "0x60001A4")]
	private void OnManagerReady(int index, CASManagerBase manager) { }

	[Address(RVA = "0xED0CB4", Offset = "0xED0CB4", Length = "0xBC")]
	[Token(Token = "0x60001A2")]
	private void Start() { }

}

