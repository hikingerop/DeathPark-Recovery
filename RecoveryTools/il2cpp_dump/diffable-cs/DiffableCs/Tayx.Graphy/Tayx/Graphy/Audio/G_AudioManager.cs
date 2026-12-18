namespace Tayx.Graphy.Audio;

[Token(Token = "0x2000027")]
public class G_AudioManager : MonoBehaviour, IMovable, IModifiableState
{
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000106")]
	private GameObject m_audioGraphGameObject; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000107")]
	private Text m_audioDbText; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x4000108")]
	private List<Image> m_backgroundImages; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000109")]
	private GraphyManager m_graphyManager; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400010A")]
	private G_AudioGraph m_audioGraph; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400010B")]
	private G_AudioMonitor m_audioMonitor; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400010C")]
	private G_AudioText m_audioText; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400010D")]
	private RectTransform m_rectTransform; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400010E")]
	private List<GameObject> m_childrenGameObjects; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400010F")]
	private ModuleState m_previousModuleState; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x4000110")]
	private ModuleState m_currentModuleState; //Field offset: 0x6C

	[Address(RVA = "0x179DCC4", Offset = "0x179DCC4", Length = "0xC4")]
	[Token(Token = "0x60000EA")]
	public G_AudioManager() { }

	[Address(RVA = "0x179D738", Offset = "0x179D738", Length = "0x4")]
	[Token(Token = "0x60000E1")]
	private void Awake() { }

	[Address(RVA = "0x179D73C", Offset = "0x179D73C", Length = "0x450")]
	[Token(Token = "0x60000E8")]
	private void Init() { }

	[Address(RVA = "0x1798E94", Offset = "0x1798E94", Length = "0x218")]
	[Token(Token = "0x60000E7")]
	public void RefreshParameters() { }

	[Address(RVA = "0x179871C", Offset = "0x179871C", Length = "0xC")]
	[Token(Token = "0x60000E5")]
	public void RestorePreviousState() { }

	[Address(RVA = "0x179DB90", Offset = "0x179DB90", Length = "0x44")]
	[Token(Token = "0x60000E9")]
	private void SetGraphActive(bool active) { }

	[Address(RVA = "0x1795FCC", Offset = "0x1795FCC", Length = "0x2FC")]
	[Token(Token = "0x60000E3")]
	public override void SetPosition(ModulePosition newModulePosition) { }

	[Address(RVA = "0x1796D2C", Offset = "0x1796D2C", Length = "0x154")]
	[Token(Token = "0x60000E4")]
	public override void SetState(ModuleState state, bool silentUpdate = false) { }

	[Address(RVA = "0x179DB8C", Offset = "0x179DB8C", Length = "0x4")]
	[Token(Token = "0x60000E2")]
	private void Start() { }

	[Address(RVA = "0x1796EA4", Offset = "0x1796EA4", Length = "0x220")]
	[Token(Token = "0x60000E6")]
	public void UpdateParameters() { }

}

