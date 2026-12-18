//Type is in global namespace

[Token(Token = "0x20001E4")]
public class ShopManager
{
	[CompilerGenerated]
	[Token(Token = "0x40007A6")]
	private static readonly ShopManager <Instance>k__BackingField; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40007A7")]
	private ShopInfoModel _defaultShopInfo; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40007A8")]
	private ShopInfoModel _cacheFromServer; //Field offset: 0x18

	[Token(Token = "0x1700019A")]
	public static ShopManager Instance
	{
		[Address(RVA = "0xE7068C", Offset = "0xE7068C", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x60009E4")]
		 get { } //Length: 88
	}

	[Address(RVA = "0xE70D58", Offset = "0xE70D58", Length = "0x64")]
	[Token(Token = "0x60009EA")]
	private static ShopManager() { }

	[Address(RVA = "0xE706E4", Offset = "0xE706E4", Length = "0x20")]
	[Token(Token = "0x60009E5")]
	private ShopManager() { }

	[Address(RVA = "0xE7068C", Offset = "0xE7068C", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x60009E4")]
	public static ShopManager get_Instance() { }

	[Address(RVA = "0xE70704", Offset = "0xE70704", Length = "0x5B4")]
	[Token(Token = "0x60009E9")]
	private ShopInfoModel GetDefaultShopInfo() { }

	[Address(RVA = "0xE70CBC", Offset = "0xE70CBC", Length = "0x8")]
	[Token(Token = "0x60009E7")]
	public ShopInfoModel GetShopInfo() { }

	[Address(RVA = "0xE70CC4", Offset = "0xE70CC4", Length = "0x84")]
	[Token(Token = "0x60009E8")]
	private void SetShopInfoFromServer(bool result, string message) { }

	[Address(RVA = "0xE70CB8", Offset = "0xE70CB8", Length = "0x4")]
	[Token(Token = "0x60009E6")]
	public void TryGetShopInfoFromServer() { }

}

