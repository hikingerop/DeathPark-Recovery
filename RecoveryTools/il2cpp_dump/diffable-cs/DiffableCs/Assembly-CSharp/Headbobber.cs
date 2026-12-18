//Type is in global namespace

[Token(Token = "0x200013B")]
public class Headbobber : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000576")]
	private float timer; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000577")]
	public float bobbingSpeed; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000578")]
	public float bobbingAmount; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000579")]
	public float midpoint; //Field offset: 0x2C

	[Address(RVA = "0xE43574", Offset = "0xE43574", Length = "0x20")]
	[Token(Token = "0x60005FF")]
	public Headbobber() { }

	[Address(RVA = "0xE43418", Offset = "0xE43418", Length = "0x15C")]
	[Token(Token = "0x60005FE")]
	private void Update() { }

}

