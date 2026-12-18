namespace Buttons;

[RequireComponent(typeof(Button))]
[RequireComponent(typeof(Image))]
[Token(Token = "0x20002DA")]
public class IconButton : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000BE8")]
	private Button button; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000BE9")]
	private GameLink game; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000BEA")]
	private string location; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000BEB")]
	private string link; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000BEC")]
	private Image image; //Field offset: 0x40

	[Address(RVA = "0xEA83FC", Offset = "0xEA83FC", Length = "0x8")]
	[Token(Token = "0x6000FD3")]
	public IconButton() { }

	[Address(RVA = "0xEA819C", Offset = "0xEA819C", Length = "0x110")]
	[Token(Token = "0x6000FD2")]
	private void OnButtonClick() { }

	[Address(RVA = "0xEA810C", Offset = "0xEA810C", Length = "0x90")]
	[Token(Token = "0x6000FD1")]
	private void OnDisable() { }

	[Address(RVA = "0xEA8004", Offset = "0xEA8004", Length = "0x108")]
	[Token(Token = "0x6000FD0")]
	private void OnEnable() { }

	[Address(RVA = "0xEA7D9C", Offset = "0xEA7D9C", Length = "0xDC")]
	[Token(Token = "0x6000FCF")]
	public void SetIconInfo(IconInfo info) { }

}

