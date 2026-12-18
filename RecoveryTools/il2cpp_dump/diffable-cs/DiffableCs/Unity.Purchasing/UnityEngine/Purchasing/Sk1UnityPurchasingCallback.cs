namespace UnityEngine.Purchasing;

[Token(Token = "0x20000F3")]
internal sealed class Sk1UnityPurchasingCallback : MulticastDelegate
{

	[Address(RVA = "0x189787C", Offset = "0x189787C", Length = "0xA0")]
	[Token(Token = "0x60002FB")]
	public Sk1UnityPurchasingCallback(object object, IntPtr method) { }

	[Address(RVA = "0x189791C", Offset = "0x189791C", Length = "0x14")]
	[Token(Token = "0x60002FC")]
	public override void Invoke(string subject, string payload, string receipt, string transactionId, string originalTransactionId, bool isRestored) { }

}

