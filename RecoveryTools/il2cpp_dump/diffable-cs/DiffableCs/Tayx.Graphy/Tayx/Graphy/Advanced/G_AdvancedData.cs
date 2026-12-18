namespace Tayx.Graphy.Advanced;

[Token(Token = "0x200002A")]
public class G_AdvancedData : MonoBehaviour, IMovable, IModifiableState
{
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x400011F")]
	private List<Image> m_backgroundImages; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000120")]
	private Text m_graphicsDeviceVersionText; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x4000121")]
	private Text m_processorTypeText; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x4000122")]
	private Text m_operatingSystemText; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[Token(Token = "0x4000123")]
	private Text m_systemMemoryText; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	[Token(Token = "0x4000124")]
	private Text m_graphicsDeviceNameText; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	[Token(Token = "0x4000125")]
	private Text m_graphicsMemorySizeText; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	[Token(Token = "0x4000126")]
	private Text m_screenResolutionText; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	[Token(Token = "0x4000127")]
	private Text m_gameWindowResolutionText; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Range(1, 60)]
	[SerializeField]
	[Token(Token = "0x4000128")]
	private float m_updateRate; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000129")]
	private GraphyManager m_graphyManager; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400012A")]
	private RectTransform m_rectTransform; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400012B")]
	private float m_deltaTime; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x400012C")]
	private StringBuilder m_sb; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400012D")]
	private ModuleState m_previousModuleState; //Field offset: 0x90
	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x400012E")]
	private ModuleState m_currentModuleState; //Field offset: 0x94
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400012F")]
	private readonly String[] m_windowStrings; //Field offset: 0x98

	[Address(RVA = "0x179F1D4", Offset = "0x179F1D4", Length = "0x190")]
	[Token(Token = "0x6000106")]
	public G_AdvancedData() { }

	[Address(RVA = "0x179E468", Offset = "0x179E468", Length = "0xADC")]
	[Token(Token = "0x6000105")]
	private void Init() { }

	[Address(RVA = "0x179E464", Offset = "0x179E464", Length = "0x4")]
	[Token(Token = "0x60000FE")]
	private void OnEnable() { }

	[Address(RVA = "0x17990AC", Offset = "0x17990AC", Length = "0x1FC")]
	[Token(Token = "0x6000104")]
	public void RefreshParameters() { }

	[Address(RVA = "0x1798728", Offset = "0x1798728", Length = "0xC")]
	[Token(Token = "0x6000102")]
	public void RestorePreviousState() { }

	[Address(RVA = "0x1797298", Offset = "0x1797298", Length = "0x7EC")]
	[Token(Token = "0x6000100")]
	public override void SetPosition(ModulePosition newModulePosition) { }

	[Address(RVA = "0x17971FC", Offset = "0x17971FC", Length = "0x78")]
	[Token(Token = "0x6000101")]
	public override void SetState(ModuleState state, bool silentUpdate = false) { }

	[Address(RVA = "0x179EF44", Offset = "0x179EF44", Length = "0x290")]
	[Token(Token = "0x60000FF")]
	private void Update() { }

	[Address(RVA = "0x179886C", Offset = "0x179886C", Length = "0x204")]
	[Token(Token = "0x6000103")]
	public void UpdateParameters() { }

}

