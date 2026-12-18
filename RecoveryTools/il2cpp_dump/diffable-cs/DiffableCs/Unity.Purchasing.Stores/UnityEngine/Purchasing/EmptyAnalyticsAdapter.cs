namespace UnityEngine.Purchasing;

[Preserve]
[Token(Token = "0x2000007")]
internal class EmptyAnalyticsAdapter : IAnalyticsAdapter
{

	[Address(RVA = "0x18A4DAC", Offset = "0x18A4DAC", Length = "0x8")]
	[Token(Token = "0x600000B")]
	public EmptyAnalyticsAdapter() { }

	[Address(RVA = "0x18A4DA4", Offset = "0x18A4DA4", Length = "0x4")]
	[Token(Token = "0x6000009")]
	public override void SendTransactionEvent(CartItem item, string receipt) { }

	[Address(RVA = "0x18A4DA8", Offset = "0x18A4DA8", Length = "0x4")]
	[Token(Token = "0x600000A")]
	public override void SendTransactionFailedEvent(PurchaseFailureDescription failureDescription) { }

}

