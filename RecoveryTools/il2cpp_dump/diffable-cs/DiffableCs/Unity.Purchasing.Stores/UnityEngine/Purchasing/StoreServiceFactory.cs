namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200006C")]
internal class StoreServiceFactory : IStoreServiceFactory
{
	[Nullable(2)]
	[Token(Token = "0x4000150")]
	private static StoreServiceFactory s_Instance; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2, 1, 1, 1, 1})]
	[Token(Token = "0x4000151")]
	private readonly Dictionary<String, Func`3<IRetryPolicy, IStoreWrapper, IStoreService>> m_StoreServiceInstantiationByName; //Field offset: 0x10

	[Address(RVA = "0x18C5574", Offset = "0x18C5574", Length = "0x1BC")]
	[Token(Token = "0x60001D6")]
	private StoreServiceFactory() { }

	[Address(RVA = "0x18C5A94", Offset = "0x18C5A94", Length = "0x358")]
	[Token(Token = "0x60001D9")]
	private static void AddStoreServiceDependencies(IDependencyInjectionService di, IRetryPolicy retryPolicy, IStoreWrapper store) { }

	[Address(RVA = "0x18C5778", Offset = "0x18C5778", Length = "0x224")]
	[Token(Token = "0x60001D7")]
	public override IStoreService Create(IStoreWrapper store, IRetryPolicy retryPolicy) { }

	[Address(RVA = "0x18C62E4", Offset = "0x18C62E4", Length = "0x5FC")]
	[Token(Token = "0x60001DB")]
	private static AppleStoreExtendedService CreateAppleStoreService(IRetryPolicy retryPolicy, IStoreWrapper store) { }

	[Address(RVA = "0x18C599C", Offset = "0x18C599C", Length = "0xF8")]
	[Token(Token = "0x60001D8")]
	private static StoreService CreateGenericStoreService(IRetryPolicy retryPolicy, IStoreWrapper storeWrapper) { }

	[Address(RVA = "0x18C5DEC", Offset = "0x18C5DEC", Length = "0x4F8")]
	[Token(Token = "0x60001DA")]
	private static GooglePlayStoreExtendedService CreateGoogleStoreService(IRetryPolicy retryPolicy, IStoreWrapper store) { }

	[Address(RVA = "0x18C550C", Offset = "0x18C550C", Length = "0x68")]
	[Token(Token = "0x60001D4")]
	internal static StoreServiceFactory Instance() { }

	[Address(RVA = "0x18C5730", Offset = "0x18C5730", Length = "0x48")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	[Token(Token = "0x60001D5")]
	private static void ResetStaticsOnLoad() { }

}

