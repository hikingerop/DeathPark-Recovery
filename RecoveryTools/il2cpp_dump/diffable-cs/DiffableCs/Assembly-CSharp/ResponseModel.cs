//Type is in global namespace

[Token(Token = "0x2000231")]
public class ResponseModel
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400091A")]
	public int Code; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400091B")]
	public string Message; //Field offset: 0x18

	[Address(RVA = "0xE83A48", Offset = "0xE83A48", Length = "0x8")]
	[Token(Token = "0x6000BA8")]
	public ResponseModel() { }

}

