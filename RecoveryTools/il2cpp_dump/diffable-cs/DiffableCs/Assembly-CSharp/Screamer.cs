//Type is in global namespace

[Token(Token = "0x2000225")]
public abstract class Screamer : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40008F4")]
	public Boolean[] usedList; //Field offset: 0x20

	[Address(RVA = "0xE81CD0", Offset = "0xE81CD0", Length = "0x8")]
	[Token(Token = "0x6000B92")]
	protected Screamer() { }

	[Address(RVA = "0xE81B7C", Offset = "0xE81B7C", Length = "0xFC")]
	[Token(Token = "0x6000B91")]
	protected void SaveChanges() { }

	[Address(RVA = "0xE8177C", Offset = "0xE8177C", Length = "0x104")]
	[Token(Token = "0x6000B90")]
	public override void Start() { }

}

