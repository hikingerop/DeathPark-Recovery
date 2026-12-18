namespace UnityEngine.Purchasing;

[Token(Token = "0x2000092")]
internal class GooglePlayStoreConnectionUseCase : IGooglePlayStoreConnectionUseCase
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000F1")]
	private readonly IBillingClient m_BillingClient; //Field offset: 0x10

	[Address(RVA = "0x188F7F0", Offset = "0x188F7F0", Length = "0x28")]
	[Preserve]
	[Token(Token = "0x60001C4")]
	public GooglePlayStoreConnectionUseCase(IBillingClient billingClient) { }

}

