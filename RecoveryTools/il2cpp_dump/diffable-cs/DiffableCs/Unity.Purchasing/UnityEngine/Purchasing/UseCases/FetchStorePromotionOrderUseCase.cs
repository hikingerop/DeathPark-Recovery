namespace UnityEngine.Purchasing.UseCases;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200012C")]
internal class FetchStorePromotionOrderUseCase : IFetchStorePromotionOrderUseCase
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400029F")]
	private readonly IAppleStoreCallbacks m_AppleStoreCallbacks; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002A0")]
	private readonly INativeAppleStore m_NativeAppleStore; //Field offset: 0x18

	[Address(RVA = "0x18D5798", Offset = "0x18D5798", Length = "0x2C")]
	[Preserve]
	[Token(Token = "0x60003A7")]
	internal FetchStorePromotionOrderUseCase(IAppleStoreCallbacks appleStoreCallbacks, INativeAppleStore nativeStore) { }

}

