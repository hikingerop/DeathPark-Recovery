namespace _2_Scripts.Helpers.UI;

[Token(Token = "0x20002DB")]
public class NewGamePanel : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000BED")]
	public IconButton button; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000BEE")]
	public IconInfo info; //Field offset: 0x28

	[Address(RVA = "0xEA8420", Offset = "0xEA8420", Length = "0x8")]
	[Token(Token = "0x6000FD5")]
	public NewGamePanel() { }

	[Address(RVA = "0xEA8404", Offset = "0xEA8404", Length = "0x1C")]
	[Token(Token = "0x6000FD4")]
	private void Start() { }

}

