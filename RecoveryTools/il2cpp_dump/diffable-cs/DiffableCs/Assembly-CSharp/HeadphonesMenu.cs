//Type is in global namespace

[Token(Token = "0x20001FB")]
public class HeadphonesMenu : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400080D")]
	public GameObject MainMenu; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400080E")]
	public GameObject AppodealMenu; //Field offset: 0x28

	[Address(RVA = "0xE78854", Offset = "0xE78854", Length = "0x8")]
	[Token(Token = "0x6000A86")]
	public HeadphonesMenu() { }

	[Address(RVA = "0xE78814", Offset = "0xE78814", Length = "0x3C")]
	[Token(Token = "0x6000A85")]
	private void ShowMainMenu() { }

	[Address(RVA = "0xE78850", Offset = "0xE78850", Length = "0x4")]
	[Token(Token = "0x6000A84")]
	private void ShowNextMenu() { }

	[Address(RVA = "0xE786E0", Offset = "0xE786E0", Length = "0x134")]
	[Token(Token = "0x6000A83")]
	private void Start() { }

}

