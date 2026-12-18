//Type is in global namespace

[Token(Token = "0x200022D")]
public class PlayerResponseModel
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000910")]
	public int Code; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000911")]
	public string Message; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000912")]
	public PlayerInfoModel PlayerInfo; //Field offset: 0x20

	[Address(RVA = "0xE83A28", Offset = "0xE83A28", Length = "0x8")]
	[Token(Token = "0x6000BA4")]
	public PlayerResponseModel() { }

}

