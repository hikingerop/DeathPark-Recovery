namespace UnityEngine.Purchasing.UseCases;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000132")]
internal class AppleRefreshAppReceiptUseCase : IRefreshAppReceiptUseCase
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002A8")]
	private readonly IAppleStoreCallbacks m_AppleStoreCallbacks; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002A9")]
	private readonly INativeAppleStore m_NativeAppleStore; //Field offset: 0x18

	[Address(RVA = "0x18D5894", Offset = "0x18D5894", Length = "0x2C")]
	[Preserve]
	[Token(Token = "0x60003AD")]
	internal AppleRefreshAppReceiptUseCase(IAppleStoreCallbacks appleStoreCallbacks, INativeAppleStore nativeStore) { }

}

