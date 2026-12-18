namespace UnityEngine.Purchasing;

[Token(Token = "0x20000D5")]
internal class UnityActivity
{
	[Token(Token = "0x40001D0")]
	private static AndroidJavaClass s_UnityPlayerClass; //Field offset: 0x0

	[Address(RVA = "0x1896708", Offset = "0x1896708", Length = "0x70")]
	[Token(Token = "0x60002C5")]
	internal static AndroidJavaObject GetCurrentActivity() { }

	[Address(RVA = "0x1896604", Offset = "0x1896604", Length = "0xA4")]
	[Token(Token = "0x60002C3")]
	private static AndroidJavaClass GetUnityPlayerClass() { }

	[Address(RVA = "0x18966A8", Offset = "0x18966A8", Length = "0x60")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	[Token(Token = "0x60002C4")]
	private static void ResetStaticsOnLoad() { }

}

