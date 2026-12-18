//Type is in global namespace

[Token(Token = "0x20001E2")]
public class ServerManager : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000798")]
	private readonly string _url; //Field offset: 0x20

	[Address(RVA = "0xE6F9E0", Offset = "0xE6F9E0", Length = "0x50")]
	[Token(Token = "0x60009B1")]
	public ServerManager() { }

	[Address(RVA = "0xE6F954", Offset = "0xE6F954", Length = "0x84")]
	[Token(Token = "0x60009AE")]
	public void GetPlayerInfo(Action<Boolean, String> callback = null) { }

	[Address(RVA = "0xE6F8DC", Offset = "0xE6F8DC", Length = "0x74")]
	[Token(Token = "0x60009AC")]
	public void GetShopInfo(Action<Boolean, String> callback = null) { }

	[Address(RVA = "0xE6F950", Offset = "0xE6F950", Length = "0x4")]
	[Token(Token = "0x60009AD")]
	public void SendPlayerInfo(Action<Boolean, String> callback = null) { }

	[Address(RVA = "0xE6F9D8", Offset = "0xE6F9D8", Length = "0x4")]
	[Token(Token = "0x60009AF")]
	public void SendPlayerReview(int rating, string review, Action<Boolean, String> callback = null) { }

	[Address(RVA = "0xE6F9DC", Offset = "0xE6F9DC", Length = "0x4")]
	[Token(Token = "0x60009B0")]
	public void SendPurchasedProduct(int productId, Action<Boolean, String> callback = null) { }

}

