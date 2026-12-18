//Type is in global namespace

[Token(Token = "0x2000147")]
public class PerkInfo : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000588")]
	public PerkType perkType; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000589")]
	public Text level; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400058A")]
	public Toggle toogle; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400058B")]
	public Image toggleBack; //Field offset: 0x38

	[Address(RVA = "0xE44318", Offset = "0xE44318", Length = "0x8")]
	[Token(Token = "0x6000621")]
	public PerkInfo() { }

}

