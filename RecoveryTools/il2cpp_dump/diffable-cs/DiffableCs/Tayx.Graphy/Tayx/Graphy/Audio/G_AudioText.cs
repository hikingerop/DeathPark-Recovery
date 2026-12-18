namespace Tayx.Graphy.Audio;

[Token(Token = "0x2000029")]
public class G_AudioText : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x400011A")]
	private Text m_DBText; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400011B")]
	private GraphyManager m_graphyManager; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400011C")]
	private G_AudioMonitor m_audioMonitor; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400011D")]
	private int m_updateRate; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400011E")]
	private float m_deltaTimeOffset; //Field offset: 0x3C

	[Address(RVA = "0x179E454", Offset = "0x179E454", Length = "0x10")]
	[Token(Token = "0x60000FD")]
	public G_AudioText() { }

	[Address(RVA = "0x179E208", Offset = "0x179E208", Length = "0x4")]
	[Token(Token = "0x60000F9")]
	private void Awake() { }

	[Address(RVA = "0x179E20C", Offset = "0x179E20C", Length = "0x154")]
	[Token(Token = "0x60000FC")]
	private void Init() { }

	[Address(RVA = "0x179E360", Offset = "0x179E360", Length = "0xF4")]
	[Token(Token = "0x60000FA")]
	private void Update() { }

	[Address(RVA = "0x179DCA8", Offset = "0x179DCA8", Length = "0x1C")]
	[Token(Token = "0x60000FB")]
	public void UpdateParameters() { }

}

