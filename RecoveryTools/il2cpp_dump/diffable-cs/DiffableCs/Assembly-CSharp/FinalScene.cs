//Type is in global namespace

[Token(Token = "0x2000036")]
public class FinalScene : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000140")]
	private bool _isQuitting; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000141")]
	public PlayableDirector director; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000142")]
	public PlayableDirector directorPenny; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000143")]
	public GameObject clown; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000144")]
	public GameObject penny; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000145")]
	public FinalType type; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000146")]
	public Button skip; //Field offset: 0x50

	[Address(RVA = "0xE16B0C", Offset = "0xE16B0C", Length = "0x8")]
	[Token(Token = "0x60000E6")]
	public FinalScene() { }

	[Address(RVA = "0xE1658C", Offset = "0xE1658C", Length = "0x198")]
	[Token(Token = "0x60000E0")]
	private void CutsceneStopped(PlayableDirector obj) { }

	[Address(RVA = "0xE16724", Offset = "0xE16724", Length = "0xC")]
	[Token(Token = "0x60000E1")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE1685C", Offset = "0xE1685C", Length = "0x144")]
	[Token(Token = "0x60000E3")]
	private void OnDisable() { }

	[Address(RVA = "0xE16730", Offset = "0xE16730", Length = "0x12C")]
	[Token(Token = "0x60000E2")]
	private void OnEnable() { }

	[Address(RVA = "0xE169A0", Offset = "0xE169A0", Length = "0x48")]
	[Token(Token = "0x60000E4")]
	private void OnSkipClick() { }

	[Address(RVA = "0xE169E8", Offset = "0xE169E8", Length = "0x124")]
	[Token(Token = "0x60000E5")]
	private void OnStartFinalScene() { }

	[Address(RVA = "0xE16308", Offset = "0xE16308", Length = "0x284")]
	[Token(Token = "0x60000DF")]
	private void Start() { }

}

