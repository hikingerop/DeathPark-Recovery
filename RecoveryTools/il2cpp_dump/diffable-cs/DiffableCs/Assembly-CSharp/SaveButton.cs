//Type is in global namespace

[Token(Token = "0x2000166")]
public class SaveButton : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005DE")]
	private Button _button; //Field offset: 0x20

	[Address(RVA = "0xE4A2A4", Offset = "0xE4A2A4", Length = "0x8")]
	[Token(Token = "0x60006C0")]
	public SaveButton() { }

	[Address(RVA = "0xE4A0D4", Offset = "0xE4A0D4", Length = "0x1D0")]
	[Token(Token = "0x60006BF")]
	private void OnClick() { }

	[Address(RVA = "0xE4A010", Offset = "0xE4A010", Length = "0xC4")]
	[Token(Token = "0x60006BE")]
	private void Start() { }

}

