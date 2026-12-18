namespace UnityEngine.Purchasing.UseCases;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200012E")]
internal class GetIntroductoryPriceDictionaryUseCase : IGetIntroductoryPriceDictionaryUseCase
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002A3")]
	private readonly IAppleFetchProductsService m_FetchProductsService; //Field offset: 0x10

	[Address(RVA = "0x18D57F0", Offset = "0x18D57F0", Length = "0x28")]
	[Preserve]
	[Token(Token = "0x60003A9")]
	internal GetIntroductoryPriceDictionaryUseCase(IAppleFetchProductsService fetchProductsService) { }

}

