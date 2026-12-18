namespace UnityEngine.Purchasing.Utilities;

[Token(Token = "0x20000FF")]
internal static class UnityUtilDependencyInjector
{

	[Address(RVA = "0x189B070", Offset = "0x189B070", Length = "0xD4")]
	[Token(Token = "0x6000319")]
	private static MonoBehaviourUtil CreateMonoBehaviourUtil() { }

	[Address(RVA = "0x189ADCC", Offset = "0x189ADCC", Length = "0x25C")]
	[Token(Token = "0x6000318")]
	internal static UnityUtil CreateUnityUtils() { }

}

