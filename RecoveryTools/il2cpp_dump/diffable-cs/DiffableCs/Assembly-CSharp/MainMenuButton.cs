//Type is in global namespace

[Token(Token = "0x2000163")]
public class MainMenuButton : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005D8")]
	private Button _button; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40005D9")]
	public GameObject currentMenu; //Field offset: 0x28

	[Address(RVA = "0xE49A54", Offset = "0xE49A54", Length = "0x8")]
	[Token(Token = "0x60006B6")]
	public MainMenuButton() { }

	[Address(RVA = "0xE499EC", Offset = "0xE499EC", Length = "0x68")]
	[Token(Token = "0x60006B5")]
	private void OnClick() { }

	[Address(RVA = "0xE49928", Offset = "0xE49928", Length = "0xC4")]
	[Token(Token = "0x60006B4")]
	private void Start() { }

}

