namespace System.Dynamic;

[Token(Token = "0x2000261")]
public abstract class DeleteIndexBinder : DynamicMetaObjectBinder
{

	[Address(RVA = "0x14170AC", Offset = "0x14170AC", Length = "0xBC")]
	[Token(Token = "0x6000BA3")]
	public virtual DynamicMetaObject Bind(DynamicMetaObject target, DynamicMetaObject[] args) { }

	[Address(RVA = "0x1417168", Offset = "0x1417168", Length = "0x10")]
	[Token(Token = "0x6000BA4")]
	public DynamicMetaObject FallbackDeleteIndex(DynamicMetaObject target, DynamicMetaObject[] indexes) { }

	[Token(Token = "0x6000BA5")]
	public abstract DynamicMetaObject FallbackDeleteIndex(DynamicMetaObject target, DynamicMetaObject[] indexes, DynamicMetaObject errorSuggestion) { }

}

