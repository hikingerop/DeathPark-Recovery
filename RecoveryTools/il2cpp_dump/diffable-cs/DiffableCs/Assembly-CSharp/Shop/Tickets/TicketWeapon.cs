namespace Shop.Tickets;

[Token(Token = "0x20002B2")]
public class TicketWeapon : TicketBase
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000B24")]
	public WeaponType type; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000B25")]
	public int shellsCount; //Field offset: 0x34

	[Address(RVA = "0xE9E0D8", Offset = "0xE9E0D8", Length = "0x8")]
	[Token(Token = "0x6000ED1")]
	public TicketWeapon() { }

	[Address(RVA = "0xE9E0E0", Offset = "0xE9E0E0", Length = "0x38")]
	[CompilerGenerated]
	[Token(Token = "0x6000ED2")]
	private bool <SetTicketInfo>b__2_0(WeaponPriceModel x) { }

	[Address(RVA = "0xE9DF08", Offset = "0xE9DF08", Length = "0xC4")]
	[Token(Token = "0x6000ECF")]
	public virtual void SetTicketInfo(ShopInfoModel shopInfo) { }

	[Address(RVA = "0xE9DFCC", Offset = "0xE9DFCC", Length = "0x10C")]
	[Token(Token = "0x6000ED0")]
	protected virtual void SuccessPurchase() { }

}

