namespace UnityEngine.Purchasing;

[Token(Token = "0x2000093")]
internal class GooglePlayStoreSetObfuscatedIdUseCase : IGooglePlayStoreSetObfuscatedIdUseCase
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000F2")]
	private readonly IBillingClient m_BillingClient; //Field offset: 0x10

	[Address(RVA = "0x188F818", Offset = "0x188F818", Length = "0x28")]
	[Preserve]
	[Token(Token = "0x60001C5")]
	internal GooglePlayStoreSetObfuscatedIdUseCase(IBillingClient billingClient) { }

}

