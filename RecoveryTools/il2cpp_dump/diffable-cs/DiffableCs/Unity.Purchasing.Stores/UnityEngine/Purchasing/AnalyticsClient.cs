namespace UnityEngine.Purchasing;

[Token(Token = "0x2000006")]
internal class AnalyticsClient : IAnalyticsClient
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000003")]
	private readonly IAnalyticsAdapter m_Analytics; //Field offset: 0x10

	[Address(RVA = "0x18A453C", Offset = "0x18A453C", Length = "0x28")]
	[Preserve]
	[Token(Token = "0x6000006")]
	internal AnalyticsClient(IAnalyticsAdapter analytics) { }

	[Address(RVA = "0x18A4998", Offset = "0x18A4998", Length = "0x40C")]
	[Token(Token = "0x6000008")]
	public override void OnPurchaseFailed(FailedOrder failedOrder) { }

	[Address(RVA = "0x18A4564", Offset = "0x18A4564", Length = "0x434")]
	[Token(Token = "0x6000007")]
	public override void OnPurchaseSucceeded(ConfirmedOrder confirmedOrder) { }

}

