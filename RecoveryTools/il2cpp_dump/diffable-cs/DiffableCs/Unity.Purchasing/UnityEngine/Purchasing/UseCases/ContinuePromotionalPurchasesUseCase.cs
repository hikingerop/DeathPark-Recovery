namespace UnityEngine.Purchasing.UseCases;

[Token(Token = "0x2000135")]
internal class ContinuePromotionalPurchasesUseCase : IContinuePromotionalPurchasesUseCase
{
	[FieldOffset(Offset = "0x10")]
	[Nullable(1)]
	[Token(Token = "0x40002AD")]
	private readonly INativeAppleStore m_NativeAppleStore; //Field offset: 0x10

	[Address(RVA = "0x18D5AD4", Offset = "0x18D5AD4", Length = "0x28")]
	[NullableContext(1)]
	[Preserve]
	[Token(Token = "0x60003B2")]
	internal ContinuePromotionalPurchasesUseCase(INativeAppleStore nativeStore) { }

}

