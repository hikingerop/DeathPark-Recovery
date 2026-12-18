namespace UnityEngine.Purchasing.UseCases;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200013A")]
internal class FetchStorefrontUseCase : IFetchStorefrontUseCase
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002B2")]
	private readonly IAppleStoreCallbacks m_AppleStoreCallbacks; //Field offset: 0x10

	[Address(RVA = "0x18D5B9C", Offset = "0x18D5B9C", Length = "0x28")]
	[Preserve]
	[Token(Token = "0x60003B7")]
	internal FetchStorefrontUseCase(IAppleStoreCallbacks appleStoreCallbacks) { }

}

