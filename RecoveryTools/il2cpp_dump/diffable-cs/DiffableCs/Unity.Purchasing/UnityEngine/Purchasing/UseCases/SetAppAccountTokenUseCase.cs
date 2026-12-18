namespace UnityEngine.Purchasing.UseCases;

[Token(Token = "0x200013B")]
internal class SetAppAccountTokenUseCase : ISetAppAccountTokenUseCase
{
	[FieldOffset(Offset = "0x10")]
	[Nullable(1)]
	[Token(Token = "0x40002B3")]
	private readonly IAppleStoreCallbacks m_AppleStoreCallbacks; //Field offset: 0x10

	[Address(RVA = "0x18D5BC4", Offset = "0x18D5BC4", Length = "0x28")]
	[NullableContext(1)]
	[Preserve]
	[Token(Token = "0x60003B8")]
	internal SetAppAccountTokenUseCase(IAppleStoreCallbacks appleStoreCallbacks) { }

}

