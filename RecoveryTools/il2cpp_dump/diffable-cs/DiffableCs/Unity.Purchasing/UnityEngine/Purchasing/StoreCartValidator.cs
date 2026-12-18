namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000035")]
internal class StoreCartValidator : ICartValidator
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000038")]
	private readonly string m_StoreName; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000039")]
	private readonly ICartValidator m_CartValidator; //Field offset: 0x18

	[Address(RVA = "0x18824A0", Offset = "0x18824A0", Length = "0x2C")]
	[Token(Token = "0x600008E")]
	public StoreCartValidator(string storeName, ICartValidator cartValidator) { }

	[Address(RVA = "0x18839FC", Offset = "0x18839FC", Length = "0x194")]
	[Token(Token = "0x600008F")]
	public override void Validate(ICart cart) { }

}

