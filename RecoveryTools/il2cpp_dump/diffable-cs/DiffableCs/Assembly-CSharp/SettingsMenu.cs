//Type is in global namespace

[Token(Token = "0x200020C")]
public class SettingsMenu : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000885")]
	private bool _isInit; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000886")]
	private readonly List<String> _difficulties; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000887")]
	private readonly List<String> _languages; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000888")]
	public Button Back; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000889")]
	public Button Continue; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400088A")]
	public Dropdown Quality; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400088B")]
	public Dropdown Difficulty; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400088C")]
	public Dropdown Language; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400088D")]
	public LeanLocalizedText Description; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400088E")]
	public GameObject PrevMenu; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400088F")]
	public GameObject NextMenu; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000890")]
	public MenuAudio MenuAudio; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000891")]
	public Toggle ImageEffects; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000892")]
	public Text Coins; //Field offset: 0x88

	[Address(RVA = "0xE7FD78", Offset = "0xE7FD78", Length = "0x3C0")]
	[Token(Token = "0x6000B1C")]
	public SettingsMenu() { }

	[Address(RVA = "0xE7F7CC", Offset = "0xE7F7CC", Length = "0x114")]
	[Token(Token = "0x6000B15")]
	private int GetLanguageValue() { }

	[Address(RVA = "0xE7F5B0", Offset = "0xE7F5B0", Length = "0x21C")]
	[Token(Token = "0x6000B14")]
	private void Init() { }

	[Address(RVA = "0xE7F8E0", Offset = "0xE7F8E0", Length = "0x3C")]
	[Token(Token = "0x6000B16")]
	private void OnBackClick() { }

	[Address(RVA = "0xE7F91C", Offset = "0xE7F91C", Length = "0x3C")]
	[Token(Token = "0x6000B17")]
	private void OnContinueClick() { }

	[Address(RVA = "0xE7FB24", Offset = "0xE7FB24", Length = "0x18C")]
	[Token(Token = "0x6000B1A")]
	private void OnDifficultyChanged(int index) { }

	[Address(RVA = "0xE7FCB0", Offset = "0xE7FCB0", Length = "0xC8")]
	[Token(Token = "0x6000B1B")]
	private void OnImageEffectsChanged(bool value) { }

	[Address(RVA = "0xE7FA74", Offset = "0xE7FA74", Length = "0xB0")]
	[Token(Token = "0x6000B19")]
	private void OnLanguageChanged(int index) { }

	[Address(RVA = "0xE7F958", Offset = "0xE7F958", Length = "0x11C")]
	[Token(Token = "0x6000B18")]
	private void OnQualityChanged(int index) { }

	[Address(RVA = "0xE7F2C8", Offset = "0xE7F2C8", Length = "0x2E8")]
	[Token(Token = "0x6000B13")]
	private void Start() { }

}

