namespace UnityEngine.Purchasing.UseCases;

[Token(Token = "0x2000138")]
internal class SimulateAskToBuyUseCase : ISimulateAskToBuyUseCase
{
	[FieldOffset(Offset = "0x10")]
	[Nullable(1)]
	[Token(Token = "0x40002B0")]
	private readonly IAppleStoreCallbacks m_AppleStoreCallbacks; //Field offset: 0x10

	[Address(RVA = "0x18D5B4C", Offset = "0x18D5B4C", Length = "0x28")]
	[NullableContext(1)]
	[Preserve]
	[Token(Token = "0x60003B5")]
	internal SimulateAskToBuyUseCase(IAppleStoreCallbacks appleStoreCallbacks) { }

}

