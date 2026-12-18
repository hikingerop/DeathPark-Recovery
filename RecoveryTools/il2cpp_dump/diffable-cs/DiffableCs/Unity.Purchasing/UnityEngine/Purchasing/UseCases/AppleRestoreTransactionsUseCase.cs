namespace UnityEngine.Purchasing.UseCases;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000133")]
internal class AppleRestoreTransactionsUseCase : IRestoreTransactionsUseCase
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002AA")]
	private readonly IAppleStoreCallbacks m_AppleStoreCallbacks; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002AB")]
	private readonly INativeAppleStore m_NativeAppleStore; //Field offset: 0x18

	[Address(RVA = "0x18D58C0", Offset = "0x18D58C0", Length = "0x2C")]
	[Preserve]
	[Token(Token = "0x60003AE")]
	internal AppleRestoreTransactionsUseCase(IAppleStoreCallbacks appleStoreCallbacks, INativeAppleStore nativeStore) { }

	[Address(RVA = "0x18D58EC", Offset = "0x18D58EC", Length = "0x120")]
	[NullableContext(2)]
	[Token(Token = "0x60003AF")]
	public override void RestoreTransactions(Action<Boolean, String> callback) { }

}

