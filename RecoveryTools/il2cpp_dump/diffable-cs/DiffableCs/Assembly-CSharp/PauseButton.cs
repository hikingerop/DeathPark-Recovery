//Type is in global namespace

[Token(Token = "0x2000165")]
public class PauseButton : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005DD")]
	private Button _button; //Field offset: 0x20

	[Address(RVA = "0xE4A008", Offset = "0xE4A008", Length = "0x8")]
	[Token(Token = "0x60006BD")]
	public PauseButton() { }

	[Address(RVA = "0xE49E5C", Offset = "0xE49E5C", Length = "0x1AC")]
	[Token(Token = "0x60006BC")]
	private void OnClick() { }

	[Address(RVA = "0xE49D98", Offset = "0xE49D98", Length = "0xC4")]
	[Token(Token = "0x60006BB")]
	private void Start() { }

}

