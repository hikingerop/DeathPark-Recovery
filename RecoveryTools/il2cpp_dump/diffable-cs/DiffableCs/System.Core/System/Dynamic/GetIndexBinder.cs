namespace System.Dynamic;

[Token(Token = "0x2000272")]
public abstract class GetIndexBinder : DynamicMetaObjectBinder
{

	[Address(RVA = "0x141CDE8", Offset = "0x141CDE8", Length = "0xB8")]
	[Token(Token = "0x6000C3A")]
	public virtual DynamicMetaObject Bind(DynamicMetaObject target, DynamicMetaObject[] args) { }

	[Address(RVA = "0x141CEA0", Offset = "0x141CEA0", Length = "0x10")]
	[Token(Token = "0x6000C3B")]
	public DynamicMetaObject FallbackGetIndex(DynamicMetaObject target, DynamicMetaObject[] indexes) { }

	[Token(Token = "0x6000C3C")]
	public abstract DynamicMetaObject FallbackGetIndex(DynamicMetaObject target, DynamicMetaObject[] indexes, DynamicMetaObject errorSuggestion) { }

}

