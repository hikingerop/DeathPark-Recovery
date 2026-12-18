namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000096")]
internal class GooglePlayStoreExtendedService : StoreService
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000F3")]
	private readonly IGooglePlayStoreSetObfuscatedIdUseCase m_GooglePlayStoreSetObfuscatedIdUseCase; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000F4")]
	private readonly IGooglePlayStoreConnectionUseCase m_GooglePlayStoreConnectionUseCase; //Field offset: 0x20

	[Address(RVA = "0x188F840", Offset = "0x188F840", Length = "0x3C")]
	[Preserve]
	[Token(Token = "0x60001C6")]
	internal GooglePlayStoreExtendedService(IGooglePlayStoreSetObfuscatedIdUseCase googlePlayStoreSetObfuscatedIdUseCase, IGooglePlayStoreConnectionUseCase googlePlayStoreConnectionUseCase, IStoreConnectUseCase connectUseCase) { }

}

