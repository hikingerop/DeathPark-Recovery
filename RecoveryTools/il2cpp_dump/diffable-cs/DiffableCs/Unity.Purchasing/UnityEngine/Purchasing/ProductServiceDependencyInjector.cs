namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200001A")]
internal class ProductServiceDependencyInjector
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000018")]
	private IStoreWrapper m_storeWrapper; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000019")]
	private IProductServiceFactoryManager m_ServiceFactoryManager; //Field offset: 0x18

	[Address(RVA = "0x187FE70", Offset = "0x187FE70", Length = "0x2C")]
	[Token(Token = "0x6000049")]
	internal ProductServiceDependencyInjector(IStoreWrapper storeWrapper) { }

	[Address(RVA = "0x187FF14", Offset = "0x187FF14", Length = "0x11C")]
	[Token(Token = "0x600004A")]
	internal IProductService CreateProductService() { }

}

