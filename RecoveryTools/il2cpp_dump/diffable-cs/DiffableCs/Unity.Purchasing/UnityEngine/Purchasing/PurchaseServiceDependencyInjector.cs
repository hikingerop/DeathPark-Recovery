namespace UnityEngine.Purchasing;

[Token(Token = "0x2000073")]
internal class PurchaseServiceDependencyInjector
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000B8")]
	private IStoreWrapper m_storeWrapper; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000B9")]
	private IPurchaseServiceFactoryManager m_ServiceFactoryManager; //Field offset: 0x18

	[Address(RVA = "0x188BCFC", Offset = "0x188BCFC", Length = "0x2C")]
	[Token(Token = "0x6000169")]
	internal PurchaseServiceDependencyInjector(IStoreWrapper storeWrapper) { }

	[Address(RVA = "0x188BDA0", Offset = "0x188BDA0", Length = "0x11C")]
	[Token(Token = "0x600016A")]
	internal IPurchaseService CreatePurchaseService() { }

}

