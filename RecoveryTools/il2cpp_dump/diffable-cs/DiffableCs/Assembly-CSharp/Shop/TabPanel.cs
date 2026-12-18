namespace Shop;

[Token(Token = "0x20002AB")]
public class TabPanel : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000B02")]
	public Button player; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000B03")]
	public Button skins; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000B04")]
	public Button clown; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000B05")]
	public Button weapon; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000B06")]
	public Button game; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000B07")]
	public Button coin; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000B08")]
	public bool hideSkins; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000B09")]
	public TicketBase[] tickets; //Field offset: 0x58

	[Address(RVA = "0xE9C350", Offset = "0xE9C350", Length = "0x8")]
	[Token(Token = "0x6000EA7")]
	public TabPanel() { }

	[Address(RVA = "0xE9BF50", Offset = "0xE9BF50", Length = "0x100")]
	[Token(Token = "0x6000EA2")]
	private void OnClownClick() { }

	[Address(RVA = "0xE9C250", Offset = "0xE9C250", Length = "0x100")]
	[Token(Token = "0x6000EA5")]
	private void OnCoinClick() { }

	[Address(RVA = "0xE9C150", Offset = "0xE9C150", Length = "0x100")]
	[Token(Token = "0x6000EA4")]
	private void OnGameClick() { }

	[Address(RVA = "0xE9BD50", Offset = "0xE9BD50", Length = "0x100")]
	[Token(Token = "0x6000EA0")]
	private void OnPlayerClick() { }

	[Address(RVA = "0xE9BE50", Offset = "0xE9BE50", Length = "0x100")]
	[Token(Token = "0x6000EA1")]
	private void OnSkinsClick() { }

	[Address(RVA = "0xE9C050", Offset = "0xE9C050", Length = "0x100")]
	[Token(Token = "0x6000EA3")]
	private void OnWeaponClick() { }

	[Address(RVA = "0xE9B9CC", Offset = "0xE9B9CC", Length = "0x28C")]
	[Token(Token = "0x6000E9F")]
	private void Start() { }

	[Address(RVA = "0xE9BC58", Offset = "0xE9BC58", Length = "0xF0")]
	[Token(Token = "0x6000EA6")]
	private void UpdateTickets() { }

}

