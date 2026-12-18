namespace UnityEngine.Purchasing.MiniJSON;

[Extension]
[Token(Token = "0x2000019")]
public static class MiniJsonExtensions
{

	[Address(RVA = "0x18D4F38", Offset = "0x18D4F38", Length = "0x98")]
	[Extension]
	[Token(Token = "0x6000053")]
	public static List<Object> ArrayListFromJson(string json) { }

	[Address(RVA = "0x18D4F34", Offset = "0x18D4F34", Length = "0x4")]
	[Extension]
	[Token(Token = "0x6000052")]
	public static string toJson(Dictionary<String, Object> obj) { }

}

