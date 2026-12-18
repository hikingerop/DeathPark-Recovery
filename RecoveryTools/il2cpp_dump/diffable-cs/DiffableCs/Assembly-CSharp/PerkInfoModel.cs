//Type is in global namespace

[Token(Token = "0x200022A")]
public class PerkInfoModel
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000902")]
	public int PerkTypeId; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000903")]
	public int Level; //Field offset: 0x14

	[Address(RVA = "0xE83A10", Offset = "0xE83A10", Length = "0x8")]
	[Token(Token = "0x6000BA1")]
	public PerkInfoModel() { }

}

