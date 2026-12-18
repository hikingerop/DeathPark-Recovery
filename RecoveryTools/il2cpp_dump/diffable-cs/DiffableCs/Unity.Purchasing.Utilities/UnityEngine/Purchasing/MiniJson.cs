namespace UnityEngine.Purchasing;

[Token(Token = "0x2000010")]
public class MiniJson
{

	[Address(RVA = "0x18D2E88", Offset = "0x18D2E88", Length = "0x2C")]
	[Token(Token = "0x600002E")]
	public static object JsonDecode(string json) { }

	[Address(RVA = "0x18D2E80", Offset = "0x18D2E80", Length = "0x4")]
	[Token(Token = "0x600002D")]
	public static string JsonEncode(object json) { }

}

