//Type is in global namespace

[Token(Token = "0x20001ED")]
public class DropdownLocalized : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40007CE")]
	private int currentOption; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40007CF")]
	public Dropdown dropdown; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40007D0")]
	public List<String> optionPhraseNames; //Field offset: 0x30

	[Address(RVA = "0xE73CC0", Offset = "0xE73CC0", Length = "0x8")]
	[Token(Token = "0x6000A23")]
	public DropdownLocalized() { }

	[Address(RVA = "0xE73CB8", Offset = "0xE73CB8", Length = "0x8")]
	[Token(Token = "0x6000A22")]
	private void OnValueChanged(int index) { }

	[Address(RVA = "0xE738B4", Offset = "0xE738B4", Length = "0x174")]
	[Token(Token = "0x6000A20")]
	private void Start() { }

	[Address(RVA = "0xE73A28", Offset = "0xE73A28", Length = "0x290")]
	[Token(Token = "0x6000A21")]
	private void UpdateOptions() { }

}

