//Type is in global namespace

[Token(Token = "0x2000164")]
public class MusicButton : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005DA")]
	private Button _button; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40005DB")]
	private Image _border; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40005DC")]
	public Image image; //Field offset: 0x30

	[Address(RVA = "0xE49D90", Offset = "0xE49D90", Length = "0x8")]
	[Token(Token = "0x60006BA")]
	public MusicButton() { }

	[Address(RVA = "0xE49CA0", Offset = "0xE49CA0", Length = "0xF0")]
	[Token(Token = "0x60006B8")]
	private void OnClick() { }

	[Address(RVA = "0xE49B58", Offset = "0xE49B58", Length = "0x148")]
	[Token(Token = "0x60006B9")]
	private void SetButtonColor() { }

	[Address(RVA = "0xE49A5C", Offset = "0xE49A5C", Length = "0xFC")]
	[Token(Token = "0x60006B7")]
	private void Start() { }

}

