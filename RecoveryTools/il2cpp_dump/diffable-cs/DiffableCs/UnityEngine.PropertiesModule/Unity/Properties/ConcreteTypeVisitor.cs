namespace Unity.Properties;

[Token(Token = "0x2000048")]
public abstract class ConcreteTypeVisitor : IPropertyBagVisitor
{

	[Address(RVA = "0x1AB08BC", Offset = "0x1AB08BC", Length = "0x8")]
	[Token(Token = "0x600012D")]
	protected ConcreteTypeVisitor() { }

	[Address(RVA = "0xF08B90", Offset = "0xF08B90", Length = "0x5C")]
	[Token(Token = "0x600012C")]
	private override void Unity.Properties.IPropertyBagVisitor.Visit(IPropertyBag<TContainer> properties, ref TContainer container) { }

	[Token(Token = "0x600012B")]
	protected abstract void VisitContainer(ref TContainer container) { }

}

