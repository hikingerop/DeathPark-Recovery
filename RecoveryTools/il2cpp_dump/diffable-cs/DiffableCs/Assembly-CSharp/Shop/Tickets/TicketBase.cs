namespace Shop.Tickets;

[Token(Token = "0x20002AE")]
public abstract class TicketBase : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000B16")]
	private int _price; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000B17")]
	public MultiImageButton buyButton; //Field offset: 0x28

	[Address(RVA = "0xE9CFF0", Offset = "0xE9CFF0", Length = "0x8")]
	[Token(Token = "0x6000EBE")]
	protected TicketBase() { }

	[Address(RVA = "0xE9CCC8", Offset = "0xE9CCC8", Length = "0x328")]
	[Token(Token = "0x6000EBB")]
	private void OnBuyClick() { }

	[Address(RVA = "0xE9CC30", Offset = "0xE9CC30", Length = "0x98")]
	[Token(Token = "0x6000EBA")]
	protected void SetPrice(int price) { }

	[Token(Token = "0x6000EBC")]
	public abstract void SetTicketInfo(ShopInfoModel shopInfo) { }

	[Address(RVA = "0xE9CBA0", Offset = "0xE9CBA0", Length = "0x90")]
	[Token(Token = "0x6000EB9")]
	public override void Start() { }

	[Token(Token = "0x6000EBD")]
	protected abstract void SuccessPurchase() { }

}

