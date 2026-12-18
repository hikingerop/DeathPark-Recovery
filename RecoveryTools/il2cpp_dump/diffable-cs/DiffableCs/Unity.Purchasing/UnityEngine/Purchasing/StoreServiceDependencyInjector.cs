namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000AA")]
internal class StoreServiceDependencyInjector
{
	[FieldOffset(Offset = "0x10")]
	[Nullable(2)]
	[Token(Token = "0x400010C")]
	private readonly IRetryPolicy m_RetryPolicy; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400010D")]
	private readonly IStoreWrapper m_Store; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400010E")]
	private IStoreServiceFactoryManager m_ServiceFactoryManager; //Field offset: 0x20

	[Address(RVA = "0x189038C", Offset = "0x189038C", Length = "0x34")]
	[Token(Token = "0x6000204")]
	internal StoreServiceDependencyInjector(IStoreWrapper storeWrapper, IRetryPolicy retryPolicy) { }

	[Address(RVA = "0x1890438", Offset = "0x1890438", Length = "0x120")]
	[Token(Token = "0x6000205")]
	internal IStoreService CreateStoreService() { }

}

