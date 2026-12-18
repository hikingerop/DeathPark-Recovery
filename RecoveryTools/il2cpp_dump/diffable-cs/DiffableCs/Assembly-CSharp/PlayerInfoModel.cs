//Type is in global namespace

[Token(Token = "0x200022B")]
public class PlayerInfoModel
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000904")]
	public string DeviceId; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000905")]
	public int PlatformTypeId; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000906")]
	public int Coins; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000907")]
	public PerkInfoModel[] Perks; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000908")]
	public WeaponInfoModel[] Weapons; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000909")]
	public SkinInfoModel[] Skins; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400090A")]
	public string GeneralProgress; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400090B")]
	public string Save; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400090C")]
	public string SkinsSave; //Field offset: 0x48

	[Address(RVA = "0xE83A18", Offset = "0xE83A18", Length = "0x8")]
	[Token(Token = "0x6000BA2")]
	public PlayerInfoModel() { }

}

