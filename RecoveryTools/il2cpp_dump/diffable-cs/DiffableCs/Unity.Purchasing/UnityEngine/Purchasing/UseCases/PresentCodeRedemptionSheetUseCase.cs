namespace UnityEngine.Purchasing.UseCases;

[Token(Token = "0x2000136")]
internal class PresentCodeRedemptionSheetUseCase : IPresentCodeRedemptionSheetUseCase
{
	[FieldOffset(Offset = "0x10")]
	[Nullable(1)]
	[Token(Token = "0x40002AE")]
	private readonly INativeAppleStore m_NativeAppleStore; //Field offset: 0x10

	[Address(RVA = "0x18D5AFC", Offset = "0x18D5AFC", Length = "0x28")]
	[NullableContext(1)]
	[Preserve]
	[Token(Token = "0x60003B3")]
	internal PresentCodeRedemptionSheetUseCase(INativeAppleStore nativeStore) { }

}

