namespace Tayx.Graphy.Ram;

[Token(Token = "0x200001E")]
public class G_RamManager : MonoBehaviour, IMovable, IModifiableState
{
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x40000BA")]
	private GameObject m_ramGraphGameObject; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x40000BB")]
	private List<Image> m_backgroundImages; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000BC")]
	private GraphyManager m_graphyManager; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000BD")]
	private G_RamGraph m_ramGraph; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000BE")]
	private G_RamText m_ramText; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000BF")]
	private RectTransform m_rectTransform; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40000C0")]
	private List<GameObject> m_childrenGameObjects; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40000C1")]
	private ModuleState m_previousModuleState; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x40000C2")]
	private ModuleState m_currentModuleState; //Field offset: 0x5C

	[Address(RVA = "0x179B644", Offset = "0x179B644", Length = "0xC4")]
	[Token(Token = "0x60000AC")]
	public G_RamManager() { }

	[Address(RVA = "0x179B134", Offset = "0x179B134", Length = "0x4")]
	[Token(Token = "0x60000A3")]
	private void Awake() { }

	[Address(RVA = "0x179B138", Offset = "0x179B138", Length = "0x424")]
	[Token(Token = "0x60000AA")]
	private void Init() { }

	[Address(RVA = "0x1798C94", Offset = "0x1798C94", Length = "0x200")]
	[Token(Token = "0x60000A9")]
	public void RefreshParameters() { }

	[Address(RVA = "0x1798710", Offset = "0x1798710", Length = "0xC")]
	[Token(Token = "0x60000A7")]
	public void RestorePreviousState() { }

	[Address(RVA = "0x179B560", Offset = "0x179B560", Length = "0x44")]
	[Token(Token = "0x60000AB")]
	private void SetGraphActive(bool active) { }

	[Address(RVA = "0x1795CE8", Offset = "0x1795CE8", Length = "0x2E4")]
	[Token(Token = "0x60000A5")]
	public override void SetPosition(ModulePosition newModulePosition) { }

	[Address(RVA = "0x1796894", Offset = "0x1796894", Length = "0x154")]
	[Token(Token = "0x60000A6")]
	public override void SetState(ModuleState state, bool silentUpdate = false) { }

	[Address(RVA = "0x179B55C", Offset = "0x179B55C", Length = "0x4")]
	[Token(Token = "0x60000A4")]
	private void Start() { }

	[Address(RVA = "0x1796A14", Offset = "0x1796A14", Length = "0x208")]
	[Token(Token = "0x60000A8")]
	public void UpdateParameters() { }

}

