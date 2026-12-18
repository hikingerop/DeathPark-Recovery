namespace Tayx.Graphy.Fps;

[Token(Token = "0x2000025")]
public class G_FpsText : MonoBehaviour
{
	[Token(Token = "0x40000F8")]
	private const int m_minFps = 0; //Field offset: 0x0
	[Token(Token = "0x40000F9")]
	private const int m_maxFps = 10000; //Field offset: 0x0
	[Token(Token = "0x40000FA")]
	private const string m_msStringFormat = "0.0"; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x40000ED")]
	private Text m_fpsText; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x40000EE")]
	private Text m_msText; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x40000EF")]
	private Text m_avgFpsText; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x40000F0")]
	private Text m_minFpsText; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[Token(Token = "0x40000F1")]
	private Text m_maxFpsText; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000F2")]
	private GraphyManager m_graphyManager; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40000F3")]
	private G_FpsMonitor m_fpsMonitor; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40000F4")]
	private int m_updateRate; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x40000F5")]
	private int m_frameCount; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40000F6")]
	private float m_deltaTime; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x40000F7")]
	private float m_fps; //Field offset: 0x64

	[Address(RVA = "0x179CC98", Offset = "0x179CC98", Length = "0x10")]
	[Token(Token = "0x60000D9")]
	public G_FpsText() { }

	[Address(RVA = "0x179C78C", Offset = "0x179C78C", Length = "0x4")]
	[Token(Token = "0x60000D4")]
	private void Awake() { }

	[Address(RVA = "0x179C790", Offset = "0x179C790", Length = "0x13C")]
	[Token(Token = "0x60000D8")]
	private void Init() { }

	[Address(RVA = "0x179CBF8", Offset = "0x179CBF8", Length = "0xA0")]
	[Token(Token = "0x60000D7")]
	private void SetFpsRelatedTextColor(Text text, float fps) { }

	[Address(RVA = "0x179C8CC", Offset = "0x179C8CC", Length = "0x32C")]
	[Token(Token = "0x60000D5")]
	private void Update() { }

	[Address(RVA = "0x179C3C4", Offset = "0x179C3C4", Length = "0x1C")]
	[Token(Token = "0x60000D6")]
	public void UpdateParameters() { }

}

