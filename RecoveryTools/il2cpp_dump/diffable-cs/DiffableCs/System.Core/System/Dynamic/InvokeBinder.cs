namespace System.Dynamic;

[Token(Token = "0x2000275")]
public abstract class InvokeBinder : DynamicMetaObjectBinder
{

	[Address(RVA = "0x141D058", Offset = "0x141D058", Length = "0xB8")]
	[Token(Token = "0x6000C48")]
	public virtual DynamicMetaObject Bind(DynamicMetaObject target, DynamicMetaObject[] args) { }

	[Token(Token = "0x6000C47")]
	public abstract DynamicMetaObject FallbackInvoke(DynamicMetaObject target, DynamicMetaObject[] args, DynamicMetaObject errorSuggestion) { }

	[Address(RVA = "0x141D048", Offset = "0x141D048", Length = "0x10")]
	[Token(Token = "0x6000C46")]
	public DynamicMetaObject FallbackInvoke(DynamicMetaObject target, DynamicMetaObject[] args) { }

}

