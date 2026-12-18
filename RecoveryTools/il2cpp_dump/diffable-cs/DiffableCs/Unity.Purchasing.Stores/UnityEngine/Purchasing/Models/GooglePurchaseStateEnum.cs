namespace UnityEngine.Purchasing.Models;

[Token(Token = "0x2000086")]
internal static class GooglePurchaseStateEnum
{
	[Token(Token = "0x4000190")]
	private static Nullable<Int32> s_Purchased; //Field offset: 0x0
	[Token(Token = "0x4000191")]
	private static Nullable<Int32> s_Pending; //Field offset: 0x8

	[Address(RVA = "0x18CE2A8", Offset = "0x18CE2A8", Length = "0x6C")]
	[Token(Token = "0x600024B")]
	private static AndroidJavaObject GetPurchaseStateJavaObject() { }

	[Address(RVA = "0x18CDFE8", Offset = "0x18CDFE8", Length = "0x228")]
	[Token(Token = "0x600024D")]
	internal static int Pending() { }

	[Address(RVA = "0x18CDDA8", Offset = "0x18CDDA8", Length = "0x224")]
	[Token(Token = "0x600024C")]
	internal static int Purchased() { }

	[Address(RVA = "0x18CE314", Offset = "0x18CE314", Length = "0x54")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	[Token(Token = "0x600024E")]
	private static void ResetStaticsOnLoad() { }

}

