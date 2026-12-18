//Type is in global namespace

[Token(Token = "0x2000235")]
public class SkinPriceModel
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000925")]
	public int SkinTypeId; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000926")]
	public int Price; //Field offset: 0x14

	[Address(RVA = "0xE83A58", Offset = "0xE83A58", Length = "0x8")]
	[Token(Token = "0x6000BAC")]
	public SkinPriceModel() { }

}

