//Type is in global namespace

[Token(Token = "0x2000169")]
public class SoundButton : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005E3")]
	private Button _button; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40005E4")]
	private Image _border; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40005E5")]
	public Image image; //Field offset: 0x30

	[Address(RVA = "0xE4AB44", Offset = "0xE4AB44", Length = "0x8")]
	[Token(Token = "0x60006D0")]
	public SoundButton() { }

	[Address(RVA = "0xE4AA54", Offset = "0xE4AA54", Length = "0xF0")]
	[Token(Token = "0x60006CE")]
	private void OnClick() { }

	[Address(RVA = "0xE4A90C", Offset = "0xE4A90C", Length = "0x148")]
	[Token(Token = "0x60006CF")]
	private void SetButtonColor() { }

	[Address(RVA = "0xE4A810", Offset = "0xE4A810", Length = "0xFC")]
	[Token(Token = "0x60006CD")]
	private void Start() { }

}

