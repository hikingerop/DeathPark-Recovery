namespace UnityEngine.Purchasing.UseCases;

[Token(Token = "0x2000137")]
internal class SetPromotionalPurchaseInterceptorCallbackUseCase : ISetPromotionalPurchaseInterceptorCallbackUseCase
{
	[FieldOffset(Offset = "0x10")]
	[Nullable(1)]
	[Token(Token = "0x40002AF")]
	private readonly IAppleStoreCallbacks m_AppleStoreCallbacks; //Field offset: 0x10

	[Address(RVA = "0x18D5B24", Offset = "0x18D5B24", Length = "0x28")]
	[NullableContext(1)]
	[Preserve]
	[Token(Token = "0x60003B4")]
	internal SetPromotionalPurchaseInterceptorCallbackUseCase(IAppleStoreCallbacks appleStoreCallbacks) { }

}

