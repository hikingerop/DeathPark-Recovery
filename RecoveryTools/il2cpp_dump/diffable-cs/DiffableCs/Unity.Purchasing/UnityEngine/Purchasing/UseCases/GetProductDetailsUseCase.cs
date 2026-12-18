namespace UnityEngine.Purchasing.UseCases;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200012F")]
internal class GetProductDetailsUseCase : IGetProductDetailsUseCase
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002A4")]
	private readonly IAppleFetchProductsService m_FetchProductsService; //Field offset: 0x10

	[Address(RVA = "0x18D5818", Offset = "0x18D5818", Length = "0x28")]
	[Preserve]
	[Token(Token = "0x60003AA")]
	internal GetProductDetailsUseCase(IAppleFetchProductsService fetchProductsService) { }

}

