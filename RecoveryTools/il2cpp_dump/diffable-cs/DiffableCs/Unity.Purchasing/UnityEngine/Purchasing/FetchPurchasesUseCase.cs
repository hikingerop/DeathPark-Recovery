namespace UnityEngine.Purchasing;

[Token(Token = "0x200007C")]
internal class FetchPurchasesUseCase : IFetchPurchasesUseCase, IStorePurchaseFetchCallback
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000C3")]
	private readonly IStore m_Store; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000C4")]
	private Action<Orders> FetchSuccessAction; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000C5")]
	private Action<PurchasesFetchFailureDescription> FetchFailureAction; //Field offset: 0x20

	[Address(RVA = "0x188D1FC", Offset = "0x188D1FC", Length = "0xB8")]
	[Preserve]
	[Token(Token = "0x6000186")]
	internal FetchPurchasesUseCase(IStore storeResponsible) { }

	[Address(RVA = "0x188D2B4", Offset = "0x188D2B4", Length = "0xB8")]
	[Token(Token = "0x6000187")]
	public override void FetchPurchases(Action<Orders> fetchSuccessAction, Action<PurchasesFetchFailureDescription> fetchFailureAction) { }

	[Address(RVA = "0x188D36C", Offset = "0x188D36C", Length = "0x1B8")]
	[Token(Token = "0x6000188")]
	public override void OnAllPurchasesRetrieved(IReadOnlyList<Order> orders) { }

	[Address(RVA = "0x188D524", Offset = "0x188D524", Length = "0x1C")]
	[Token(Token = "0x6000189")]
	public override void OnPurchasesRetrievalFailed(PurchasesFetchFailureDescription failureReason) { }

}

