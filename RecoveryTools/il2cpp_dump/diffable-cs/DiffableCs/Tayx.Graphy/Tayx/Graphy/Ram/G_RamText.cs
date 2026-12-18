namespace Tayx.Graphy.Ram;

[Token(Token = "0x2000020")]
public class G_RamText : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x40000C6")]
	private Text m_allocatedSystemMemorySizeText; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x40000C7")]
	private Text m_reservedSystemMemorySizeText; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x40000C8")]
	private Text m_monoSystemMemorySizeText; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000C9")]
	private GraphyManager m_graphyManager; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000CA")]
	private G_RamMonitor m_ramMonitor; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000CB")]
	private float m_updateRate; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x40000CC")]
	private float m_deltaTime; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40000CD")]
	private readonly string m_memoryStringFormat; //Field offset: 0x50

	[Address(RVA = "0x179B9E4", Offset = "0x179B9E4", Length = "0x58")]
	[Token(Token = "0x60000B6")]
	public G_RamText() { }

	[Address(RVA = "0x179B768", Offset = "0x179B768", Length = "0x4")]
	[Token(Token = "0x60000B2")]
	private void Awake() { }

	[Address(RVA = "0x179B76C", Offset = "0x179B76C", Length = "0x14C")]
	[Token(Token = "0x60000B5")]
	private void Init() { }

	[Address(RVA = "0x179B8B8", Offset = "0x179B8B8", Length = "0x12C")]
	[Token(Token = "0x60000B3")]
	private void Update() { }

	[Address(RVA = "0x179B5A4", Offset = "0x179B5A4", Length = "0xA0")]
	[Token(Token = "0x60000B4")]
	public void UpdateParameters() { }

}

