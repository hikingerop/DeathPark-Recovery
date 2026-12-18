//Type is in global namespace

[Token(Token = "0x200018C")]
public class Perk : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000676")]
	private Image _image; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000677")]
	private int _currentLevel; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000678")]
	public PerkType type; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000679")]
	public Image[] level; //Field offset: 0x30

	[Address(RVA = "0xE55338", Offset = "0xE55338", Length = "0x8")]
	[Token(Token = "0x600079C")]
	public Perk() { }

	[Address(RVA = "0xE54F7C", Offset = "0xE54F7C", Length = "0x60")]
	[Token(Token = "0x6000798")]
	public override void Awake() { }

	[Address(RVA = "0xE55340", Offset = "0xE55340", Length = "0x1CC")]
	[Token(Token = "0x6000799")]
	public override void SetActivePerk(float visibleAlpha) { }

	[Address(RVA = "0xE5550C", Offset = "0xE5550C", Length = "0xA8")]
	[Token(Token = "0x600079B")]
	private void SetLevel(int lvl) { }

	[Address(RVA = "0xE55080", Offset = "0xE55080", Length = "0x190")]
	[Token(Token = "0x600079A")]
	public override void SetVisible(float alpha) { }

}

