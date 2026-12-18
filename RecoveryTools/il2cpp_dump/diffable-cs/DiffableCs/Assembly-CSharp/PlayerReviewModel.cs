//Type is in global namespace

[Token(Token = "0x200022E")]
public class PlayerReviewModel
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000913")]
	public string DeviceId; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000914")]
	public int PlatformTypeId; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000915")]
	public int Rating; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000916")]
	public string Review; //Field offset: 0x20

	[Address(RVA = "0xE83A30", Offset = "0xE83A30", Length = "0x8")]
	[Token(Token = "0x6000BA5")]
	public PlayerReviewModel() { }

}

