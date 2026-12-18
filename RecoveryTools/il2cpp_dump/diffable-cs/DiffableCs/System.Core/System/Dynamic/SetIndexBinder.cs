namespace System.Dynamic;

[Token(Token = "0x2000277")]
public abstract class SetIndexBinder : DynamicMetaObjectBinder
{

	[Address(RVA = "0x141D1D8", Offset = "0x141D1D8", Length = "0x12C")]
	[Token(Token = "0x6000C4F")]
	public virtual DynamicMetaObject Bind(DynamicMetaObject target, DynamicMetaObject[] args) { }

	[Address(RVA = "0x141D304", Offset = "0x141D304", Length = "0x10")]
	[Token(Token = "0x6000C50")]
	public DynamicMetaObject FallbackSetIndex(DynamicMetaObject target, DynamicMetaObject[] indexes, DynamicMetaObject value) { }

	[Token(Token = "0x6000C51")]
	public abstract DynamicMetaObject FallbackSetIndex(DynamicMetaObject target, DynamicMetaObject[] indexes, DynamicMetaObject value, DynamicMetaObject errorSuggestion) { }

}

