namespace UnityEngine.Purchasing;

[Token(Token = "0x200000E")]
internal class GooglePlayCheckEntitlementUseCase : IGooglePlayCheckEntitlementUseCase
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000015")]
	private readonly IGoogleQueryPurchasesUseCase m_GoogleQueryPurchasesUseCase; //Field offset: 0x10

	[Address(RVA = "0x18A61A4", Offset = "0x18A61A4", Length = "0x28")]
	[Preserve]
	[Token(Token = "0x6000027")]
	internal GooglePlayCheckEntitlementUseCase(IGoogleQueryPurchasesUseCase googleQueryPurchasesUseCase) { }

}

