//Type is in global namespace

[Token(Token = "0x200009F")]
public class HiddenObject
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002C6")]
	public string name; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002C7")]
	public Sprite image; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002C8")]
	public string messageOnPickup; //Field offset: 0x20

	[Address(RVA = "0xE2A004", Offset = "0xE2A004", Length = "0x3C")]
	[Token(Token = "0x60002EE")]
	public HiddenObject(ItemData item) { }

}

