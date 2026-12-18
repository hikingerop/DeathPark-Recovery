//Type is in global namespace

[Token(Token = "0x200015C")]
public class ChangeLevelButton : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005CA")]
	private Button _button; //Field offset: 0x20

	[Address(RVA = "0xE48B50", Offset = "0xE48B50", Length = "0x8")]
	[Token(Token = "0x600069B")]
	public ChangeLevelButton() { }

	[Address(RVA = "0xE489AC", Offset = "0xE489AC", Length = "0x1A4")]
	[Token(Token = "0x600069A")]
	private void OnClick() { }

	[Address(RVA = "0xE488E8", Offset = "0xE488E8", Length = "0xC4")]
	[Token(Token = "0x6000699")]
	private void Start() { }

}

