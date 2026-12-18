//Type is in global namespace

[Token(Token = "0x2000157")]
public class BloodScreen : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005B8")]
	public Sprite blood1; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40005B9")]
	public Sprite blood2; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40005BA")]
	public Sprite blood3; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40005BB")]
	public Sprite blood4; //Field offset: 0x38

	[Address(RVA = "0xE468F4", Offset = "0xE468F4", Length = "0x8")]
	[Token(Token = "0x600067E")]
	public BloodScreen() { }

}

