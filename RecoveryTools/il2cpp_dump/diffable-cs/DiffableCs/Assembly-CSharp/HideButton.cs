//Type is in global namespace

[Token(Token = "0x200015F")]
public class HideButton : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005CD")]
	private Button _button; //Field offset: 0x20

	[Token(Token = "0x17000126")]
	private Player Player
	{
		[Address(RVA = "0xE49014", Offset = "0xE49014", Length = "0x58")]
		[Token(Token = "0x60006A2")]
		private get { } //Length: 88
	}

	[Address(RVA = "0xE49310", Offset = "0xE49310", Length = "0x8")]
	[Token(Token = "0x60006A5")]
	public HideButton() { }

	[Address(RVA = "0xE49014", Offset = "0xE49014", Length = "0x58")]
	[Token(Token = "0x60006A2")]
	private Player get_Player() { }

	[Address(RVA = "0xE49130", Offset = "0xE49130", Length = "0x1E0")]
	[Token(Token = "0x60006A4")]
	private void OnClick() { }

	[Address(RVA = "0xE4906C", Offset = "0xE4906C", Length = "0xC4")]
	[Token(Token = "0x60006A3")]
	private void Start() { }

}

