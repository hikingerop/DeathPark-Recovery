namespace UnityEngine.Purchasing;

[Token(Token = "0x2000025")]
internal class GooglePlayRestoreTransactionUseCase : IRestoreTransactionsUseCase
{
	[FieldOffset(Offset = "0x10")]
	[Nullable(1)]
	[Token(Token = "0x400002C")]
	private readonly IFetchPurchasesUseCase m_FetchPurchasesUseCase; //Field offset: 0x10

	[Address(RVA = "0x1882260", Offset = "0x1882260", Length = "0x28")]
	[NullableContext(1)]
	[Preserve]
	[Token(Token = "0x600006E")]
	public GooglePlayRestoreTransactionUseCase(IFetchPurchasesUseCase fetchPurchasesUseCase) { }

	[Address(RVA = "0x1882288", Offset = "0x1882288", Length = "0x30")]
	[NullableContext(2)]
	[Token(Token = "0x600006F")]
	public override void RestoreTransactions(Action<Boolean, String> callback) { }

}

