namespace Shop.Tickets;

[Token(Token = "0x20002B1")]
public class TicketSkin : TicketBase
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000B21")]
	public SkinType type; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000B22")]
	public MultiImageButton selectButton; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000B23")]
	public GameObject selectedButton; //Field offset: 0x40

	[Address(RVA = "0xE9DEE0", Offset = "0xE9DEE0", Length = "0x8")]
	[Token(Token = "0x6000ECD")]
	public TicketSkin() { }

	[Address(RVA = "0xE9DEE8", Offset = "0xE9DEE8", Length = "0x20")]
	[CompilerGenerated]
	[Token(Token = "0x6000ECE")]
	private bool <SetTicketInfo>b__5_0(SkinPriceModel x) { }

	[Address(RVA = "0xE9DE3C", Offset = "0xE9DE3C", Length = "0xA4")]
	[Token(Token = "0x6000ECB")]
	private void OnSelectClick() { }

	[Address(RVA = "0xE9D96C", Offset = "0xE9D96C", Length = "0x158")]
	[Token(Token = "0x6000ECC")]
	private void SetSelectedSkin() { }

	[Address(RVA = "0xE9DAC4", Offset = "0xE9DAC4", Length = "0x170")]
	[Token(Token = "0x6000EC9")]
	public virtual void SetTicketInfo(ShopInfoModel shopInfo) { }

	[Address(RVA = "0xE9D7FC", Offset = "0xE9D7FC", Length = "0x98")]
	[Token(Token = "0x6000EC7")]
	public virtual void Start() { }

	[Address(RVA = "0xE9DC34", Offset = "0xE9DC34", Length = "0x208")]
	[Token(Token = "0x6000ECA")]
	protected virtual void SuccessPurchase() { }

	[Address(RVA = "0xE9D894", Offset = "0xE9D894", Length = "0xD8")]
	[Token(Token = "0x6000EC8")]
	private void Update() { }

}

