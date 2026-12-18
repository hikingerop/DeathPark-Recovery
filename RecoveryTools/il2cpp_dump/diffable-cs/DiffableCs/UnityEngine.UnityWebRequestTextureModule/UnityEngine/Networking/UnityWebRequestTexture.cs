namespace UnityEngine.Networking;

[Token(Token = "0x2000006")]
public static class UnityWebRequestTexture
{

	[Address(RVA = "0x1D17528", Offset = "0x1D17528", Length = "0x8")]
	[Token(Token = "0x600000F")]
	public static UnityWebRequest GetTexture(string uri) { }

	[Address(RVA = "0x1D17530", Offset = "0x1D17530", Length = "0xBC")]
	[Token(Token = "0x6000010")]
	public static UnityWebRequest GetTexture(string uri, bool nonReadable) { }

}

