//Type is in global namespace

[Token(Token = "0x2000159")]
public class AttackButton : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005BE")]
	private Button _button; //Field offset: 0x20

	[Address(RVA = "0xE46C34", Offset = "0xE46C34", Length = "0x8")]
	[Token(Token = "0x6000683")]
	public AttackButton() { }

	[Address(RVA = "0xE46AB0", Offset = "0xE46AB0", Length = "0x184")]
	[Token(Token = "0x6000682")]
	private void OnClick() { }

	[Address(RVA = "0xE469EC", Offset = "0xE469EC", Length = "0xC4")]
	[Token(Token = "0x6000681")]
	private void Start() { }

}

