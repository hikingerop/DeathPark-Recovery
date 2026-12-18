namespace UnityEngine.Purchasing.UseCases;

[Token(Token = "0x2000139")]
internal class CanMakePaymentsUseCase : ICanMakePaymentsUseCase
{
	[FieldOffset(Offset = "0x10")]
	[Nullable(1)]
	[Token(Token = "0x40002B1")]
	private readonly INativeAppleStore m_NativeAppleStore; //Field offset: 0x10

	[Address(RVA = "0x18D5B74", Offset = "0x18D5B74", Length = "0x28")]
	[NullableContext(1)]
	[Preserve]
	[Token(Token = "0x60003B6")]
	internal CanMakePaymentsUseCase(INativeAppleStore nativeStore) { }

}

