namespace Shop;

[Token(Token = "0x20002AA")]
public class TabController : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000AFB")]
	private bool _isQuitting; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000AFC")]
	public GameObject tabplayer; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000AFD")]
	public GameObject tabskins; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000AFE")]
	public GameObject tabclown; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000AFF")]
	public GameObject tabweapon; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000B00")]
	public GameObject tabgame; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000B01")]
	public GameObject tabcoin; //Field offset: 0x50

	[Address(RVA = "0xE9B9C4", Offset = "0xE9B9C4", Length = "0x8")]
	[Token(Token = "0x6000E9E")]
	public TabController() { }

	[Address(RVA = "0xE9B50C", Offset = "0xE9B50C", Length = "0xC")]
	[Token(Token = "0x6000E99")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE9B658", Offset = "0xE9B658", Length = "0x158")]
	[Token(Token = "0x6000E9B")]
	private void OnDisable() { }

	[Address(RVA = "0xE9B518", Offset = "0xE9B518", Length = "0x140")]
	[Token(Token = "0x6000E9A")]
	private void OnEnable() { }

	[Address(RVA = "0xE9B7B0", Offset = "0xE9B7B0", Length = "0x16C")]
	[Token(Token = "0x6000E9C")]
	private void OnShowTabPanel(string name) { }

	[Address(RVA = "0xE9B91C", Offset = "0xE9B91C", Length = "0xA8")]
	[Token(Token = "0x6000E9D")]
	private void SetVisiblePanels(GameObject curPanel) { }

}

