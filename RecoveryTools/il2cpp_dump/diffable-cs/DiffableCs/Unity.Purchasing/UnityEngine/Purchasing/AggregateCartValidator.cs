namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x200002E")]
public class AggregateCartValidator : ICartValidator
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000033")]
	private readonly List<ICartValidator> m_CartValidators; //Field offset: 0x10

	[Address(RVA = "0x18830F0", Offset = "0x18830F0", Length = "0x88")]
	[Token(Token = "0x600007F")]
	public AggregateCartValidator(ICartValidator[] cartValidators) { }

	[Address(RVA = "0x1883178", Offset = "0x1883178", Length = "0x234")]
	[Token(Token = "0x6000080")]
	public override void Validate(ICart cart) { }

}

