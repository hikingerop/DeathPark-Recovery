//Type is in global namespace

[Token(Token = "0x200015B")]
public class CancelAttackButton : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005C9")]
	private Button _button; //Field offset: 0x20

	[Address(RVA = "0xE488E0", Offset = "0xE488E0", Length = "0x8")]
	[Token(Token = "0x6000698")]
	public CancelAttackButton() { }

	[Address(RVA = "0xE4873C", Offset = "0xE4873C", Length = "0x1A4")]
	[Token(Token = "0x6000697")]
	private void OnClick() { }

	[Address(RVA = "0xE48678", Offset = "0xE48678", Length = "0xC4")]
	[Token(Token = "0x6000696")]
	private void Start() { }

}

