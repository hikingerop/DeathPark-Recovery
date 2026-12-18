namespace Menu;

[Token(Token = "0x20002C8")]
public class BannerMenu : MonoBehaviour
{

	[Token(Token = "0x170002D6")]
	private AdsManager AdsManager
	{
		[Address(RVA = "0xEA3C4C", Offset = "0xEA3C4C", Length = "0x50")]
		[Token(Token = "0x6000F56")]
		private get { } //Length: 80
	}

	[Address(RVA = "0xEA3F58", Offset = "0xEA3F58", Length = "0x8")]
	[Token(Token = "0x6000F5A")]
	public BannerMenu() { }

	[Address(RVA = "0xEA3C4C", Offset = "0xEA3C4C", Length = "0x50")]
	[Token(Token = "0x6000F56")]
	private AdsManager get_AdsManager() { }

	[Address(RVA = "0xEA3D9C", Offset = "0xEA3D9C", Length = "0x100")]
	[Token(Token = "0x6000F58")]
	private void OnDisable() { }

	[Address(RVA = "0xEA3C9C", Offset = "0xEA3C9C", Length = "0x100")]
	[Token(Token = "0x6000F57")]
	private void OnEnable() { }

	[Address(RVA = "0xEA3E9C", Offset = "0xEA3E9C", Length = "0xBC")]
	[Token(Token = "0x6000F59")]
	private void OnPaidSettingChanged(Product obj) { }

}

