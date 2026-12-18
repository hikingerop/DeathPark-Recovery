namespace UnityEngine.Purchasing;

[Token(Token = "0x2000048")]
internal class GooglePlayStoreConnectionService : IGooglePlayStoreConnectionService
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000ED")]
	private readonly IBillingClient m_BillingClient; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000EE")]
	private readonly IBillingClientStateListener m_BillingClientStateListener; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000EF")]
	private IStoreConnectCallback m_ConnectCallback; //Field offset: 0x20

	[Address(RVA = "0x18B573C", Offset = "0x18B573C", Length = "0x2C")]
	[Preserve]
	[Token(Token = "0x6000103")]
	public GooglePlayStoreConnectionService(IBillingClient billingClient, IBillingClientStateListener billingClientStateListener) { }

	[Address(RVA = "0x18B5768", Offset = "0x18B5768", Length = "0x220")]
	[Token(Token = "0x6000104")]
	public override void Connect() { }

	[Address(RVA = "0x18B5990", Offset = "0x18B5990", Length = "0xA0")]
	[Token(Token = "0x6000106")]
	private void OnConnected() { }

	[Address(RVA = "0x18B5A30", Offset = "0x18B5A30", Length = "0xF4")]
	[Token(Token = "0x6000107")]
	private void OnDisconnected(GoogleBillingResponseCode responseCode) { }

	[Address(RVA = "0x18B5988", Offset = "0x18B5988", Length = "0x8")]
	[Token(Token = "0x6000105")]
	public override void SetConnectionCallback(IStoreConnectCallback storeConnectCallback) { }

}

