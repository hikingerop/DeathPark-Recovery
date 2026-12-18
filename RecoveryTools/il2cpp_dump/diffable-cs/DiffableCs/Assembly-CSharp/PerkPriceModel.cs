//Type is in global namespace

[Token(Token = "0x2000232")]
public class PerkPriceModel
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400091C")]
	public int PerkTypeId; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400091D")]
	public int Level; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400091E")]
	public int Price; //Field offset: 0x18

	[Address(RVA = "0xE70D48", Offset = "0xE70D48", Length = "0x8")]
	[Token(Token = "0x6000BA9")]
	public PerkPriceModel() { }

}

