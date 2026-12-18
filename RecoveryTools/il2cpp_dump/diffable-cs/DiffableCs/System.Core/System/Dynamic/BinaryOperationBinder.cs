namespace System.Dynamic;

[Token(Token = "0x2000256")]
public abstract class BinaryOperationBinder : DynamicMetaObjectBinder
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000433")]
	private readonly ExpressionType <Operation>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000258")]
	public ExpressionType Operation
	{
		[Address(RVA = "0x1415CCC", Offset = "0x1415CCC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000B7E")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1415CE4", Offset = "0x1415CE4", Length = "0xE8")]
	[Token(Token = "0x6000B81")]
	public virtual DynamicMetaObject Bind(DynamicMetaObject target, DynamicMetaObject[] args) { }

	[Address(RVA = "0x1415CD4", Offset = "0x1415CD4", Length = "0x10")]
	[Token(Token = "0x6000B7F")]
	public DynamicMetaObject FallbackBinaryOperation(DynamicMetaObject target, DynamicMetaObject arg) { }

	[Token(Token = "0x6000B80")]
	public abstract DynamicMetaObject FallbackBinaryOperation(DynamicMetaObject target, DynamicMetaObject arg, DynamicMetaObject errorSuggestion) { }

	[Address(RVA = "0x1415CCC", Offset = "0x1415CCC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000B7E")]
	public ExpressionType get_Operation() { }

}

