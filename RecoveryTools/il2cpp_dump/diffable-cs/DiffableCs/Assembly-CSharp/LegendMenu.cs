//Type is in global namespace

[Token(Token = "0x20001FE")]
public class LegendMenu : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400081D")]
	private bool _isInit; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400081E")]
	public Button StartGame; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400081F")]
	public LoadingMenu Loading; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000820")]
	public MenuAudio MenuAudio; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000821")]
	public PerkInfo[] perkList; //Field offset: 0x40

	[Address(RVA = "0xE79F70", Offset = "0xE79F70", Length = "0x8")]
	[Token(Token = "0x6000A9D")]
	public LegendMenu() { }

	[Address(RVA = "0xE797C4", Offset = "0xE797C4", Length = "0x4")]
	[Token(Token = "0x6000A99")]
	private void OnEnable() { }

	[Address(RVA = "0xE79F50", Offset = "0xE79F50", Length = "0x20")]
	[Token(Token = "0x6000A9B")]
	private void OnPerkToggleChanged(bool value) { }

	[Address(RVA = "0xE79AA4", Offset = "0xE79AA4", Length = "0x4AC")]
	[Token(Token = "0x6000A9A")]
	private void OnStartGameClick() { }

	[Address(RVA = "0xE797C8", Offset = "0xE797C8", Length = "0x2DC")]
	[Token(Token = "0x6000A9C")]
	private void SetPerkList() { }

	[Address(RVA = "0xE7954C", Offset = "0xE7954C", Length = "0x278")]
	[Token(Token = "0x6000A98")]
	private void Start() { }

}

