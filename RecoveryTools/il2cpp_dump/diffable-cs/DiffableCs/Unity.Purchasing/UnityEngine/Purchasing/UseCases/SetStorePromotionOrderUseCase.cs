namespace UnityEngine.Purchasing.UseCases;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000130")]
internal class SetStorePromotionOrderUseCase : ISetStorePromotionOrderUseCase
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002A5")]
	private readonly INativeAppleStore m_NativeAppleStore; //Field offset: 0x10

	[Address(RVA = "0x18D5840", Offset = "0x18D5840", Length = "0x28")]
	[Preserve]
	[Token(Token = "0x60003AB")]
	internal SetStorePromotionOrderUseCase(INativeAppleStore nativeStore) { }

}

