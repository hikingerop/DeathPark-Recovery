namespace UnityEngine.Purchasing.UseCases.Interfaces;

[Token(Token = "0x2000148")]
internal class ClearAppleTransactionLogsUseCase : IClearAppleTransactionLogsUseCase
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002B4")]
	private readonly IAppleStoreCallbacks m_AppleStoreCallbacks; //Field offset: 0x10

	[Address(RVA = "0x18D5BEC", Offset = "0x18D5BEC", Length = "0x28")]
	[Preserve]
	[Token(Token = "0x60003BA")]
	internal ClearAppleTransactionLogsUseCase(IAppleStoreCallbacks appleStoreCallbacks) { }

}

