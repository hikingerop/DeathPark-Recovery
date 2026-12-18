namespace UnityEngine.Purchasing;

[Extension]
[Token(Token = "0x20000D4")]
internal static class ListExtension
{

	[Address(RVA = "0xF3BB58", Offset = "0xF3BB58", Length = "0x38")]
	[Extension]
	[Token(Token = "0x60002C1")]
	internal static AndroidJavaObject ToJava(List<T> values) { }

	[Address(RVA = "0xF3BB90", Offset = "0xF3BB90", Length = "0x480")]
	[Token(Token = "0x60002C2")]
	private static AndroidJavaObject ToJavaArray(List<T> values) { }

}

