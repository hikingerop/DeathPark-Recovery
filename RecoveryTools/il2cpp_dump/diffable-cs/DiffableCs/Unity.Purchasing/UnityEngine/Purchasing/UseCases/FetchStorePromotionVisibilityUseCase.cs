namespace UnityEngine.Purchasing.UseCases;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200012D")]
internal class FetchStorePromotionVisibilityUseCase : IFetchStorePromotionVisibilityUseCase
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002A1")]
	private readonly IAppleStoreCallbacks m_AppleStoreCallbacks; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002A2")]
	private readonly INativeAppleStore m_NativeAppleStore; //Field offset: 0x18

	[Address(RVA = "0x18D57C4", Offset = "0x18D57C4", Length = "0x2C")]
	[Preserve]
	[Token(Token = "0x60003A8")]
	internal FetchStorePromotionVisibilityUseCase(IAppleStoreCallbacks appleStoreCallbacks, INativeAppleStore nativeStore) { }

}

