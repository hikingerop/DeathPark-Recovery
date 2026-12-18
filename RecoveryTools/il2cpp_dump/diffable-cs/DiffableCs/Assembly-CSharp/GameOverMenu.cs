//Type is in global namespace

[Token(Token = "0x20001F8")]
public class GameOverMenu : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000802")]
	public Text gameOver; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000803")]
	public Image line; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000804")]
	public Image mainButton; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000805")]
	public Text mainText; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000806")]
	public Button loadGame; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000807")]
	public Text loadText; //Field offset: 0x48

	[Address(RVA = "0xE78228", Offset = "0xE78228", Length = "0x8")]
	[Token(Token = "0x6000A76")]
	public GameOverMenu() { }

	[Address(RVA = "0xE77EE4", Offset = "0xE77EE4", Length = "0x98")]
	[Token(Token = "0x6000A71")]
	private void Awake() { }

	[Address(RVA = "0xE780A8", Offset = "0xE780A8", Length = "0x4")]
	[Token(Token = "0x6000A73")]
	private void OnDisable() { }

	[Address(RVA = "0xE77FF8", Offset = "0xE77FF8", Length = "0xB0")]
	[Token(Token = "0x6000A72")]
	private void OnLoadClick() { }

	[Address(RVA = "0xE77F7C", Offset = "0xE77F7C", Length = "0x7C")]
	[Token(Token = "0x6000A74")]
	private void ResetMenu() { }

	[Address(RVA = "0xE780AC", Offset = "0xE780AC", Length = "0x17C")]
	[Token(Token = "0x6000A75")]
	private void UpdateContinueButton() { }

}

