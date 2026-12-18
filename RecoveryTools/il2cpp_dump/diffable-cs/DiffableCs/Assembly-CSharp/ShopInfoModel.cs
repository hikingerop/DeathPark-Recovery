//Type is in global namespace

[Token(Token = "0x2000233")]
public class ShopInfoModel
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400091F")]
	public PerkPriceModel[] Perks; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000920")]
	public WeaponPriceModel[] Weapons; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000921")]
	public SkinPriceModel[] Skins; //Field offset: 0x20

	[Address(RVA = "0xE70D50", Offset = "0xE70D50", Length = "0x8")]
	[Token(Token = "0x6000BAA")]
	public ShopInfoModel() { }

}

