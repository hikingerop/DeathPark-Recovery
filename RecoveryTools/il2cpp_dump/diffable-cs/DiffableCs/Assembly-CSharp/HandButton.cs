//Type is in global namespace

[Token(Token = "0x200015E")]
public class HandButton : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005CC")]
	private Button _button; //Field offset: 0x20

	[Address(RVA = "0xE4900C", Offset = "0xE4900C", Length = "0x8")]
	[Token(Token = "0x60006A1")]
	public HandButton() { }

	[Address(RVA = "0xE48E68", Offset = "0xE48E68", Length = "0x1A4")]
	[Token(Token = "0x60006A0")]
	private void OnClick() { }

	[Address(RVA = "0xE48DA4", Offset = "0xE48DA4", Length = "0xC4")]
	[Token(Token = "0x600069F")]
	private void Start() { }

}

