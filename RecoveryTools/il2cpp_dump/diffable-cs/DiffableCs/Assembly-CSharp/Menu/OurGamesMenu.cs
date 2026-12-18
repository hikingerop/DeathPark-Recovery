namespace Menu;

[Token(Token = "0x20002CB")]
public class OurGamesMenu : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000B9E")]
	public Button closeButton; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000B9F")]
	public Button closeButtonOverlay; //Field offset: 0x28

	[Address(RVA = "0xEA4AA8", Offset = "0xEA4AA8", Length = "0x8")]
	[Token(Token = "0x6000F71")]
	public OurGamesMenu() { }

	[Address(RVA = "0xEA4A84", Offset = "0xEA4A84", Length = "0x24")]
	[Token(Token = "0x6000F70")]
	private void Close() { }

	[Address(RVA = "0xEA49B0", Offset = "0xEA49B0", Length = "0xD4")]
	[Token(Token = "0x6000F6F")]
	private void Start() { }

}

