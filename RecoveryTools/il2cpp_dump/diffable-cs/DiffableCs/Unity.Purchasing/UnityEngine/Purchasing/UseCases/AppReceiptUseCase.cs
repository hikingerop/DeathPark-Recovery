namespace UnityEngine.Purchasing.UseCases;

[Token(Token = "0x2000134")]
internal class AppReceiptUseCase : IAppReceiptUseCase
{
	[FieldOffset(Offset = "0x10")]
	[Nullable(1)]
	[Token(Token = "0x40002AC")]
	private readonly IAppleAppReceiptViewer m_AppleAppReceiptViewer; //Field offset: 0x10

	[Address(RVA = "0x18D5A0C", Offset = "0x18D5A0C", Length = "0x28")]
	[NullableContext(1)]
	[Preserve]
	[Token(Token = "0x60003B0")]
	internal AppReceiptUseCase(IAppleAppReceiptViewer appleAppReceiptViewer) { }

	[Address(RVA = "0x18D5A34", Offset = "0x18D5A34", Length = "0xA0")]
	[NullableContext(2)]
	[Token(Token = "0x60003B1")]
	public override string AppReceipt() { }

}

