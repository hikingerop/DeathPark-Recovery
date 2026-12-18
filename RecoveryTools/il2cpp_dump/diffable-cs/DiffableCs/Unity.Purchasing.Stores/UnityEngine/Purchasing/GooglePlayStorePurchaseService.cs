namespace UnityEngine.Purchasing;

[Token(Token = "0x2000050")]
internal class GooglePlayStorePurchaseService : IGooglePlayStorePurchaseService
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000109")]
	private readonly IGooglePlayStoreService m_GooglePlayStoreService; //Field offset: 0x10

	[Address(RVA = "0x18B7A14", Offset = "0x18B7A14", Length = "0x28")]
	[Preserve]
	[Token(Token = "0x6000129")]
	internal GooglePlayStorePurchaseService(IGooglePlayStoreService googlePlayStoreService) { }

	[Address(RVA = "0x18B7A3C", Offset = "0x18B7A3C", Length = "0xAC")]
	[Token(Token = "0x600012A")]
	public override void Purchase(ProductDefinition product) { }

}

