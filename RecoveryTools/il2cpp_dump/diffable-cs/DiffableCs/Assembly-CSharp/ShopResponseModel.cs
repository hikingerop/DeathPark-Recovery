//Type is in global namespace

[Token(Token = "0x2000234")]
public class ShopResponseModel
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000922")]
	public int Code; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000923")]
	public string Message; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000924")]
	public ShopInfoModel ShopInfo; //Field offset: 0x20

	[Address(RVA = "0xE83A50", Offset = "0xE83A50", Length = "0x8")]
	[Token(Token = "0x6000BAB")]
	public ShopResponseModel() { }

}

