namespace Shop.Tickets;

[Token(Token = "0x20002AF")]
public class TicketPerk : TicketBase
{
	[CompilerGenerated]
	[Token(Token = "0x20002B0")]
	private sealed class <>c__DisplayClass7_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B1F")]
		public TicketPerk <>4__this; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000B20")]
		public int lvl; //Field offset: 0x18

		[Address(RVA = "0xE9D3B8", Offset = "0xE9D3B8", Length = "0x8")]
		[Token(Token = "0x6000EC3")]
		public <>c__DisplayClass7_0() { }

		[Address(RVA = "0xE9D608", Offset = "0xE9D608", Length = "0xD8")]
		[Token(Token = "0x6000EC4")]
		internal bool <SetTicketInfo>b__0(KeyValuePair<PerkType, Int32> x) { }

		[Address(RVA = "0xE9D7B8", Offset = "0xE9D7B8", Length = "0x44")]
		[Token(Token = "0x6000EC6")]
		internal bool <SetTicketInfo>b__1(PerkPriceModel x) { }

		[Address(RVA = "0xE9D6E0", Offset = "0xE9D6E0", Length = "0xD8")]
		[Token(Token = "0x6000EC5")]
		internal bool <SetTicketInfo>b__2(KeyValuePair<PerkType, Int32> x) { }

	}

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000B18")]
	private int _level; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000B19")]
	public PerkType type; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000B1A")]
	public int maxLevel; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000B1B")]
	public Text lvlText; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000B1C")]
	public Text bonus; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000B1D")]
	public string translationNameBonus; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000B1E")]
	public Sprite halfTicket; //Field offset: 0x58

	[Address(RVA = "0xE9D5F8", Offset = "0xE9D5F8", Length = "0x10")]
	[Token(Token = "0x6000EC2")]
	public TicketPerk() { }

	[Address(RVA = "0xE9D3C0", Offset = "0xE9D3C0", Length = "0x19C")]
	[Token(Token = "0x6000EC1")]
	private void SetLevel(int lvl) { }

	[Address(RVA = "0xE9CFF8", Offset = "0xE9CFF8", Length = "0x3C0")]
	[Token(Token = "0x6000EBF")]
	public virtual void SetTicketInfo(ShopInfoModel shopInfo) { }

	[Address(RVA = "0xE9D55C", Offset = "0xE9D55C", Length = "0x9C")]
	[Token(Token = "0x6000EC0")]
	protected virtual void SuccessPurchase() { }

}

