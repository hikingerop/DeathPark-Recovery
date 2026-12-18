namespace Tayx.Graphy.Fps;

[Token(Token = "0x2000023")]
public class G_FpsManager : MonoBehaviour, IMovable, IModifiableState
{
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x40000D7")]
	private GameObject m_fpsGraphGameObject; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x40000D8")]
	private List<GameObject> m_nonBasicTextGameObjects; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x40000D9")]
	private List<Image> m_backgroundImages; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000DA")]
	private GraphyManager m_graphyManager; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000DB")]
	private G_FpsGraph m_fpsGraph; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000DC")]
	private G_FpsMonitor m_fpsMonitor; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40000DD")]
	private G_FpsText m_fpsText; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40000DE")]
	private RectTransform m_rectTransform; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40000DF")]
	private List<GameObject> m_childrenGameObjects; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40000E0")]
	private ModuleState m_previousModuleState; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x40000E1")]
	private ModuleState m_currentModuleState; //Field offset: 0x6C

	[Address(RVA = "0x179C3E0", Offset = "0x179C3E0", Length = "0xDC")]
	[Token(Token = "0x60000CA")]
	public G_FpsManager() { }

	[Address(RVA = "0x179BF0C", Offset = "0x179BF0C", Length = "0x4")]
	[Token(Token = "0x60000C1")]
	private void Awake() { }

	[Address(RVA = "0x179BF10", Offset = "0x179BF10", Length = "0x450")]
	[Token(Token = "0x60000C8")]
	private void Init() { }

	[Address(RVA = "0x1798A70", Offset = "0x1798A70", Length = "0x224")]
	[Token(Token = "0x60000C7")]
	public void RefreshParameters() { }

	[Address(RVA = "0x1798704", Offset = "0x1798704", Length = "0xC")]
	[Token(Token = "0x60000C5")]
	public void RestorePreviousState() { }

	[Address(RVA = "0x179C364", Offset = "0x179C364", Length = "0x44")]
	[Token(Token = "0x60000C9")]
	private void SetGraphActive(bool active) { }

	[Address(RVA = "0x1795A04", Offset = "0x1795A04", Length = "0x2E4")]
	[Token(Token = "0x60000C3")]
	public override void SetPosition(ModulePosition newModulePosition) { }

	[Address(RVA = "0x17962F0", Offset = "0x17962F0", Length = "0x1B8")]
	[Token(Token = "0x60000C4")]
	public override void SetState(ModuleState state, bool silentUpdate = false) { }

	[Address(RVA = "0x179C360", Offset = "0x179C360", Length = "0x4")]
	[Token(Token = "0x60000C2")]
	private void Start() { }

	[Address(RVA = "0x17964CC", Offset = "0x17964CC", Length = "0x22C")]
	[Token(Token = "0x60000C6")]
	public void UpdateParameters() { }

}

