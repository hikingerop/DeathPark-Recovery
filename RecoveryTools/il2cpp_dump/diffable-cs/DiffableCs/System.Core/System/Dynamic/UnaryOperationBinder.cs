namespace System.Dynamic;

[Token(Token = "0x2000279")]
public abstract class UnaryOperationBinder : DynamicMetaObjectBinder
{

	[Address(RVA = "0x141D4C4", Offset = "0x141D4C4", Length = "0xAC")]
	[Token(Token = "0x6000C5C")]
	public virtual DynamicMetaObject Bind(DynamicMetaObject target, DynamicMetaObject[] args) { }

	[Token(Token = "0x6000C5B")]
	public abstract DynamicMetaObject FallbackUnaryOperation(DynamicMetaObject target, DynamicMetaObject errorSuggestion) { }

	[Address(RVA = "0x141D4B4", Offset = "0x141D4B4", Length = "0x10")]
	[Token(Token = "0x6000C5A")]
	public DynamicMetaObject FallbackUnaryOperation(DynamicMetaObject target) { }

}

