//Type is in global namespace

[Token(Token = "0x2000236")]
public class WeaponPriceModel
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000927")]
	public int WeaponTypeId; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000928")]
	public int ShellsCount; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000929")]
	public int Price; //Field offset: 0x18

	[Address(RVA = "0xE83A60", Offset = "0xE83A60", Length = "0x8")]
	[Token(Token = "0x6000BAD")]
	public WeaponPriceModel() { }

}

