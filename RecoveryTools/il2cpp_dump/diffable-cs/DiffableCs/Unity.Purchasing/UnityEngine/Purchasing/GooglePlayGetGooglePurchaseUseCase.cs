namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000024")]
internal class GooglePlayGetGooglePurchaseUseCase
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400002B")]
	private readonly IStore m_Store; //Field offset: 0x10

	[Address(RVA = "0x1882238", Offset = "0x1882238", Length = "0x28")]
	[Preserve]
	[Token(Token = "0x600006D")]
	public GooglePlayGetGooglePurchaseUseCase(IStore store) { }

}

