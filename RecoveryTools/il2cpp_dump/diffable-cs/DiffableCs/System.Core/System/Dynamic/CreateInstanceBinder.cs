namespace System.Dynamic;

[Token(Token = "0x2000260")]
public abstract class CreateInstanceBinder : DynamicMetaObjectBinder
{

	[Address(RVA = "0x1416FEC", Offset = "0x1416FEC", Length = "0xC0")]
	[Token(Token = "0x6000BA2")]
	public virtual DynamicMetaObject Bind(DynamicMetaObject target, DynamicMetaObject[] args) { }

	[Token(Token = "0x6000BA1")]
	public abstract DynamicMetaObject FallbackCreateInstance(DynamicMetaObject target, DynamicMetaObject[] args, DynamicMetaObject errorSuggestion) { }

	[Address(RVA = "0x1416FDC", Offset = "0x1416FDC", Length = "0x10")]
	[Token(Token = "0x6000BA0")]
	public DynamicMetaObject FallbackCreateInstance(DynamicMetaObject target, DynamicMetaObject[] args) { }

}

