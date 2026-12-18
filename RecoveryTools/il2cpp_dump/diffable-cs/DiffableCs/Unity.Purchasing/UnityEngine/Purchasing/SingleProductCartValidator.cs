namespace UnityEngine.Purchasing;

[Token(Token = "0x2000031")]
public class SingleProductCartValidator : ICartValidator
{

	[Address(RVA = "0x18837B0", Offset = "0x18837B0", Length = "0x8")]
	[Token(Token = "0x6000087")]
	public SingleProductCartValidator() { }

	[Address(RVA = "0x18836A8", Offset = "0x18836A8", Length = "0x108")]
	[NullableContext(1)]
	[Token(Token = "0x6000086")]
	public override void Validate(ICart cart) { }

}

